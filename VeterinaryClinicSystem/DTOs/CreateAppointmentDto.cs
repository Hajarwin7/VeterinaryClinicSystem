
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.DTOs;

public class CreateAppointmentDto
{
    [Required]
    public int PetId { get; set; }

    [Required]
    public int ServiceId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a valid veterinarian.")]
    public int? VeterinarianId { get; set; }

    [Required]
    public DateTime AppointmentDateTime { get; set; }
}
