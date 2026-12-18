
using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using ModelContextProtocol.Server;
using VeterinaryClinicSystem.Services.Interfaces;

namespace VeterinaryClinicSystem.Mcp.Tools;

[McpServerToolType]
public class AvailabilityTools
{
    private readonly IAppointmentService _appointmentService;

    public AvailabilityTools(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [McpServerTool(Name = "get_available_slots")]
    [Description(
        "Gets available appointment time slots for a service on a specific date.")]
    [Authorize]
    public async Task<string> GetAvailableSlots(
        [Description("The ID of the veterinary service.")]
        int serviceId,

        [Description("The requested date in YYYY-MM-DD format.")]
        DateOnly date)
    {
        if (serviceId <= 0)
            return "Please provide a valid service ID.";
        if (date < DateOnly.FromDateTime(DateTime.Today))
            return "The requested date cannot be in the past.";

        var slots = await _appointmentService.GetAvailableSlotsAsync(
            serviceId,
            date);

        if (slots.Count == 0)
            return $"No available appointment slots found for {date:yyyy-MM-dd}.";

        var result = new System.Text.StringBuilder();

        result.AppendLine($"Available appointment slots for {date:yyyy-MM-dd}:");

        foreach (var slot in slots)
        {
            result.AppendLine(
                $"- Veterinarian: {slot.VeterinarianName}, " +
                $"Available from: {slot.AvailableFrom:HH:mm}, " +
                $"Last available start: {slot.LastAvailableStart:HH:mm}, " +
                $"Duration: {slot.DurationMinutes} minutes");
        }

        return result.ToString();
    }
}
