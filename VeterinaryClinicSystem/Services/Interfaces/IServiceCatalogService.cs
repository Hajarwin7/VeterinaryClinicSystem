
using VeterinaryClinicSystem.Models;

namespace VeterinaryClinicSystem.Services.Interfaces;

public interface IServiceCatalogService
{
    Task<IReadOnlyList<Service>> GetAllAsync();

    Task<IReadOnlyList<Service>> GetActiveAsync();

    Task<Service?> GetByIdAsync(int id);

    Task CreateAsync(Service service);

    Task<bool> UpdateAsync(int id, Service service);

    Task<bool> DeleteAsync(int id);

}
