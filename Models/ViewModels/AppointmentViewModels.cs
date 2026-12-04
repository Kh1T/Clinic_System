using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Clinic_System.Models.ViewModels;

public class ScheduleAppointmentViewModel
{
    [Required(ErrorMessage = "Select a patient.")]
    [Display(Name = "Patient")]
    public int? PatientId { get; set; }

    [Required(ErrorMessage = "Select a doctor.")]
    [Display(Name = "Doctor")]
    public int? DoctorId { get; set; }

    [Required(ErrorMessage = "Choose a date and time.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Date and time")]
    public DateTime? ScheduledAt { get; set; }

    [Required(ErrorMessage = "Enter the reason for the visit.")]
    [StringLength(200, ErrorMessage = "Keep the reason under 200 characters.")]
    [Display(Name = "Reason for visit")]
    public string Reason { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Keep notes under 500 characters.")]
    [Display(Name = "Notes")]
    public string? Notes { get; set; }

    [BindNever]
    public IReadOnlyList<SelectListItem> PatientOptions { get; set; } = [];

    [BindNever]
    public IReadOnlyList<SelectListItem> DoctorOptions { get; set; } = [];
}

public class AppointmentRecordItemViewModel
{
    public int Id { get; init; }

    public required string PatientName { get; init; }

    public required string DoctorName { get; init; }

    public required string Specialization { get; init; }

    public DateTime ScheduledAt { get; init; }

    public required string Reason { get; init; }

    public required string Status { get; init; }

    public string StatusBadgeClass => Status switch
    {
        "Scheduled" => "text-bg-primary",
        "Completed" => "text-bg-success",
        "Cancelled" => "text-bg-secondary",
        "No-Show" => "text-bg-danger",
        _ => "text-bg-light"
    };

    public string PatientInitials
    {
        get
        {
            var parts = PatientName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length switch
            {
                0 => "?",
                1 => parts[0][..1].ToUpperInvariant(),
                _ => string.Concat(parts[0][..1], parts[^1][..1]).ToUpperInvariant()
            };
        }
    }
}

public class AppointmentRecordsViewModel
{
    public string? Search { get; init; }

    public string Status { get; init; } = "all";

    public DateOnly? Date { get; init; }

    public IReadOnlyList<AppointmentRecordItemViewModel> Appointments { get; init; } = [];

    public IReadOnlyList<SelectListItem> StatusOptions { get; init; } = [];

    public int TotalCount => Appointments.Count;

    public int ScheduledCount => Appointments.Count(appointment => appointment.Status == "Scheduled");

    public int CompletedCount => Appointments.Count(appointment => appointment.Status == "Completed");
}
