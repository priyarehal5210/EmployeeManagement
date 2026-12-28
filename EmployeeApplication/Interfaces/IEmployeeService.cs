using EmployeeApplication.Dtos;

namespace EmployeeApplication.Interfaces
{
    public interface IEmployeeService
    {
        Task CreateAsync(CreateEmployeeDto dto);
        Task<EmployeeResponseDto?> GetByIdAsync(int id);

        Task<List<EmployeeResponseDto>> GetAllAsync();
    }
}
