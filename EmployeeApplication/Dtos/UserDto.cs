namespace EmployeeApplication.Dtos
{
    public class UserRequestDto
    {
        public string Name { get; set; }

        public string Email { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }
    }
    public class UserResponseDto
    {
        public string Token { get; set; }
    }
}
