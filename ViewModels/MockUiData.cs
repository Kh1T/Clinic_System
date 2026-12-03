using Microsoft.AspNetCore.Mvc.Rendering;

namespace Clinic_System.ViewModels;

public static class MockUiData
{
    public static IReadOnlyList<DoctorListItemViewModel> Doctors { get; } =
    [
        new()
        {
            Id = 1,
            FullName = "Dr. Amara Okafor",
            Specialization = "Cardiology",
            Email = "amara.okafor@clinic.test",
            Phone = "(555) 010-2201",
            IsActive = true
        },
        new()
        {
            Id = 2,
            FullName = "Dr. Liam Chen",
            Specialization = "Pediatrics",
            Email = "liam.chen@clinic.test",
            Phone = "(555) 010-2202",
            IsActive = true
        },
        new()
        {
            Id = 3,
            FullName = "Dr. Sofia Ramirez",
            Specialization = "Dermatology",
            Email = "sofia.ramirez@clinic.test",
            Phone = "(555) 010-2203",
            IsActive = true
        },
        new()
        {
            Id = 4,
            FullName = "Dr. Noah Patel",
            Specialization = "General Medicine",
            Email = "noah.patel@clinic.test",
            Phone = "(555) 010-2204",
            IsActive = true
        },
        new()
        {
            Id = 5,
            FullName = "Dr. Priya Nair",
            Specialization = "Neurology",
            Email = "priya.nair@clinic.test",
            Phone = "(555) 010-2205",
            IsActive = false
        }
    ];

    public static IReadOnlyList<PatientListItemViewModel> Patients { get; } =
    [
        new()
        {
            Id = 1,
            FullName = "Maria Santos",
            DateOfBirth = new DateTime(1989, 4, 12),
            Gender = "Female",
            Phone = "(555) 014-3301",
            Email = "maria.santos@example.test",
            RegisteredAt = DateTime.Today.AddMonths(-8)
        },
        new()
        {
            Id = 2,
            FullName = "James Carter",
            DateOfBirth = new DateTime(1976, 11, 3),
            Gender = "Male",
            Phone = "(555) 014-3302",
            Email = "james.carter@example.test",
            RegisteredAt = DateTime.Today.AddMonths(-5)
        },
        new()
        {
            Id = 3,
            FullName = "Aisha Rahman",
            DateOfBirth = new DateTime(2001, 7, 21),
            Gender = "Female",
            Phone = "(555) 014-3303",
            Email = "aisha.rahman@example.test",
            RegisteredAt = DateTime.Today.AddMonths(-2)
        },
        new()
        {
            Id = 4,
            FullName = "Daniel Kim",
            DateOfBirth = new DateTime(1965, 2, 17),
            Gender = "Male",
            Phone = "(555) 014-3304",
            Email = "daniel.kim@example.test",
            RegisteredAt = DateTime.Today.AddMonths(-1)
        },
        new()
        {
            Id = 5,
            FullName = "Grace Thompson",
            DateOfBirth = new DateTime(1994, 9, 30),
            Gender = "Female",
            Phone = "(555) 014-3305",
            Email = "grace.thompson@example.test",
            RegisteredAt = DateTime.Today.AddDays(-9)
        }
    ];

    public static IReadOnlyList<AppointmentRecordItemViewModel> Appointments { get; } =
    [
        new()
        {
            Id = 1,
            PatientName = "Maria Santos",
            DoctorName = "Dr. Amara Okafor",
            Specialization = "Cardiology",
            ScheduledAt = DateTime.Today.AddHours(10).AddMinutes(30),
            Reason = "Follow-up consultation",
            Status = "Scheduled"
        },
        new()
        {
            Id = 2,
            PatientName = "James Carter",
            DoctorName = "Dr. Noah Patel",
            Specialization = "General Medicine",
            ScheduledAt = DateTime.Today.AddHours(14),
            Reason = "Annual physical",
            Status = "Completed"
        },
        new()
        {
            Id = 3,
            PatientName = "Aisha Rahman",
            DoctorName = "Dr. Sofia Ramirez",
            Specialization = "Dermatology",
            ScheduledAt = DateTime.Today.AddDays(1).AddHours(9).AddMinutes(15),
            Reason = "Skin rash evaluation",
            Status = "Scheduled"
        },
        new()
        {
            Id = 4,
            PatientName = "Daniel Kim",
            DoctorName = "Dr. Amara Okafor",
            Specialization = "Cardiology",
            ScheduledAt = DateTime.Today.AddDays(2).AddHours(11),
            Reason = "Blood pressure review",
            Status = "Scheduled"
        },
        new()
        {
            Id = 5,
            PatientName = "Grace Thompson",
            DoctorName = "Dr. Liam Chen",
            Specialization = "Pediatrics",
            ScheduledAt = DateTime.Today.AddDays(1).AddHours(15).AddMinutes(30),
            Reason = "Vaccination",
            Status = "Scheduled"
        },
        new()
        {
            Id = 6,
            PatientName = "Aisha Rahman",
            DoctorName = "Dr. Noah Patel",
            Specialization = "General Medicine",
            ScheduledAt = DateTime.Today.AddDays(-1).AddHours(9),
            Reason = "Allergy consultation",
            Status = "Cancelled"
        },
        new()
        {
            Id = 7,
            PatientName = "Daniel Kim",
            DoctorName = "Dr. Priya Nair",
            Specialization = "Neurology",
            ScheduledAt = DateTime.Today.AddDays(-3).AddHours(13),
            Reason = "Migraine assessment",
            Status = "No-show"
        }
    ];

    public static IReadOnlyList<SelectListItem> PatientOptions =>
        Patients
            .Select(patient => new SelectListItem(patient.FullName, patient.Id.ToString()))
            .ToList();

    public static IReadOnlyList<SelectListItem> DoctorOptions =>
        Doctors
            .Where(doctor => doctor.IsActive)
            .Select(doctor => new SelectListItem($"{doctor.FullName} — {doctor.Specialization}", doctor.Id.ToString()))
            .ToList();

    public static IReadOnlyList<SelectListItem> StatusOptions { get; } =
    [
        new("All statuses", "all"),
        new("Scheduled", "Scheduled"),
        new("Completed", "Completed"),
        new("Cancelled", "Cancelled"),
        new("No-show", "No-show")
    ];
}
