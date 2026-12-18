
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Data;
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.Services.Interfaces;

namespace VeterinaryClinicSystem.Services.Implementations;

public class ServiceCatalogService : IServiceCatalogService
{
    private readonly ApplicationDbContext _context;

    public ServiceCatalogService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Service>> GetAllAsync()
    {
        return await _context.Services
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Service>> GetActiveAsync()
    {
        return await _context.Services
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<Service?> GetByIdAsync(int id)
    {
        return await _context.Services
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task CreateAsync(Service service)
    {
        service.CreatedAtUtc = DateTime.UtcNow;

        _context.Services.Add(service);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(int id, Service service)
    {
        var existingService = await _context.Services.FindAsync(id);

        if (existingService == null)
            return false;

        existingService.Name = service.Name;
        existingService.Description = service.Description;
        existingService.Category = service.Category;
        existingService.DurationMinutes = service.DurationMinutes;
        existingService.Price = service.Price;
        existingService.IsActive = service.IsActive;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var service = await _context.Services.FindAsync(id);

        if (service == null)
            return false;

        bool hasAppointments = await _context.Appointments
            .AnyAsync(a => a.ServiceId == id);

        bool hasVeterinarians = await _context.VeterinarianServices
            .AnyAsync(vs => vs.ServiceId == id);

        if (hasAppointments || hasVeterinarians)
            return false;

        _context.Services.Remove(service);
        await _context.SaveChangesAsync();

        return true;
    }
}
