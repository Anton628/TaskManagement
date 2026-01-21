using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Domain.Tasks.Interfaces;
using TaskManagement.Infrastructure.Database;
using TaskManagement.Infrastructure.Tasks.Repositories;

namespace TaskManagement.Infrastructure
{
    public static class InfrastructureRegistration
    {

        /// <summary>
        /// Registers infrastructure-layer services using application configuration,
        /// including persistence, repositories, and other external dependencies.
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <returns></returns>
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ITaskRepository, TaskRepository>();

            services.AddDbContext<TaskManagementContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("TaskConnection")));

            return services;
        }
    }
}
