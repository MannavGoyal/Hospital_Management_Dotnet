# Indus Hospital Management System

A Hospital Management System developed during my internship at **Indus Hospital** using **C#/.NET and SQL Server**. The system was designed to digitize and streamline hospital workflows such as patient registration, patient visits, laboratory test booking, and related record management.

This project is an independently developed prototype created during my internship at Indus Hospital to learn and demonstrate the organization's .NET technology stack. It is not the production hospital management system and does not contain production data or proprietary production code.

## Overview

This project started as a **Windows Forms desktop application** and was later developed into a web-based application using **ASP.NET Core MVC and Entity Framework Core**.

The application manages patient information and their associated visits and laboratory bookings while maintaining relationships between different hospital records through a SQL Server database.

## Features

* Patient registration and management
* Automatic generation of unique UHIDs
* Patient information validation
* Patient visit management
* Laboratory test booking
* Multiple laboratory tests associated with a booking
* Patient visit and laboratory record management
* SQL Server database integration
* Entity Framework Core database access
* MVC-based web architecture
* CRUD operations for hospital records
* Prevention of duplicate patient records
* Structured relational database design

## Modules

### Patient Registration

The patient module allows hospital staff to register and manage patient information such as:

* Patient Name
* Phone Number
* Age
* Gender
* Disease/Diagnosis
* UHID

The system generates a unique **UHID (Unique Hospital Identification)** for each patient and validates patient information before storing it.

### Patient Visits

The visit module maintains records of individual patient visits and associates them with the corresponding patient using the UHID.

This allows multiple visits to be maintained for the same patient without duplicating the patient's primary information.

### Laboratory Booking

The laboratory module allows staff to create laboratory bookings for patients and associate multiple tests with a single booking.

The database uses separate entities for laboratory bookings and the tests associated with each booking.

## Technology Stack

| Technology            | Usage                       |
| --------------------- | --------------------------- |
| C#                    | Application development     |
| .NET 8                | Application framework       |
| ASP.NET Core MVC      | Web application             |
| Entity Framework Core | ORM and database operations |
| SQL Server            | Database                    |
| HTML/CSS              | Frontend                    |
| Razor Views           | Dynamic web pages           |
| Visual Studio         | Development environment     |
| Git/GitHub            | Version control             |

## Application Architecture

The web application follows the **Model-View-Controller (MVC)** architecture.

```text
                ┌─────────────────────┐
                │       Browser       │
                └──────────┬──────────┘
                           │
                           ▼
                ┌─────────────────────┐
                │      Controllers    │
                │                     │
                │ PatientController   │
                │ VisitController     │
                │ LabBookingController│
                └──────────┬──────────┘
                           │
                           ▼
                ┌─────────────────────┐
                │       Models        │
                │                     │
                │ Patient             │
                │ PatientVisit        │
                │ LabBooking          │
                │ LabBookingTest      │
                └──────────┬──────────┘
                           │
                           ▼
                ┌─────────────────────┐
                │   Entity Framework  │
                │        Core         │
                └──────────┬──────────┘
                           │
                           ▼
                ┌─────────────────────┐
                │     SQL Server      │
                │     HospitalDB      │
                └─────────────────────┘
```

## Database Structure

The application uses a relational SQL Server database.

The primary entities include:

```text
Patients
   │
   ├── PatientVisits
   │        │
   │        └── LabBookings
   │                 │
   │                 └── LabBookingTests
   │
   └── Patient Information
```

The relationships ensure that patient records, visits, and laboratory bookings remain connected and can be retrieved through their associated identifiers.

## Controllers

The ASP.NET Core MVC application contains dedicated controllers for the major modules:

### PatientController

Handles:

* Patient registration
* Patient listing
* Patient information
* UHID generation
* Duplicate phone-number validation
* Adding patient visits

### VisitController

Handles:

* Patient visit records
* Creating and managing visits
* Retrieving patient visit information

### LabBookingController

Handles:

* Laboratory bookings
* Laboratory test selection
* Saving test-booking information
* Managing booking-related records

## Project Structure

