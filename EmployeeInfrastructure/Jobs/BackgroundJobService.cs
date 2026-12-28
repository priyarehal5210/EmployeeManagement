using EmployeeApplication.IJobs;
using Hangfire;

namespace EmployeeInfrastructure.Jobs
{
    public class BackgroundJobService : IBackgroundJobService
    {
        private readonly IBackgroundJobClient _backgroundJobClient;

        public BackgroundJobService(IBackgroundJobClient backgroundJobClient)
        {
            _backgroundJobClient = backgroundJobClient;
        }

        public string EnqueueWelcomeEmail(string name, string email)
        {
            return _backgroundJobClient.Enqueue<IEmployeeJob>(
                job => job.SendEmail(name,email)
            );
        }
    }
}
