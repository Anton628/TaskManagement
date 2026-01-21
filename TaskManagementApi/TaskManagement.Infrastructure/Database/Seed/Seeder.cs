using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace TaskManagement.Infrastructure.Database.Seed
{
    public static class Seeder
    {
        public static IApplicationBuilder MigrateAndSeedDatabase(this IApplicationBuilder app)
        {
            using var serviceScope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope();
            var context = serviceScope.ServiceProvider.GetRequiredService<TaskManagementContext>();
            context.Database.EnsureCreated();

            return app;
        }
    }
}
