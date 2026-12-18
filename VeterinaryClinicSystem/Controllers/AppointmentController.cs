
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using VeterinaryClinicSystem.DTOs;
using VeterinaryClinicSystem.Exceptions;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Controllers;

[Authorize]
public class AppointmentController : Controller
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    // Displays appointments according to the current user's role.
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (User.IsInRole("Admin"))
        {
            var appointments = await _appointmentService
                .GetAllAppointmentsAsync();

            return View(appointments);
        }

        if (User.IsInRole("Veterinarian"))
        {
            var appointments = await _appointmentService
                .GetAppointmentsForVeterinarianAsync(userId);

            return View(appointments);
        }

        if (User.IsInRole("Member"))
        {
            var appointments = await _appointmentService
                .GetAppointmentsForOwnerAsync(userId);

            return View(appointments);
        }

        return Forbid();
    }

    // Displays the appointment creation form.
    [Authorize(Roles = "Member")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(ownerId))
            return Unauthorized();

        var viewModel = new CreateAppointmentViewModel
        {
            AppointmentDateTime = DateTime.Now.AddMinutes(1)
        };

        await PopulateAppointmentFormAsync(viewModel, ownerId);

        return View(viewModel);
    }

    // Creates an appointment after validating the submitted data.
    [Authorize(Roles = "Member")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateAppointmentViewModel viewModel)
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(ownerId))
            return Unauthorized();

        if (!ModelState.IsValid)
        {
            await PopulateAppointmentFormAsync(viewModel, ownerId);
            return View(viewModel);
        }

        var dto = new CreateAppointmentDto
        {
            PetId = viewModel.PetId,
            ServiceId = viewModel.ServiceId,
            VeterinarianId = viewModel.VeterinarianId,
            AppointmentDateTime = viewModel.AppointmentDateTime
        };

        try
        {
            await _appointmentService.CreateAppointmentAsync(dto, ownerId);

            TempData["SuccessMessage"] =
                "Your appointment request has been submitted successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (NotFoundException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateAppointmentFormAsync(viewModel, ownerId);
            return View(viewModel);
        }
        catch (ConflictException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateAppointmentFormAsync(viewModel, ownerId);
            return View(viewModel);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateAppointmentFormAsync(viewModel, ownerId);
            return View(viewModel);
        }
    }

    // Displays the edit form for a pending appointment.
    [Authorize(Roles = "Member")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(ownerId))
            return Unauthorized();

        var appointment = await _appointmentService
            .GetAppointmentForEditAsync(id, ownerId);

        if (appointment == null)
            return NotFound();

        var viewModel = new CreateAppointmentViewModel
        {
            PetId = appointment.PetId,
            ServiceId = appointment.ServiceId,
            VeterinarianId = appointment.VeterinarianId,
            AppointmentDateTime = appointment.AppointmentDateTime
        };

        await PopulateAppointmentFormAsync(viewModel, ownerId);

        return View(viewModel);
    }

    // Updates a pending appointment.
    [Authorize(Roles = "Member")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        CreateAppointmentViewModel viewModel)
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(ownerId))
            return Unauthorized();

        if (!ModelState.IsValid)
        {
            await PopulateAppointmentFormAsync(viewModel, ownerId);
            return View(viewModel);
        }

        var dto = new CreateAppointmentDto
        {
            PetId = viewModel.PetId,
            ServiceId = viewModel.ServiceId,
            VeterinarianId = viewModel.VeterinarianId,
            AppointmentDateTime = viewModel.AppointmentDateTime
        };

        try
        {
            var result = await _appointmentService
                .UpdateAppointmentAsync(id, dto, ownerId);

            if (!result)
                return NotFound();

            TempData["SuccessMessage"] =
                "Appointment updated successfully.";

            return RedirectToAction(nameof(Index));
        }
        catch (NotFoundException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateAppointmentFormAsync(viewModel, ownerId);
            return View(viewModel);
        }
        catch (ConflictException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateAppointmentFormAsync(viewModel, ownerId);
            return View(viewModel);
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateAppointmentFormAsync(viewModel, ownerId);
            return View(viewModel);
        }
    }

    // Gets active veterinarians who offer the selected service.
    [Authorize(Roles = "Member")]
    [HttpGet]
    public async Task<IActionResult> GetVeterinariansForService(int serviceId)
    {
        if (serviceId <= 0)
            return BadRequest();

        var veterinarians = await _appointmentService
            .GetVeterinariansForServiceAsync(serviceId);

        return Json(veterinarians.Select(v => new
        {
            id = v.Id,
            name = v.Name
        }));
    }
    // Gets available appointment slots for the selected service and date.
    [Authorize(Roles = "Member")]
    [HttpGet]
    public async Task<IActionResult> GetAvailableSlots(
        int serviceId,
        DateOnly date)
    {
        if (serviceId <= 0)
            return BadRequest();

        if (date < DateOnly.FromDateTime(DateTime.Today))
            return BadRequest("The selected date cannot be in the past.");

        var slots = await _appointmentService
            .GetAvailableSlotsAsync(serviceId, date);

        return Json(slots);
    }

    // Approves a pending appointment.
    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var isAdmin = User.IsInRole("Admin");

        var result = await _appointmentService
            .ApproveAppointmentAsync(id, userId, isAdmin);

        TempData[result ? "SuccessMessage" : "ErrorMessage"] =
            result
                ? "Appointment approved successfully."
                : "The appointment could not be approved.";

        return RedirectToAction(nameof(Index));
    }

    // Rejects a pending appointment.
    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var isAdmin = User.IsInRole("Admin");

        var result = await _appointmentService
            .RejectAppointmentAsync(id, userId, isAdmin);

        TempData[result ? "SuccessMessage" : "ErrorMessage"] =
            result
                ? "Appointment rejected successfully."
                : "The appointment could not be rejected.";

        return RedirectToAction(nameof(Index));
    }

    // Marks an approved appointment as completed.
    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var isAdmin = User.IsInRole("Admin");

        var result = await _appointmentService
            .CompleteAppointmentAsync(id, userId, isAdmin);

        TempData[result ? "SuccessMessage" : "ErrorMessage"] =
            result
                ? "Appointment marked as completed."
                : "The appointment could not be completed.";

        return RedirectToAction(nameof(Index));
    }

    // Displays the examination notes form.
    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpGet]
    public async Task<IActionResult> AddExaminationNotes(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var isAdmin = User.IsInRole("Admin");

        var appointment = await _appointmentService
            .GetAppointmentByIdAsync(id, userId, isAdmin);

        if (appointment == null || appointment.Status != "Completed")
            return NotFound();

        ViewBag.Appointment = appointment;

        return View(new AddExaminationNotesDto());
    }

    // Saves examination notes for a completed appointment.
    [Authorize(Roles = "Admin,Veterinarian")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddExaminationNotes(
        int id,
        AddExaminationNotesDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var isAdmin = User.IsInRole("Admin");

        if (!ModelState.IsValid)
        {
            var appointment = await _appointmentService
                .GetAppointmentByIdAsync(id, userId, isAdmin);

            if (appointment == null || appointment.Status != "Completed")
                return NotFound();

            ViewBag.Appointment = appointment;
            return View(dto);
        }

        var result = await _appointmentService
            .AddExaminationNotesAsync(id, dto, userId, isAdmin);

        if (!result)
            return NotFound();

        TempData["SuccessMessage"] =
            "Examination notes saved successfully.";

        return RedirectToAction(nameof(Index));
    }

    // Cancels a pending appointment or requests cancellation of an approved appointment.
    [Authorize(Roles = "Member,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var isAdmin = User.IsInRole("Admin");

        var result = await _appointmentService
            .CancelAppointmentAsync(id, userId, isAdmin);

        TempData[result ? "SuccessMessage" : "ErrorMessage"] =
            result
                ? (isAdmin
                    ? "Appointment cancelled successfully."
                    : "Your cancellation request has been submitted.")
                : "The appointment could not be cancelled.";

        return RedirectToAction(nameof(Index));
    }

    // Approves or rejects a cancellation request.
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewCancellationRequest(
        int id,
        bool approve)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        var result = await _appointmentService
            .ReviewCancellationRequestAsync(id, approve, userId, true);

        TempData[result ? "SuccessMessage" : "ErrorMessage"] =
            result
                ? (approve
                    ? "Cancellation request approved."
                    : "Cancellation request rejected.")
                : "The cancellation request could not be processed.";

        return RedirectToAction(nameof(Index));
    }

    // Loads the dropdown lists used by the appointment form.
    private async Task PopulateAppointmentFormAsync(
        CreateAppointmentViewModel viewModel,
        string ownerId)
    {
        var formData = await _appointmentService
            .GetAppointmentFormDataAsync(ownerId);

        viewModel.Pets = formData.Pets.Select(p => new SelectListItem
        {
            Value = p.Id.ToString(),
            Text = p.Name
        }).ToList();

        viewModel.Services = formData.Services.Select(s => new SelectListItem
        {
            Value = s.Id.ToString(),
            Text = s.Name
        }).ToList();

        viewModel.ServiceCategories = formData.Services.ToDictionary(
            s => s.Id,
            s => s.Category?.ToString() ?? string.Empty
        );

        viewModel.Veterinarians = formData.Veterinarians.Select(v => new SelectListItem
        {
            Value = v.Id.ToString(),
            Text = v.Name
        }).ToList();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _appointmentService.DeleteAppointmentAsync(id);

        if (!deleted)
        {
            TempData["ErrorMessage"] = "Appointment not found.";
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Appointment deleted successfully.";
        return RedirectToAction(nameof(Index));
    }
}
