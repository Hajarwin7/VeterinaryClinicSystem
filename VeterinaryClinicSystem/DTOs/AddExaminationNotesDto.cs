
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.DTOs;

public class AddExaminationNotesDto
{
    [Required]
    [StringLength(1000)]
    public string ExaminationNotes { get; set; } = string.Empty;
}
