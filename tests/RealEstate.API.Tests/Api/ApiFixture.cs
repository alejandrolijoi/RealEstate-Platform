using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RealEstate.API.Domain.Properties;
using RealEstate.API.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace RealEstate.API.Tests.Api;

/// <summary>
/// Levanta PostgreSQL real en Docker, aplica migraciones, carga datos sintéticos
/// y expone un HttpClient contra la API.
/// </summary>
public sealed class ApiFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16")
        // El fixture detiene y elimina el contenedor en DisposeAsync; no depende de Ryuk.
        .WithCleanUp(false)
        .WithDatabase("realestate_tests")
        .WithUsername("realestate")
        .WithPassword("realestate_test")
        .Build();

    private WebApplicationFactory<Program>? _factory;

    public HttpClient Client { get; private set; } = null!;

    public Guid PublishedHouseId { get; private set; }

    public Guid PublishedRentApartmentId { get; private set; }

    public Guid PublishedOfficeId { get; private set; }

    public Guid DraftHouseId { get; private set; }

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_postgres.GetConnectionString())
            .UseSnakeCaseNamingConvention()
            .Options;

        await using (var db = new AppDbContext(options))
        {
            await db.Database.MigrateAsync();
            await SeedAsync(db);
        }

        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, configuration) =>
            {
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["DATABASE_URL"] = string.Empty,
                    ["ConnectionStrings:Postgres"] = _postgres.GetConnectionString(),
                    ["Database:ApplyMigrations"] = "false",
                    ["Database:SeedDemo"] = "false",
                });
            });
        });

        Client = _factory.CreateClient();
    }

    public async Task DisposeAsync()
    {
        Client?.Dispose();

        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        await _postgres.DisposeAsync();
    }

    private async Task SeedAsync(AppDbContext db)
    {
        var now = new DateTimeOffset(2026, 1, 10, 12, 0, 0, TimeSpan.Zero);

        var house = Property.Create(
            new PropertyDraft(
                "Casa en Palermo",
                "Casa de prueba con patio.",
                PropertyOperation.Sale,
                PropertyType.House,
                PriceCents: 25_000_000_000,
                Currency: "ARS",
                City: "Buenos Aires",
                Neighborhood: "Palermo",
                AddressLine: "Calle Falsa 123",
                Bedrooms: 4,
                Bathrooms: 3,
                TotalAreaM2: 220,
                CoveredAreaM2: 180),
            now.AddDays(-3));
        house.Publish(now.AddDays(-3));
        PublishedHouseId = house.Id;

        var rentApartment = Property.Create(
            new PropertyDraft(
                "Departamento en alquiler en Córdoba",
                "Monoambiente de prueba.",
                PropertyOperation.Rent,
                PropertyType.Apartment,
                PriceCents: 85_000_000,
                Currency: "ARS",
                City: "Córdoba",
                Neighborhood: "Nueva Córdoba",
                AddressLine: "Bv. Ejemplo 789",
                Bedrooms: 1,
                Bathrooms: 1,
                TotalAreaM2: 42,
                CoveredAreaM2: 40),
            now.AddDays(-2));
        rentApartment.Publish(now.AddDays(-2));
        PublishedRentApartmentId = rentApartment.Id;

        var office = Property.Create(
            new PropertyDraft(
                "Oficina en microcentro",
                "Oficina de prueba.",
                PropertyOperation.Sale,
                PropertyType.Office,
                PriceCents: 5_000_000_000,
                Currency: "USD",
                City: "Buenos Aires",
                Neighborhood: "Microcentro",
                AddressLine: "Av. Corrientes 1000",
                Bedrooms: null,
                Bathrooms: 1,
                TotalAreaM2: 110,
                CoveredAreaM2: 110),
            now.AddDays(-1));
        office.Publish(now.AddDays(-1));
        PublishedOfficeId = office.Id;

        var draft = Property.Create(
            new PropertyDraft(
                "Casa en borrador",
                "No debe aparecer en el catálogo público.",
                PropertyOperation.Sale,
                PropertyType.House,
                PriceCents: 10_000_000_000,
                Currency: "ARS",
                City: "Buenos Aires",
                Neighborhood: "Belgrano",
                AddressLine: null,
                Bedrooms: 3,
                Bathrooms: 2,
                TotalAreaM2: 150,
                CoveredAreaM2: 120),
            now);
        DraftHouseId = draft.Id;

        db.Properties.AddRange(house, rentApartment, office, draft);
        await db.SaveChangesAsync();
    }
}

[CollectionDefinition("api")]
public sealed class ApiCollection : ICollectionFixture<ApiFixture>;
