using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Clinic_System.Models;
using Clinic_System.ViewModels;

namespace Clinic_System.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var now = DateTime.Now;
        var upcoming = MockUiData.Appointments
            .Where(appointment => appointment.Status == "Scheduled" && appointment.ScheduledAt >= now)
            .OrderBy(appointment => appointment.ScheduledAt)
            .Take(5)
            .ToList();

        return View(new DashboardViewModel
        {
            DoctorCount = MockUiData.Doctors.Count,
            ActiveDoctorCount = MockUiData.Doctors.Count(doctor => doctor.IsActive),
            PatientCount = MockUiData.Patients.Count,
            TodayAppointmentCount = MockUiData.Appointments.Count(appointment =>
                appointment.ScheduledAt.Date == DateTime.Today),
            ScheduledAppointmentCount = MockUiData.Appointments.Count(appointment =>
                appointment.Status == "Scheduled"),
            UpcomingAppointments = upcoming
        });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
