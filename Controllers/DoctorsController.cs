using Microsoft.AspNetCore.Mvc;
using Clinic_System.ViewModels;

namespace Clinic_System.Controllers;

public class DoctorsController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new DoctorListViewModel { Doctors = MockUiData.Doctors });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new DoctorFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(DoctorFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        TempData["Success"] = $"{model.FullName} was added to the doctor directory.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var doctor = MockUiData.Doctors.FirstOrDefault(item => item.Id == id);
        if (doctor is null)
        {
            return NotFound();
        }

        return View(new DoctorFormViewModel
        {
            Id = doctor.Id,
            FullName = doctor.FullName,
            Specialization = doctor.Specialization,
            Email = doctor.Email,
            Phone = doctor.Phone
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, DoctorFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        TempData["Success"] = $"{model.FullName}'s profile was updated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ToggleActive(int id)
    {
        var doctor = MockUiData.Doctors.FirstOrDefault(item => item.Id == id);
        if (doctor is null)
        {
            return NotFound();
        }

        TempData["Success"] = doctor.IsActive
            ? $"{doctor.FullName} was marked inactive."
            : $"{doctor.FullName} was marked active.";

        return RedirectToAction(nameof(Index));
    }
}
