
using VeterinaryClinicSystem.DTOs;

namespace VeterinaryClinicSystem.Services.Interfaces;

public interface IAppointmentService
{
    Task<AppointmentDto> CreateAppointmentAsync(
        CreateAppointmentDto dto,
        string ownerId);

    Task<AppointmentDto?> GetAppointmentByIdAsync(
        int appointmentId,
        string requestingUserId,
        bool isAdmin);

    Task<IReadOnlyList<AppointmentDto>> GetAppointmentsForOwnerAsync(
        string ownerId);

    Task<IReadOnlyList<AppointmentDto>> GetAllAppointmentsAsync();

    Task<bool> ApproveAppointmentAsync(
        int appointmentId,
        string requestingUserId,
        bool isAdmin);

    Task<bool> RejectAppointmentAsync(
        int appointmentId,
        string requestingUserId,
        bool isAdmin);

    Task<bool> CompleteAppointmentAsync(
        int appointmentId,
        string requestingUserId,
        bool isAdmin);

    Task<bool> AddExaminationNotesAsync(
        int appointmentId,
        AddExaminationNotesDto dto,
        string requestingUserId,
        bool isAdmin);

    Task<bool> DeleteAppointmentAsync(int appointmentId);

    Task<IReadOnlyList<AppointmentDto>> GetAppointmentsForVeterinarianAsync(
        string veterinarianUserId);

    Task<IReadOnlyList<AppointmentDto>> SearchAppointmentsAsync(
    string userId,
    bool isAdmin,
    bool isVeterinarian,
    string? status,
    DateTime? date,
    string? veterinarian,
    string? service);

    Task<AppointmentFormDataDto> GetAppointmentFormDataAsync(
        string ownerId);

    Task<IReadOnlyList<LookupItemDto>> GetVeterinariansForServiceAsync(
        int serviceId);

    Task<bool> UpdateAppointmentAsync(
        int appointmentId,
        CreateAppointmentDto dto,
        string ownerId);

    Task<bool> CancelAppointmentAsync(
        int appointmentId,
        string requestingUserId,
        bool isAdmin);

    Task<bool> ReviewCancellationRequestAsync(
      int appointmentId,
      bool approve,
      string requestingUserId,
      bool isAdmin);

    Task<CreateAppointmentDto?> GetAppointmentForEditAsync(
    int appointmentId,
    string ownerId);

    Task<IReadOnlyList<AvailableAppointmentSlotDto>>
    GetAvailableSlotsAsync(int serviceId, DateOnly date);
}
