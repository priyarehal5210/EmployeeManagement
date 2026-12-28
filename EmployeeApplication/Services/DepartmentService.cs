using EmployeeApplication.Dtos;
using EmployeeApplication.Exceptions;
using EmployeeApplication.Interfaces;
using EmployeeDomain.Entity;
using EmployeeDomain.Interfaces;
using System.Net;

namespace EmployeeApplication.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IUnitOfWork _unitOfWork;
        public DepartmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task AddAsync(DepartmentRequestDto requestDto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(requestDto.Name)) throw new BusinessException("Name cannot be empty", HttpStatusCode.BadRequest);
                Department department = new Department
                {
                    Name = requestDto.Name,
                };
                await _unitOfWork.Departments.AddAsync(department);
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message);
            }

        }

        public async Task<List<DepartmentResponseDto>> GetAllAsync()
        {
            try
            {
                List<Department> response = await _unitOfWork.Departments.GetAllAsync();
                return response.Select(x => new DepartmentResponseDto
                {
                    Id = x.Id,
                    Name = x.Name,
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message);
            }

        }

        public async Task<DepartmentResponseDto> GetByIdAsync(int id)
        {
            try
            {
                if (id == 0) throw new BusinessException("Id cannot be 0", HttpStatusCode.BadRequest);
                Department department = await _unitOfWork.Departments.GetByIdAsync(id);
                if (department == null) throw new BusinessException($"Department not found with id {id}", HttpStatusCode.NotFound);
                DepartmentResponseDto departmentResponseDto = new DepartmentResponseDto
                {
                    Id = department.Id,
                    Name = department.Name,
                };
                return departmentResponseDto;
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message);
            }
        }
    }
}
