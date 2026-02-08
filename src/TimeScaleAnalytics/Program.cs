using Microsoft.EntityFrameworkCore;
using TSA.Application;
using TSA.Application.Contracts.Options;
using TSA.Infrastructure.Parsing;
using TSA.Infrastructure.Persistence;
using TSA.Presentation.Http;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddOptions<MetricsOptions>()
    .Bind(builder.Configuration.GetSection("MetricsSettings"))
    .ValidateDataAnnotations() 
    .ValidateOnStart(); 


builder.Services
    .AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString))
    .AddApplication()
    .AddInfrastructurePersistence()
    .AddInfrastructureParsing()
    .AddPresentationHttp();

builder.Services.AddSwaggerGen().AddEndpointsApiExplorer();

WebApplication app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        if (context.Database.GetPendingMigrations().Any())
        {
            context.Database.Migrate();
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка миграции: {ex.Message}");
    }
}

app.Run();