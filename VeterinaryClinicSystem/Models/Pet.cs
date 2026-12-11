
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.Models;

public class Pet
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Species { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Breed { get; set; }

    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Range(typeof(decimal), "0.01", "500")]
    public decimal Weight { get; set; }

    public string? PhotoPath { get; set; }

    [Required]
    public string OwnerId { get; set; } = string.Empty;

    public VeterinaryClinicSystem.Data.ApplicationUser Owner { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
