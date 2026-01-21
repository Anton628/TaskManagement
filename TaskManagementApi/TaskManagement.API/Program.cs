using TaskManagement.API;
using TaskManagement.Infrastructure;
using TaskManagement.Infrastructure.Database.Seed;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services
    .AddUseCases()
    .AddInfrastructureServices(builder.Configuration)
    .AddApi();

var app = builder.Build();

app.UseRouting();
app.UseCors("DevCors");
app.UseExceptionHandler();
app.MigrateAndSeedDatabase();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthorization();
app.MapControllers();

app.Run();
