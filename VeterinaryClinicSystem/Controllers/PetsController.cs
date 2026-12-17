
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Controllers;

[Authorize(Roles = "Member")]
public class PetsController : Controller
{
    private readonly IPetManagementService _petService;

    public PetsController(IPetManagementService petService)
    {
        _petService = petService;
    }

    private string GetOwnerId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    public async Task<IActionResult> Index()
    {
        var pets = await _petService.GetPetsAsync(GetOwnerId());
        return View(pets);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new PetFormViewModel
        {
            DateOfBirth = DateTime.Today
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PetFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _petService.CreateAsync(model, GetOwnerId());

        if (!result)
        {
            ModelState.AddModelError(
                nameof(model.Photo),
                "The photo must be a valid JPG, JPEG, PNG, or WebP image up to 5 MB.");

            return View(model);
        }

        TempData["SuccessMessage"] = "Pet added successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var pet = await _petService.GetByIdAsync(id, GetOwnerId());

        if (pet == null)
            return NotFound();

        var model = new PetFormViewModel
        {
            Name = pet.Name,
            Species = pet.Species,
            Breed = pet.Breed,
            DateOfBirth = pet.DateOfBirth,
            Weight = pet.Weight
        };

        ViewBag.ExistingPhotoPath = pet.PhotoPath;

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PetFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var existingPet = await _petService.GetByIdAsync(id, GetOwnerId());

            if (existingPet == null)
                return NotFound();

            ViewBag.ExistingPhotoPath = existingPet.PhotoPath;
            return View(model);
        }

        var result = await _petService.UpdateAsync(id, model, GetOwnerId());

        if (!result)
        {
            var existingPet = await _petService.GetByIdAsync(id, GetOwnerId());

            if (existingPet == null)
                return NotFound();

            ViewBag.ExistingPhotoPath = existingPet.PhotoPath;

            ModelState.AddModelError(
                nameof(model.Photo),
                "The photo must be a valid JPG, JPEG, PNG, or WebP image up to 5 MB.");

            return View(model);
        }

        TempData["SuccessMessage"] = "Pet updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _petService.DeleteAsync(id, GetOwnerId());

        if (!result)
            return NotFound();

        TempData["SuccessMessage"] = "Pet deleted successfully.";

        return RedirectToAction(nameof(Index));
    }
}
