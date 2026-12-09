
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.Models;

public class Veterinarian
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    [StringLength(500)]
    public string? Bio { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<VeterinarianService> VeterinarianServices { get; set; }
    = new List<VeterinarianService>();

    public ICollection<VeterinarianAvailability> Availabilities { get; set; }
    = new List<VeterinarianAvailability>();
}

