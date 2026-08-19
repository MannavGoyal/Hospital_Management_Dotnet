-- Migration script: move PatientVisits.Tests into LabBooking and LabBookingTests
-- Run this in SSMS (or your SQL client) against HospitalDB. Review results before dropping columns.
-- Requirements: SQL Server 2016+ for STRING_SPLIT. If older, use a split function.

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- 1) Create LabBooking table if it doesn't exist
IF OBJECT_ID('dbo.LabBooking','U') IS NULL
BEGIN
	CREATE TABLE dbo.LabBooking
	(
		BookingID INT IDENTITY(1,1) PRIMARY KEY,
		UHID NVARCHAR(50) NOT NULL,
		PatientName NVARCHAR(200) NULL,
		BookingDate DATETIME2 DEFAULT SYSUTCDATETIME(),
		VisitID INT NULL
	);
END

-- 2) Create LabBookingTests if it doesn't exist
IF OBJECT_ID('dbo.LabBookingTests','U') IS NULL
BEGIN
	CREATE TABLE dbo.LabBookingTests
	(
		TestID INT IDENTITY(1,1) PRIMARY KEY,
		BookingID INT NOT NULL,
		TestName NVARCHAR(200) NOT NULL
		-- Add FK after data verification if desired
	);
END

-- 3) Collect PatientVisits rows that have Tests text
IF OBJECT_ID('tempdb..#ToMigrate') IS NOT NULL DROP TABLE #ToMigrate;
CREATE TABLE #ToMigrate(
	VisitID INT PRIMARY KEY,
	Tests NVARCHAR(MAX)
);

INSERT INTO #ToMigrate(VisitID, Tests)
SELECT VisitID, Tests
FROM dbo.PatientVisits pv
WHERE pv.Tests IS NOT NULL
  AND LTRIM(RTRIM(pv.Tests)) <> '';

-- 4) Insert LabBooking rows for those visits that don't already have a LabBooking with the same VisitID
IF OBJECT_ID('tempdb..#Bookings') IS NOT NULL DROP TABLE #Bookings;
CREATE TABLE #Bookings(VisitID INT, BookingID INT);

INSERT INTO dbo.LabBooking (UHID, PatientName, BookingDate, VisitID)
OUTPUT inserted.VisitID, inserted.BookingID INTO #Bookings(VisitID, BookingID)
SELECT pv.UHID, pv.PatientName, pv.VisitDate, pv.VisitID
FROM dbo.PatientVisits pv
WHERE pv.VisitID IN (SELECT VisitID FROM #ToMigrate)
  AND NOT EXISTS (SELECT 1 FROM dbo.LabBooking lb WHERE lb.VisitID = pv.VisitID);

-- 5) For any visits that already had a LabBooking (VisitID match), map those BookingIDs
INSERT INTO #Bookings(VisitID, BookingID)
SELECT t.VisitID, lb.BookingID
FROM #ToMigrate t
JOIN dbo.LabBooking lb ON lb.VisitID = t.VisitID
WHERE NOT EXISTS (SELECT 1 FROM #Bookings b WHERE b.VisitID = t.VisitID);

-- 6) Split tests and insert into LabBookingTests
-- Note: STRING_SPLIT returns rows; trim values to remove whitespace
INSERT INTO dbo.LabBookingTests (BookingID, TestName)
SELECT b.BookingID, LTRIM(RTRIM(s.value))
FROM #ToMigrate t
JOIN #Bookings b ON b.VisitID = t.VisitID
CROSS APPLY STRING_SPLIT(t.Tests, ',') s
WHERE LTRIM(RTRIM(s.value)) <> '';

-- 7) Optional: add FK constraint for LabBookingTests -> LabBooking (uncomment after verification)
-- ALTER TABLE dbo.LabBookingTests
-- ADD CONSTRAINT FK_LabBookingTests_LabBooking FOREIGN KEY (BookingID) REFERENCES dbo.LabBooking(BookingID);

COMMIT TRANSACTION;

PRINT 'Migration complete. Verify LabBooking and LabBookingTests data BEFORE dropping PatientVisits.Tests column.';

-- AFTER you verify data is correct, you can drop the Tests column from PatientVisits:
-- ALTER TABLE dbo.PatientVisits DROP COLUMN Tests;

-- Also consider adding indexes and foreign keys after data cleanup:
-- ALTER TABLE dbo.LabBooking ADD CONSTRAINT FK_LabBooking_PatientVisits FOREIGN KEY (VisitID) REFERENCES dbo.PatientVisits(VisitID);
-- ALTER TABLE dbo.LabBooking ADD INDEX IX_LabBooking_UHID (UHID);

GO
