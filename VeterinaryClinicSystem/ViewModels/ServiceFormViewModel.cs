
using System.ComponentModel.DataAnnotations;
using VeterinaryClinicSystem.Models;

namespace VeterinaryClinicSystem.ViewModels;

public class ServiceFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Service name is required.")]
    [StringLength(100, ErrorMessage = "Service name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
    public string? Description { get; set; }

    [Required]
    public ServiceCategory Category { get; set; } = ServiceCategory.Medical;

    [Range(5, 480, ErrorMessage = "Duration must be between 5 and 480 minutes.")]
    public int DurationMinutes { get; set; }

    [Range(typeof(decimal), "0", "999999.99",
        ErrorMessage = "Price must be zero or greater.")]
    public decimal Price { get; set; }

    public bool IsActive { get; set; } = true;
}
