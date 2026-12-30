namespace RealEstate.API.Domain;

/// <summary>Errores de validación de una regla de dominio, indexados por campo.</summary>
public sealed class DomainValidationException : Exception
{
    public DomainValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("La operación no cumple las reglas de dominio.")
    {
        Errors = errors;
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }
}
