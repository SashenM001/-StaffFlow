using StaffFlow.Application.DTOs;
using StaffFlow.Application.Interfaces;
using StaffFlow.Domain.Entities;
using StaffFlow.Domain.Enums;
using StaffFlow.Domain.Interfaces;

namespace StaffFlow.Application.Services;

public class LeaveRequestService(ILeaveRequestRepository repo) : ILeaveRequestService
{
    public async Task<IEnumerable<LeaveRequestDto>> GetAllAsync()
    {
        var requests = await repo.GetAllAsync();
        return requests.Select(ToDto);
    }

    public async Task<IEnumerable<LeaveRequestDto>> GetByEmployeeAsync(int employeeId) =>
        (await repo.GetByEmployeeAsync(employeeId)).Select(ToDto);

    public async Task<IEnumerable<LeaveRequestDto>> GetPendingAsync() =>
        (await repo.GetPendingAsync()).Select(ToDto);

    public async Task<LeaveRequestDto?> GetByIdAsync(int id)
    {
        var request = await repo.GetWithDetailsAsync(id);
        return request is null ? null : ToDto(request);
    }

    public async Task<LeaveRequestDto> CreateAsync(int employeeId, CreateLeaveRequestDto dto)
    {
        var request = new LeaveRequest
        {
            EmployeeId = employeeId,
            LeaveType = dto.LeaveType,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Reason = dto.Reason
        };
        var created = await repo.AddAsync(request);
        var withDetails = await repo.GetWithDetailsAsync(created.Id);
        return ToDto(withDetails!);
    }

    public async Task<LeaveRequestDto?> ReviewAsync(int id, int reviewerId, ReviewLeaveRequestDto dto)
    {
        var request = await repo.GetByIdAsync(id);
        if (request is null || request.Status != LeaveStatus.Pending) return null;

        request.Status = dto.Status;
        request.ReviewerComment = dto.ReviewerComment;
        request.ReviewedById = reviewerId;
        request.ReviewedAt = DateTime.UtcNow;

        await repo.UpdateAsync(request);
        var updated = await repo.GetWithDetailsAsync(id);
        return ToDto(updated!);
    }

    public async Task<bool> CancelAsync(int id, int employeeId)
    {
        var request = await repo.GetByIdAsync(id);
        if (request is null || request.EmployeeId != employeeId || request.Status != LeaveStatus.Pending)
            return false;

        request.Status = LeaveStatus.Cancelled;
        await repo.UpdateAsync(request);
        return true;
    }

    private static LeaveRequestDto ToDto(LeaveRequest r) => new(
        r.Id, r.LeaveType, r.StartDate, r.EndDate, r.TotalDays, r.Reason,
        r.Status, r.ReviewerComment, r.CreatedAt, r.ReviewedAt,
        r.EmployeeId, r.Employee?.FullName ?? string.Empty,
        r.ReviewedBy?.FullName
    );
}
