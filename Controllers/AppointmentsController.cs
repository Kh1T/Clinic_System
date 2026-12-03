using Microsoft.AspNetCore.Mvc;
using Clinic_System.ViewModels;

namespace Clinic_System.Controllers;

public class AppointmentsController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return RedirectToAction(nameof(Records));
    }

    [HttpGet]
    public IActionResult Schedule()
    {
        return View(BuildScheduleViewModel(new ScheduleAppointmentViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Schedule(ScheduleAppointmentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(BuildScheduleViewModel(model));
        }

        var patient = MockUiData.Patients.FirstOrDefault(item => item.Id == model.PatientId);
        TempData["Success"] = patient is null
            ? "Appointment scheduled."
            : $"Appointment scheduled for {patient.FullName}.";

        return RedirectToAction(nameof(Records));
    }

    [HttpGet]
    public IActionResult Records(string? search, string? status, DateTime? date)
    {
        var statusValue = string.IsNullOrWhiteSpace(status) ? "all" : status;
        var appointments = MockUiData.Appointments.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            appointments = appointments.Where(appointment =>
                appointment.PatientName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                appointment.DoctorName.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (!statusValue.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            appointments = appointments.Where(appointment =>
                appointment.Status.Equals(statusValue, StringComparison.OrdinalIgnoreCase));
        }

        if (date.HasValue)
        {
            appointments = appointments.Where(appointment =>
                appointment.ScheduledAt.Date == date.Value.Date);
        }

        return View(new AppointmentRecordsViewModel
        {
            Search = search,
            Status = statusValue,
            Date = date,
            Appointments = appointments.OrderByDescending(appointment => appointment.ScheduledAt).ToList(),
            StatusOptions = MockUiData.StatusOptions
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateStatus(int id, string status)
    {
        var appointment = MockUiData.Appointments.FirstOrDefault(item => item.Id == id);
        if (appointment is null)
        {
            return NotFound();
        }

        if (status is not ("Completed" or "Cancelled"))
        {
            return BadRequest();
        }

        TempData["Success"] = status == "Completed"
            ? $"Appointment for {appointment.PatientName} was marked completed."
            : $"Appointment for {appointment.PatientName} was cancelled.";

        return RedirectToAction(nameof(Records));
    }

    private static ScheduleAppointmentViewModel BuildScheduleViewModel(ScheduleAppointmentViewModel model)
    {
        model.ScheduledAt ??= DateTime.Today.AddDays(1).AddHours(9);
        model.PatientOptions = MockUiData.PatientOptions;
        model.DoctorOptions = MockUiData.DoctorOptions;
        return model;
    }
}
