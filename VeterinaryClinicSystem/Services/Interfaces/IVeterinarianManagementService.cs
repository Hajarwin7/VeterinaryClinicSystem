
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Services.Interfaces;

public interface IVeterinarianManagementService
{
    Task<IReadOnlyList<Veterinarian>> GetAllAsync();

    Task<Veterinarian?> GetByIdAsync(int id);

    Task<bool> CreateAsync(VeterinarianFormViewModel model);

    Task<bool> UpdateAsync(int id, VeterinarianFormViewModel model);

    Task<bool> DeactivateAsync(int id);
    Task<bool> DeleteAsync(int id);

    Task<VeterinarianFormViewModel> GetFormDataAsync();
}
