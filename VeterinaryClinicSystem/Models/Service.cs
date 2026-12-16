
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.Models;

public class Service
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public ServiceCategory Category { get; set; } = ServiceCategory.Medical;

    [Range(5, 480)]
    public int DurationMinutes { get; set; }

    [Range(typeof(decimal), "0", "9999999.99")]
    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<VeterinarianService> VeterinarianServices { get; set; }
        = new List<VeterinarianService>();
}
