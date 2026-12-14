
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.ViewModels;

public class SpecialtyFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Specialty name is required.")]
    [StringLength(100, ErrorMessage = "Specialty name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
