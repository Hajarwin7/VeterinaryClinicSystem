
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Data;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Controllers;

[Authorize]
public class VaccinationRecordsController : Controller
{
    private readonly IVaccinationRecordService _vaccinationService;
    private readonly ApplicationDbContext _context;

    public VaccinationRecordsController(
        IVaccinationRecordService vaccinationService,
        ApplicationDbContext context)
    {
        _vaccinationService = vaccinationService;
        _context = context;
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    private async Task LoadPetsAsync(int? selectedPetId = null)
    {
        var petsQuery = _context.Pets
            .AsNoTracking()
            .AsQueryable();

        if (User.IsInRole("Veterinarian"))
        {
            var veterinarianUserId = GetUserId();

            petsQuery = petsQuery.Where(p =>
                _context.Appointments.Any(a =>
                    a.PetId == p.Id &&
                    a.Veterinarian != null &&
                    a.Veterinarian.UserId == veterinarianUserId));
        }

        var pets = await petsQuery
            .OrderBy(p => p.Name)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Species
            })
            .ToListAsync();

        ViewBag.Pets = new SelectList(
            pets.Select(p => new
            {
                p.Id,
                DisplayName = $"{p.Name} ({p.Species})"
            }),
            "Id",
            "DisplayName",
            selectedPetId);
    }

    // Member: View their own pets' vaccination records.
    // Veterinarian: View records for pets with appointments assigned to them.
    // Admin: View all vaccination records.
    public async Task<IActionResult> Index()
    {
        ViewBag.CanManage =
            User.IsInRole("Admin") ||
            User.IsInRole("Veterinarian");

        if (User.IsInRole("Admin"))
        {
            var allRecords = await _vaccinationService.GetAllAsync();
            return View(allRecords);
        }

        if (User.IsInRole("Veterinarian"))
        {
            var records = await _vaccinationService
                .GetByVeterinarianAsync(GetUserId());

            return View(records);
        }

        var ownerRecords = await _vaccinationService
            .GetByOwnerAsync(GetUserId());

        return View(ownerRecords);
    }

    // Only Admin and Veterinarian can create records.
    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadPetsAsync();

        return View(new VaccinationRecordFormViewModel
        {
            AdministeredDate = DateTime.Today
        });
    }

    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        VaccinationRecordFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadPetsAsync(model.PetId);
            return View(model);
        }

        bool result;

        if (User.IsInRole("Admin"))
        {
            result = await _vaccinationService.CreateByAdminAsync(model);
        }
        else
        {
            result = await _vaccinationService.CreateAsync(
                model,
                GetUserId());
        }

        if (!result)
        {
            ModelState.AddModelError(
                nameof(model.PetId),
                "The selected pet is not available for your account.");

            await LoadPetsAsync(model.PetId);
            return View(model);
        }

        TempData["SuccessMessage"] =
            "Vaccination record added successfully.";

        return RedirectToAction(nameof(Index));
    }

    // Only Admin and Veterinarian can edit records.
    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var record = await GetEditableRecordAsync(id);

        if (record == null)
            return NotFound();

        ViewData["RecordId"] = id;

        var model = new VaccinationRecordFormViewModel
        {
            VaccineName = record.VaccineName,
            AdministeredDate = record.AdministeredDate,
            NextDoseDate = record.NextDoseDate,
            Notes = record.Notes,
            PetId = record.PetId
        };

        await LoadPetsAsync(model.PetId);

        return View(model);
    }

    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        VaccinationRecordFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["RecordId"] = id;

            await LoadPetsAsync(model.PetId);

            return View(model);
        }

        bool result;

        if (User.IsInRole("Admin"))
        {
            result = await _vaccinationService.UpdateByAdminAsync(
                id,
                model);
        }
        else
        {
            result = await _vaccinationService.UpdateAsync(
                id,
                model,
                GetUserId());
        }

        if (!result)
            return NotFound();

        TempData["SuccessMessage"] =
            "Vaccination record updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    // Only Admin and Veterinarian can delete records.
    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        bool result;

        if (User.IsInRole("Admin"))
        {
            result = await _vaccinationService.DeleteByAdminAsync(id);
        }
        else
        {
            result = await _vaccinationService.DeleteAsync(
                id,
                GetUserId());
        }

        if (!result)
            return NotFound();

        TempData["SuccessMessage"] =
            "Vaccination record deleted successfully.";

        return RedirectToAction(nameof(Index));
    }

    private async Task<VeterinaryClinicSystem.Models.VaccinationRecord?>
        GetEditableRecordAsync(int id)
    {
        if (User.IsInRole("Admin"))
        {
            return await _context.VaccinationRecords
                .Include(v => v.Pet)
                .FirstOrDefaultAsync(v => v.Id == id);
        }

        return await _vaccinationService.GetByIdForVeterinarianAsync(
            id,
            GetUserId());
    }
}
