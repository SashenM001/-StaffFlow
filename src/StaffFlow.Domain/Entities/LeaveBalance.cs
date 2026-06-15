using StaffFlow.Domain.Enums;

namespace StaffFlow.Domain.Entities;

public class LeaveBalance
{
    public int Id { get; set; }
    public int Year { get; set; }
    public LeaveType LeaveType { get; set; }
    public int TotalDays { get; set; }
    public int UsedDays { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int RemainingDays => TotalDays - UsedDays;
}
