
using EmployeeApplication.Dtos;

namespace EmployeeApplication.Interfaces
{
    public interface IAuthenticationService
    {
        Task CreateAsync(UserRequestDto request);
        Task<UserResponseDto> LoginAsync(UserRequestDto request);
    }
}
