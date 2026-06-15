using StaffFlow.Application.DTOs;
using StaffFlow.Application.Interfaces;
using StaffFlow.Domain.Entities;
using StaffFlow.Domain.Interfaces;

namespace StaffFlow.Application.Services;

public class DepartmentService(IDepartmentRepository repo) : IDepartmentService
{
    public async Task<IEnumerable<DepartmentDto>> GetAllAsync()
    {
        var depts = await repo.GetAllAsync();
        return depts.Select(d => new DepartmentDto(d.Id, d.Name, d.Description, d.Employees.Count));
    }

    public async Task<DepartmentDto?> GetByIdAsync(int id)
    {
        var dept = await repo.GetWithEmployeesAsync(id);
        return dept is null ? null : new DepartmentDto(dept.Id, dept.Name, dept.Description, dept.Employees.Count);
    }

    public async Task<DepartmentDto> CreateAsync(CreateDepartmentDto dto)
    {
        var dept = new Department { Name = dto.Name, Description = dto.Description };
        var created = await repo.AddAsync(dept);
        return new DepartmentDto(created.Id, created.Name, created.Description, 0);
    }

    public async Task<DepartmentDto?> UpdateAsync(int id, UpdateDepartmentDto dto)
    {
        var dept = await repo.GetByIdAsync(id);
        if (dept is null) return null;
        dept.Name = dto.Name;
        dept.Description = dto.Description;
        await repo.UpdateAsync(dept);
        return new DepartmentDto(dept.Id, dept.Name, dept.Description, dept.Employees.Count);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var dept = await repo.GetByIdAsync(id);
        if (dept is null) return false;
        await repo.DeleteAsync(dept);
        return true;
    }
}
