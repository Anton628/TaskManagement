using Microsoft.OpenApi.Models;
using System.Reflection;
using TaskManagement.API.Middlewares;
using TaskManagement.API.UseCases.Tasks.CreateTask;
using TaskManagement.API.UseCases.Tasks.DeleteTask;
using TaskManagement.API.UseCases.Tasks.GetSingleTask;
using TaskManagement.API.UseCases.Tasks.GetTasks;
using TaskManagement.API.UseCases.Tasks.UpdateTask;
using TaskManagement.API.UseCases.Tasks.UpdateTaskStatus;

namespace TaskManagement.API
{
    public static class ApplicationRegistration
    {
        /// <summary>
        /// Registers application use-case services responsible for
        /// orchestrating domain logic.
        /// </summary>
        public static IServiceCollection AddUseCases(this IServiceCollection services)
        {
            services.AddScoped<CreateTaskUseCase>();
            services.AddScoped<DeleteTaskUseCase>();
            services.AddScoped<GetSingleTaskUseCase>();
            services.AddScoped<GetTasksUseCase>();
            services.AddScoped<UpdateTaskUseCase>();
            services.AddScoped<UpdateTaskStatusUseCase>();

            return services;
        }

        /// <summary>
        /// Configures and registers API-layer services such as controllers,
        /// exception handling, and API documentation.
        /// </summary>
        public static IServiceCollection AddApi(this IServiceCollection services)
        {
            services.AddProblemDetails();
            services.AddExceptionHandler<DomainExceptionHandler>();
            services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(
                        new System.Text.Json.Serialization.JsonStringEnumConverter()
                    );
                });

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "TaskManagement API",
                    Version = "v1",
                    Description = "TaskManagement REST API (tasks, pagination, ordering, filtering)"
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                    options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);

                options.UseInlineDefinitionsForEnums();
            });

            services.AddCors(options =>
            {
                options.AddPolicy("DevCors", policy =>
                {
                    policy
                        .WithOrigins("http://localhost:5173")
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
            });

            return services;
        }
    }
}

