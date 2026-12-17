
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.Models;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    public int PetId { get; set; }
    public Pet Pet { get; set; } = null!;

    [Required]
    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    // Veterinarian is optional for non-medical services.
    public int? VeterinarianId { get; set; }
    public Veterinarian? Veterinarian { get; set; }

    [Required]
    public DateTime AppointmentDateTime { get; set; }

    [Range(5, 480)]
    public int DurationMinutes { get; set; }

    [Range(typeof(decimal), "0.01", "9999999.99")]
    public decimal Price { get; set; }

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Pending";

    [StringLength(1000)]
    public string? ExaminationNotes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
