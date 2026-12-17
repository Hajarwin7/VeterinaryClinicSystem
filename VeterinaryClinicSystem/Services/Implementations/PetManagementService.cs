
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Data;
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.Services.Interfaces;
using VeterinaryClinicSystem.ViewModels;

namespace VeterinaryClinicSystem.Services.Implementations;

public class PetManagementService : IPetManagementService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    private const long MaxPhotoSize = 5 * 1024 * 1024;

    private static readonly string[] AllowedExtensions =
    [
        ".jpg", ".jpeg", ".png", ".webp"
    ];

    public PetManagementService(
        ApplicationDbContext context,
        IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    public async Task<IReadOnlyList<Pet>> GetPetsAsync(string ownerId)
    {
        return await _context.Pets
            .AsNoTracking()
            .Where(p => p.OwnerId == ownerId)
            .OrderBy(p => p.Name)
            .ToListAsync();
    }

    public async Task<Pet?> GetByIdAsync(int id, string ownerId)
    {
        return await _context.Pets
            .FirstOrDefaultAsync(p =>
                p.Id == id &&
                p.OwnerId == ownerId);
    }

    public async Task<bool> CreateAsync(
        PetFormViewModel model,
        string ownerId)
    {
        string? photoPath = null;

        if (model.Photo != null)
        {
            photoPath = await SavePhotoAsync(model.Photo);

            if (photoPath == null)
                return false;
        }

        var pet = new Pet
        {
            Name = model.Name.Trim(),
            Species = model.Species.Trim(),
            Breed = model.Breed?.Trim(),
            DateOfBirth = model.DateOfBirth,
            Weight = model.Weight,
            PhotoPath = photoPath,
            OwnerId = ownerId,
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Pets.Add(pet);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateAsync(
        int id,
        PetFormViewModel model,
        string ownerId)
    {
        var pet = await _context.Pets.FirstOrDefaultAsync(p =>
            p.Id == id &&
            p.OwnerId == ownerId);

        if (pet == null)
            return false;

        string? newPhotoPath = null;

        if (model.Photo != null)
        {
            newPhotoPath = await SavePhotoAsync(model.Photo);

            if (newPhotoPath == null)
                return false;
        }

        var oldPhotoPath = pet.PhotoPath;

        pet.Name = model.Name.Trim();
        pet.Species = model.Species.Trim();
        pet.Breed = model.Breed?.Trim();
        pet.DateOfBirth = model.DateOfBirth;
        pet.Weight = model.Weight;

        if (newPhotoPath != null)
            pet.PhotoPath = newPhotoPath;

        await _context.SaveChangesAsync();

        if (newPhotoPath != null)
            DeletePhoto(oldPhotoPath);

        return true;
    }

    public async Task<bool> DeleteAsync(int id, string ownerId)
    {
        var pet = await _context.Pets.FirstOrDefaultAsync(p =>
            p.Id == id &&
            p.OwnerId == ownerId);

        if (pet == null)
            return false;

        var photoPath = pet.PhotoPath;

        _context.Pets.Remove(pet);
        await _context.SaveChangesAsync();

        DeletePhoto(photoPath);

        return true;
    }

    private async Task<string?> SavePhotoAsync(IFormFile photo)
    {
        if (photo.Length == 0 || photo.Length > MaxPhotoSize)
            return null;

        var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
            return null;

        var allowedContentTypes = new[]
        {
            "image/jpeg",
            "image/png",
            "image/webp"
        };

        if (!allowedContentTypes.Contains(photo.ContentType.ToLowerInvariant()))
            return null;

        var uploadsFolder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "pets");

        Directory.CreateDirectory(uploadsFolder);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);

        await photo.CopyToAsync(stream);

        return $"/uploads/pets/{fileName}";
    }

    private void DeletePhoto(string? photoPath)
    {
        if (string.IsNullOrWhiteSpace(photoPath))
            return;

        var fileName = Path.GetFileName(photoPath);

        var filePath = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "pets",
            fileName);

        if (File.Exists(filePath))
            File.Delete(filePath);
    }
}
