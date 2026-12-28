
namespace EmployeeApplication.IJobs
{
    public interface IBackgroundJobService
    {
        string EnqueueWelcomeEmail(string name, string email);
    }
}
