
using EmployeeApplication.Dtos;

namespace EmployeeApplication.Interfaces
{
    public interface IDepartmentService
    {
        Task AddAsync(DepartmentRequestDto requestDto);
        Task<List<DepartmentResponseDto>> GetAllAsync();
        Task<DepartmentResponseDto> GetByIdAsync(int id);
    }
}
