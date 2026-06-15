using StaffFlow.Application.DTOs;
using StaffFlow.Application.Interfaces;
using StaffFlow.Domain.Entities;
using StaffFlow.Domain.Interfaces;

namespace StaffFlow.Application.Services;

public class EmployeeService(IEmployeeRepository repo, IDepartmentRepository deptRepo) : IEmployeeService
{
    public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
    {
        var employees = await repo.GetAllAsync();
        return employees.Select(ToDto);
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        var employee = await repo.GetWithDetailsAsync(id);
        return employee is null ? null : ToDto(employee);
    }

    public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto)
    {
        var employee = new Employee
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Phone = dto.Phone,
            Position = dto.Position,
            Role = dto.Role,
            DepartmentId = dto.DepartmentId
        };

        var created = await repo.AddAsync(employee);
        var withDetails = await repo.GetWithDetailsAsync(created.Id);
        return ToDto(withDetails!);
    }

    public async Task<EmployeeDto?> UpdateAsync(int id, UpdateEmployeeDto dto)
    {
        var employee = await repo.GetByIdAsync(id);
        if (employee is null) return null;

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Phone = dto.Phone;
        employee.Position = dto.Position;
        employee.Role = dto.Role;
        employee.DepartmentId = dto.DepartmentId;
        employee.IsActive = dto.IsActive;

        await repo.UpdateAsync(employee);
        var updated = await repo.GetWithDetailsAsync(id);
        return ToDto(updated!);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var employee = await repo.GetByIdAsync(id);
        if (employee is null) return false;
        await repo.DeleteAsync(employee);
        return true;
    }

    private static EmployeeDto ToDto(Employee e) => new(
        e.Id, e.FirstName, e.LastName, e.Email, e.Phone, e.Position,
        e.Role, e.DepartmentId, e.Department?.Name ?? string.Empty,
        e.JoinedAt, e.IsActive
    );
}
