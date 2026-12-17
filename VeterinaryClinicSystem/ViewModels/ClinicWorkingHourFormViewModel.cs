
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.ViewModels;

public class ClinicWorkingHourFormViewModel
{
    [Required]
    public DayOfWeek DayOfWeek { get; set; }

    [Required]
    [DataType(DataType.Time)]
    public TimeOnly StartTime { get; set; }

    [Required]
    [DataType(DataType.Time)]
    public TimeOnly EndTime { get; set; }
}
