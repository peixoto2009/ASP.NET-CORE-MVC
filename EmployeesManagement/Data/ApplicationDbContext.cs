using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Models;
using DepartmentsManagement.Models;
namespace EmployeesManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
    }
}