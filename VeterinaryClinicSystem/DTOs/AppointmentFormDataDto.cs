
namespace VeterinaryClinicSystem.DTOs;

public class AppointmentFormDataDto
{
    public List<LookupItemDto> Pets { get; set; } = new();

    public List<LookupItemDto> Services { get; set; } = new();

    public List<LookupItemDto> Veterinarians { get; set; } = new();
}
