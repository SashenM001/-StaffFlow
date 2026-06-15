using Microsoft.EntityFrameworkCore;
using StaffFlow.Domain.Entities;

namespace StaffFlow.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Employee>(e =>
        {
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Role).HasConversion<string>();
            e.HasOne(x => x.Department)
             .WithMany(d => d.Employees)
             .HasForeignKey(x => x.DepartmentId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LeaveRequest>(e =>
        {
            e.Property(x => x.LeaveType).HasConversion<string>();
            e.Property(x => x.Status).HasConversion<string>();
            e.HasOne(x => x.Employee)
             .WithMany(emp => emp.LeaveRequests)
             .HasForeignKey(x => x.EmployeeId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.ReviewedBy)
             .WithMany()
             .HasForeignKey(x => x.ReviewedById)
             .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<LeaveBalance>(e =>
        {
            e.Property(x => x.LeaveType).HasConversion<string>();
            e.HasIndex(x => new { x.EmployeeId, x.LeaveType, x.Year }).IsUnique();
        });

        // Seed initial departments and admin user
        modelBuilder.Entity<Department>().HasData(
            new Department { Id = 1, Name = "Engineering", Description = "Software development team", CreatedAt = DateTime.UtcNow },
            new Department { Id = 2, Name = "Human Resources", Description = "People & culture team", CreatedAt = DateTime.UtcNow },
            new Department { Id = 3, Name = "Finance", Description = "Finance and accounting", CreatedAt = DateTime.UtcNow }
        );
    }
}
