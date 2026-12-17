
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinaryClinicSystem.DTOs;
using VeterinaryClinicSystem.Services.Interfaces;

namespace VeterinaryClinicSystem.Controllers;

[Route("api/appointments")]
[ApiController]
[Authorize]
public class AppointmentsApiController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsApiController(
        IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    // GET: api/appointments
    // Returns appointments according to the current user's role.
    [HttpGet]
    public async Task<IActionResult> GetAppointments()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (User.IsInRole("Admin"))
        {
            var appointments =
                await _appointmentService.GetAllAppointmentsAsync();

            return Ok(appointments);
        }

        if (User.IsInRole("Veterinarian"))
        {
            var appointments =
                await _appointmentService
                    .GetAppointmentsForVeterinarianAsync(userId);

            return Ok(appointments);
        }

        if (User.IsInRole("Member"))
        {
            var appointments =
                await _appointmentService
                    .GetAppointmentsForOwnerAsync(userId);

            return Ok(appointments);
        }

        return Forbid();
    }

    // GET: api/appointments/5
    // Returns one appointment if the user is authorized to access it.
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetAppointmentById(int id)
    {
        if (id <= 0)
            return BadRequest(new { message = "Invalid appointment ID." });

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        if (User.IsInRole("Veterinarian"))
        {
            var assignedAppointments =
                await _appointmentService
                    .GetAppointmentsForVeterinarianAsync(userId);

            var appointment = assignedAppointments
                .FirstOrDefault(a => a.Id == id);

            if (appointment == null)
                return NotFound();

            return Ok(appointment);
        }

        var result = await _appointmentService
            .GetAppointmentByIdAsync(
                id,
                userId,
                User.IsInRole("Admin"));

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    // GET: api/appointments/search
    // All filters are optional and can be combined.
    //
    // Examples:
    // ?status=Pending
    // ?date=2026-12-21
    // ?veterinarian=Maria
    // ?service=Basic
    // ?status=Pending&date=2026-12-21
    // ?status=Pending&veterinarian=Maria&service=Basic
    // ?status=Pending&date=2026-12-21&veterinarian=Maria&service=Basic

    [HttpGet("search")]
    public async Task<IActionResult> SearchAppointments(
        [FromQuery] string? status,
        [FromQuery] DateTime? date,
        [FromQuery] string? veterinarian,
        [FromQuery] string? service)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        // Retrieve only appointments the current user
        // is authorized to access.
        IReadOnlyList<AppointmentDto> appointments;

        if (User.IsInRole("Admin"))
        {
            appointments =
                await _appointmentService.GetAllAppointmentsAsync();
        }
        else if (User.IsInRole("Veterinarian"))
        {
            appointments =
                await _appointmentService
                    .GetAppointmentsForVeterinarianAsync(userId);
        }
        else if (User.IsInRole("Member"))
        {
            appointments =
                await _appointmentService
                    .GetAppointmentsForOwnerAsync(userId);
        }
        else
        {
            return Forbid();
        }

        // Apply only the filters provided by the user.
        // Unspecified filters are ignored.
        IEnumerable<AppointmentDto> query = appointments;

        // Filter by appointment status.
        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(a =>
                a.Status.Equals(
                    status.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        // Filter by appointment date.
        if (date.HasValue)
        {
            var selectedDate = date.Value.Date;

            query = query.Where(a =>
                a.AppointmentDateTime.Date == selectedDate);
        }

        // Filter by veterinarian name.
        if (!string.IsNullOrWhiteSpace(veterinarian))
        {
            var searchName = veterinarian.Trim();

            query = query.Where(a =>
                a.VeterinarianName.Contains(
                    searchName,
                    StringComparison.OrdinalIgnoreCase));
        }

        // Filter by service name.
        if (!string.IsNullOrWhiteSpace(service))
        {
            var searchService = service.Trim();

            query = query.Where(a =>
                a.ServiceName.Contains(
                    searchService,
                    StringComparison.OrdinalIgnoreCase));
        }

        return Ok(query.ToList());
    }

    // POST: api/appointments
    // Creates a new appointment for the authenticated Member.
    [HttpPost]
    [Authorize(Roles = "Member")]
    public async Task<IActionResult> CreateAppointment(
        [FromBody] CreateAppointmentDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        try
        {
            var appointment =
                await _appointmentService.CreateAppointmentAsync(
                    dto,
                    userId);

            return CreatedAtAction(
                nameof(GetAppointmentById),
                new { id = appointment.Id },
                appointment);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
