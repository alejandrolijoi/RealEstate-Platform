using Microsoft.EntityFrameworkCore;
using RealEstate.API.Domain.Properties;
using RealEstate.API.Infrastructure.Persistence;

namespace RealEstate.API.Features.Properties;

public static class PropertyEndpoints
{
    private const int DefaultPageSize = 20;
    private const int MaxPageSize = 100;

    public static IEndpointRouteBuilder MapPropertyEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/properties").WithTags("Properties");

        group.MapGet("/", ListPropertiesAsync)
            .WithName("ListProperties")
            .Produces<PagedResponse<PropertySummaryResponse>>()
            .ProducesValidationProblem();

        group.MapGet("/{id:guid}", GetPropertyAsync)
            .WithName("GetProperty")
            .Produces<PropertyDetailResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> ListPropertiesAsync(
        string? operation,
        string? type,
        string? city,
        int? page,
        int? pageSize,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, string[]>();

        PropertyOperation? operationFilter = null;
        if (!string.IsNullOrWhiteSpace(operation))
        {
            if (Enum.TryParse<PropertyOperation>(operation, ignoreCase: true, out var parsedOperation)
                && Enum.IsDefined(parsedOperation))
            {
                operationFilter = parsedOperation;
            }
            else
            {
                errors["operation"] = ["Valor inválido. Valores permitidos: sale, rent."];
            }
        }

        PropertyType? typeFilter = null;
        if (!string.IsNullOrWhiteSpace(type))
        {
            if (Enum.TryParse<PropertyType>(type, ignoreCase: true, out var parsedType)
                && Enum.IsDefined(parsedType))
            {
                typeFilter = parsedType;
            }
            else
            {
                errors["type"] = ["Valor inválido. Valores permitidos: house, apartment, land, office, commercial."];
            }
        }

        var currentPage = page ?? 1;
        if (currentPage < 1)
        {
            errors["page"] = ["Debe ser mayor o igual a 1."];
        }

        var currentPageSize = pageSize ?? DefaultPageSize;
        if (currentPageSize is < 1 or > MaxPageSize)
        {
            errors["pageSize"] = [$"Debe estar entre 1 y {MaxPageSize}."];
        }

        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var query = db.Properties
            .AsNoTracking()
            .Where(p => p.Status == PropertyStatus.Published);

        if (operationFilter is not null)
        {
            query = query.Where(p => p.Operation == operationFilter);
        }

        if (typeFilter is not null)
        {
            query = query.Where(p => p.Type == typeFilter);
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            var cityFilter = city.Trim();
            query = query.Where(p => EF.Functions.ILike(p.City, cityFilter));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.CreatedAtUtc)
            .ThenBy(p => p.Id)
            .Skip((currentPage - 1) * currentPageSize)
            .Take(currentPageSize)
            .Select(p => new PropertySummaryResponse(
                p.Id,
                p.Title,
                p.Operation,
                p.Type,
                p.PriceCents,
                p.Currency,
                p.City,
                p.Neighborhood,
                p.Bedrooms,
                p.Bathrooms,
                p.TotalAreaM2))
            .ToListAsync(cancellationToken);

        return Results.Ok(new PagedResponse<PropertySummaryResponse>(items, currentPage, currentPageSize, total));
    }

    private static async Task<IResult> GetPropertyAsync(
        Guid id,
        AppDbContext db,
        CancellationToken cancellationToken)
    {
        var property = await db.Properties
            .AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.Id == id && p.Status == PropertyStatus.Published,
                cancellationToken);

        return property is null
            ? Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Propiedad no encontrada",
                detail: $"No existe una propiedad publicada con id '{id}'.")
            : Results.Ok(PropertyDetailResponse.From(property));
    }
}
