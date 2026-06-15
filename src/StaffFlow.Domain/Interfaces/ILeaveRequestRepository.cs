using StaffFlow.Domain.Entities;
using StaffFlow.Domain.Enums;

namespace StaffFlow.Domain.Interfaces;

public interface ILeaveRequestRepository : IRepository<LeaveRequest>
{
    Task<IEnumerable<LeaveRequest>> GetByEmployeeAsync(int employeeId);
    Task<IEnumerable<LeaveRequest>> GetPendingAsync();
    Task<IEnumerable<LeaveRequest>> GetByStatusAsync(LeaveStatus status);
    Task<LeaveRequest?> GetWithDetailsAsync(int id);
}
