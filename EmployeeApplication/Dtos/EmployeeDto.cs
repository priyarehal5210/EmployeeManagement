namespace EmployeeApplication.Dtos
{
    public class CreateEmployeeDto
    {
        public string Name { get; set; }

        public string Email { get; set; }

        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }
    }
    public class EmployeeResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; }
    }
}
