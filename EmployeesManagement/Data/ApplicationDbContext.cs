using Microsoft.EntityFrameworkCore;
using EmployeesManagement.Models;
using DepartmentsManagement.Models;
using CargosManagement.Models;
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
        public DbSet<Cargo> Cargos { get; set; }
    }
}

namespace CargosManagement.Data

{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }
        public DbSet<Cargo> Cargos { get; set; }

    }
}
