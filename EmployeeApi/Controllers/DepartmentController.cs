using EmployeeApplication.Dtos;
using EmployeeApplication.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        [HttpGet("GetAll"),Authorize(Policy = "DepartmentEmailOnly")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _departmentService.GetAllAsync());
        }
        [HttpGet("GetById"),Authorize(Policy = "AdminWithEmail")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _departmentService.GetByIdAsync(id));
        }
        [HttpPost("Add")]
        public async Task<IActionResult> Add(DepartmentRequestDto request)
        {
            await _departmentService.AddAsync(request);
            return Ok();
        }
    }
}
