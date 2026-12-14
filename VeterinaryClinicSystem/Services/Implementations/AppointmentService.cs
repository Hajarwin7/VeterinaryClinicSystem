
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Data;
using VeterinaryClinicSystem.DTOs;
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.Services.Interfaces;

namespace VeterinaryClinicSystem.Services.Implementations;

public class AppointmentService : IAppointmentService
{
    private readonly ApplicationDbContext _context;

    public AppointmentService(ApplicationDbContext context)
    {
        _context = context;
    }


    // Gets the data needed to display the appointment creation form.
    public async Task<AppointmentFormDataDto> GetAppointmentFormDataAsync(
        string ownerId)
    {
        var pets = await _context.Pets
            .Where(p => p.OwnerId == ownerId)
            .OrderBy(p => p.Name)
            .Select(p => new LookupItemDto
            {
                Id = p.Id,
                Name = p.Name
            })
            .ToListAsync();

        var services = await _context.Services
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new LookupItemDto
            {
                Id = s.Id,
                Name = s.Name
            })
            .ToListAsync();

        var veterinarians = await _context.Veterinarians
            .Where(v =>
                v.IsActive &&
                v.VeterinarianServices.Any(vs => vs.Service.IsActive))
            .OrderBy(v => v.User.FullName)
            .Select(v => new LookupItemDto
            {
                Id = v.Id,
                Name = v.User.FullName
            })
            .ToListAsync();

