
using System.ComponentModel;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.Server;
using VeterinaryClinicSystem.DTOs;
using VeterinaryClinicSystem.Exceptions;
using VeterinaryClinicSystem.Services.Interfaces;

namespace VeterinaryClinicSystem.Mcp.Tools;

[McpServerToolType]
public class AppointmentTools
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentTools(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [McpServerTool(Name = "create_appointment")]
    [Description(
        "Creates a veterinary clinic appointment for the authenticated " +
        "user. The appointment is created with Pending status.")]
    [Authorize(Roles = "Member")]
    public async Task<string> CreateAppointment(
        [Description("The ID of the pet.")]
        int petId,

        [Description("The ID of the selected service.")]
        int serviceId,

        [Description(
            "The veterinarian ID. Required for Medical services; " +
            "leave empty for Grooming services.")]
        int? veterinarianId,

        [Description("The appointment date and time.")]
        DateTime appointmentDateTime,

        ClaimsPrincipal user)
    {
        var ownerId = user.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(ownerId))
            return "Unable to identify the authenticated user.";

        var dto = new CreateAppointmentDto
        {
            PetId = petId,
            ServiceId = serviceId,
            VeterinarianId = veterinarianId,
            AppointmentDateTime = appointmentDateTime
        };

        try
        {
            var appointment =
                await _appointmentService.CreateAppointmentAsync(
                    dto,
                    ownerId);

            return
                $"Appointment created successfully.\n" +
                $"Appointment ID: {appointment.Id}\n" +
                $"Pet: {appointment.PetName}\n" +
                $"Service: {appointment.ServiceName}\n" +
                $"Veterinarian: {appointment.VeterinarianName}\n" +
                $"Date: {appointment.AppointmentDateTime:yyyy-MM-dd HH:mm}\n" +
                $"Status: {appointment.Status}";
        }
        catch (NotFoundException ex)
        {
            return $"Appointment could not be created: {ex.Message}";
        }
        catch (ConflictException ex)
        {
            return $"Appointment could not be created: {ex.Message}";
        }
        catch (InvalidOperationException ex)
        {
            return $"Appointment could not be created: {ex.Message}";
        }
    }
}
