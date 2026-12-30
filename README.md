# RealEstate-Platform

Plataforma inmobiliaria: catálogo público de propiedades y (próximamente) back
office de administración. API REST con ASP.NET Core Web API sobre .NET 10 y
PostgreSQL.

## Estado

**Fase 2 completada: catálogo público de propiedades (solo lectura).**

- Listado paginado con filtros por operación, tipo y ciudad.
- Detalle de propiedad publicada.
- Persistencia real en PostgreSQL (EF Core + migraciones) con datos sintéticos de
  demo.
- Health checks, Docker Compose, CI en GitHub Actions y tests unitarios + de
  integración (Testcontainers).

Las propiedades en borrador no se exponen. Los endpoints de escritura y el panel
de administración quedan para después de implementar autenticación OIDC/JWT.
Alcance completo y fases en [`docs/scope.md`](docs/scope.md); decisión de
arquitectura en
[`docs/adr/0001-monolito-modular-minimal-apis-postgres.md`](docs/adr/0001-monolito-modular-minimal-apis-postgres.md).

## Stack

- .NET 10 LTS · ASP.NET Core Web API (Minimal APIs) · OpenAPI
- PostgreSQL 16 · EF Core + Npgsql · `EFCore.NamingConventions` (`snake_case`)
- ProblemDetails · health checks
- xUnit · Testcontainers · `WebApplicationFactory`
- Docker Compose · GitHub Actions

## Requisitos

- .NET SDK 10 (`dotnet --version` → 10.x)
- Docker (para PostgreSQL local, tests de integración y Compose)

## Inicio rápido con Docker Compose

```bash
docker compose up --build
```

Levanta PostgreSQL (`db`) y la API (`api`) en <http://localhost:5080>. Al
arrancar aplica migraciones y carga 4 propiedades sintéticas (3 publicadas y 1
borrador).

```bash
curl http://localhost:5080/health/ready
curl "http://localhost:5080/api/v1/properties?operation=sale&city=buenos%20aires"
```

## Desarrollo local

```bash
# 1. Base de datos
docker compose up -d db

# 2. API (usa ConnectionStrings:Postgres de appsettings.Development.json)
dotnet run --project src/RealEstate.API
# o con datos de demo:
Database__SeedDemo=true dotnet run --project src/RealEstate.API
```

La API queda en <http://localhost:5015> y OpenAPI en desarrollo en
<http://localhost:5015/openapi/v1.json>. Para usar otra base (por ejemplo Neon),
copiá `.env.example` a `.env` o exportá `DATABASE_URL`; si está definida, tiene
prioridad sobre `ConnectionStrings:Postgres`. **Nunca** subas secretos a Git.

## Endpoints

| Método | Ruta | Descripción |
| --- | --- | --- |
| GET | `/api/v1/properties` | Listado paginado de propiedades publicadas. Query: `operation` (`sale`/`rent`), `type` (`house`/`apartment`/`land`/`office`/`commercial`), `city` (case-insensitive), `page` (≥1, default 1), `pageSize` (1–100, default 20). |
| GET | `/api/v1/properties/{id}` | Detalle de una propiedad publicada. `404` ProblemDetails si no existe o está en borrador. |
| GET | `/health/live` | Liveness (sin dependencias). |
| GET | `/health/ready` | Readiness (incluye PostgreSQL). |

Respuesta del listado: `{ "items": [...], "page": 1, "pageSize": 20, "total": 3 }`.
Errores y validaciones se devuelven como `application/problem+json`.

## Base de datos y migraciones

Las migraciones viven en
`src/RealEstate.API/Infrastructure/Persistence/Migrations` y se versionan en Git.
Para crear o aplicar migraciones:

```bash
dotnet tool restore
dotnet ef migrations add NombreMigracion --project src/RealEstate.API --output-dir Infrastructure/Persistence/Migrations
dotnet ef database update --project src/RealEstate.API
```

En `Development`, `Database:ApplyMigrations` está activo y las migraciones se
aplican al arrancar. En producción se recomienda aplicar migraciones como paso
explícito de despliegue y no habilitar `Database:SeedDemo`.

## Compilar y testear

| Comando | Descripción |
| --- | --- |
| `dotnet build` | Compila la solución (`RealEstate-Platform.slnx`) |
| `dotnet test` | Unitarios + integración (levanta PostgreSQL con Testcontainers; requiere Docker) |
| `dotnet run --project src/RealEstate.API` | Levanta la API en desarrollo |

Los tests de integración usan la imagen local `postgres:16` y no dependen de
Ryuk (el fixture elimina el contenedor al terminar).

## Estructura

```text
RealEstate-Platform.slnx
src/
└── RealEstate.API/
    ├── Program.cs                     # Composicion, health checks, migraciones/seed
    ├── Domain/                        # Entidades y reglas de dominio (Property)
    ├── Features/Properties/           # Endpoints y contratos de la rebanada
    └── Infrastructure/Persistence/    # DbContext, configuracion EF, migraciones, seed
tests/
└── RealEstate.API.Tests/              # Unitarios (dominio/config) + integracion API
docs/
├── scope.md                           # Alcance, roles, MVP y fases
└── adr/0001-monolito-modular-minimal-apis-postgres.md
Dockerfile · docker-compose.yml · .env.example · .github/workflows/ci.yml
```

## Próximos pasos

1. Definir proveedor de identidad (OIDC/JWT) y frontend (si aplica).
2. Implementar auth de administrador y back office de propiedades (alta, edición,
   publicar/despublicar).
3. Sumar imágenes de propiedades, búsqueda avanzada, leads, observabilidad
   (OpenTelemetry/Prometheus/Grafana) y despliegue.
