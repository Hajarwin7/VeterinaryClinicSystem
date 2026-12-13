
namespace VeterinaryClinicSystem.DTOs;

public class AppointmentDto
{
    public int Id { get; set; }

    public string PetName { get; set; } = string.Empty;

    public string ServiceName { get; set; } = string.Empty;

    public string VeterinarianName { get; set; } = string.Empty;

    public DateTime AppointmentDateTime { get; set; }

    public int DurationMinutes { get; set; }

    public decimal Price { get; set; }

    public string Status { get; set; } = string.Empty;
}
