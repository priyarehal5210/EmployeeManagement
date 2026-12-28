using EmployeeApplication.Dtos;
using EmployeeApplication.Exceptions;
using EmployeeApplication.IJobs;
using EmployeeApplication.Interfaces;
using EmployeeDomain.Entity;
using EmployeeDomain.Interfaces;
using System.Net;

namespace EmployeeApplication.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IBackgroundJobService _backgroundJobService;
        public EmployeeService(IUnitOfWork unitOfWork, IBackgroundJobService backgroundJobService)
        {
            _unitOfWork = unitOfWork;
            _backgroundJobService = backgroundJobService;
        }
        public async Task CreateAsync(CreateEmployeeDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Name)) throw new BusinessException("Employee name is required", HttpStatusCode.BadRequest);
                if (string.IsNullOrWhiteSpace(dto.Email)) throw new BusinessException("Employee email is required", HttpStatusCode.BadRequest);
                // Duplicate email validation
                var existingEmployee = await _unitOfWork.Employees
                    .FindFirstAsync(e => e.Email.ToLower() == dto.Email.Trim().ToLower());
                if (existingEmployee != null) throw new BusinessException("Employee with this email already exists", HttpStatusCode.Conflict);
                Department department = await _unitOfWork.Departments.GetByIdAsync(dto.DepartmentId);
                if (department == null) throw new BusinessException($"Department not found with id {dto.DepartmentId}", HttpStatusCode.NotFound);
                var employee = new Employee
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Salary = dto.Salary,
                    DepartmentId = dto.DepartmentId
                };
                await _unitOfWork.Employees.AddAsync(employee);
                await _unitOfWork.SaveChangesAsync();

                _backgroundJobService.EnqueueWelcomeEmail(employee.Name, employee.Email);
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message);
            }
        }

        public async Task<List<EmployeeResponseDto>> GetAllAsync()
        {
            try
            {
                List<Employee> response = await _unitOfWork.Employees.GetAllAsync(x => x.Department);
                return response.Select(e => new EmployeeResponseDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    Email = e.Email,
                    Salary = e.Salary,
                    DepartmentId = e.DepartmentId,
                    DepartmentName = e.Department.Name
                }).ToList();
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message);
            }
        }

        public async Task<EmployeeResponseDto?> GetByIdAsync(int id)
        {
            try
            {
                if (id == 0) throw new BusinessException("Id cannot be 0", HttpStatusCode.BadRequest);
                Employee employee = await _unitOfWork.Employees.GetByIdAsync(id);
                if (employee == null) throw new BusinessException($"Employee not found with id {id}", HttpStatusCode.NotFound);
                EmployeeResponseDto employeeResponseDto = new EmployeeResponseDto
                {
                    Id = employee.Id,
                    Name = employee.Name,
                    Email = employee.Email,
                    Salary = employee.Salary,
                    DepartmentId = employee.DepartmentId
                };
                return employeeResponseDto;
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message);
            }
        }
    }
}
