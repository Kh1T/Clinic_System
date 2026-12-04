namespace Clinic_System.Models;

public static class AppointmentStatuses
{
    public const string Scheduled = "Scheduled";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
    public const string NoShow = "No-Show";

    public static readonly IReadOnlyList<string> All =
    [
        Scheduled,
        Completed,
        Cancelled,
        NoShow
    ];
}