```text
Indus-Hospital-Management-System/
│
├── Controllers/
│   ├── PatientController.cs
│   ├── VisitController.cs
│   └── LabBookingController.cs
│
├── Models/
│   ├── Patient.cs
│   ├── PatientVisit.cs
│   ├── LabBooking.cs
│   └── LabBookingTest.cs
│
├── Views/
│   ├── Patient/
│   ├── Visit/
│   ├── LabBooking/
│   └── Shared/
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── ...
│
├── Data/
│
├── appsettings.json
├── Program.cs
└── README.md
```

## Key Implementation Details

### Unique UHID Generation

Each patient is assigned a unique Hospital ID during registration. This identifier is subsequently used to associate the patient's visits and other hospital records.

### Duplicate Patient Validation

The registration workflow validates existing patient information to reduce duplicate records, including checking for previously registered phone numbers.

### Relational Data Management

Entity Framework Core is used to work with relationships between patients, visits, laboratory bookings, and individual laboratory tests.

This allows the application to maintain structured hospital data instead of storing all information in a single table.

## Screenshots

Screenshots of the application:

### Patient Registration

<img width="1877" height="958" alt="image" src="https://github.com/user-attachments/assets/8f9741bf-647d-4afd-9717-ab07cef9db3f" />


```text
screenshots/patient-registration.png
```

### Patient Records

<img width="1870" height="958" alt="image" src="https://github.com/user-attachments/assets/055c0468-5b4d-4b8c-8f6e-6bc0c312fff4" />


```text
screenshots/patient-list.png
```

### Patient Visits

<img width="1872" height="957" alt="image" src="https://github.com/user-attachments/assets/a367f968-a477-4175-be74-8c7c03444e9e" />


```text
screenshots/patient-visits.png
```

### Laboratory Booking

<img width="1870" height="958" alt="image" src="https://github.com/user-attachments/assets/9cefe08f-fff6-48b2-a649-61e4fd35a196" />


```text
screenshots/lab-booking.png
```

## Running the Project

### Prerequisites

Make sure the following are installed:

* .NET 8 SDK
* Visual Studio 2022 or later
* SQL Server
* SQL Server Management Studio (SSMS)

### Setup

Clone the repository:

```bash
git clone <https://github.com/MannavGoyal/Hospital_Management_Dotnet>
```

Navigate to the project directory:

```bash
cd <Hospital_Management_Dotnet
>
```

Restore the required packages:

```bash
dotnet restore
```

Configure the SQL Server connection string in:

```text
appsettings.json
```

Create or restore the required `HospitalDB` database and ensure that the database schema matches the Entity Framework models.

Run the application:

```bash
dotnet run
```

Alternatively, open the solution in Visual Studio and run the project using the configured development profile.

## Security Note

Database connection strings and other sensitive configuration values should **not** be committed to GitHub.

For local development, configure the connection string through an appropriate local configuration mechanism or user secrets.

## Internship Contribution

This project was developed as part of my internship at **Indus Hospital**, where I worked on developing hospital workflow forms and implementing the underlying application and database functionality using C#/.NET and SQL Server.

My work included developing application forms, implementing data-entry and validation workflows, connecting the application with the relational database, and working with patient, visit, and laboratory records.

The project provided practical experience in:

* C# application development
* .NET development
* ASP.NET Core MVC
* Entity Framework Core
* SQL Server
* Relational database design
* CRUD operations
* MVC architecture
* Git and GitHub
* Developing software for real-world organizational workflows

## Future Improvements

Potential improvements include:

* Role-based authentication and authorization
* Doctor and staff management
* Appointment scheduling
* Prescription management
* Billing and payment management
* Advanced laboratory reporting
* Dashboard and analytics
* Audit logging
* Improved search and filtering
* Deployment to a production server

## Disclaimer

This repository represents a software project developed during an internship. Any patient-related information, credentials, connection strings, or other confidential hospital information should be removed before public distribution.

## Author

**Mannav Goyal**

B.Tech Computer Science Engineering

Developed during internship at **Indus Hospital**
