namespace EmployeeApplication.IJobs
{
    public interface IEmployeeJob
    {
        Task SendEmail(string name, string email);
    }
}
