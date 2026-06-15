using Microsoft.EntityFrameworkCore;
using StaffFlow.Domain.Entities;
using StaffFlow.Domain.Interfaces;
using StaffFlow.Infrastructure.Data;

namespace StaffFlow.Infrastructure.Repositories;

public class EmployeeRepository(AppDbContext context) : BaseRepository<Employee>(context), IEmployeeRepository
{
    public async Task<Employee?> GetByEmailAsync(string email) =>
        await DbSet.Include(e => e.Department).FirstOrDefaultAsync(e => e.Email == email);

    public async Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId) =>
        await DbSet.Include(e => e.Department).Where(e => e.DepartmentId == departmentId).ToListAsync();

    public async Task<Employee?> GetWithDetailsAsync(int id) =>
        await DbSet.Include(e => e.Department).FirstOrDefaultAsync(e => e.Id == id);
}
