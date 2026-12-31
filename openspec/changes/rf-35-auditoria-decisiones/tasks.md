# Tareas de Implementación: RF-35 — Trazabilidad y Auditoría de Decisiones

> **Prerrequisito:** Aprobación humana de `proposal.md`, `specs/auditoria-decisiones/spec.md`, `design.md` y este `tasks.md` antes de escribir cualquier línea de código de producción.

## 1. Dominio Puro (`src/Ascenso.Domain`)

- [x] 1.1 Agregar constantes `JustificacionObligatoria` (`JUSTIFICACION_OBLIGATORIA`) y `AuditoriaInmutable` (`AUDITORIA_INMUTABLE`) en `src/Ascenso.Domain/Common/ErrorCodes.cs`.
- [x] 1.2 Crear las enumeraciones oficiales Nivel A `src/Ascenso.Domain/Enums/TipoDecisionAuditoria.cs` (`Otorgamiento`, `RechazoNoSeleccion`, `AceptacionOferta`, `RechazoOferta`, `VencimientoAutomatico`) y `src/Ascenso.Domain/Enums/TipoActorAuditoria.cs` (`CoordinadorDePrograma`, `Postulante`, `SistemaVencimientoAutomatico`), verificando ausencia total de estados prohibidos del Nivel B.
- [x] 1.3 Crear el *Value Object* inmutable `src/Ascenso.Domain/ValueObjects/JustificacionDecision.cs` con fábrica `Crear(string? texto)` (trim, rechazo vacío/espacios y tope `2000` chars lanzando `DomainRuleViolationException`) y constantes estándar (`AceptacionEstandar`, `RechazoPostulanteEstandar`, `VencimientoAutomaticoEstandar`).
- [x] 1.4 Crear el agregado raíz inmutable `src/Ascenso.Domain/Auditoria/RegistroAuditoria.cs` (heredando de `AggregateRoot`, propiedades `{ get; private init; }`, constructor privado para EF Core, constante `EtiquetaSistemaVencimientoAutomatico`, y fábrica estática `RegistroAuditoria.Crear(...)` validando todos los invariantes y exigiendo `fechaHoraUtc` por parámetro).
- [x] 1.5 Crear la interfaz *append-only* `src/Ascenso.Domain/Repositories/IRegistroAuditoriaRepository.cs` exponiendo únicamente `AddAsync` y `GetByPostulacionIdAsync` (sin `Update`, `Delete` ni `Remove`).

## 2. Capa de Aplicación (`src/Ascenso.Application`)

- [x] 2.1 Crear los DTOs de lectura `RegistroAuditoriaDto` y `HistorialAuditoriaDto` en `src/Ascenso.Application/Auditoria/HistorialAuditoriaDtos.cs`.
- [x] 2.2 Crear `GetHistorialAuditoriaQuery` (con `[AuthorizeRoles(RolUsuario.CoordinadorDePrograma, RolUsuario.DireccionFundacion)]`), `GetHistorialAuditoriaQueryValidator` (validando `PostulacionId != Guid.Empty` → `400`) y `GetHistorialAuditoriaQueryHandler` en `src/Ascenso.Application/Auditoria/GetHistorialAuditoriaQuery.cs`.

## 3. Infraestructura, Migración y Trigger SQL (`src/Ascenso.Infrastructure`)

- [x] 3.1 Crear `src/Ascenso.Infrastructure/Persistence/Configurations/RegistroAuditoriaConfiguration.cs` mapeando `registros_auditoria` con `ValueGeneratedNever()` en `Id`, conversión de `JustificacionDecision`, FKs físicas hacia `usuarios` (`estudiante_id`, `actor_id`) y `periodos_academicos` (`periodo_id`) con `DeleteBehavior.Restrict`, columnas `postulacion_id` y `beca_id` como `uuid` indexados sin FK física aún, e invariantes `CHECK` (`LENGTH(TRIM(justificacion)) > 0`, `tipo_decision`, `actor_tipo`, estados y etiqueta no vacíos).
- [x] 3.2 Registrar `DbSet<RegistroAuditoria> RegistrosAuditoria` en `src/Ascenso.Infrastructure/Persistence/AppDbContext.cs`.
- [x] 3.3 Implementar `src/Ascenso.Infrastructure/Persistence/Repositories/RegistroAuditoriaRepository.cs` (`AddAsync` sin `SaveChangesAsync` propio para respetar `IUnitOfWork`, y `GetByPostulacionIdAsync` con `AsNoTracking` ordenado por `FechaHoraUtc ASC, Id ASC`) y registrarlo en `src/Ascenso.Infrastructure/DependencyInjection.cs`.
- [x] 3.4 Generar la migración EF Core `AddRegistrosAuditoria` e incluir en `Up()` el SQL explícito de la función `fn_bloquear_mutacion_registros_auditoria()` y el trigger `trg_registros_auditoria_append_only` (`BEFORE UPDATE OR DELETE ON registros_auditoria FOR EACH ROW`, `ERRCODE = 'P0001'`, sin bloquear `TRUNCATE`), junto con su `DROP TRIGGER` / `DROP FUNCTION` en `Down()`.

## 4. API REST (`src/Ascenso.Api`)

- [x] 4.1 Crear `src/Ascenso.Api/Controllers/AuditoriaController.cs` bajo `[Route("api/v1/postulaciones")]` exponiendo únicamente `[HttpGet("{id}/auditoria")]` con `[Authorize(Roles = "CoordinadorDePrograma,DireccionFundacion")]` y documentación Swagger `ProducesResponseType` (`200`, `400`, `401`, `403`), omitiendo por completo cualquier acción `POST`, `PUT`, `PATCH` o `DELETE`.

