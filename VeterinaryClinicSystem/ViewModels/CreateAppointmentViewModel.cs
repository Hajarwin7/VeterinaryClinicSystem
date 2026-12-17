
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace VeterinaryClinicSystem.ViewModels;

public class CreateAppointmentViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Please select a pet.")]
    public int PetId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a service.")]
    public int ServiceId { get; set; }

    public int? VeterinarianId { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    public DateTime AppointmentDateTime { get; set; }

    public IEnumerable<SelectListItem> Pets { get; set; }
        = new List<SelectListItem>();

    public IEnumerable<SelectListItem> Services { get; set; }
        = new List<SelectListItem>();

    public IEnumerable<SelectListItem> Veterinarians { get; set; }
        = new List<SelectListItem>();

    public Dictionary<int, string> ServiceCategories { get; set; }
    = new();
}
