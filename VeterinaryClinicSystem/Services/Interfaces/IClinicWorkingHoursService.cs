
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Services.Interfaces;

public interface IClinicWorkingHoursService
{
    Task<IReadOnlyList<ClinicWorkingHour>> GetAllAsync();

    Task<bool> AddAsync(ClinicWorkingHourFormViewModel model);

    Task<bool> UpdateAsync(int id, ClinicWorkingHourFormViewModel model);

    Task<bool> DeleteAsync(int id);
}
