
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.Models;

public class Specialty
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<VeterinarianSpecialty> VeterinarianSpecialties { get; set; }
        = new List<VeterinarianSpecialty>();
}
