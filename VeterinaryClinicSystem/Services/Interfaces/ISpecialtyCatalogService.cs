
using VeterinaryClinicSystem.Models;

namespace VeterinaryClinicSystem.Services.Interfaces;

public interface ISpecialtyCatalogService
{
    Task<IReadOnlyList<Specialty>> GetAllAsync();

    Task<Specialty?> GetByIdAsync(int id);

    Task CreateAsync(Specialty specialty);

    Task<bool> UpdateAsync(int id, Specialty specialty);

    Task<bool> DeleteAsync(int id);
}
