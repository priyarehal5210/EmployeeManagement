namespace EmployeeDomain.Entity
{
    public class Employee
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }

        public Department Department { get; set; }

        public ICollection<LeaveRequest> LeaveRequests { get; set; }
    }
}
