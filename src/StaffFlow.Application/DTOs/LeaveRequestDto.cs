using StaffFlow.Domain.Enums;

namespace StaffFlow.Application.DTOs;

public record LeaveRequestDto(
    int Id,
    LeaveType LeaveType,
    DateTime StartDate,
    DateTime EndDate,
    int TotalDays,
    string Reason,
    LeaveStatus Status,
    string? ReviewerComment,
    DateTime CreatedAt,
    DateTime? ReviewedAt,
    int EmployeeId,
    string EmployeeName,
    string? ReviewedByName
);

public record CreateLeaveRequestDto(
    LeaveType LeaveType,
    DateTime StartDate,
    DateTime EndDate,
    string Reason
);

public record ReviewLeaveRequestDto(
    LeaveStatus Status,
    string? ReviewerComment
);
