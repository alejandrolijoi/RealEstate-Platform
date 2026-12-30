# ADR 0001 — Monolito modular con Minimal APIs, EF Core y PostgreSQL

- **Fecha:** 2026-12-30
- **Estado:** Aceptado
- **Contexto:** Proyecto nuevo (`RealEstate-Platform`), sin dominio implementado.
  El stack por defecto de `agente.md` es .NET 10 LTS, Minimal APIs, PostgreSQL,
  Docker Compose, OpenTelemetry y GitHub Actions; empezar simple y escalar solo
  con evidencia.

## Decisión

1. **Un solo proyecto de API** (`src/RealEstate.API`) con carpetas por feature
   (`Features/Properties`), dominio en `Domain/` e infraestructura en
   `Infrastructure/`. Se evitan capas vacías (Application/Infrastructure como
   proyectos separados) hasta que el dominio las justifique.
2. **Minimal APIs** con endpoints versionados en la URL (`/api/v1/properties`)
   y `ProblemDetails` para errores (validación, 404, excepciones no
   controladas).
3. **Persistencia:** PostgreSQL + EF Core (Npgsql) con migraciones versionadas
   en `Infrastructure/Persistence/Migrations`. Nombres en `snake_case` vía
   `EFCore.NamingConventions`. Se acepta `DATABASE_URL` (formato
   `postgresql://…`, típico de Neon) o `ConnectionStrings:Postgres`.
4. **Primera rebanada vertical = lectura pública** (`GET /api/v1/properties` y
   `GET /api/v1/properties/{id}`), filtrada a propiedades `Published`. Los
   endpoints de escritura se posponen hasta tener auth OIDC/JWT; no se expone
   creación sin autenticación.
5. **Salud:** `/health/live` (sin dependencias) y `/health/ready` (verifica
   PostgreSQL).
6. **Pruebas:** unitarias de dominio y de configuración; integración de API con
   PostgreSQL real vía Testcontainers y `WebApplicationFactory`.
7. **Operación:** `docker compose up` levanta PostgreSQL + API (migraciones
   automáticas y seed sintético solo en Development).

## Consecuencias

- Positivas: entrega rápida de una rebanada demostrable, sin sobre-ingeniería;
  tests de integración contra el motor real; despliegue reproducible con una
  imagen multi-stage no-root.
- Negativas / deuda asumida: un solo proyecto crecerá en tamaño y habrá que
  extraer módulos/proyectos cuando el dominio lo pida; sin auth todavía no hay
  back office; observabilidad OpenTelemetry/Prometheus y el frontend quedan para
  fases posteriores (documentado en `docs/scope.md`).
- Se debe registrar un ADR nuevo antes de introducir microservicios, un ORM
  distinto o separar capas en proyectos.

## Alternativas consideradas

- **Clean Architecture con N proyectos desde el día 1:** descartada por
  abstracciones vacías sin evidencia.
- **Dapper / SQL a mano:** descartado; EF Core con migraciones es suficiente
  para el MVP y facilita tests.
- **SQLite / InMemory para tests:** descartado; se prefiere PostgreSQL real vía
  Testcontainers para detectar diferencias de SQL y migraciones.
