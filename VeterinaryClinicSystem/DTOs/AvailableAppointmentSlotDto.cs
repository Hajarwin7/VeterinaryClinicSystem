
namespace VeterinaryClinicSystem.DTOs;

public class AvailableAppointmentSlotDto
{
    public int? VeterinarianId { get; set; }

    public string VeterinarianName { get; set; } = string.Empty;

    public DateTime AvailableFrom { get; set; }

    public DateTime LastAvailableStart { get; set; }

    public int DurationMinutes { get; set; }
}
