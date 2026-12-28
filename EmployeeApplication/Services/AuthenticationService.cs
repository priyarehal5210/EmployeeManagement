using EmployeeApplication.Dtos;
using EmployeeApplication.Exceptions;
using EmployeeApplication.Helpers;
using EmployeeApplication.Interfaces;
using EmployeeDomain.Entity;
using EmployeeDomain.Interfaces;
using System.Net;

namespace EmployeeApplication.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJWTTokenService _jWTToken;
        public AuthenticationService(IUnitOfWork unitOfWork,IJWTTokenService jWTToken)
        {
            _unitOfWork = unitOfWork;
            _jWTToken= jWTToken;
        }
        public async Task CreateAsync(UserRequestDto request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Name)) throw new BusinessException("Name can't be empty", HttpStatusCode.BadRequest);
                if (string.IsNullOrWhiteSpace(request.Email)) throw new BusinessException("Email can't be empty", HttpStatusCode.BadRequest);
                if (string.IsNullOrWhiteSpace(request.Password)) throw new BusinessException("Password Hash can't be empty", HttpStatusCode.BadRequest);
                if (string.IsNullOrWhiteSpace(request.Role)) throw new BusinessException("Role can't be empty", HttpStatusCode.BadRequest);

                User user = await _unitOfWork.UserRequests.FindFirstAsync(x => x.Email == request.Email);
                if (user != null) throw new BusinessException($"User already exist with email {request.Email}", HttpStatusCode.BadRequest);

                user = new()
                {
                    Name = request.Name,
                    Email = request.Email,
                    PasswordHash = PasswordService.HashPassword(request.Password),
                    Role = request.Role,
                };
                await _unitOfWork.UserRequests.AddAsync(user);
                await _unitOfWork.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message);
            }
        }

        public async Task<UserResponseDto> LoginAsync(UserRequestDto request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Email)) throw new BusinessException("Email can't be empty", HttpStatusCode.BadRequest);
                if (string.IsNullOrWhiteSpace(request.Password)) throw new BusinessException("Password can't be empty", HttpStatusCode.BadRequest);
               
                User user = await _unitOfWork.UserRequests.FindFirstAsync(x => x.Email == request.Email);
                if (user == null) throw new BusinessException("User not found", HttpStatusCode.NotFound);
                else
                {
                    if(!PasswordService.VerifyPassword(user.PasswordHash, request.Password)) throw new BusinessException("Password does not match", HttpStatusCode.BadRequest);

                    UserResponseDto userResponseDto = new UserResponseDto();
                    userResponseDto.Token = _jWTToken.GenerateToken(user);
                    return userResponseDto;
                }
            }
            catch (Exception ex)
            {
                throw new BusinessException(ex.Message);
            }
        }
    }
}
