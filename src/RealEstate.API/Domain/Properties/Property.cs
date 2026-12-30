using System.Text.RegularExpressions;

namespace RealEstate.API.Domain.Properties;

public sealed partial class Property
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 4000;
    public const int CityMaxLength = 120;
    public const int NeighborhoodMaxLength = 120;
    public const int AddressLineMaxLength = 200;
    public const int MaxRooms = 100;

    private Property()
    {
        // Requerido por EF Core.
    }

    public Guid Id { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public PropertyOperation Operation { get; private set; }

    public PropertyType Type { get; private set; }

    public PropertyStatus Status { get; private set; }

    public long PriceCents { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public string City { get; private set; } = string.Empty;

    public string? Neighborhood { get; private set; }

    public string? AddressLine { get; private set; }

    public int? Bedrooms { get; private set; }

    public int? Bathrooms { get; private set; }

    public decimal? TotalAreaM2 { get; private set; }

    public decimal? CoveredAreaM2 { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset UpdatedAtUtc { get; private set; }

    /// <summary>Crea una propiedad en estado <see cref="PropertyStatus.Draft"/>.</summary>
    /// <exception cref="DomainValidationException">Si algún dato no cumple las reglas de dominio.</exception>
    public static Property Create(PropertyDraft draft, DateTimeOffset nowUtc)
    {
        ArgumentNullException.ThrowIfNull(draft);

        var errors = new Dictionary<string, string[]>();
        var title = Normalize(draft.Title);
        var description = Normalize(draft.Description);
        var currency = Normalize(draft.Currency)?.ToUpperInvariant();
        var city = Normalize(draft.City);
        var neighborhood = Normalize(draft.Neighborhood);
        var addressLine = Normalize(draft.AddressLine);

        if (title is null)
        {
            AddError(errors, "title", "El título es obligatorio.");
        }
        else if (title.Length > TitleMaxLength)
        {
            AddError(errors, "title", $"El título no puede superar los {TitleMaxLength} caracteres.");
        }

        if (description?.Length > DescriptionMaxLength)
        {
            AddError(errors, "description", $"La descripción no puede superar los {DescriptionMaxLength} caracteres.");
        }

        if (!Enum.IsDefined(draft.Operation))
        {
            AddError(errors, "operation", "La operación no es válida.");
        }

        if (!Enum.IsDefined(draft.Type))
        {
            AddError(errors, "type", "El tipo de propiedad no es válido.");
        }

        if (draft.PriceCents < 0)
        {
            AddError(errors, "priceCents", "El precio no puede ser negativo.");
        }

        if (currency is null || !CurrencyRegex().IsMatch(currency))
        {
            AddError(errors, "currency", "La moneda debe ser un código ISO 4217 de 3 letras (por ejemplo, ARS o USD).");
        }

        if (city is null)
        {
            AddError(errors, "city", "La ciudad es obligatoria.");
        }
        else if (city.Length > CityMaxLength)
        {
            AddError(errors, "city", $"La ciudad no puede superar los {CityMaxLength} caracteres.");
        }

        if (neighborhood?.Length > NeighborhoodMaxLength)
        {
            AddError(errors, "neighborhood", $"El barrio no puede superar los {NeighborhoodMaxLength} caracteres.");
        }

        if (addressLine?.Length > AddressLineMaxLength)
        {
            AddError(errors, "addressLine", $"La dirección no puede superar los {AddressLineMaxLength} caracteres.");
        }

        if (draft.Bedrooms is < 0 or > MaxRooms)
        {
            AddError(errors, "bedrooms", $"Los dormitorios deben estar entre 0 y {MaxRooms}.");
        }

        if (draft.Bathrooms is < 0 or > MaxRooms)
        {
            AddError(errors, "bathrooms", $"Los baños deben estar entre 0 y {MaxRooms}.");
        }

        if (draft.TotalAreaM2 is < 0)
        {
            AddError(errors, "totalAreaM2", "La superficie total no puede ser negativa.");
        }

        if (draft.CoveredAreaM2 is < 0)
        {
            AddError(errors, "coveredAreaM2", "La superficie cubierta no puede ser negativa.");
        }

        if (draft.TotalAreaM2 is not null && draft.CoveredAreaM2 is not null && draft.CoveredAreaM2 > draft.TotalAreaM2)
        {
            AddError(errors, "coveredAreaM2", "La superficie cubierta no puede superar la superficie total.");
        }

        if (errors.Count > 0)
        {
            throw new DomainValidationException(errors);
        }

        return new Property
        {
            Id = Guid.NewGuid(),
            Title = title!,
            Description = description,
            Operation = draft.Operation,
            Type = draft.Type,
            Status = PropertyStatus.Draft,
            PriceCents = draft.PriceCents,
            Currency = currency!,
            City = city!,
            Neighborhood = neighborhood,
            AddressLine = addressLine,
            Bedrooms = draft.Bedrooms,
            Bathrooms = draft.Bathrooms,
            TotalAreaM2 = draft.TotalAreaM2,
            CoveredAreaM2 = draft.CoveredAreaM2,
            CreatedAtUtc = nowUtc,
            UpdatedAtUtc = nowUtc,
        };
    }

    /// <summary>Publica la propiedad si sigue en borrador.</summary>
    public void Publish(DateTimeOffset nowUtc)
    {
        if (Status != PropertyStatus.Draft)
        {
            throw new InvalidOperationException("Solo se puede publicar una propiedad en borrador.");
        }

        Status = PropertyStatus.Published;
        UpdatedAtUtc = nowUtc;
    }

    private static string? Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return value.Trim();
    }

    private static void AddError(Dictionary<string, string[]> errors, string field, string message)
    {
        errors[field] = errors.TryGetValue(field, out var existing)
            ? [.. existing, message]
            : [message];
    }

    [GeneratedRegex("^[A-Z]{3}$")]
    private static partial Regex CurrencyRegex();
}
