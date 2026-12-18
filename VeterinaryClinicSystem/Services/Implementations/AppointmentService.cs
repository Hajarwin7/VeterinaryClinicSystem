
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Data;
using VeterinaryClinicSystem.DTOs;
using VeterinaryClinicSystem.Exceptions;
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
                Name = s.Name,
                Category = s.Category
            })
            .ToListAsync();

        return new AppointmentFormDataDto
        {
            Pets = pets,
            Services = services,
            Veterinarians = new List<LookupItemDto>()
        };
    }

    // Gets only active veterinarians who offer the selected medical service.
    public async Task<IReadOnlyList<LookupItemDto>> GetVeterinariansForServiceAsync(
        int serviceId)
    {
        var service = await _context.Services
            .FirstOrDefaultAsync(s =>
                s.Id == serviceId &&
                s.IsActive);

        if (service == null ||
            service.Category != ServiceCategory.Medical)
        {
            return new List<LookupItemDto>();
        }

        return await _context.Veterinarians
            .Where(v =>
                v.IsActive &&
                v.VeterinarianServices.Any(vs =>
                    vs.ServiceId == serviceId &&
                    vs.Service.IsActive))
            .OrderBy(v => v.User.FullName)
            .Select(v => new LookupItemDto
            {
                Id = v.Id,
                Name = v.User.FullName
            })
            .ToListAsync();
    }


    public async Task<IReadOnlyList<AvailableAppointmentSlotDto>>
        GetAvailableSlotsAsync(int serviceId, DateOnly date)
    {
        var service = await _context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == serviceId && s.IsActive);

        if (service == null)
            return Array.Empty<AvailableAppointmentSlotDto>();

        var dayOfWeek = date.DayOfWeek;
        var duration = service.DurationMinutes;
        var dayStart = date.ToDateTime(TimeOnly.MinValue);
        var dayEnd = dayStart.AddDays(1);

        var clinicHours = await _context.ClinicWorkingHours
            .AsNoTracking()
            .Where(h => h.DayOfWeek == dayOfWeek && h.IsActive)
            .OrderBy(h => h.StartTime)
            .ToListAsync();

        var result = new List<AvailableAppointmentSlotDto>();

        if (clinicHours.Count == 0)
            return result;


        if (service.Category == ServiceCategory.Grooming)
        {
            var appointments = await _context.Appointments
                .AsNoTracking()
                .Where(a =>
                    a.AppointmentDateTime >= dayStart &&
                    a.AppointmentDateTime < dayEnd &&
                    a.Status != "Rejected" &&
                    a.Status != "Cancelled" &&
                    a.Service.Category == ServiceCategory.Grooming)
                .Select(a => new
                {
                    a.AppointmentDateTime,
                    a.DurationMinutes
                })
                .ToListAsync();

            foreach (var hour in clinicHours)
            {
                var start = date.ToDateTime(hour.StartTime);
                var end = date.ToDateTime(hour.EndTime);

                if (start < DateTime.Now)
                    start = DateTime.Now;

                if (end - start < TimeSpan.FromMinutes(duration))
                    continue;

                var busyPeriods = appointments
                    .Select(a => new
                    {
                        Start = a.AppointmentDateTime,
                        End = a.AppointmentDateTime.AddMinutes(a.DurationMinutes)
                    })
                    .Where(a =>
                        a.Start < end &&
                        a.End > start)
                    .OrderBy(a => a.Start)
                    .ToList();

                var freeStart = start;

                foreach (var busy in busyPeriods)
                {
                    if (busy.Start > freeStart &&
                        busy.Start - freeStart >= TimeSpan.FromMinutes(duration))
                    {
                        result.Add(new AvailableAppointmentSlotDto
                        {
                            VeterinarianId = null,
                            VeterinarianName = "Not required",
                            AvailableFrom = freeStart,
                            LastAvailableStart = busy.Start.AddMinutes(-duration),
                            DurationMinutes = duration
                        });
                    }

                    if (busy.End > freeStart)
                        freeStart = busy.End;
                }

                if (end - freeStart >= TimeSpan.FromMinutes(duration))
                {
                    result.Add(new AvailableAppointmentSlotDto
                    {
                        VeterinarianId = null,
                        VeterinarianName = "Not required",
                        AvailableFrom = freeStart,
                        LastAvailableStart = end.AddMinutes(-duration),
                        DurationMinutes = duration
                    });
                }
            }

            return result;
        }


        var veterinarians = await _context.Veterinarians
            .AsNoTracking()
            .Where(v =>
                v.IsActive &&
                v.VeterinarianServices.Any(vs =>
                    vs.ServiceId == serviceId &&
                    vs.Service.IsActive))
            .OrderBy(v => v.User.FullName)
            .Select(v => new LookupItemDto
            {
                Id = v.Id,
                Name = v.User.FullName
            })
            .ToListAsync();

        foreach (var veterinarian in veterinarians)
        {
            var availability = await _context.VeterinarianAvailabilities
                .AsNoTracking()
                .Where(a =>
                    a.VeterinarianId == veterinarian.Id &&
                    a.DayOfWeek == dayOfWeek &&
                    a.IsActive)
                .OrderBy(a => a.StartTime)
                .ToListAsync();

            var appointments = await _context.Appointments
                .AsNoTracking()
                .Where(a =>
                    a.VeterinarianId == veterinarian.Id &&
                    a.AppointmentDateTime >= dayStart &&
                    a.AppointmentDateTime < dayEnd &&
                    a.Status != "Rejected" &&
                    a.Status != "Cancelled")
                .OrderBy(a => a.AppointmentDateTime)
                .Select(a => new
                {
                    a.AppointmentDateTime,
                    a.DurationMinutes
                })
                .ToListAsync();

            foreach (var clinicHour in clinicHours)
            {
                var clinicStart = date.ToDateTime(clinicHour.StartTime);
                var clinicEnd = date.ToDateTime(clinicHour.EndTime);

                foreach (var vetHour in availability)
                {
                    var vetStart = date.ToDateTime(vetHour.StartTime);
                    var vetEnd = date.ToDateTime(vetHour.EndTime);

                    var windowStart = clinicStart > vetStart
                        ? clinicStart
                        : vetStart;

                    var windowEnd = clinicEnd < vetEnd
                        ? clinicEnd
                        : vetEnd;

                    if (windowStart < DateTime.Now)
                        windowStart = DateTime.Now;

                    if (windowEnd - windowStart < TimeSpan.FromMinutes(duration))
                        continue;

                    var busyPeriods = appointments
                        .Select(a => new
                        {
                            Start = a.AppointmentDateTime,
                            End = a.AppointmentDateTime.AddMinutes(a.DurationMinutes)
                        })
                        .Where(a =>
                            a.Start < windowEnd &&
                            a.End > windowStart)
                        .OrderBy(a => a.Start)
                        .ToList();

                    var freeStart = windowStart;

                    foreach (var busy in busyPeriods)
                    {
                        if (busy.Start > freeStart &&
                            busy.Start - freeStart >= TimeSpan.FromMinutes(duration))
                        {
                            result.Add(new AvailableAppointmentSlotDto
                            {
                                VeterinarianId = veterinarian.Id,
                                VeterinarianName = veterinarian.Name,
                                AvailableFrom = freeStart,
                                LastAvailableStart = busy.Start.AddMinutes(-duration),
                                DurationMinutes = duration
                            });
                        }

                        if (busy.End > freeStart)
                            freeStart = busy.End;
                    }

                    if (windowEnd - freeStart >= TimeSpan.FromMinutes(duration))
                    {
                        result.Add(new AvailableAppointmentSlotDto
                        {
                            VeterinarianId = veterinarian.Id,
                            VeterinarianName = veterinarian.Name,
                            AvailableFrom = freeStart,
                            LastAvailableStart = windowEnd.AddMinutes(-duration),
                            DurationMinutes = duration
                        });
                    }
                }
            }
        }

        return result
            .OrderBy(s => s.AvailableFrom)
            .ToList();
    }


    // Creates a new appointment after checking the pet, service,
    // veterinarian requirements, and availability.
    public async Task<AppointmentDto> CreateAppointmentAsync(
        CreateAppointmentDto dto,
        string ownerId)
    {
        if (dto.AppointmentDateTime <= DateTime.Now)
        {
            throw new InvalidOperationException(
                "Appointment date must be in the future.");
        }

        var pet = await _context.Pets
            .FirstOrDefaultAsync(p =>
                p.Id == dto.PetId &&
                p.OwnerId == ownerId);

        if (pet == null)
        {
            throw new NotFoundException(
                "Pet not found or does not belong to this owner.");
        }

        var service = await _context.Services
            .FirstOrDefaultAsync(s =>
                s.Id == dto.ServiceId &&
                s.IsActive);

        if (service == null)
        {
            throw new NotFoundException(
                "Service not found or is inactive.");
        }

        Veterinarian? veterinarian = null;

        // A veterinarian is required only for Medical services.
        if (service.Category == ServiceCategory.Medical)
        {
            if (!dto.VeterinarianId.HasValue)
            {
                throw new InvalidOperationException(
                    "Please select a veterinarian for this medical service.");
            }

            veterinarian = await _context.Veterinarians
                .Include(v => v.User)
                .FirstOrDefaultAsync(v =>
                    v.Id == dto.VeterinarianId.Value &&
                    v.IsActive);

            if (veterinarian == null)
            {
                throw new NotFoundException(
                    "Veterinarian not found or is inactive.");
            }

            var offersService = await _context.VeterinarianServices
                .AnyAsync(vs =>
                    vs.VeterinarianId == veterinarian.Id &&
                    vs.ServiceId == service.Id &&
                    vs.Service.IsActive);

            if (!offersService)
            {
                throw new InvalidOperationException(
                    "The veterinarian does not offer this service.");
            }
        }

        // Grooming services do not require a veterinarian.
        int? veterinarianId = veterinarian?.Id;

        var appointmentStart = dto.AppointmentDateTime;
        var appointmentEnd = appointmentStart.AddMinutes(
            service.DurationMinutes);

        var dayOfWeek = appointmentStart.DayOfWeek;
        var startTime = TimeOnly.FromDateTime(appointmentStart);
        var endTime = TimeOnly.FromDateTime(appointmentEnd);

        // Check clinic working hours for all services.
        var clinicIsOpen = await _context.ClinicWorkingHours
            .AnyAsync(h =>
                h.DayOfWeek == dayOfWeek &&
                h.IsActive &&
                h.StartTime <= startTime &&
                h.EndTime >= endTime);

        if (!clinicIsOpen)
        {
            throw new InvalidOperationException(
                "The appointment is outside clinic working hours.");
        }

        // Check veterinarian availability only for Medical services.
        if (veterinarianId.HasValue)
        {
            var veterinarianIsAvailable =
                await _context.VeterinarianAvailabilities
                    .AnyAsync(a =>
                        a.VeterinarianId == veterinarianId.Value &&
                        a.DayOfWeek == dayOfWeek &&
                        a.IsActive &&
                        a.StartTime <= startTime &&
                        a.EndTime >= endTime);

            if (!veterinarianIsAvailable)
            {
                throw new InvalidOperationException(
                    "The veterinarian is not available at this time.");
            }
        }


        // Prevent overlapping appointments.
        var hasConflict = await _context.Appointments
            .AnyAsync(a =>
                a.Status != "Rejected" &&
                a.Status != "Cancelled" &&
                a.AppointmentDateTime < appointmentEnd &&
                a.AppointmentDateTime.AddMinutes(a.DurationMinutes) > appointmentStart &&
                (
                    // The same pet cannot have overlapping appointments.
                    a.PetId == pet.Id ||

                    // Grooming appointments share the same grooming resource.
                    (service.Category == ServiceCategory.Grooming &&
                     a.Service.Category == ServiceCategory.Grooming) ||

                    // The same veterinarian cannot have overlapping appointments.
                    (veterinarianId.HasValue &&
                     a.VeterinarianId == veterinarianId.Value)
                ));


        if (hasConflict)
        {
            throw new ConflictException(
                "The selected time conflicts with an existing appointment for this veterinarian or pet.");
        }

        var appointment = new Appointment
        {
            PetId = pet.Id,
            ServiceId = service.Id,
            VeterinarianId = veterinarianId,
            AppointmentDateTime = appointmentStart,
            DurationMinutes = service.DurationMinutes,
            Price = service.Price,
            Status = "Pending"
        };

        _context.Appointments.Add(appointment);

        await _context.SaveChangesAsync();

        return MapToDto(appointment, pet, service, veterinarian);
    }

    // Gets an appointment by ID while checking the user's access permissions.
    public async Task<AppointmentDto?> GetAppointmentByIdAsync(
        int appointmentId,
        string requestingUserId,
        bool isAdmin)
    {
        var query = _context.Appointments
            .Include(a => a.Pet)
            .Include(a => a.Service)
            .Include(a => a.Veterinarian)
                .ThenInclude(v => v!.User)
            .AsQueryable();

        if (!isAdmin)
        {
            var veterinarian = await _context.Veterinarians
                .FirstOrDefaultAsync(v =>
                    v.UserId == requestingUserId);

            query = query.Where(a =>
                a.Pet.OwnerId == requestingUserId ||
                (veterinarian != null &&
                 a.VeterinarianId == veterinarian.Id));
        }

        var appointment = await query
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
        {
            return null;
        }

        return MapToDto(appointment);
    }

    // Gets all appointments that belong to a specific pet owner.
    public async Task<IReadOnlyList<AppointmentDto>> GetAppointmentsForOwnerAsync(
        string ownerId)
    {
        var appointments = await _context.Appointments
            .Where(a => a.Pet.OwnerId == ownerId)
            .Include(a => a.Pet)
            .Include(a => a.Service)
            .Include(a => a.Veterinarian)
                .ThenInclude(v => v!.User)
            .OrderByDescending(a => a.AppointmentDateTime)
            .ToListAsync();

        return appointments
            .Select(a => MapToDto(a))
            .ToList();
    }

    // Gets all appointments assigned to a specific veterinarian.
    public async Task<IReadOnlyList<AppointmentDto>> GetAppointmentsForVeterinarianAsync(
        string veterinarianUserId)
    {
        var appointments = await _context.Appointments
            .Where(a =>
                a.Veterinarian != null &&
                a.Veterinarian.UserId == veterinarianUserId)
            .Include(a => a.Pet)
            .Include(a => a.Service)
            .Include(a => a.Veterinarian)
                .ThenInclude(v => v!.User)
            .OrderByDescending(a => a.AppointmentDateTime)
            .ToListAsync();

        return appointments
            .Select(a => MapToDto(a))
            .ToList();
    }

    // Searches appointments in the database using optional filters.
    public async Task<IReadOnlyList<AppointmentDto>> SearchAppointmentsAsync(
        string userId,
        bool isAdmin,
        bool isVeterinarian,
        string? status,
        DateTime? date,
        string? veterinarian,
        string? service)
    {
        IQueryable<Appointment> query = _context.Appointments;

        // Restrict results according to the current user's role.
        if (isVeterinarian)
        {
            query = query.Where(a =>
                a.Veterinarian != null &&
                a.Veterinarian.UserId == userId);
        }
        else if (!isAdmin)
        {
            query = query.Where(a =>
                a.Pet.OwnerId == userId);
        }

        // Filter by appointment status.
        if (!string.IsNullOrWhiteSpace(status))
        {
            var selectedStatus = status.Trim();

            query = query.Where(a =>
                a.Status == selectedStatus);
        }

        // Filter by appointment date.
        if (date.HasValue)
        {
            var selectedDate = date.Value.Date;
            var nextDate = selectedDate.AddDays(1);

            query = query.Where(a =>
                a.AppointmentDateTime >= selectedDate &&
                a.AppointmentDateTime < nextDate);
        }

        // Filter by veterinarian name.
        if (!string.IsNullOrWhiteSpace(veterinarian))
        {
            var searchName = veterinarian.Trim();

            query = query.Where(a =>
                a.Veterinarian != null &&
                a.Veterinarian.User.FullName.Contains(searchName));
        }

        // Filter by service name.
        if (!string.IsNullOrWhiteSpace(service))
        {
            var searchService = service.Trim();

            query = query.Where(a =>
                a.Service.Name.Contains(searchService));
        }

        var appointments = await query
            .Include(a => a.Pet)
            .Include(a => a.Service)
            .Include(a => a.Veterinarian)
                .ThenInclude(v => v!.User)
            .OrderByDescending(a => a.AppointmentDateTime)
            .ToListAsync();

        return appointments
            .Select(a => MapToDto(a))
            .ToList();
    }

    // Gets all appointments for the admin.
    public async Task<IReadOnlyList<AppointmentDto>> GetAllAppointmentsAsync()
    {
        var appointments = await _context.Appointments
            .Include(a => a.Pet)
            .Include(a => a.Service)
            .Include(a => a.Veterinarian)
                .ThenInclude(v => v!.User)
            .OrderByDescending(a => a.AppointmentDateTime)
            .ToListAsync();

        return appointments
            .Select(a => MapToDto(a))
            .ToList();
    }

    // Approves a pending appointment by the admin or assigned veterinarian.
    public async Task<bool> ApproveAppointmentAsync(
        int appointmentId,
        string requestingUserId,
        bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Veterinarian)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
        {
            return false;
        }

        if (!isAdmin &&
            appointment.Veterinarian?.UserId != requestingUserId)
        {
            return false;
        }

        if (appointment.Status != "Pending")
        {
            return false;
        }

        appointment.Status = "Approved";

        await _context.SaveChangesAsync();

        return true;
    }

    // Rejects a pending appointment by the admin or assigned veterinarian.
    public async Task<bool> RejectAppointmentAsync(
        int appointmentId,
        string requestingUserId,
        bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Veterinarian)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
        {
            return false;
        }

        if (!isAdmin &&
            appointment.Veterinarian?.UserId != requestingUserId)
        {
            return false;
        }

        if (appointment.Status != "Pending")
        {
            return false;
        }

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
        {
            return false;
        }

        if (!isAdmin &&
            appointment.Veterinarian?.UserId != requestingUserId)
        {
            return false;
        }

        if (appointment.Status != "Approved")
        {
            return false;
        }

        appointment.Status = "Completed";

        await _context.SaveChangesAsync();

        return true;
    }


    // Updates a pending appointment after rechecking ownership and availability.
    public async Task<bool> UpdateAppointmentAsync(
        int appointmentId,
        CreateAppointmentDto dto,
        string ownerId)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Pet)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null ||
            appointment.Pet.OwnerId != ownerId ||
            appointment.Status != "Pending")
        {
            return false;
        }

        if (dto.AppointmentDateTime <= DateTime.Now)
        {
            throw new InvalidOperationException(
                "Appointment date must be in the future.");
        }

        var pet = await _context.Pets
            .FirstOrDefaultAsync(p =>
                p.Id == dto.PetId &&
                p.OwnerId == ownerId);

        if (pet == null)
        {
            throw new NotFoundException(
                "Pet not found or does not belong to this owner.");
        }

        var service = await _context.Services
            .FirstOrDefaultAsync(s =>
                s.Id == dto.ServiceId &&
                s.IsActive);

        if (service == null)
        {
            throw new NotFoundException(
                "Service not found or is inactive.");
        }

        Veterinarian? veterinarian = null;

        // A veterinarian is required only for Medical services.
        if (service.Category == ServiceCategory.Medical)
        {
            if (!dto.VeterinarianId.HasValue)
            {
                throw new InvalidOperationException(
                    "Please select a veterinarian for this medical service.");
            }

            veterinarian = await _context.Veterinarians
                .FirstOrDefaultAsync(v =>
                    v.Id == dto.VeterinarianId.Value &&
                    v.IsActive);

            if (veterinarian == null)
            {
                throw new NotFoundException(
                    "Veterinarian not found or is inactive.");
            }

            var offersService = await _context.VeterinarianServices
                .AnyAsync(vs =>
                    vs.VeterinarianId == veterinarian.Id &&
                    vs.ServiceId == service.Id &&
                    vs.Service.IsActive);

            if (!offersService)
            {
                throw new InvalidOperationException(
                    "The veterinarian does not offer this service.");
            }
        }


        int? veterinarianId = veterinarian?.Id;

        var appointmentStart = dto.AppointmentDateTime;
        var appointmentEnd = appointmentStart.AddMinutes(
            service.DurationMinutes);

        var dayOfWeek = appointmentStart.DayOfWeek;
        var startTime = TimeOnly.FromDateTime(appointmentStart);
        var endTime = TimeOnly.FromDateTime(appointmentEnd);

        // Check clinic working hours.
        var clinicIsOpen = await _context.ClinicWorkingHours
            .AnyAsync(h =>
                h.DayOfWeek == dayOfWeek &&
                h.IsActive &&
                h.StartTime <= startTime &&
                h.EndTime >= endTime);

        if (!clinicIsOpen)
        {
            throw new InvalidOperationException(
                "The appointment is outside clinic working hours.");
        }

        // Check veterinarian availability for Medical services.
        if (veterinarianId.HasValue)
        {
            var veterinarianIsAvailable =
                await _context.VeterinarianAvailabilities
                    .AnyAsync(a =>
                        a.VeterinarianId == veterinarianId.Value &&
                        a.DayOfWeek == dayOfWeek &&
                        a.IsActive &&
                        a.StartTime <= startTime &&
                        a.EndTime >= endTime);

            if (!veterinarianIsAvailable)
            {
                throw new InvalidOperationException(
                    "The veterinarian is not available at this time.");
            }
        }
        // Exclude the current appointment from the conflict check.
        var hasConflict = await _context.Appointments
            .AnyAsync(a =>
                a.Id != appointmentId &&
                a.Status != "Rejected" &&
                a.Status != "Cancelled" &&
                a.AppointmentDateTime < appointmentEnd &&
                a.AppointmentDateTime.AddMinutes(a.DurationMinutes) > appointmentStart &&
                (
                    // The same pet cannot have overlapping appointments.
                    a.PetId == pet.Id ||

                    // Grooming appointments share the same grooming resource.
                    (service.Category == ServiceCategory.Grooming &&
                     a.Service.Category == ServiceCategory.Grooming) ||

                    // The same veterinarian cannot have overlapping appointments.
                    (veterinarianId.HasValue &&
                     a.VeterinarianId == veterinarianId.Value)
                ));


        if (hasConflict)
        {
            throw new ConflictException(
                "The selected time conflicts with an existing appointment for this veterinarian or pet.");
        }

        // Update appointment details using database values.
        appointment.PetId = pet.Id;
        appointment.ServiceId = service.Id;
        appointment.VeterinarianId = veterinarianId;
        appointment.AppointmentDateTime = appointmentStart;
        appointment.DurationMinutes = service.DurationMinutes;
        appointment.Price = service.Price;

        await _context.SaveChangesAsync();

        return true;
    }

    // Adds examination notes after a completed medical appointment.
    public async Task<bool> AddExaminationNotesAsync(
        int appointmentId,
        AddExaminationNotesDto dto,
        string requestingUserId,
        bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Veterinarian)
            .Include(a => a.Service)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
        {
            return false;
        }

        if (appointment.Service.Category != ServiceCategory.Medical)
        {
            return false;
        }

        if (!isAdmin &&
            appointment.Veterinarian?.UserId != requestingUserId)
        {
            return false;
        }

        if (appointment.Status != "Completed")
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(dto.ExaminationNotes))
        {
            return false;
        }

        appointment.ExaminationNotes = dto.ExaminationNotes.Trim();

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> CancelAppointmentAsync(
        int appointmentId,
        string requestingUserId,
        bool isAdmin)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Pet)
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
        {
            return false;
        }

        // Members can only manage appointments for their own pets.
        if (!isAdmin && appointment.Pet.OwnerId != requestingUserId)
        {
            return false;
        }

        if (appointment.Status == "Pending")
        {
            appointment.Status = "Cancelled";
        }
        else if (appointment.Status == "Approved")
        {
            appointment.Status = isAdmin
                ? "Cancelled"
                : "CancellationRequested";
        }
        else
        {
            return false;
        }

        await _context.SaveChangesAsync();

        return true;
    }


    public async Task<bool> ReviewCancellationRequestAsync(
        int appointmentId,
        bool approve,
        string requestingUserId,
        bool isAdmin)
    {
        if (!isAdmin)
        {
            return false;
        }

        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null ||
            appointment.Status != "CancellationRequested")
        {
            return false;
        }

        appointment.Status = approve
            ? "Cancelled"
            : "Approved";

        await _context.SaveChangesAsync();

        return true;
    }


    public async Task<CreateAppointmentDto?> GetAppointmentForEditAsync(
        int appointmentId,
        string ownerId)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Pet)
            .FirstOrDefaultAsync(a =>
                a.Id == appointmentId &&
                a.Pet.OwnerId == ownerId &&
                a.Status == "Pending");

        if (appointment == null)
            return null;

        return new CreateAppointmentDto
        {
            PetId = appointment.PetId,
            ServiceId = appointment.ServiceId,
            VeterinarianId = appointment.VeterinarianId,
            AppointmentDateTime = appointment.AppointmentDateTime
        };
    }

    public async Task<bool> DeleteAppointmentAsync(int appointmentId)
    {
        var appointment = await _context.Appointments
            .FirstOrDefaultAsync(a => a.Id == appointmentId);

        if (appointment == null)
            return false;

        _context.Appointments.Remove(appointment);

        await _context.SaveChangesAsync();

        return true;
    }

    // Maps an appointment and its related data to AppointmentDto.
    private static AppointmentDto MapToDto(
        Appointment appointment,
        Pet? pet = null,
        Service? service = null,
        Veterinarian? veterinarian = null)
    {
        return new AppointmentDto
        {
            Id = appointment.Id,
            PetName = pet?.Name ?? appointment.Pet.Name,
            ServiceName = service?.Name ?? appointment.Service.Name,
            VeterinarianName =
                veterinarian?.User.FullName ??
                appointment.Veterinarian?.User.FullName ??
                "Not required",
            AppointmentDateTime = appointment.AppointmentDateTime,
            DurationMinutes = appointment.DurationMinutes,
            Price = appointment.Price,
            Status = appointment.Status
        };
    }
}
