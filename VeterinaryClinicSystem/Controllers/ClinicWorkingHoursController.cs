using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Controllers;

[Authorize(Roles = "Admin")]
public class ClinicWorkingHoursController : Controller
{
    private readonly IClinicWorkingHoursService _workingHoursService;

    public ClinicWorkingHoursController(
        IClinicWorkingHoursService workingHoursService)
    {
        _workingHoursService = workingHoursService;
    }

    public async Task<IActionResult> Index()
    {
        var workingHours = await _workingHoursService.GetAllAsync();
        return View(workingHours);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ClinicWorkingHourFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ClinicWorkingHourFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _workingHoursService.AddAsync(model);

        if (!result)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid working hours or overlapping time period.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Working hours added successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var workingHour = (await _workingHoursService.GetAllAsync())
            .FirstOrDefault(h => h.Id == id);

        if (workingHour == null)
            return NotFound();

        var model = new ClinicWorkingHourFormViewModel
        {
            DayOfWeek = workingHour.DayOfWeek,
            StartTime = workingHour.StartTime,
            EndTime = workingHour.EndTime
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        ClinicWorkingHourFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await _workingHoursService.UpdateAsync(id, model);

        if (!result)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid working hours or overlapping time period.");
            return View(model);
        }

        TempData["SuccessMessage"] = "Working hours updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _workingHoursService.DeleteAsync(id);

        if (!result)
            return NotFound();

        TempData["SuccessMessage"] = "Working hours deleted successfully.";

        return RedirectToAction(nameof(Index));
    }
}