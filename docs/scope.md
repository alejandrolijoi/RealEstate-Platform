# Alcance — RealEstate-Platform (v0.1)

> Propuesta escrita para validar con el dueño del proyecto. Cualquier cambio de
> alcance se acuerda antes de implementarse (ver `agente.md`).

## Propósito

Plataforma inmobiliaria con un **catálogo público de propiedades** y un
**back office** para administrarlas. Supuesto principal: el nombre del repo y el
stack elegido (.NET 10 + PostgreSQL) apuntan a un producto propio o de cliente
con catálogo web; no hay requisitos previos escritos.

## Roles

| Rol | Descripción | Estado |
| --- | --- | --- |
| Visitante público | Navega propiedades publicadas, filtra y ve el detalle. Sin cuenta. | En alcance (rebanada 1) |
| Administrador | Gestiona propiedades: alta, edición, publicación y baja. Requiere auth OIDC/JWT. | Próxima fase |

## MVP

1. **Catálogo público de propiedades** — listado paginado con filtros por
   operación, tipo y ciudad; detalle de propiedad publicada. **Implementado.**
2. **Back office de propiedades** — login de administrador (OIDC/JWT), alta y
   edición con validación, publicar/despublicar, y carga de imágenes.
   **Pendiente (requiere definir proveedor de identidad y almacenamiento de
   imágenes).**
3. **Búsqueda avanzada** — rango de precio, ambientes, superficie y
   ordenamiento. **Pendiente.**
4. **Consultas de interesados (leads)** — formulario público por propiedad y
   listado en el panel. **Pendiente.**

## Fuera de alcance (v1)

- Cuentas de usuarios finales, pagos o reservas online.
- Mensajería en tiempo real y notificaciones push.
- Multi-tenant / múltiples inmobiliarias en una instancia.
- Aplicación móvil.

## Supuestos

- Una sola inmobiliaria / instancia (no multi-tenant) en v1.
- Precios en centavos (`price_cents`) y moneda ISO 4217 (`ARS`, `USD`, etc.).
- Los datos de demo son sintéticos; los datos reales se migrarán más adelante.
- Los endpoints de escritura no se exponen hasta tener autenticación.

## Fases

| Fase | Alcance | Estado |
| --- | --- | --- |
| 0 | Repo ordenado, build y README | Completada |
| 1 | Alcance, arquitectura base, PostgreSQL/EF Core, health checks, Docker, CI | Completada |
| 2 | Rebanada vertical: catálogo público de propiedades (listado + detalle + tests) | Completada |
| 3 | Auth de administrador (OIDC/JWT) | Pendiente |
| 4 | Back office: ABM de propiedades y publicación | Pendiente |
| 5 | Imágenes de propiedades | Pendiente |
| 6 | Búsqueda avanzada y ordenamientos | Pendiente |
| 7 | Leads / consultas | Pendiente |
| 8 | Observabilidad (OpenTelemetry, métricas, trazas) y deploy | Pendiente |
| 9 | SEO/rendimiento si hay frontend, migración de datos | Pendiente |

## Próxima decisión requerida

- Confirmar alcance y roles del MVP (¿back office propio? ¿proveedor de auth:
  Auth0, Keycloak, Entra ID?).
- Definir frontend (¿Next.js aparte, Blazor, otro?) o si el repo será solo API.
