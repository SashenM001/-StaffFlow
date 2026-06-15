using Microsoft.EntityFrameworkCore;
using StaffFlow.Domain.Entities;
using StaffFlow.Domain.Interfaces;
using StaffFlow.Infrastructure.Data;

namespace StaffFlow.Infrastructure.Repositories;

public class DepartmentRepository(AppDbContext context) : BaseRepository<Department>(context), IDepartmentRepository
{
    public async Task<Department?> GetWithEmployeesAsync(int id) =>
        await DbSet.Include(d => d.Employees).FirstOrDefaultAsync(d => d.Id == id);
}
