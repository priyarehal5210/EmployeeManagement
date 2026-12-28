using EmployeeDomain.Entity;

namespace EmployeeApplication.Interfaces
{
    public interface IJWTTokenService
    {
        string GenerateToken(User user);
    }
}
