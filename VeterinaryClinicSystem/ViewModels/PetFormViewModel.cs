
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace VeterinaryClinicSystem.ViewModels;

public class PetFormViewModel
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Species { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Breed { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; }

    [Required]
    [Range(typeof(decimal), "0.01", "500")]
    public decimal Weight { get; set; }

    public IFormFile? Photo { get; set; }
}
