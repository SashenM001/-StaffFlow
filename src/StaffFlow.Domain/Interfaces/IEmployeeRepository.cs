using StaffFlow.Domain.Entities;

namespace StaffFlow.Domain.Interfaces;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<Employee?> GetByEmailAsync(string email);
    Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId);
    Task<Employee?> GetWithDetailsAsync(int id);
}
