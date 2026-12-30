using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstate.API.Domain.Properties;

namespace RealEstate.API.Infrastructure.Persistence;

public sealed class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.ToTable("properties");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Title)
            .HasMaxLength(Property.TitleMaxLength)
            .IsRequired();

        builder.Property(p => p.Description)
            .HasMaxLength(Property.DescriptionMaxLength);

        builder.Property(p => p.Operation)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.Type)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.PriceCents)
            .IsRequired();

        builder.Property(p => p.Currency)
            .HasMaxLength(3)
            .IsFixedLength()
            .IsRequired();

        builder.Property(p => p.City)
            .HasMaxLength(Property.CityMaxLength)
            .IsRequired();

        builder.Property(p => p.Neighborhood)
            .HasMaxLength(Property.NeighborhoodMaxLength);

        builder.Property(p => p.AddressLine)
            .HasMaxLength(Property.AddressLineMaxLength);

        builder.Property(p => p.TotalAreaM2)
            .HasPrecision(10, 2);

        builder.Property(p => p.CoveredAreaM2)
            .HasPrecision(10, 2);

        builder.Property(p => p.CreatedAtUtc)
            .IsRequired();

        builder.Property(p => p.UpdatedAtUtc)
            .IsRequired();

        // Consultas públicas: filtro por estado/operación/tipo/ciudad y orden por fecha.
        builder.HasIndex(p => new { p.Status, p.Operation, p.Type, p.City });
        builder.HasIndex(p => p.CreatedAtUtc);
    }
}
