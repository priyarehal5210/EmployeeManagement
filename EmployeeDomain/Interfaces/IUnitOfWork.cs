
using EmployeeDomain.Entity;

namespace EmployeeDomain.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<Employee> Employees { get; }
        IGenericRepository<Department> Departments { get; }
        IGenericRepository<LeaveRequest> LeaveRequests { get; }
        IGenericRepository<User> UserRequests { get; }

        Task<int> SaveChangesAsync();
    }
}
