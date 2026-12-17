
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Services.Interfaces;

public interface IPetManagementService
{
    Task<IReadOnlyList<Pet>> GetPetsAsync(string ownerId);
    Task<Pet?> GetByIdAsync(int id, string ownerId);
    Task<bool> CreateAsync(PetFormViewModel model, string ownerId);
    Task<bool> UpdateAsync(int id, PetFormViewModel model, string ownerId);
    Task<bool> DeleteAsync(int id, string ownerId);
}
