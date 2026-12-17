
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Services.Interfaces;

public interface IVeterinarianAvailabilityService
{
    Task<IReadOnlyList<VeterinarianAvailability>> GetByVeterinarianAsync(int veterinarianId);

    Task<bool> AddAsync(VeterinarianAvailabilityFormViewModel model);

    Task<bool> UpdateAsync(int id, VeterinarianAvailabilityFormViewModel model);

    Task<bool> DeleteAsync(int id);
}
