using Microsoft.AspNetCore.Mvc;
using Clinic_System.ViewModels;

namespace Clinic_System.Controllers;

public class PatientsController : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new PatientListViewModel { Patients = MockUiData.Patients });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new PatientFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(PatientFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        TempData["Success"] = $"{model.FullName} was registered as a patient.";
        return RedirectToAction(nameof(Index));
    }
}
