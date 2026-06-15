using StaffFlow.Domain.Enums;

namespace StaffFlow.Domain.Entities;

public class LeaveRequest
{
    public int Id { get; set; }
    public LeaveType LeaveType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string Reason { get; set; } = string.Empty;
    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
    public string? ReviewerComment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int? ReviewedById { get; set; }
    public Employee? ReviewedBy { get; set; }

    public int TotalDays => (EndDate - StartDate).Days + 1;
}
