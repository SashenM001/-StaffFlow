using StaffFlow.Domain.Enums;

namespace StaffFlow.Application.DTOs;

public record EmployeeDto(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string Position,
    Role Role,
    int DepartmentId,
    string DepartmentName,
    DateTime JoinedAt,
    bool IsActive
);

public record CreateEmployeeDto(
    string FirstName,
    string LastName,
    string Email,
    string Password,
    string Phone,
    string Position,
    Role Role,
    int DepartmentId
);

public record UpdateEmployeeDto(
    string FirstName,
    string LastName,
    string Phone,
    string Position,
    Role Role,
    int DepartmentId,
    bool IsActive
);
