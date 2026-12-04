namespace Clinic_System.Models.ViewModels;

public class DashboardViewModel
{
    public int DoctorCount { get; init; }

    public int ActiveDoctorCount { get; init; }

    public int PatientCount { get; init; }

    public int TodayAppointmentCount { get; init; }

    public int ScheduledAppointmentCount { get; init; }

    public IReadOnlyList<AppointmentRecordItemViewModel> UpcomingAppointments { get; init; } = [];
}
