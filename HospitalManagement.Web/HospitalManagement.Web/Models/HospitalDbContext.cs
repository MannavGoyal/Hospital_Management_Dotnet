using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Web.Models;

public partial class HospitalDbContext : DbContext
{
    public HospitalDbContext()
    {
    }

    public HospitalDbContext(DbContextOptions<HospitalDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<LabBooking> LabBookings { get; set; }

    public virtual DbSet<LabBookingTest> LabBookingTests { get; set; }

    public virtual DbSet<Patient> Patients { get; set; }

    public virtual DbSet<PatientVisit> PatientVisits { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<TestMaster> TestMasters { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=HospitalDB;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LabBooking>(entity =>
        {
            entity.HasKey(e => e.BookingId).HasName("PK__LabBooki__73951ACD51053E22");

            entity.ToTable("LabBooking");

            entity.Property(e => e.BookingId).HasColumnName("BookingID");
            entity.Property(e => e.PatientName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Uhid)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("UHID");
            entity.Property(e => e.VisitId).HasColumnName("VisitID");

            entity.HasOne(d => d.Visit).WithMany(p => p.LabBookings)
                .HasForeignKey(d => d.VisitId)
                .HasConstraintName("Fk_LabBooking_Visit");
        });

        modelBuilder.Entity<LabBookingTest>(entity =>
        {
            entity.HasKey(e => e.TestBookingId).HasName("PK__LabBooki__E0204FBFE0C2CA01");

            entity.Property(e => e.TestBookingId).HasColumnName("TestBookingID");
            entity.Property(e => e.BookingId).HasColumnName("BookingID");
            entity.Property(e => e.TestName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Booking).WithMany(p => p.LabBookingTests)
                .HasForeignKey(d => d.BookingId)
                .HasConstraintName("FK__LabBookin__Booki__5EBF139D");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Patients__3214EC0738DAAF5E");

            entity.HasIndex(e => e.Uhid, "UQ_Patients_UHID").IsUnique();

            entity.HasOne(d => d.Doctor)
                  .WithMany()
                  .HasForeignKey(d => d.DoctorId)
                  .HasConstraintName("FK_Patients_Doctors");
            entity.Property(e => e.Disease)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.DoctorName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Uhid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UHID");
        });

        modelBuilder.Entity<PatientVisit>(entity =>
        {
            entity.HasKey(e => e.VisitId).HasName("PK__PatientV__C52F04C5B4E3133C");

            entity.Property(e => e.VisitId).HasColumnName("VisitID");
            entity.Property(e => e.DoctorName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.PatientName)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Tests)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Uhid)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("UHID");

            entity.HasOne(d => d.Uh).WithMany(p => p.PatientVisits)
                .HasPrincipalKey(p => p.Uhid)
                .HasForeignKey(d => d.Uhid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PatientVis__UHID__76969D2E");
        });

        modelBuilder.Entity<TestMaster>(entity =>
        {
            entity.HasKey(e => e.TestId);

            entity.ToTable("TestMaster");

            entity.Property(e => e.TestName)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Price)
                .HasColumnType("decimal(10,2)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
