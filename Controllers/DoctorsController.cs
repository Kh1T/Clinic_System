using Clinic_System.Data;
using Clinic_System.Models;
using Clinic_System.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Clinic_System.Controllers;

public class DoctorsController(ClinicDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var doctors = await db.Doctors
            .AsNoTracking()
            .OrderBy(doctor => doctor.FullName)
            .Select(doctor => new DoctorListItemViewModel
            {
                Id = doctor.Id,
                FullName = doctor.FullName,
                Specialization = doctor.Specialization,
                Email = doctor.Email,
                Phone = doctor.Phone,
                IsActive = doctor.IsActive
            })
            .ToListAsync();

        return View(new DoctorListViewModel { Doctors = doctors });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new DoctorFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DoctorFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        db.Doctors.Add(new Doctor
        {
            DoctorCode = GenerateCode("DR"),
            FullName = model.FullName.Trim(),
            Gender = model.Gender,
            Specialization = model.Specialization.Trim(),
            Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim(),
            Phone = model.Phone.Trim(),
            IsActive = true
        });

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsDuplicateEntry(ex))
        {
            ModelState.AddModelError(string.Empty, "A doctor with this email already exists.");
            return View(model);
        }

        TempData["Success"] = $"{model.FullName} was added to the doctor directory.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var doctor = await db.Doctors.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        if (doctor is null)
        {
            return NotFound();
        }

        return View(new DoctorFormViewModel
        {
            Id = doctor.Id,
            FullName = doctor.FullName,
            Gender = doctor.Gender,
            Specialization = doctor.Specialization,
            Email = doctor.Email,
            Phone = doctor.Phone
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, DoctorFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var doctor = await db.Doctors.FirstOrDefaultAsync(item => item.Id == id);
        if (doctor is null)
        {
            return NotFound();
        }

        doctor.FullName = model.FullName.Trim();
        doctor.Gender = model.Gender;
        doctor.Specialization = model.Specialization.Trim();
        doctor.Email = string.IsNullOrWhiteSpace(model.Email) ? null : model.Email.Trim();
        doctor.Phone = model.Phone.Trim();

        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (IsDuplicateEntry(ex))
        {
            ModelState.AddModelError(string.Empty, "A doctor with this email already exists.");
            return View(model);
        }

        TempData["Success"] = $"{model.FullName}'s profile was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var doctor = await db.Doctors.FirstOrDefaultAsync(item => item.Id == id);
        if (doctor is null)
        {
            return NotFound();
        }

        doctor.IsActive = !doctor.IsActive;
        await db.SaveChangesAsync();

        TempData["Success"] = doctor.IsActive
            ? $"{doctor.FullName} was marked active."
            : $"{doctor.FullName} was marked inactive.";

        return RedirectToAction(nameof(Index));
    }

    private static string GenerateCode(string prefix) =>
        $"{prefix}{Guid.NewGuid():N}"[..10].ToUpperInvariant();

    private static bool IsDuplicateEntry(DbUpdateException exception) =>
        exception.InnerException?.Message.Contains("Duplicate entry", StringComparison.OrdinalIgnoreCase) == true;
}
