using RealEstate.API.Domain.Properties;

namespace RealEstate.API.Features.Properties;

public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);

public sealed record PropertySummaryResponse(
    Guid Id,
    string Title,
    PropertyOperation Operation,
    PropertyType Type,
    long PriceCents,
    string Currency,
    string City,
    string? Neighborhood,
    int? Bedrooms,
    int? Bathrooms,
    decimal? TotalAreaM2);

public sealed record PropertyDetailResponse(
    Guid Id,
    string Title,
    string? Description,
    PropertyOperation Operation,
    PropertyType Type,
    long PriceCents,
    string Currency,
    string City,
    string? Neighborhood,
    string? AddressLine,
    int? Bedrooms,
    int? Bathrooms,
    decimal? TotalAreaM2,
    decimal? CoveredAreaM2)
{
    public static PropertyDetailResponse From(Property property) => new(
        property.Id,
        property.Title,
        property.Description,
        property.Operation,
        property.Type,
        property.PriceCents,
        property.Currency,
        property.City,
        property.Neighborhood,
        property.AddressLine,
        property.Bedrooms,
        property.Bathrooms,
        property.TotalAreaM2,
        property.CoveredAreaM2);
}
