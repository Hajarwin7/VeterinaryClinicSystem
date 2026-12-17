
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Data;
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Services.Implementations;

public class VaccinationRecordService : IVaccinationRecordService
{
    private readonly ApplicationDbContext _context;

    public VaccinationRecordService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Member: View records belonging to their own pets.
    public async Task<IReadOnlyList<VaccinationRecord>> GetByOwnerAsync(
        string ownerId)
    {
        return await _context.VaccinationRecords
            .AsNoTracking()
            .Include(v => v.Pet)
            .Where(v => v.Pet.OwnerId == ownerId)
            .OrderByDescending(v => v.AdministeredDate)
            .ToListAsync();
    }

    // Admin: View all records.
    public async Task<IReadOnlyList<VaccinationRecord>> GetAllAsync()
    {
        return await _context.VaccinationRecords
            .AsNoTracking()
            .Include(v => v.Pet)
            .OrderByDescending(v => v.AdministeredDate)
            .ToListAsync();
    }

    // Veterinarian: View records for pets with appointments assigned to them.
    public async Task<IReadOnlyList<VaccinationRecord>> GetByVeterinarianAsync(
        string veterinarianUserId)
    {
        return await _context.VaccinationRecords
            .AsNoTracking()
            .Include(v => v.Pet)
            .Where(v => _context.Appointments.Any(a =>
                a.PetId == v.PetId &&
                a.Veterinarian != null &&
                a.Veterinarian.UserId == veterinarianUserId))
            .OrderByDescending(v => v.AdministeredDate)
            .ToListAsync();
    }

    // Member: Get one record belonging to their own pet.
    public async Task<VaccinationRecord?> GetByIdAsync(
        int id,
        string ownerId)
    {
        return await _context.VaccinationRecords
            .Include(v => v.Pet)
            .FirstOrDefaultAsync(v =>
                v.Id == id &&
                v.Pet.OwnerId == ownerId);
    }

    // Veterinarian: Get one record only if the pet has an appointment with them.
    public async Task<VaccinationRecord?> GetByIdForVeterinarianAsync(
        int id,
        string veterinarianUserId)
    {
        return await _context.VaccinationRecords
            .Include(v => v.Pet)
            .FirstOrDefaultAsync(v =>
                v.Id == id &&
                _context.Appointments.Any(a =>
                    a.PetId == v.PetId &&
                    a.Veterinarian != null &&
                    a.Veterinarian.UserId == veterinarianUserId));
    }

    // Veterinarian: Create a record only for a pet with an appointment with them.
    public async Task<bool> CreateAsync(
        VaccinationRecordFormViewModel model,
        string veterinarianUserId)
    {
        var hasAppointment = await _context.Appointments.AnyAsync(a =>
            a.PetId == model.PetId &&
            a.Veterinarian != null &&
            a.Veterinarian.UserId == veterinarianUserId);

        if (!hasAppointment)
            return false;

        var record = new VaccinationRecord
        {
            VaccineName = model.VaccineName.Trim(),
            AdministeredDate = model.AdministeredDate,
            NextDoseDate = model.NextDoseDate,
            Notes = model.Notes?.Trim(),
            PetId = model.PetId
        };

        _context.VaccinationRecords.Add(record);
        await _context.SaveChangesAsync();

        return true;
    }

    // Veterinarian: Update a record only for a pet with an appointment with them.
    public async Task<bool> UpdateAsync(
        int id,
        VaccinationRecordFormViewModel model,
        string veterinarianUserId)
    {
        var record = await _context.VaccinationRecords
            .FirstOrDefaultAsync(v =>
                v.Id == id &&
                _context.Appointments.Any(a =>
                    a.PetId == v.PetId &&
                    a.Veterinarian != null &&
                    a.Veterinarian.UserId == veterinarianUserId));

        if (record == null)
            return false;

        var hasAppointmentForSelectedPet =
            await _context.Appointments.AnyAsync(a =>
                a.PetId == model.PetId &&
                a.Veterinarian != null &&
                a.Veterinarian.UserId == veterinarianUserId);

        if (!hasAppointmentForSelectedPet)
            return false;

        record.VaccineName = model.VaccineName.Trim();
        record.AdministeredDate = model.AdministeredDate;
        record.NextDoseDate = model.NextDoseDate;
        record.Notes = model.Notes?.Trim();
        record.PetId = model.PetId;

        await _context.SaveChangesAsync();

        return true;
    }

    // Veterinarian: Delete a record only for a pet with an appointment with them.
    public async Task<bool> DeleteAsync(
        int id,
        string veterinarianUserId)
    {
        var record = await _context.VaccinationRecords
            .FirstOrDefaultAsync(v =>
                v.Id == id &&
                _context.Appointments.Any(a =>
                    a.PetId == v.PetId &&
                    a.Veterinarian != null &&
                    a.Veterinarian.UserId == veterinarianUserId));

        if (record == null)
            return false;

        _context.VaccinationRecords.Remove(record);
        await _context.SaveChangesAsync();

        return true;
    }

    // Admin: Create a record for any existing pet.
    public async Task<bool> CreateByAdminAsync(
        VaccinationRecordFormViewModel model)
    {
        var petExists = await _context.Pets.AnyAsync(p =>
            p.Id == model.PetId);

        if (!petExists)
            return false;

        var record = new VaccinationRecord
        {
            VaccineName = model.VaccineName.Trim(),
            AdministeredDate = model.AdministeredDate,
            NextDoseDate = model.NextDoseDate,
            Notes = model.Notes?.Trim(),
            PetId = model.PetId
        };

        _context.VaccinationRecords.Add(record);
        await _context.SaveChangesAsync();

        return true;
    }

    // Admin: Update any existing vaccination record.
    public async Task<bool> UpdateByAdminAsync(
        int id,
        VaccinationRecordFormViewModel model)
    {
        var record = await _context.VaccinationRecords
            .FirstOrDefaultAsync(v => v.Id == id);

        if (record == null)
            return false;

        var petExists = await _context.Pets.AnyAsync(p =>
            p.Id == model.PetId);

        if (!petExists)
            return false;

        record.VaccineName = model.VaccineName.Trim();
        record.AdministeredDate = model.AdministeredDate;
        record.NextDoseDate = model.NextDoseDate;
        record.Notes = model.Notes?.Trim();
        record.PetId = model.PetId;

        await _context.SaveChangesAsync();

        return true;
    }

    // Admin: Delete any vaccination record.
    public async Task<bool> DeleteByAdminAsync(int id)
    {
        var record = await _context.VaccinationRecords
            .FirstOrDefaultAsync(v => v.Id == id);

        if (record == null)
            return false;

        _context.VaccinationRecords.Remove(record);
        await _context.SaveChangesAsync();

        return true;
    }
}
