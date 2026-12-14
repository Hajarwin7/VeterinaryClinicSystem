
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace VeterinaryClinicSystem.ViewModels;

public class VeterinarianFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required.")]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Enter a valid phone number.")]
    public string? PhoneNumber { get; set; }

    [StringLength(500)]
    public string? Bio { get; set; }

    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 8,
        ErrorMessage = "Password must be at least 8 characters long.")]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(Password),
        ErrorMessage = "Passwords do not match.")]
    public string? ConfirmPassword { get; set; }

    public List<int> SelectedSpecialtyIds { get; set; } = new();

    public List<int> SelectedServiceIds { get; set; } = new();

    public IEnumerable<SelectListItem> AvailableSpecialties { get; set; }
        = new List<SelectListItem>();

    public IEnumerable<SelectListItem> AvailableServices { get; set; }
        = new List<SelectListItem>();

    public bool IsActive { get; set; } = true;
}
