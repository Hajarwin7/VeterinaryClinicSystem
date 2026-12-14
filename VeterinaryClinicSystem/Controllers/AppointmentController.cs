
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using VeterinaryClinicSystem.DTOs;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Controllers;

public class AppointmentController : Controller
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    // Displays appointments belonging to the current member.
    [Authorize(Roles = "Member")]
    public async Task<IActionResult> Index()
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(ownerId))
            return Unauthorized();

        var appointments = await _appointmentService
            .GetAppointmentsForOwnerAsync(ownerId);

        return View(appointments);
    }

    // Displays the appointment creation form.
    [Authorize(Roles = "Member")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(ownerId))
            return Unauthorized();

        var viewModel = new CreateAppointmentViewModel();

        await PopulateAppointmentFormAsync(viewModel, ownerId);

        return View(viewModel);
    }

    // Creates an appointment after validating the submitted data.
    [Authorize(Roles = "Member")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateAppointmentViewModel viewModel)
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

            return RedirectToAction(nameof(Create));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);

            await PopulateAppointmentFormAsync(viewModel, ownerId);

            return View(viewModel);
        }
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

        viewModel.Veterinarians = formData.Veterinarians.Select(v => new SelectListItem
        {
            Value = v.Id.ToString(),
            Text = v.Name
        }).ToList();
    }
}
