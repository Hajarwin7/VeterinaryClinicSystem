
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Controllers;

[Authorize(Roles = "Admin")]
public class SpecialtiesController : Controller
{
    private readonly ISpecialtyCatalogService _specialtyCatalog;

    public SpecialtiesController(ISpecialtyCatalogService specialtyCatalog)
    {
        _specialtyCatalog = specialtyCatalog;
    }

    // GET: /Specialties
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var specialties = await _specialtyCatalog.GetAllAsync();
        return View(specialties);
    }

    // GET: /Specialties/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new SpecialtyFormViewModel());
    }

    // POST: /Specialties/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SpecialtyFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var specialty = new Specialty
        {
            Name = model.Name.Trim(),
            Description = model.Description?.Trim(),
            IsActive = model.IsActive
        };

        await _specialtyCatalog.CreateAsync(specialty);

        TempData["SuccessMessage"] = "Specialty created successfully.";

        return RedirectToAction(nameof(Index));
    }

    // GET: /Specialties/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var specialty = await _specialtyCatalog.GetByIdAsync(id.Value);

        if (specialty == null)
            return NotFound();

        var model = new SpecialtyFormViewModel
        {
            Id = specialty.Id,
            Name = specialty.Name,
            Description = specialty.Description,
            IsActive = specialty.IsActive
        };

        return View(model);
    }

    // POST: /Specialties/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        SpecialtyFormViewModel model)
    {
        if (id != model.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(model);

        var specialty = new Specialty
        {
            Name = model.Name.Trim(),
            Description = model.Description?.Trim(),
            IsActive = model.IsActive
        };

        bool updated = await _specialtyCatalog.UpdateAsync(id, specialty);

        if (!updated)
            return NotFound();

        TempData["SuccessMessage"] = "Specialty updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    // GET: /Specialties/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var specialty = await _specialtyCatalog.GetByIdAsync(id.Value);

        if (specialty == null)
            return NotFound();

        return View(specialty);
    }

    // POST: /Specialties/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        bool deleted = await _specialtyCatalog.DeleteAsync(id);

        if (!deleted)
        {
            var specialty = await _specialtyCatalog.GetByIdAsync(id);

            if (specialty == null)
                return NotFound();

            TempData["InfoMessage"] =
                "This specialty is assigned to one or more veterinarians and cannot be deleted.";
        }
        else
        {
            TempData["SuccessMessage"] = "Specialty deleted successfully.";
        }

        return RedirectToAction(nameof(Index));
    }
}
