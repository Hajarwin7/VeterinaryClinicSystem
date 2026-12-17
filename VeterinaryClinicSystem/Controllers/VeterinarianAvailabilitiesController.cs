
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Controllers;

[Authorize(Roles = "Admin")]
public class VeterinarianAvailabilitiesController : Controller
{
    private readonly IVeterinarianAvailabilityService _availabilityService;

    public VeterinarianAvailabilitiesController(
        IVeterinarianAvailabilityService availabilityService)
    {
        _availabilityService = availabilityService;
    }

    public async Task<IActionResult> Index(int veterinarianId)
    {
        var availabilities =
            await _availabilityService.GetByVeterinarianAsync(veterinarianId);

        ViewBag.VeterinarianId = veterinarianId;

        return View(availabilities);
    }

    [HttpGet]
    public IActionResult Create(int veterinarianId)
    {
        var model = new VeterinarianAvailabilityFormViewModel
        {
            VeterinarianId = veterinarianId
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        VeterinarianAvailabilityFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _availabilityService.AddAsync(model);

        if (!result)
        {
            ModelState.AddModelError(
                string.Empty,
                "The selected time is invalid or overlaps with another availability period.");

            return View(model);
        }

        TempData["Success"] = "Availability added successfully.";

        return RedirectToAction(
            nameof(Index),
            new { veterinarianId = model.VeterinarianId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, int veterinarianId)
    {
        var availabilities =
            await _availabilityService.GetByVeterinarianAsync(veterinarianId);

        var availability = availabilities.FirstOrDefault(a => a.Id == id);

        if (availability == null)
            return NotFound();

        ViewBag.AvailabilityId = id;

        var model = new VeterinarianAvailabilityFormViewModel
        {
            VeterinarianId = availability.VeterinarianId,
            DayOfWeek = availability.DayOfWeek,
            StartTime = availability.StartTime,
            EndTime = availability.EndTime
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        VeterinarianAvailabilityFormViewModel model)
    {
        ViewBag.AvailabilityId = id;

        if (!ModelState.IsValid)
            return View(model);

        var result = await _availabilityService.UpdateAsync(id, model);

        if (!result)
        {
            ModelState.AddModelError(
                string.Empty,
                "The selected time is invalid or overlaps with another availability period.");

            return View(model);
        }

        TempData["Success"] = "Availability updated successfully.";

        return RedirectToAction(
            nameof(Index),
            new { veterinarianId = model.VeterinarianId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int veterinarianId)
    {
        var result = await _availabilityService.DeleteAsync(id);

        TempData[result ? "Success" : "Error"] = result
            ? "Availability deleted successfully."
            : "Availability could not be found.";

        return RedirectToAction(
            nameof(Index),
            new { veterinarianId });
    }
}
