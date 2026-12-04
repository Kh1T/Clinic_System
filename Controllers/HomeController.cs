using System.Diagnostics;
using Clinic_System.Data;
using Clinic_System.Models;
using Clinic_System.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinic_System.Controllers;

public class HomeController(ClinicDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var now = DateTime.Now;
        var today = now.Date;
        var currentTime = now.TimeOfDay;

        var upcomingRows = await db.Appointments
            .AsNoTracking()
            .Where(appointment => appointment.Status == AppointmentStatuses.Scheduled &&
                (appointment.AppointmentDate > today ||
                 (appointment.AppointmentDate == today && appointment.AppointmentTime >= currentTime)))
            .OrderBy(appointment => appointment.AppointmentDate)
            .ThenBy(appointment => appointment.AppointmentTime)
            .Take(5)
            .Select(appointment => new
            {
                appointment.Id,
                PatientName = appointment.Patient.FullName,
                DoctorName = appointment.Doctor.FullName,
                appointment.Doctor.Specialization,
                appointment.AppointmentDate,
                appointment.AppointmentTime,
                appointment.Reason,
                appointment.Status
            })
            .ToListAsync();

        return View(new DashboardViewModel
        {
            DoctorCount = await db.Doctors.CountAsync(),
            ActiveDoctorCount = await db.Doctors.CountAsync(doctor => doctor.IsActive),
            PatientCount = await db.Patients.CountAsync(),
            TodayAppointmentCount = await db.Appointments.CountAsync(appointment =>
                appointment.AppointmentDate == today),
            ScheduledAppointmentCount = await db.Appointments.CountAsync(appointment =>
                appointment.Status == AppointmentStatuses.Scheduled),
            UpcomingAppointments = upcomingRows
                .Select(appointment => new AppointmentRecordItemViewModel
                {
                    Id = appointment.Id,
                    PatientName = appointment.PatientName,
                    DoctorName = appointment.DoctorName,
                    Specialization = appointment.Specialization,
                    ScheduledAt = appointment.AppointmentDate.Add(appointment.AppointmentTime),
                    Reason = appointment.Reason ?? string.Empty,
                    Status = appointment.Status
                })
                .ToList()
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
