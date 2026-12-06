
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.Models;

public class VaccinationRecord
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string VaccineName { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime AdministeredDate { get; set; }

    [DataType(DataType.Date)]
    public DateTime? NextDoseDate { get; set; }

    [StringLength(500)]
    public string? Notes { get; set; }

    [Required]
    public int PetId { get; set; }

    public Pet Pet { get; set; } = null!;
}
