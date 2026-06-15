using StaffFlow.Domain.Enums;

namespace StaffFlow.Application.DTOs;

public record LoginDto(string Email, string Password);

public record AuthResponseDto(
    string Token,
    string Email,
    string FullName,
    Role Role,
    int EmployeeId
);
