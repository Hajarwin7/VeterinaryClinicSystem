
using VeterinaryClinicSystem.Models;

namespace VeterinaryClinicSystem.DTOs;

public class LookupItemDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ServiceCategory? Category { get; set; }
}
