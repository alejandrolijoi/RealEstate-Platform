# RealEstate-Platform

Backend de la plataforma inmobiliaria. Esqueleto inicial de la API con
ASP.NET Core Web API sobre .NET 10; por ahora solo existe el endpoint de ejemplo
del template (`/weatherforecast`) y todavía no hay dominio ni funcionalidades
de negocio implementadas.

## Estado

- **Fase actual:** esqueleto inicial (template `dotnet new webapi`).
- **Pendiente:** definir el alcance funcional (brief) antes de implementar
  modelo de datos, endpoints reales, auth, etc.

## Stack

- .NET 10 LTS · ASP.NET Core Web API (Minimal APIs)
- OpenAPI (`Microsoft.AspNetCore.OpenApi`) expuesto en desarrollo
- PostgreSQL, Docker, OpenTelemetry y tests: a definir en la siguiente fase

## Requisitos

- .NET SDK 10 (`dotnet --version` → 10.x)

## Puesta en marcha

```bash
dotnet restore
dotnet run --project src/RealEstate.API
```

La API queda en <http://localhost:5015> (perfil `http` de
`Properties/launchSettings.json`). En desarrollo, OpenAPI se sirve en
<http://localhost:5015/openapi/v1.json>.

Ejemplo de request: ver `src/RealEstate.API/RealEstate.API.http`.

## Compilar y verificar

| Comando | Descripción |
| --- | --- |
| `dotnet build` | Compila la solución (`RealEstate-Platform.slnx`) |
| `dotnet run --project src/RealEstate.API` | Levanta la API en desarrollo |
| `dotnet test` | Tests (todavía no hay proyectos de test) |

## Estructura

```text
RealEstate-Platform.slnx
src/
└── RealEstate.API/          # API ASP.NET Core (.NET 10)
    ├── Program.cs           # Arranque, OpenAPI y endpoints
    ├── Properties/          # Perfiles de lanzamiento (puertos 5015 / 7292)
    ├── appsettings*.json    # Configuración
    └── RealEstate.API.http  # Requests de ejemplo
```

## Próximos pasos

1. Escribir el brief/alcance funcional (qué entidades, casos de uso y roles).
2. Definir arquitectura base: health checks, ProblemDetails, PostgreSQL con
   migraciones, Docker Compose, auth OIDC/JWT si aplica y CI en GitHub Actions.
3. Primer vertical slice del dominio con tests e índice de decisiones (ADR).
