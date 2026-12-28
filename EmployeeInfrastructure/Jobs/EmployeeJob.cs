using EmployeeApplication.IJobs;

namespace EmployeeInfrastructure.Jobs
{
    internal class EmployeeJob : IEmployeeJob
    {
        public async Task SendEmail(string name, string email)
        {
            Console.WriteLine("Preparing welcome email...");
            Console.WriteLine($"Employee Name: {name}");
            Console.WriteLine($"Employee Email: {email}");

            await Task.Delay(5000);

            Console.WriteLine("Welcome email sent successfully!");
        }
    }
}
