using EmployeeDomain.Entity;
using EmployeeDomain.Interfaces;
using EmployeeInfrastructure.Data;
using EmployeeInfrastructure.Repository;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IGenericRepository<Employee> Employees { get; }
    public IGenericRepository<Department> Departments { get; }
    public IGenericRepository<LeaveRequest> LeaveRequests { get; }

    public IGenericRepository<User> UserRequests { get; }

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;

        Employees = new GenericRepository<Employee>(_context);
        Departments = new GenericRepository<Department>(_context);
        LeaveRequests = new GenericRepository<LeaveRequest>(_context);
        UserRequests = new GenericRepository<User>(_context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}