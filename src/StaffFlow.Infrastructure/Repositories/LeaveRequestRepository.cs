using Microsoft.EntityFrameworkCore;
using StaffFlow.Domain.Entities;
using StaffFlow.Domain.Enums;
using StaffFlow.Domain.Interfaces;
using StaffFlow.Infrastructure.Data;

namespace StaffFlow.Infrastructure.Repositories;

public class LeaveRequestRepository(AppDbContext context) : BaseRepository<LeaveRequest>(context), ILeaveRequestRepository
{
    public async Task<IEnumerable<LeaveRequest>> GetByEmployeeAsync(int employeeId) =>
        await DbSet
            .Include(r => r.Employee)
            .Include(r => r.ReviewedBy)
            .Where(r => r.EmployeeId == employeeId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<LeaveRequest>> GetPendingAsync() =>
        await DbSet
            .Include(r => r.Employee)
            .Where(r => r.Status == LeaveStatus.Pending)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<LeaveRequest>> GetByStatusAsync(LeaveStatus status) =>
        await DbSet.Include(r => r.Employee).Where(r => r.Status == status).ToListAsync();

    public async Task<LeaveRequest?> GetWithDetailsAsync(int id) =>
        await DbSet
            .Include(r => r.Employee).ThenInclude(e => e.Department)
            .Include(r => r.ReviewedBy)
            .FirstOrDefaultAsync(r => r.Id == id);
}
