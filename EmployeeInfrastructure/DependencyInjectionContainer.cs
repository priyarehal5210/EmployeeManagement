using EmployeeApplication.IJobs;
using EmployeeDomain.Interfaces;
using EmployeeInfrastructure.Jobs;
using Microsoft.Extensions.DependencyInjection;

namespace EmployeeInfrastructure
{
    public static class DependencyInjectionContainer
    {
        public static void AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IEmployeeJob, EmployeeJob>();
            services.AddScoped<IBackgroundJobService, BackgroundJobService>();
        }
    }
}
