
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Controllers;

[Authorize(Roles = "Admin")]
public class ServicesController : Controller
{
    private readonly IServiceCatalogService _serviceCatalog;

    public ServicesController(IServiceCatalogService serviceCatalog)
    {
        _serviceCatalog = serviceCatalog;
    }

    // GET: /Services
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var services = await _serviceCatalog.GetAllAsync();
        return View(services);
    }

    // GET: /Services/Create
    [HttpGet]
    public IActionResult Create()
    {
        return View(new ServiceFormViewModel());
    }

    // POST: /Services/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var service = new Service
        {
            Name = model.Name,
            Description = model.Description,
            DurationMinutes = model.DurationMinutes,
            Price = model.Price,
            IsActive = model.IsActive
        };

        await _serviceCatalog.CreateAsync(service);

        TempData["SuccessMessage"] = "Service created successfully.";

        return RedirectToAction(nameof(Index));
    }

    // GET: /Services/Edit/5
    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var service = await _serviceCatalog.GetByIdAsync(id.Value);

        if (service == null)
            return NotFound();

        var model = new ServiceFormViewModel
        {
            Id = service.Id,
            Name = service.Name,
            Description = service.Description,
            DurationMinutes = service.DurationMinutes,
            Price = service.Price,
            IsActive = service.IsActive
        };

        return View(model);
    }

    // POST: /Services/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        ServiceFormViewModel model)
    {
        if (id != model.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(model);

        var service = new Service
        {
            Name = model.Name,
            Description = model.Description,
            DurationMinutes = model.DurationMinutes,
            Price = model.Price,
            IsActive = model.IsActive
        };

        bool updated = await _serviceCatalog.UpdateAsync(id, service);

        if (!updated)
            return NotFound();

        TempData["SuccessMessage"] = "Service updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    // GET: /Services/Delete/5
    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var service = await _serviceCatalog.GetByIdAsync(id.Value);

        if (service == null)
            return NotFound();

        return View(service);
    }

    // POST: /Services/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        bool deleted = await _serviceCatalog.DeleteAsync(id);

        if (!deleted)
        {
            var service = await _serviceCatalog.GetByIdAsync(id);

            if (service == null)
                return NotFound();

            TempData["InfoMessage"] =
                "This service is assigned to veterinarians or has appointments. It cannot be deleted.";
        }
        else
        {
            TempData["SuccessMessage"] = "Service deleted successfully.";
        }

        return RedirectToAction(nameof(Index));
    }
}
