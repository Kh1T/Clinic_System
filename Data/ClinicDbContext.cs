using Clinic_System.Models;
using Microsoft.EntityFrameworkCore;

namespace Clinic_System.Data;

public class ClinicDbContext(DbContextOptions<ClinicDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    public DbSet<Doctor> Doctors => Set<Doctor>();

    public DbSet<Patient> Patients => Set<Patient>();

    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(user => user.Id);
            entity.Property(user => user.Id).HasColumnName("id");
            entity.Property(user => user.Username).HasColumnName("username").HasMaxLength(50).IsRequired();
            entity.HasIndex(user => user.Username).IsUnique();
            entity.Property(user => user.PasswordHash).HasColumnName("password_hash").HasMaxLength(255).IsRequired();
            entity.Property(user => user.FullName).HasColumnName("full_name").HasMaxLength(100).IsRequired();
            entity.Property(user => user.Email).HasColumnName("email").HasMaxLength(100);
            entity.HasIndex(user => user.Email).IsUnique();
            entity.Property(user => user.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(user => user.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();
            entity.Property(user => user.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAddOrUpdate();
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.ToTable("doctors");
            entity.HasKey(doctor => doctor.Id);
            entity.Property(doctor => doctor.Id).HasColumnName("id");
            entity.Property(doctor => doctor.DoctorCode).HasColumnName("doctor_code").HasMaxLength(20).IsRequired();
            entity.HasIndex(doctor => doctor.DoctorCode).IsUnique();
            entity.Property(doctor => doctor.FullName).HasColumnName("full_name").HasMaxLength(100).IsRequired();
            entity.Property(doctor => doctor.Gender).HasColumnName("gender").HasMaxLength(10).IsRequired();
            entity.Property(doctor => doctor.Specialization).HasColumnName("specialization").HasMaxLength(100).IsRequired();
            entity.Property(doctor => doctor.Phone).HasColumnName("phone").HasMaxLength(20).IsRequired();
            entity.Property(doctor => doctor.Email).HasColumnName("email").HasMaxLength(100);
            entity.Property(doctor => doctor.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(doctor => doctor.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();
            entity.Property(doctor => doctor.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAddOrUpdate();
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.ToTable("patients");
            entity.HasKey(patient => patient.Id);
            entity.Property(patient => patient.Id).HasColumnName("id");
            entity.Property(patient => patient.PatientCode).HasColumnName("patient_code").HasMaxLength(20).IsRequired();
            entity.HasIndex(patient => patient.PatientCode).IsUnique();
            entity.Property(patient => patient.FullName).HasColumnName("full_name").HasMaxLength(100).IsRequired();
            entity.Property(patient => patient.Gender).HasColumnName("gender").HasMaxLength(10).IsRequired();
            entity.Property(patient => patient.DateOfBirth).HasColumnName("date_of_birth").HasColumnType("date").IsRequired();
            entity.Property(patient => patient.Phone).HasColumnName("phone").HasMaxLength(20).IsRequired();
            entity.Property(patient => patient.Email).HasColumnName("email").HasMaxLength(100);
            entity.Property(patient => patient.Address).HasColumnName("address").HasMaxLength(255);
            entity.Property(patient => patient.IsActive).HasColumnName("is_active").HasDefaultValue(true);
            entity.Property(patient => patient.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();
            entity.Property(patient => patient.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAddOrUpdate();
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.ToTable("appointments");
            entity.HasKey(appointment => appointment.Id);
            entity.Property(appointment => appointment.Id).HasColumnName("id");
            entity.Property(appointment => appointment.PatientId).HasColumnName("patient_id").IsRequired();
            entity.Property(appointment => appointment.DoctorId).HasColumnName("doctor_id").IsRequired();
            entity.Property(appointment => appointment.AppointmentDate).HasColumnName("appointment_date").HasColumnType("date").IsRequired();
            entity.Property(appointment => appointment.AppointmentTime).HasColumnName("appointment_time").HasColumnType("time").IsRequired();
            entity.Property(appointment => appointment.Status).HasColumnName("status").HasMaxLength(20).HasDefaultValue(AppointmentStatuses.Scheduled).IsRequired();
            entity.Property(appointment => appointment.Reason).HasColumnName("reason").HasMaxLength(255);
            entity.Property(appointment => appointment.Notes).HasColumnName("notes").HasColumnType("text");
            entity.Property(appointment => appointment.CreatedBy).HasColumnName("created_by").IsRequired();
            entity.Property(appointment => appointment.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAdd();
            entity.Property(appointment => appointment.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("CURRENT_TIMESTAMP").ValueGeneratedOnAddOrUpdate();
            entity.Property(appointment => appointment.OccupiedSlot)
                .HasColumnName("occupied_slot")
                .HasColumnType("tinyint")
                .HasComputedColumnSql("CASE WHEN status = 'Cancelled' THEN NULL ELSE 1 END", stored: true);

            entity.HasIndex(appointment => appointment.PatientId).HasDatabaseName("idx_appointment_patient");
            entity.HasIndex(appointment => appointment.AppointmentDate).HasDatabaseName("idx_appointment_date");
            entity.HasIndex(appointment => new
            {
                appointment.DoctorId,
                appointment.AppointmentDate,
                appointment.AppointmentTime,
                appointment.OccupiedSlot
            }).HasDatabaseName("uq_doctor_slot").IsUnique();

            entity.HasOne(appointment => appointment.Patient)
                .WithMany(patient => patient.Appointments)
                .HasForeignKey(appointment => appointment.PatientId)
                .HasConstraintName("fk_appointment_patient")
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(appointment => appointment.Doctor)
                .WithMany(doctor => doctor.Appointments)
                .HasForeignKey(appointment => appointment.DoctorId)
                .HasConstraintName("fk_appointment_doctor")
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(appointment => appointment.CreatedByUser)
                .WithMany(user => user.CreatedAppointments)
                .HasForeignKey(appointment => appointment.CreatedBy)
                .HasConstraintName("fk_appointment_user")
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
