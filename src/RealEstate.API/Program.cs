using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using RealEstate.API.Features.Properties;
using RealEstate.API.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
});

builder.Services.AddDbContext<AppDbContext>((services, options) =>
{
    var configuration = services.GetRequiredService<IConfiguration>();
    var connectionString = DatabaseConnection.Resolve(configuration);
    options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention();
});

builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("postgres", tags: ["ready"]);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var applyMigrations = app.Configuration.GetValue<bool>("Database:ApplyMigrations");
var seedDemo = app.Configuration.GetValue<bool>("Database:SeedDemo");
if (applyMigrations || seedDemo)
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (applyMigrations)
    {
        await db.Database.MigrateAsync();
    }

    if (seedDemo)
    {
        if (app.Environment.IsDevelopment())
        {
            await DemoDataSeeder.SeedAsync(db);
        }
        else
        {
            app.Logger.LogWarning("Database:SeedDemo está activo fuera de Development; no se cargaron datos de demo.");
        }
    }
}

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false,
});

app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = registration => registration.Tags.Contains("ready"),
});

app.MapPropertyEndpoints();

app.Run();

public partial class Program;
