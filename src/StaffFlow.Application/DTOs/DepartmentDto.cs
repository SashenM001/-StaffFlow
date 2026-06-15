namespace StaffFlow.Application.DTOs;

public record DepartmentDto(int Id, string Name, string? Description, int EmployeeCount);

public record CreateDepartmentDto(string Name, string? Description);

public record UpdateDepartmentDto(string Name, string? Description);
