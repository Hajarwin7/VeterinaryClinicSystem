
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.ViewModels;

public class VaccinationRecordFormViewModel
{
    [Required]
    [StringLength(100)]
    public string VaccineName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    public DateTime AdministeredDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime? NextDoseDate { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    [Required]
    public int PetId { get; set; }
}
