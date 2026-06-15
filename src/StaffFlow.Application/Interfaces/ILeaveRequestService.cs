using StaffFlow.Application.DTOs;

namespace StaffFlow.Application.Interfaces;

public interface ILeaveRequestService
{
    Task<IEnumerable<LeaveRequestDto>> GetAllAsync();
    Task<IEnumerable<LeaveRequestDto>> GetByEmployeeAsync(int employeeId);
    Task<IEnumerable<LeaveRequestDto>> GetPendingAsync();
    Task<LeaveRequestDto?> GetByIdAsync(int id);
    Task<LeaveRequestDto> CreateAsync(int employeeId, CreateLeaveRequestDto dto);
    Task<LeaveRequestDto?> ReviewAsync(int id, int reviewerId, ReviewLeaveRequestDto dto);
    Task<bool> CancelAsync(int id, int employeeId);
}
