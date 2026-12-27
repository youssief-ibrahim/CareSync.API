using CareSync.Application.Common;
using CareSync.Application.DTOs.Appointment;
using System.Security.Claims;

namespace CareSync.Application.IServices
{
    public interface IAppointmentService
    {
        Task<Result<IReadOnlyList<AvailableSlotDto>>> GetAvailableSlotsAsync(int doctorId, DateOnly date);

        Task<IReadOnlyList<AppointmentDto>> GetAllAsync();

        Task<Result<AppointmentDto>> GetByIdAsync(int id, ClaimsPrincipal user);

        Task<Result<IReadOnlyList<AppointmentDto>>> GetMyAppointmentsAsync(ClaimsPrincipal user);

        Task<Result<AppointmentDto>> CreateAsync(CreateAppointmentDto dto, ClaimsPrincipal user);

        Task<Result> ConfirmAsync(int id, ClaimsPrincipal user);

        Task<Result> CompleteAsync(int id, ClaimsPrincipal user);

        Task<Result> CancelAsync(int id, ClaimsPrincipal user);
    }
}
