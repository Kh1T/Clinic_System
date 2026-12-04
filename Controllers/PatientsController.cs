using Clinic_System.Data;
using Clinic_System.Models;
using Clinic_System.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinic_System.Controllers;

public class PatientsController(ClinicDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var patients = await db.Patients
            .AsNoTracking()
            .OrderBy(patient => patient.FullName)
            .Select(patient => new PatientListItemViewModel
            {
                Id = patient.Id,
                FullName = patient.FullName,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                Phone = patient.Phone,
                Email = patient.Email,
                RegisteredAt = patient.CreatedAt
            })
            .ToListAsync();

        return View(new PatientListViewModel { Patients = patients });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new PatientFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PatientFormViewModel model)
    {
        if (model.DateOfBirth is not { } dateOfBirth)
        {
            ModelState.AddModelError(nameof(model.DateOfBirth), "Select a date of birth.");
            return View(model);
        }

        if (dateOfBirth > DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(nameof(model.DateOfBirth), "Date of birth cannot be in the future.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        db.Patients.Add(new Patient
        {
            PatientCode = GenerateCode("PT"),
            FullName = model.FullName.Trim(),
            DateOfBirth = dateOfBirth.ToDateTime(TimeOnly.MinValue),
            Gender = model.Gender,
            Phone = model.Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
            Address = string.IsNullOrWhiteSpace(model.Address) ? null : model.Address.Trim(),
            IsActive = true
        });

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsDuplicateEntry(ex))
        {
            ModelState.AddModelError(string.Empty, "A patient with this email already exists.");
            return View(model);
        }

        TempData["Success"] = $"{model.FullName} was registered as a patient.";
        return RedirectToAction(nameof(Index));
    }

    private static string GenerateCode(string prefix) =>
        $"{prefix}{Guid.NewGuid():N}"[..10].ToUpperInvariant();

    private static bool IsDuplicateEntry(DbUpdateException exception) =>
        exception.InnerException?.Message.Contains("Duplicate entry", StringComparison.OrdinalIgnoreCase) == true;
}
