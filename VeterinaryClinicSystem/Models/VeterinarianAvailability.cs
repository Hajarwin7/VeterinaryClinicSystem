
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.Models;

public class VeterinarianAvailability
{
    public int Id { get; set; }

    [Required]
    public int VeterinarianId { get; set; }

    public Veterinarian Veterinarian { get; set; } = null!;

    [Required]
    public DayOfWeek DayOfWeek { get; set; }

    [Required]
    public TimeOnly StartTime { get; set; }

    [Required]
    public TimeOnly EndTime { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
