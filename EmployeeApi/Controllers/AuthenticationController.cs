using EmployeeApplication.Dtos;
using EmployeeApplication.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly IAuthenticationService _authenticationService;
        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        [HttpPost("AddUser")]
        public async Task<IActionResult> Add(UserRequestDto request)
        {
            await _authenticationService.CreateAsync(request);
            return Ok();
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(UserRequestDto requestDto)
        {
            UserResponseDto response = await _authenticationService.LoginAsync(requestDto);
            return Ok(response);
        }
    }
}
