using RealEstate.API.Domain;
using RealEstate.API.Domain.Properties;

namespace RealEstate.API.Tests.Domain;

public sealed class PropertyTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 10, 12, 0, 0, TimeSpan.Zero);

    private static PropertyDraft ValidDraft() => new(
        Title: "  Casa en Palermo  ",
        Description: "  Casa con patio.  ",
        Operation: PropertyOperation.Sale,
        Type: PropertyType.House,
        PriceCents: 25_000_000_000,
        Currency: "usd",
        City: "  Buenos Aires  ",
        Neighborhood: "  Palermo  ",
        AddressLine: "  Calle Falsa 123  ",
        Bedrooms: 4,
        Bathrooms: 3,
        TotalAreaM2: 220,
        CoveredAreaM2: 180);

    [Fact]
    public void Create_valid_draft_normalizes_fields_and_starts_as_draft()
    {
        var property = Property.Create(ValidDraft(), Now);

        Assert.NotEqual(Guid.Empty, property.Id);
        Assert.Equal("Casa en Palermo", property.Title);
        Assert.Equal("Casa con patio.", property.Description);
        Assert.Equal("USD", property.Currency);
        Assert.Equal("Buenos Aires", property.City);
        Assert.Equal("Palermo", property.Neighborhood);
        Assert.Equal("Calle Falsa 123", property.AddressLine);
        Assert.Equal(PropertyStatus.Draft, property.Status);
        Assert.Equal(Now, property.CreatedAtUtc);
        Assert.Equal(Now, property.UpdatedAtUtc);
    }

    [Fact]
    public void Create_normalizes_blank_optional_fields_to_null()
    {
        var draft = ValidDraft() with { Description = "   ", Neighborhood = "", AddressLine = "  " };

        var property = Property.Create(draft, Now);

        Assert.Null(property.Description);
        Assert.Null(property.Neighborhood);
        Assert.Null(property.AddressLine);
    }

    [Fact]
    public void Create_rejects_invalid_fields()
    {
        var draft = ValidDraft() with
        {
            Title = "   ",
            PriceCents = -1,
            Currency = "pesos",
            City = "",
            Bedrooms = -1,
            TotalAreaM2 = 50,
            CoveredAreaM2 = 60,
        };

        var exception = Assert.Throws<DomainValidationException>(() => Property.Create(draft, Now));

        Assert.Contains("title", exception.Errors.Keys);
        Assert.Contains("priceCents", exception.Errors.Keys);
        Assert.Contains("currency", exception.Errors.Keys);
        Assert.Contains("city", exception.Errors.Keys);
        Assert.Contains("bedrooms", exception.Errors.Keys);
        Assert.Contains("coveredAreaM2", exception.Errors.Keys);
    }

    [Fact]
    public void Create_rejects_undefined_enum_values()
    {
        var draft = ValidDraft() with
        {
            Operation = (PropertyOperation)99,
            Type = (PropertyType)99,
        };

        var exception = Assert.Throws<DomainValidationException>(() => Property.Create(draft, Now));

        Assert.Contains("operation", exception.Errors.Keys);
        Assert.Contains("type", exception.Errors.Keys);
    }

    [Fact]
    public void Publish_changes_status_and_updated_timestamp()
    {
        var property = Property.Create(ValidDraft(), Now);
        var publishedAt = Now.AddHours(1);

        property.Publish(publishedAt);

        Assert.Equal(PropertyStatus.Published, property.Status);
        Assert.Equal(Now, property.CreatedAtUtc);
        Assert.Equal(publishedAt, property.UpdatedAtUtc);
    }

    [Fact]
    public void Publish_twice_throws()
    {
        var property = Property.Create(ValidDraft(), Now);
        property.Publish(Now.AddHours(1));

        Assert.Throws<InvalidOperationException>(() => property.Publish(Now.AddHours(2)));
    }
}
