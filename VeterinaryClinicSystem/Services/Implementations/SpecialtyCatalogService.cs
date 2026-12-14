
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Data;
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.Services.Interfaces;

namespace VeterinaryClinicSystem.Services.Implementations;

public class SpecialtyCatalogService : ISpecialtyCatalogService
{
    private readonly ApplicationDbContext _context;

    public SpecialtyCatalogService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Specialty>> GetAllAsync()
    {
        return await _context.Specialties
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<Specialty?> GetByIdAsync(int id)
    {
        return await _context.Specialties
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task CreateAsync(Specialty specialty)
    {
        _context.Specialties.Add(specialty);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(int id, Specialty specialty)
    {
        var existingSpecialty = await _context.Specialties.FindAsync(id);

        if (existingSpecialty == null)
            return false;

        existingSpecialty.Name = specialty.Name;
        existingSpecialty.Description = specialty.Description;
        existingSpecialty.IsActive = specialty.IsActive;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var specialty = await _context.Specialties.FindAsync(id);

        if (specialty == null)
            return false;

        bool isAssignedToVeterinarian = await _context.VeterinarianSpecialties
            .AnyAsync(vs => vs.SpecialtyId == id);

        if (isAssignedToVeterinarian)
            return false;

        _context.Specialties.Remove(specialty);
        await _context.SaveChangesAsync();

        return true;
    }
}
