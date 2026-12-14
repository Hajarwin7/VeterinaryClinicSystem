
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Controllers;

[Authorize(Roles = "Admin")]
public class VeterinariansController : Controller
{
    private readonly IVeterinarianManagementService _veterinarianManagement;

    public VeterinariansController(
        IVeterinarianManagementService veterinarianManagement)
    {
        _veterinarianManagement = veterinarianManagement;
    }

    // GET: /Veterinarians
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var veterinarians =
            await _veterinarianManagement.GetAllAsync();

        return View(veterinarians);
    }

    // GET: /Veterinarians/Create
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = await _veterinarianManagement.GetFormDataAsync();

        return View(model);
    }

    // POST: /Veterinarians/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        VeterinarianFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadFormDataAsync(model);
            return View(model);
        }

        var result = await _veterinarianManagement.CreateAsync(model);

        if (!result)
        {
            ModelState.AddModelError(
                string.Empty,
                "Unable to create the veterinarian. Check the email, password requirements, specialties, and services.");

            await LoadFormDataAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] =
            "Veterinarian created successfully.";

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadFormDataAsync(
        VeterinarianFormViewModel model)
    {
        var formData =
            await _veterinarianManagement.GetFormDataAsync();

        model.AvailableSpecialties = formData.AvailableSpecialties;
        model.AvailableServices = formData.AvailableServices;
    }
}
