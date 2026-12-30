using Microsoft.EntityFrameworkCore;
using RealEstate.API.Domain.Properties;

namespace RealEstate.API.Infrastructure.Persistence;

/// <summary>
/// Datos sintéticos para desarrollo y demos. Solo se ejecuta si <c>Database:SeedDemo</c>
/// está activo y no hay propiedades cargadas.
/// </summary>
public static class DemoDataSeeder
{
    public static async Task SeedAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Properties.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;

        var palermo = Property.Create(
            new PropertyDraft(
                "Casa en Palermo",
                "Casa luminosa de 4 ambientes con patio y cochera. Datos de demostración.",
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
        palermo.Publish(now.AddDays(-3));

        var rosario = Property.Create(
            new PropertyDraft(
                "Departamento en Rosario",
                "Departamento a estrenar frente al río. Datos de demostración.",
                PropertyOperation.Sale,
                PropertyType.Apartment,
                PriceCents: 12_000_000_000,
                Currency: "ARS",
                City: "Rosario",
                Neighborhood: "Centro",
                AddressLine: "Av. Ejemplo 456",
                Bedrooms: 2,
                Bathrooms: 2,
                TotalAreaM2: 95,
                CoveredAreaM2: 80),
            now.AddDays(-2));
        rosario.Publish(now.AddDays(-2));

        var cordoba = Property.Create(
            new PropertyDraft(
                "Departamento en alquiler en Córdoba",
                "Monoambiente amoblado en zona universitaria. Datos de demostración.",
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
            now.AddDays(-1));
        cordoba.Publish(now.AddDays(-1));

        var draft = Property.Create(
            new PropertyDraft(
                "Terreno en Mendoza (borrador)",
                "Terreno en zona residencial. Datos de demostración.",
                PropertyOperation.Sale,
                PropertyType.Land,
                PriceCents: 6_000_000_000,
                Currency: "ARS",
                City: "Mendoza",
                Neighborhood: "Chacras de Coria",
                AddressLine: null,
                Bedrooms: null,
                Bathrooms: null,
                TotalAreaM2: 600,
                CoveredAreaM2: null),
            now);

        db.Properties.AddRange(palermo, rosario, cordoba, draft);
        await db.SaveChangesAsync(cancellationToken);
    }
}
