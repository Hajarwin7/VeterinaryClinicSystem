
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Data;
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Services.Implementations;

public class VeterinarianManagementService : IVeterinarianManagementService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public VeterinarianManagementService(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IReadOnlyList<Veterinarian>> GetAllAsync()
    {
        return await _context.Veterinarians
            .AsNoTracking()
            .Include(v => v.User)
            .Include(v => v.VeterinarianServices)
                .ThenInclude(vs => vs.Service)
            .Include(v => v.Availabilities)
            .OrderBy(v => v.User.FullName)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Service>> GetMyServicesAsync(string userId)
    {
        return await _context.VeterinarianServices
            .AsNoTracking()
            .Where(vs => vs.Veterinarian.UserId == userId
                         && vs.Service.IsActive)
            .Select(vs => vs.Service)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }


    public async Task<Veterinarian?> GetByIdAsync(int id)
    {
        return await _context.Veterinarians
            .Include(v => v.User)
            .Include(v => v.VeterinarianServices)
                .ThenInclude(vs => vs.Service)
            .Include(v => v.VeterinarianSpecialties)
                .ThenInclude(vs => vs.Specialty)
            .Include(v => v.Availabilities)
            .FirstOrDefaultAsync(v => v.Id == id);
    }


    public async Task<VeterinarianFormViewModel> GetFormDataAsync()
    {
        var specialties = await _context.Specialties
            .AsNoTracking()
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name
            })
            .ToListAsync();

        var services = await _context.Services
            .AsNoTracking()
            .Where(s => s.IsActive &&
                        s.Category == ServiceCategory.Medical)
            .OrderBy(s => s.Name)
            .Select(s => new SelectListItem
            {
                Value = s.Id.ToString(),
                Text = s.Name
            })
            .ToListAsync();

        return new VeterinarianFormViewModel
        {
            AvailableSpecialties = specialties,
            AvailableServices = services
        };
    }

    public async Task<bool> CreateAsync(VeterinarianFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Password) ||
            model.Password.Length < 8 ||
            model.Password != model.ConfirmPassword)
        {
            return false;
        }

        var specialtyIds = model.SelectedSpecialtyIds
            .Distinct()
            .ToList();

        var serviceIds = model.SelectedServiceIds
            .Distinct()
            .ToList();

        var validSpecialtyIds = await _context.Specialties
            .Where(s => s.IsActive && specialtyIds.Contains(s.Id))
            .Select(s => s.Id)
            .ToListAsync();

        var validServiceIds = await _context.Services
            .Where(s => s.IsActive &&
                        s.Category == ServiceCategory.Medical &&
                        serviceIds.Contains(s.Id))
            .Select(s => s.Id)
            .ToListAsync();

        if (validSpecialtyIds.Count != specialtyIds.Count ||
            validServiceIds.Count != serviceIds.Count)
        {
            return false;
        }

        var user = new ApplicationUser
        {
            UserName = model.Email.Trim(),
            Email = model.Email.Trim(),
            FullName = model.FullName.Trim(),
            PhoneNumber = model.PhoneNumber?.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        var createUserResult = await _userManager.CreateAsync(
            user,
            model.Password);

        if (!createUserResult.Succeeded)
            return false;

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            "Veterinarian");

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return false;
        }

        try
        {
            var veterinarian = new Veterinarian
            {
                UserId = user.Id,
                Bio = model.Bio?.Trim(),
                IsActive = model.IsActive,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.Veterinarians.Add(veterinarian);

            foreach (var specialtyId in specialtyIds)
            {
                _context.VeterinarianSpecialties.Add(
                    new VeterinarianSpecialty
                    {
                        Veterinarian = veterinarian,
                        SpecialtyId = specialtyId
                    });
            }

            foreach (var serviceId in serviceIds)
            {
                _context.VeterinarianServices.Add(
                    new VeterinarianService
                    {
                        Veterinarian = veterinarian,
                        ServiceId = serviceId
                    });
            }

            await _context.SaveChangesAsync();

            return true;
        }
        catch (DbUpdateException)
        {
            await _userManager.DeleteAsync(user);
            return false;
        }
    }

    public async Task<bool> UpdateAsync(
        int id,
        VeterinarianFormViewModel model)
    {
        var veterinarian = await _context.Veterinarians
            .Include(v => v.User)
            .Include(v => v.VeterinarianServices)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veterinarian == null)
            return false;

        var specialtyIds = model.SelectedSpecialtyIds
            .Distinct()
            .ToList();

        var serviceIds = model.SelectedServiceIds
            .Distinct()
            .ToList();

        var validSpecialtyIds = await _context.Specialties
            .Where(s => s.IsActive && specialtyIds.Contains(s.Id))
            .Select(s => s.Id)
            .ToListAsync();

        var validServiceIds = await _context.Services
            .Where(s => s.IsActive &&
                        s.Category == ServiceCategory.Medical &&
                        serviceIds.Contains(s.Id))
            .Select(s => s.Id)
            .ToListAsync();

        if (validSpecialtyIds.Count != specialtyIds.Count ||
            validServiceIds.Count != serviceIds.Count)
        {
            return false;
        }

        veterinarian.User.FullName = model.FullName.Trim();
        veterinarian.User.Email = model.Email.Trim();
        veterinarian.User.UserName = model.Email.Trim();
        veterinarian.User.PhoneNumber = model.PhoneNumber?.Trim();

        var userUpdateResult = await _userManager.UpdateAsync(
            veterinarian.User);

        if (!userUpdateResult.Succeeded)
            return false;

        veterinarian.Bio = model.Bio?.Trim();
        veterinarian.IsActive = model.IsActive;

        _context.VeterinarianSpecialties.RemoveRange(
            await _context.VeterinarianSpecialties
                .Where(vs => vs.VeterinarianId == id)
                .ToListAsync());

        _context.VeterinarianServices.RemoveRange(
            veterinarian.VeterinarianServices);

        foreach (var specialtyId in specialtyIds)
        {
            _context.VeterinarianSpecialties.Add(
                new VeterinarianSpecialty
                {
                    VeterinarianId = id,
                    SpecialtyId = specialtyId
                });
        }

        foreach (var serviceId in serviceIds)
        {
            _context.VeterinarianServices.Add(
                new VeterinarianService
                {
                    VeterinarianId = id,
                    ServiceId = serviceId
                });
        }

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var veterinarian = await _context.Veterinarians
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veterinarian == null)
            return false;

        veterinarian.IsActive = false;

        await _context.SaveChangesAsync();

        return true;
    }


    public async Task<bool> DeleteAsync(int id)
    {
        var veterinarian = await _context.Veterinarians
            .Include(v => v.User)
            .Include(v => v.VeterinarianServices)
            .Include(v => v.VeterinarianSpecialties)
            .Include(v => v.Availabilities)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (veterinarian == null)
            return false;

        // Prevent deletion if appointments exist.
        var hasAppointments = await _context.Appointments
            .AnyAsync(a => a.VeterinarianId == id);

        if (hasAppointments)
            return false;

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
            _context.VeterinarianServices.RemoveRange(
                veterinarian.VeterinarianServices);

            _context.VeterinarianSpecialties.RemoveRange(
                veterinarian.VeterinarianSpecialties);

            _context.VeterinarianAvailabilities.RemoveRange(
                veterinarian.Availabilities);

            _context.Veterinarians.Remove(veterinarian);

            await _context.SaveChangesAsync();

            var deleteUserResult =
                await _userManager.DeleteAsync(veterinarian.User);

            if (!deleteUserResult.Succeeded)
            {
                await transaction.RollbackAsync();
                return false;
            }

            await transaction.CommitAsync();

            return true;
        }
        catch (DbUpdateException)
        {
            await transaction.RollbackAsync();
            return false;
        }
    }
}
