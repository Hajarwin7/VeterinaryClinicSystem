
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

    // GET: /Veterinarians/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var veterinarian =
            await _veterinarianManagement.GetByIdAsync(id);

        if (veterinarian == null)
            return NotFound();

        var model = await _veterinarianManagement.GetFormDataAsync();

        model.Id = veterinarian.Id;
        model.FullName = veterinarian.User.FullName;
        model.Email = veterinarian.User.Email!;
        model.PhoneNumber = veterinarian.User.PhoneNumber;
        model.Bio = veterinarian.Bio;
        model.IsActive = veterinarian.IsActive;

        model.SelectedSpecialtyIds = veterinarian.VeterinarianSpecialties
            .Select(vs => vs.SpecialtyId)
            .ToList();

        model.SelectedServiceIds = veterinarian.VeterinarianServices
            .Select(vs => vs.ServiceId)
            .ToList();

        return View(model);
    }

    // POST: /Veterinarians/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        VeterinarianFormViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await LoadFormDataAsync(model);
            return View(model);
        }

        var result = await _veterinarianManagement.UpdateAsync(id, model);

        if (!result)
        {
            ModelState.AddModelError(
                string.Empty,
                "Unable to update the veterinarian. Check the email, specialties, and services.");

            await LoadFormDataAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] =
            "Veterinarian updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    // POST: /Veterinarians/Deactivate/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        var result =
            await _veterinarianManagement.DeactivateAsync(id);

        if (!result)
        {
            TempData["ErrorMessage"] =
                "Unable to deactivate the veterinarian.";

            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] =
            "Veterinarian deactivated successfully.";

        return RedirectToAction(nameof(Index));
    }


    // POST: /Veterinarians/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _veterinarianManagement.DeleteAsync(id);

        if (!result)
        {
            TempData["ErrorMessage"] =
                "Unable to delete this veterinarian. The veterinarian may have existing appointments.";

            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] =
            "Veterinarian deleted successfully.";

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
