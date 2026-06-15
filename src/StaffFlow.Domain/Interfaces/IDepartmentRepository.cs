using StaffFlow.Domain.Entities;

namespace StaffFlow.Domain.Interfaces;

public interface IDepartmentRepository : IRepository<Department>
{
    Task<Department?> GetWithEmployeesAsync(int id);
}
