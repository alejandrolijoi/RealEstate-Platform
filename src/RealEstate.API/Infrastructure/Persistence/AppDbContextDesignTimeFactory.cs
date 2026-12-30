using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RealEstate.API.Infrastructure.Persistence;

/// <summary>
/// Permite generar migraciones con <c>dotnet ef</c> sin levantar la aplicación.
/// Usa <c>DATABASE_URL</c> si está definida o una cadena local de desarrollo.
/// </summary>
public sealed class AppDbContextDesignTimeFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string DefaultDevelopmentConnectionString =
        "Host=localhost;Port=5432;Database=realestate;Username=realestate;Password=realestate_dev";

    public AppDbContext CreateDbContext(string[] args)
    {
        var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
        var connectionString = string.IsNullOrWhiteSpace(databaseUrl)
            ? DefaultDevelopmentConnectionString
            : DatabaseConnection.FromPostgresUrl(databaseUrl);

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention()
            .Options;

        return new AppDbContext(options);
    }
}
