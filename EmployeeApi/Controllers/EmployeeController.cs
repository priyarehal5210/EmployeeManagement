using EmployeeApplication.Dtos;
using EmployeeApplication.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        [HttpGet("GetAll"), Authorize(Roles = "admin,employee")]
        public async Task<IActionResult> GetAll()
        {
            List<EmployeeResponseDto> response = await _employeeService.GetAllAsync();
            return Ok(response);
        }
        [HttpGet("GetById"), Authorize(Roles = "admin")]
        public async Task<IActionResult> GetById(int id)
        {
            EmployeeResponseDto response = await _employeeService.GetByIdAsync(id);
            return Ok(response);
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(CreateEmployeeDto dto)
        {
            await _employeeService.CreateAsync(dto);
            return Ok();
        }
    }
}