        return new AppointmentFormDataDto
        {
            Pets = pets,
            Services = services,
            Veterinarians = veterinarians
        };
    }


    // Creates a new appointment after checking the pet, service, veterinarian, and availability.
    public async Task<AppointmentDto> CreateAppointmentAsync(
        CreateAppointmentDto dto,
        string ownerId)
    {
        if (dto.AppointmentDateTime <= DateTime.Now)
            throw new InvalidOperationException(
                "Appointment date must be in the future.");

        var pet = await _context.Pets
            .FirstOrDefaultAsync(p =>
                p.Id == dto.PetId &&
                p.OwnerId == ownerId);

        if (pet == null)
            throw new InvalidOperationException(
                "Pet not found or does not belong to this owner.");

        var service = await _context.Services
            .FirstOrDefaultAsync(s =>
                s.Id == dto.ServiceId &&
                s.IsActive);

        if (service == null)
            throw new InvalidOperationException(
                "Service not found or is inactive.");

        var veterinarian = await _context.Veterinarians
     .Include(v => v.User)
     .FirstOrDefaultAsync(v =>
         v.Id == dto.VeterinarianId &&
         v.IsActive);

        if (veterinarian == null)
            throw new InvalidOperationException(
                "Veterinarian not found or is inactive.");

        var offersService = await _context.VeterinarianServices
            .AnyAsync(vs =>
                vs.VeterinarianId == veterinarian.Id &&
                vs.ServiceId == service.Id);

        if (!offersService)
            throw new InvalidOperationException(
                "The veterinarian does not offer this service.");

        var appointmentStart = dto.AppointmentDateTime;
        var appointmentEnd = appointmentStart.AddMinutes(
            service.DurationMinutes);

        var dayOfWeek = appointmentStart.DayOfWeek;
        var startTime = TimeOnly.FromDateTime(appointmentStart);
        var endTime = TimeOnly.FromDateTime(appointmentEnd);

        var clinicIsOpen = await _context.ClinicWorkingHours
            .AnyAsync(h =>
                h.DayOfWeek == dayOfWeek &&
                h.IsActive &&
                h.StartTime <= startTime &&
                h.EndTime >= endTime);

        if (!clinicIsOpen)
            throw new InvalidOperationException(
                "The appointment is outside clinic working hours.");

        var veterinarianIsAvailable =
            await _context.VeterinarianAvailabilities
                .AnyAsync(a =>
                    a.VeterinarianId == veterinarian.Id &&
                    a.DayOfWeek == dayOfWeek &&
                    a.IsActive &&
                    a.StartTime <= startTime &&
                    a.EndTime >= endTime);

        if (!veterinarianIsAvailable)
            throw new InvalidOperationException(
                "The veterinarian is not available at this time.");

        var hasConflict = await _context.Appointments
            .AnyAsync(a =>
                a.Status != "Rejected" &&
                a.AppointmentDateTime < appointmentEnd &&
                a.AppointmentDateTime.AddMinutes(
                    a.DurationMinutes) > appointmentStart &&
                (a.VeterinarianId == veterinarian.Id ||
                 a.PetId == pet.Id));

        if (hasConflict)
            throw new InvalidOperationException(
                "The selected time conflicts with an existing appointment for this veterinarian or pet.");

        var appointment = new Appointment
        {
            PetId = pet.Id,
            ServiceId = service.Id,
            VeterinarianId = veterinarian.Id,
            AppointmentDateTime = appointmentStart,
            DurationMinutes = service.DurationMinutes,
            Price = service.Price,
            Status = "Pending"
        };

        _context.Appointments.Add(appointment);

        await _context.SaveChangesAsync();

        return new AppointmentDto
        {
            Id = appointment.Id,
            PetName = pet.Name,
            ServiceName = service.Name,
            VeterinarianName = veterinarian.User.FullName,
            AppointmentDateTime = appointment.AppointmentDateTime,
            DurationMinutes = appointment.DurationMinutes,
            Price = appointment.Price,
            Status = appointment.Status
        };


    }
    // Gets an appointment by ID while checking the user's access permissions
    public async Task<AppointmentDto?> GetAppointmentByIdAsync(
    int appointmentId,
    string requestingUserId,
    bool isAdmin)
    {
        var query = _context.Appointments
            .Include(a => a.Pet)
            .Include(a => a.Service)
            .Include(a => a.Veterinarian)
                .ThenInclude(v => v.User)
            .AsQueryable();

        if (!isAdmin)
        {
            var veterinarian = await _context.Veterinarians
                .FirstOrDefaultAsync(v => v.UserId == requestingUserId);

            query = query.Where(a =>
                a.Pet.OwnerId == requestingUserId ||
                (veterinarian != null &&
                 a.VeterinarianId == veterinarian.Id));
        }

        var appointment = await query
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return null;

        return new AppointmentDto
        {
            Id = appointment.Id,
            PetName = appointment.Pet.Name,
            ServiceName = appointment.Service.Name,
            VeterinarianName = appointment.Veterinarian.User.FullName,
            AppointmentDateTime = appointment.AppointmentDateTime,
            DurationMinutes = appointment.DurationMinutes,
            Price = appointment.Price,
            Status = appointment.Status
        };
    }
    // Gets all appointments that belong to a specific pet owner
    public async Task<IReadOnlyList<AppointmentDto>> GetAppointmentsForOwnerAsync(
    string ownerId)
    {
        var appointments = await _context.Appointments
            .Where(a => a.Pet.OwnerId == ownerId)
            .Include(a => a.Pet)
            .Include(a => a.Service)
            .Include(a => a.Veterinarian)
                .ThenInclude(v => v.User)
            .OrderByDescending(a => a.AppointmentDateTime)
            .ToListAsync();

        return appointments.Select(a => new AppointmentDto
        {
            Id = a.Id,
            PetName = a.Pet.Name,
            ServiceName = a.Service.Name,
            VeterinarianName = a.Veterinarian.User.FullName,
            AppointmentDateTime = a.AppointmentDateTime,
            DurationMinutes = a.DurationMinutes,
            Price = a.Price,
            Status = a.Status
        }).ToList();
    }
    // Gets all appointments assigned to a specific veterinarian
    public async Task<IReadOnlyList<AppointmentDto>> GetAppointmentsForVeterinarianAsync(
    string veterinarianUserId)
    {
        var appointments = await _context.Appointments
            .Where(a => a.Veterinarian.UserId == veterinarianUserId)
            .Include(a => a.Pet)
            .Include(a => a.Service)
            .Include(a => a.Veterinarian)
                .ThenInclude(v => v.User)
            .OrderByDescending(a => a.AppointmentDateTime)
            .ToListAsync();

        return appointments.Select(a => new AppointmentDto
        {
            Id = a.Id,
            PetName = a.Pet.Name,
            ServiceName = a.Service.Name,
            VeterinarianName = a.Veterinarian.User.FullName,
            AppointmentDateTime = a.AppointmentDateTime,
            DurationMinutes = a.DurationMinutes,
            Price = a.Price,
            Status = a.Status
        }).ToList();
    }
    // Approves a pending appointment by the admin or the assigned veterinarian.
    public async Task<bool> ApproveAppointmentAsync(
        int appointmentId,
        string requestingUserId,
        bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Veterinarian)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return false;

        if (!isAdmin &&
            appointment.Veterinarian.UserId != requestingUserId)
            return false;

        if (appointment.Status != "Pending")
            return false;

        appointment.Status = "Approved";

        await _context.SaveChangesAsync();

        return true;
    }

    // Rejects a pending appointment by the admin or the assigned veterinarian.
    public async Task<bool> RejectAppointmentAsync(
        int appointmentId,
        string requestingUserId,
        bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Veterinarian)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return false;

        if (!isAdmin &&
            appointment.Veterinarian.UserId != requestingUserId)
            return false;

        if (appointment.Status != "Pending")
            return false;

        appointment.Status = "Rejected";

        await _context.SaveChangesAsync();

        return true;
    }

    // Marks an approved appointment as completed by the admin or assigned veterinarian.
    public async Task<bool> CompleteAppointmentAsync(
        int appointmentId,
        string requestingUserId,
        bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Veterinarian)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return false;

        if (!isAdmin &&
            appointment.Veterinarian.UserId != requestingUserId)
            return false;

        if (appointment.Status != "Approved")
            return false;

        appointment.Status = "Completed";

        await _context.SaveChangesAsync();

        return true;
    }

    // Adds examination notes after the appointment is completed.
    public async Task<bool> AddExaminationNotesAsync(
        int appointmentId,
        AddExaminationNotesDto dto,
        string requestingUserId,
        bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Veterinarian)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return false;

        if (!isAdmin &&
            appointment.Veterinarian.UserId != requestingUserId)
            return false;

        if (appointment.Status != "Completed")
            return false;

        if (string.IsNullOrWhiteSpace(dto.ExaminationNotes))
            return false;

        appointment.ExaminationNotes = dto.ExaminationNotes.Trim();

        await _context.SaveChangesAsync();

        return true;
    }
}
