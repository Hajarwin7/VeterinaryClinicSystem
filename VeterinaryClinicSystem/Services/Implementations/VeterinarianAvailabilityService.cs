
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Data;
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Services.Implementations;

public class VeterinarianAvailabilityService
    : IVeterinarianAvailabilityService
{
    private readonly ApplicationDbContext _context;

    public VeterinarianAvailabilityService(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<VeterinarianAvailability>>
        GetByVeterinarianAsync(int veterinarianId)
    {
        return await _context.VeterinarianAvailabilities
            .AsNoTracking()
            .Where(a => a.VeterinarianId == veterinarianId)
            .OrderBy(a => a.DayOfWeek)
            .ThenBy(a => a.StartTime)
            .ToListAsync();
    }

    public async Task<bool> AddAsync(
        VeterinarianAvailabilityFormViewModel model)
    {
        if (model.StartTime >= model.EndTime)
            return false;

        var veterinarianExists = await _context.Veterinarians
            .AnyAsync(v => v.Id == model.VeterinarianId);

        if (!veterinarianExists)
            return false;

        var hasOverlap = await _context.VeterinarianAvailabilities
            .AnyAsync(a =>
                a.VeterinarianId == model.VeterinarianId &&
                a.DayOfWeek == model.DayOfWeek &&
                a.IsActive &&
                a.StartTime < model.EndTime &&
                model.StartTime < a.EndTime);

        if (hasOverlap)
            return false;

        var availability = new VeterinarianAvailability
        {
            VeterinarianId = model.VeterinarianId,
            DayOfWeek = model.DayOfWeek,
            StartTime = model.StartTime,
            EndTime = model.EndTime,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.VeterinarianAvailabilities.Add(availability);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateAsync(
        int id,
        VeterinarianAvailabilityFormViewModel model)
    {
        if (model.StartTime >= model.EndTime)
            return false;

        var availability = await _context.VeterinarianAvailabilities
            .FirstOrDefaultAsync(a => a.Id == id);

        if (availability == null)
            return false;

        var veterinarianExists = await _context.Veterinarians
            .AnyAsync(v => v.Id == model.VeterinarianId);

        if (!veterinarianExists)
            return false;

        var hasOverlap = await _context.VeterinarianAvailabilities
            .AnyAsync(a =>
                a.Id != id &&
                a.VeterinarianId == model.VeterinarianId &&
                a.DayOfWeek == model.DayOfWeek &&
                a.IsActive &&
                a.StartTime < model.EndTime &&
                model.StartTime < a.EndTime);

        if (hasOverlap)
            return false;

        availability.VeterinarianId = model.VeterinarianId;
        availability.DayOfWeek = model.DayOfWeek;
        availability.StartTime = model.StartTime;
        availability.EndTime = model.EndTime;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var availability = await _context.VeterinarianAvailabilities
            .FirstOrDefaultAsync(a => a.Id == id);

        if (availability == null)
            return false;

        _context.VeterinarianAvailabilities.Remove(availability);

        await _context.SaveChangesAsync();

        return true;
    }
}