## 5. Pruebas Unitarias (`tests/Ascenso.Domain.Tests`)

- [x] 5.1 Implementar `tests/Ascenso.Domain.Tests/Auditoria/RegistroAuditoriaTests.cs` cubriendo:
  - **`CP-U-51`:** creación válida de `RegistroAuditoria` para los 3 tipos de actor (`CoordinadorDePrograma`, `Postulante` y `SistemaVencimientoAutomatico`) con `FakeClock` / `DateTimeOffset` determinista.
  - **`CP-U-52`:** rechazo con `DomainRuleViolationException` ante justificación vacía/espacios (`CP-U-06` parcial sobre `JustificacionDecision`), `PostulacionId` vacío, `EstudianteId` vacío, `PeriodoAcademicoId` vacío, `BecaId` `Guid.Empty`, `ActorEtiqueta` vacía, `ActorId` faltante en actor humano, `ActorId` presente en `SistemaVencimientoAutomatico`, `estadoAnterior`/`estadoNuevo` vacíos y `fechaHoraUtc == default`.
  - **`CP-U-53`:** verificación por reflexión de inmutabilidad estructural de `RegistroAuditoria` (cero propiedades con `set` público, cero métodos mutadores) y ausencia de métodos `Update`/`Delete`/`Remove` en `IRegistroAuditoriaRepository`.
- [x] 5.2 Verificar que `DomainArchitectureTests` (`CP-U-01`) sigue 100 % verde (cero dependencias de infraestructura/web, cero uso de reloj del sistema en `Ascenso.Domain` y cero estados prohibidos del Nivel B).

## 6. Pruebas de Integración y Seguridad (`tests/Ascenso.Integration.Tests` contra `ascenso_test`)

- [x] 6.1 Implementar `tests/Ascenso.Integration.Tests/Auditoria/AuditoriaIntegrationTests.cs` (en `[Collection(AscensoApiFactory.CollectionName)]`) cubriendo:
  - **`CP-I-11(a)` (Rollback atómico):** simular fallo al persistir `RegistroAuditoria` dentro de una transacción `IUnitOfWork` / `TransactionBehavior` sobre PostgreSQL (`ascenso_test`) y verificar rollback completo sin cambios parciales persistidos.
  - **`CP-I-11(b)` (Trigger *append-only* y HTTP inmutable):** ejecutar `UPDATE` y `DELETE` SQL directos sobre `registros_auditoria` verificando rechazo con `PostgresException.SqlState == "P0001"` y fila intacta; verificar que `PUT`, `PATCH` y `DELETE` sobre `/api/v1/postulaciones/{id}/auditoria` devuelven `405 Method Not Allowed`; verificar que `ResetDatabaseAsync()` (`TRUNCATE`) sigue operando limpiamente en `ascenso_test`.
  - **`CP-I-11(c)` y `CP-I-08` (JWT y matriz RBAC):** verificar `401` sin token, `403` (`application/problem+json`, `ACCESO_DENEGADO`) para `Postulante`, `Evaluador` y `AdministradorFinanciero`, `200` con orden cronológico `[t1, t2]` para `DireccionFundacion` y `CoordinadorDePrograma`, `200` con lista vacía `[]` cuando no existen decisiones, y `400` (`ValidationProblemDetails`, `VALIDACION_ENTRADA`) para `id` no-UUID y `Guid.Empty`.

## 7. Frontend Cliente Delgado (`web/`)

- [x] 7.1 Agregar los tipos `TipoDecisionAuditoria`, `TipoActorAuditoria`, `RegistroAuditoriaItem` y `HistorialAuditoriaResponse` en `web/src/lib/types.ts`, y el cliente HTTP tipado en `web/src/lib/auditoriaApi.ts`.
- [x] 7.2 Crear el componente reutilizable `web/src/components/auditoria/AuditTimeline.tsx` (desacoplado y listo para incrustar en `P-07`), mostrando badge `"Registro Append-Only — Solo Lectura"`, skeleton de carga, estado vacío controlado, manejo de errores con reintento, fechas en `America/Caracas (UTC-4)` vía `formatCaracasDateTime` y cero botones de edición/eliminación.
- [x] 7.3 Implementar la pantalla `P-14` en `web/src/app/direccion/auditoria/page.tsx` dentro de `RoleLayout` (rol `DireccionFundacion`, acento púrpura), con búsqueda por `postulacionId` (UUID), validación preventiva UX reteniendo siempre el valor ingresado ante error, y renderizado de `<AuditTimeline />`.

## 8. Documentación Viva y Compuertas Obligatorias de Verificación

- [x] 8.1 Actualizar `MEMORY.md` reflejando el avance de `RF-35` (OpenSpec, backend/pruebas `CP-U-51..53`, `CP-I-11`, `CP-I-08`, frontend `P-14` + `AuditTimeline`, nuevo endpoint y migración).
- [x] 8.2 Ejecutar y verificar en verde todas las compuertas obligatorias:
  - `openspec validate --all --strict`
  - `dotnet build`
  - `dotnet test` (100 % verde contra `ascenso_test`)
  - `cd web && npm run lint`
  - `cd web && npm run build`
- [x] 8.3 Realizar verificación manual en Swagger (`GET /api/v1/postulaciones/{id}/auditoria` con roles permitidos/denegados) y recorrido funcional en navegador de `P-14` (`/direccion/auditoria`) sin errores de consola.
- [ ] 8.4 Dejar la rama lista para ejecutar la auditoría independiente (`prompts/auditar-pr.md`) en una sesión nueva antes de abrir PR hacia `main`.
