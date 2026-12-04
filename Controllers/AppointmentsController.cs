using Clinic_System.Data;
using Clinic_System.Models;
using Clinic_System.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Clinic_System.Controllers;

public class AppointmentsController(ClinicDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return RedirectToAction(nameof(Records));
    }

    [HttpGet]
    public async Task<IActionResult> Schedule()
    {
        return View(await BuildScheduleViewModelAsync(new ScheduleAppointmentViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Schedule(ScheduleAppointmentViewModel model)
    {
        if (model.ScheduledAt is { } scheduledAt)
        {
            if (scheduledAt < DateTime.Now)
            {
                ModelState.AddModelError(nameof(model.ScheduledAt), "Choose a date and time in the future.");
            }

            if (scheduledAt.Minute is not (0 or 30) || scheduledAt.Second != 0)
            {
                ModelState.AddModelError(nameof(model.ScheduledAt), "Appointments must start on the hour or half-hour.");
            }
        }

        var patient = model.PatientId is { } patientId
            ? await db.Patients.FirstOrDefaultAsync(item => item.Id == patientId && item.IsActive)
            : null;
        if (patient is null)
        {
            ModelState.AddModelError(nameof(model.PatientId), "Select an active patient.");
        }

        var doctor = model.DoctorId is { } doctorId
            ? await db.Doctors.FirstOrDefaultAsync(item => item.Id == doctorId && item.IsActive)
            : null;
        if (doctor is null)
        {
            ModelState.AddModelError(nameof(model.DoctorId), "Select an active doctor.");
        }

        var createdBy = await db.Users
            .Where(user => user.IsActive)
            .OrderBy(user => user.Id)
            .Select(user => (int?)user.Id)
            .FirstOrDefaultAsync();
        if (createdBy is null)
        {
            ModelState.AddModelError(string.Empty, "No active staff account exists to create appointments.");
        }

        if (!ModelState.IsValid || model.ScheduledAt is null || patient is null || doctor is null || createdBy is null)
        {
            return View(await BuildScheduleViewModelAsync(model));
        }

        db.Appointments.Add(new Appointment
        {
            PatientId = patient.Id,
            DoctorId = doctor.Id,
            AppointmentDate = model.ScheduledAt.Value.Date,
            AppointmentTime = model.ScheduledAt.Value.TimeOfDay,
            Status = AppointmentStatuses.Scheduled,
            Reason = model.Reason.Trim(),
            Notes = string.IsNullOrWhiteSpace(model.Notes) ? null : model.Notes.Trim(),
            CreatedBy = createdBy.Value
        });

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException?.Message.Contains("Duplicate entry", StringComparison.OrdinalIgnoreCase) == true)
        {
            ModelState.AddModelError(string.Empty, "That doctor already has an appointment at this time. Choose another slot.");
            return View(await BuildScheduleViewModelAsync(model));
        }

        TempData["Success"] = $"Appointment scheduled for {patient.FullName}.";
        return RedirectToAction(nameof(Records));
    }

    [HttpGet]
    public async Task<IActionResult> Records(string? search, string? status, DateOnly? date)
    {
        var statusValue = AppointmentStatuses.All
            .FirstOrDefault(item => item.Equals(status, StringComparison.OrdinalIgnoreCase)) ?? "all";

        var query = db.Appointments.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(appointment =>
                appointment.Patient.FullName.Contains(term) ||
                appointment.Doctor.FullName.Contains(term));
        }

        if (!statusValue.Equals("all", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(appointment => appointment.Status == statusValue);
        }

        if (date.HasValue)
        {
            var appointmentDate = date.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(appointment => appointment.AppointmentDate == appointmentDate);
        }

        var rows = await query
            .OrderByDescending(appointment => appointment.AppointmentDate)
            .ThenByDescending(appointment => appointment.AppointmentTime)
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

        return View(new AppointmentRecordsViewModel
        {
            Search = search,
            Status = statusValue,
            Date = date,
            Appointments = rows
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
                .ToList(),
            StatusOptions = BuildStatusOptions()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        if (status is not (AppointmentStatuses.Completed or AppointmentStatuses.Cancelled))
        {
            return BadRequest();
        }

        var appointment = await db.Appointments
            .Include(item => item.Patient)
            .FirstOrDefaultAsync(item => item.Id == id);
        if (appointment is null)
        {
            return NotFound();
        }

        if (appointment.Status != AppointmentStatuses.Scheduled)
        {
            TempData["Error"] = "Only scheduled appointments can be completed or cancelled.";
            return RedirectToAction(nameof(Records));
        }

        appointment.Status = status;
        await db.SaveChangesAsync();

        TempData["Success"] = status == AppointmentStatuses.Completed
            ? $"Appointment for {appointment.Patient.FullName} was marked completed."
            : $"Appointment for {appointment.Patient.FullName} was cancelled.";

        return RedirectToAction(nameof(Records));
    }

    private async Task<ScheduleAppointmentViewModel> BuildScheduleViewModelAsync(ScheduleAppointmentViewModel model)
    {
        model.ScheduledAt ??= DateTime.Today.AddDays(1).AddHours(9);

        var patients = await db.Patients
            .AsNoTracking()
            .Where(patient => patient.IsActive)
            .OrderBy(patient => patient.FullName)
            .Select(patient => new { patient.Id, patient.FullName })
            .ToListAsync();

        var doctors = await db.Doctors
            .AsNoTracking()
            .Where(doctor => doctor.IsActive)
            .OrderBy(doctor => doctor.FullName)
            .Select(doctor => new { doctor.Id, doctor.FullName, doctor.Specialization })
            .ToListAsync();

        model.PatientOptions = patients
            .Select(patient => new SelectListItem(patient.FullName, patient.Id.ToString()))
            .ToList();

        model.DoctorOptions = doctors
            .Select(doctor => new SelectListItem($"{doctor.FullName} - {doctor.Specialization}", doctor.Id.ToString()))
            .ToList();

        return model;
    }

    private static List<SelectListItem> BuildStatusOptions()
    {
        var options = new List<SelectListItem>
        {
            new("All statuses", "all")
        };

        options.AddRange(AppointmentStatuses.All.Select(status => new SelectListItem(status, status)));
        return options;
    }
}
