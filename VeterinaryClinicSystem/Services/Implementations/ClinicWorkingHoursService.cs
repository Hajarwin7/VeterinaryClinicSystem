
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Data;
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Services.Implementations;

public class ClinicWorkingHoursService : IClinicWorkingHoursService
{
    private readonly ApplicationDbContext _context;

    public ClinicWorkingHoursService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ClinicWorkingHour>> GetAllAsync()
    {
        return await _context.ClinicWorkingHours
            .AsNoTracking()
            .OrderBy(h => h.DayOfWeek)
            .ThenBy(h => h.StartTime)
            .ToListAsync();
    }

    public async Task<bool> AddAsync(
        ClinicWorkingHourFormViewModel model)
    {
        if (model.StartTime >= model.EndTime)
            return false;

        var hasOverlap = await _context.ClinicWorkingHours
            .AnyAsync(h =>
                h.DayOfWeek == model.DayOfWeek &&
                h.IsActive &&
                h.StartTime < model.EndTime &&
                model.StartTime < h.EndTime);

        if (hasOverlap)
            return false;

        var workingHour = new ClinicWorkingHour
        {
            DayOfWeek = model.DayOfWeek,
            StartTime = model.StartTime,
            EndTime = model.EndTime,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.ClinicWorkingHours.Add(workingHour);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateAsync(
        int id,
        ClinicWorkingHourFormViewModel model)
    {
        if (model.StartTime >= model.EndTime)
            return false;

        var workingHour = await _context.ClinicWorkingHours
            .FirstOrDefaultAsync(h => h.Id == id);

        if (workingHour == null)
            return false;

        var hasOverlap = await _context.ClinicWorkingHours
            .AnyAsync(h =>
                h.Id != id &&
                h.DayOfWeek == model.DayOfWeek &&
                h.IsActive &&
                h.StartTime < model.EndTime &&
                model.StartTime < h.EndTime);

        if (hasOverlap)
            return false;

        workingHour.DayOfWeek = model.DayOfWeek;
        workingHour.StartTime = model.StartTime;
        workingHour.EndTime = model.EndTime;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var workingHour = await _context.ClinicWorkingHours
            .FirstOrDefaultAsync(h => h.Id == id);

        if (workingHour == null)
            return false;

        _context.ClinicWorkingHours.Remove(workingHour);

        await _context.SaveChangesAsync();

        return true;
    }
}
