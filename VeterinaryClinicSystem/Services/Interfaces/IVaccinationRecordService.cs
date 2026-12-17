
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Services.Interfaces;

public interface IVaccinationRecordService
{
    // Member: View vaccination records belonging to their pets.
    Task<IReadOnlyList<VaccinationRecord>> GetByOwnerAsync(string ownerId);

    // Admin: View all vaccination records.
    Task<IReadOnlyList<VaccinationRecord>> GetAllAsync();

    // Veterinarian: View records for pets with appointments assigned to them.
    Task<IReadOnlyList<VaccinationRecord>> GetByVeterinarianAsync(
        string veterinarianUserId);

    // Member: Get one record belonging to their pet.
    Task<VaccinationRecord?> GetByIdAsync(int id, string ownerId);

    // Veterinarian: Get one record only if the pet has an appointment with them.
    Task<VaccinationRecord?> GetByIdForVeterinarianAsync(
        int id,
        string veterinarianUserId);

    // Veterinarian: Create a record for a pet with an appointment with them.
    Task<bool> CreateAsync(
        VaccinationRecordFormViewModel model,
        string veterinarianUserId);

    // Veterinarian: Update a record for a pet with an appointment with them.
    Task<bool> UpdateAsync(
        int id,
        VaccinationRecordFormViewModel model,
        string veterinarianUserId);

    // Veterinarian: Delete a record for a pet with an appointment with them.
    Task<bool> DeleteAsync(int id, string veterinarianUserId);

    // Admin: Full management permissions.
    Task<bool> CreateByAdminAsync(VaccinationRecordFormViewModel model);

    Task<bool> UpdateByAdminAsync(
        int id,
        VaccinationRecordFormViewModel model);

    Task<bool> DeleteByAdminAsync(int id);
}
