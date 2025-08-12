using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace HospitalMangement.Models;

public partial class HospitalbContext : DbContext
{
    public HospitalbContext()
    {
    }

    public HospitalbContext(DbContextOptions<HospitalbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<AppointmentDay> AppointmentDays { get; set; }

    public virtual DbSet<Doctor> Doctors { get; set; }

    public virtual DbSet<HrmAtdRosterScheduleEntry> HrmAtdRosterScheduleEntries { get; set; }

    public virtual DbSet<HrmAtdShift> HrmAtdShifts { get; set; }

    public virtual DbSet<HrmDefDesignation> HrmDefDesignations { get; set; }

    public virtual DbSet<HrmEmployee> HrmEmployees { get; set; }

    public virtual DbSet<Specialist> Specialists { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=Faruk-Abdullah;Database=Hospitalb;User=sa;Password=123;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.AppointmentId).HasName("PK__Appointm__8ECDFCC2F3AB33C1");

            entity.Property(e => e.DoctorId).HasMaxLength(10);

            entity.HasOne(d => d.Day).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.DayId)
                .HasConstraintName("FK__Appointme__DayId__440B1D61");

            entity.HasOne(d => d.Doctor).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.DoctorId)
                .HasConstraintName("FK__Appointme__Docto__44FF419A");
        });

        modelBuilder.Entity<AppointmentDay>(entity =>
        {
            entity.HasKey(e => e.DayId).HasName("PK__Appointm__BF3DD8C59996B713");

            entity.Property(e => e.DayNames).HasMaxLength(20);
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.DoctorId).HasName("PK__Doctors__2DC00EBF4388985B");

            entity.Property(e => e.DoctorId).HasMaxLength(10);
            entity.Property(e => e.Addres).HasMaxLength(200);
            entity.Property(e => e.DoctorName).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.Photo).HasMaxLength(200);
            entity.Property(e => e.VisitingFee).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Specialist).WithMany(p => p.Doctors)
                .HasForeignKey(d => d.SpecialistId)
                .HasConstraintName("FK__Doctors__Special__45F365D3");
        });

        modelBuilder.Entity<HrmAtdRosterScheduleEntry>(entity =>
        {
            entity.HasKey(e => e.AiId);

            entity.ToTable("HRM_ATD_RosterScheduleEntry");

            entity.Property(e => e.AiId)
                .ValueGeneratedOnAdd()
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("AI_ID");
            entity.Property(e => e.Date).HasColumnType("datetime");
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .HasColumnName("EmployeeID");
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.RosterScheduleCode).HasMaxLength(50);
        });

        modelBuilder.Entity<HrmAtdShift>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HRM_ATD_Shift");

            entity.Property(e => e.AbsentTime).HasColumnType("datetime");
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.LateTime).HasColumnType("datetime");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.ShiftCode).ValueGeneratedOnAdd();
            entity.Property(e => e.ShiftEndTime).HasColumnType("datetime");
            entity.Property(e => e.ShiftName).HasMaxLength(50);
            entity.Property(e => e.ShiftShortName).HasMaxLength(250);
            entity.Property(e => e.ShiftStartTime).HasColumnType("datetime");
            entity.Property(e => e.Wef)
                .HasColumnType("datetime")
                .HasColumnName("WEF");
        });

        modelBuilder.Entity<HrmDefDesignation>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HRM_Def_Designation");

            entity.Property(e => e.AiId)
                .ValueGeneratedOnAdd()
                .HasColumnName("AI_ID");
            entity.Property(e => e.DesignationCode).HasMaxLength(50);
            entity.Property(e => e.DesignationName).HasMaxLength(100);
            entity.Property(e => e.DesignationShortName).HasMaxLength(50);
            entity.Property(e => e.EntryDate).HasColumnType("datetime");
            entity.Property(e => e.ModifyDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<HrmEmployee>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("HRM_Employee");

            entity.Property(e => e.AiId)
                .ValueGeneratedOnAdd()
                .HasColumnName("AI_ID");
            entity.Property(e => e.DesignationCode).HasMaxLength(50);
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(50)
                .HasColumnName("EmployeeID");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Specialist>(entity =>
        {
            entity.HasKey(e => e.SpecialistId).HasName("PK__Speciali__7092086E81B191BB");

            entity.Property(e => e.SpecialistName).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
