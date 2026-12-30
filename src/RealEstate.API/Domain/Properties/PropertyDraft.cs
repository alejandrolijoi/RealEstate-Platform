namespace RealEstate.API.Domain.Properties;

/// <summary>Datos de entrada para crear una propiedad antes de validarlos y normalizarlos.</summary>
public sealed record PropertyDraft(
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
    decimal? CoveredAreaM2);
