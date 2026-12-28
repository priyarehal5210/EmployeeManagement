using EmployeeDomain.Entity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeInfrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<Employee> EmployeesTest { get; set; }

        public DbSet<Department> DepartmentsTest { get; set; }

        public DbSet<LeaveRequest> LeaveRequestsTest { get; set; }
        public DbSet<User> UserTest { get; set; }
    }
}
