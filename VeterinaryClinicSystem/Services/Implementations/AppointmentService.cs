
using Microsoft.EntityFrameworkCore;
using VeterinaryClinicSystem.Data;
using VeterinaryClinicSystem.DTOs;
using VeterinaryClinicSystem.Models;
using VeterinaryClinicSystem.Services.Interfaces;

namespace VeterinaryClinicSystem.Services.Implementations;

public class AppointmentService
{
    private readonly ApplicationDbContext _context;

    public AppointmentService(ApplicationDbContext context)
    {
        _context = context;
    }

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
}
