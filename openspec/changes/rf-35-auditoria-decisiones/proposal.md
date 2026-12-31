# Propuesta: RF-35 — Trazabilidad y Auditoría de Decisiones

## Why

La Fundación Ascenso requiere rendición de cuentas completa e inalterable sobre todas las decisiones que cambian el estado de una postulación o beca durante el periodo académico (`RF-35`: `RF-35-HU-1`, `RF-35-HU-2`, `RF-35-HU-3`). Sin un registro *append-only* persistido atómicamente junto a cada decisión, podrían ocurrir cambios de estado silenciosos o modificaciones retroactivas que comprometan la transparencia institucional (`RNT-07`, `RNF-08`, `RNF-14`).

Además, implementar `RF-35` en paralelo sobre la base de `chore/setup-base` habilita de inmediato el agregado `RegistroAuditoria`, el *Value Object* `JustificacionDecision` y el repositorio *append-only* `IRegistroAuditoriaRepository` que necesitarán `RF-15` (otorgamiento y rechazo) y `RF-16` (aceptación, rechazo y vencimiento automático de ofertas), mientras entrega desde hoy la consulta auditable (`GET /api/v1/postulaciones/{id}/auditoria`), el componente reutilizable `AuditTimeline` y la pantalla `P-14` (`/direccion/auditoria`).

## What Changes

- **Dominio puro (`Ascenso.Domain`):**
  - Se incorporan las enumeraciones oficiales del Nivel A `TipoDecisionAuditoria` (`Otorgamiento`, `RechazoNoSeleccion`, `AceptacionOferta`, `RechazoOferta`, `VencimientoAutomatico`) y `TipoActorAuditoria` (`CoordinadorDePrograma`, `Postulante`, `SistemaVencimientoAutomatico`), sin valores prohibidos del Nivel B.
  - Se incorpora el *Value Object* inmutable `JustificacionDecision` con validación de texto no vacío y constantes estándar (`AceptacionEstandar`, `RechazoPostulanteEstandar`, `VencimientoAutomaticoEstandar`).
  - Se incorpora el agregado raíz inmutable `RegistroAuditoria` (`RF-35-HU-1`, `RF-35-HU-3`) con fábrica estática `RegistroAuditoria.Crear(...)`, sin propiedades con `set` público ni métodos mutadores, operando siempre con reloj determinista recibido por parámetro (`DateTimeOffset fechaHoraUtc`).
  - Se incorpora la interfaz de repositorio *append-only* `IRegistroAuditoriaRepository`, exponiendo únicamente inserción (`AddAsync`) y consulta cronológica (`GetByPostulacionIdAsync`), sin métodos de actualización ni eliminación.
  - Se agregan en `ErrorCodes` las constantes oficiales `JUSTIFICACION_OBLIGATORIA` y `AUDITORIA_INMUTABLE`.
- **Aplicación (`Ascenso.Application`):**
  - Se implementa el caso de uso de consulta `GetHistorialAuditoriaQuery` con autorización por rol (`CoordinadorDePrograma` y `DireccionFundacion`), validación `FluentValidation` del `PostulacionId` (`Guid` no vacío → `400 Bad Request`) y DTOs de salida cronológicos (`HistorialAuditoriaDto`, `RegistroAuditoriaDto`).
- **Infraestructura y Persistencia PostgreSQL (`Ascenso.Infrastructure`):**
  - Se agrega `DbSet<RegistroAuditoria>`, su configuración Fluent `RegistroAuditoriaConfiguration` (`ValueGeneratedNever()`, `CHECK (LENGTH(TRIM(justificacion)) > 0)`, índices por `(postulacion_id, fecha_hora_utc)` y `beca_id`) y el repositorio `RegistroAuditoriaRepository`.
  - **Decisión de desarrollo en paralelo:** `postulacion_id` (`uuid NOT NULL`) y `beca_id` (`uuid NULL`) se persisten como columnas `uuid` indexadas **sin claves foráneas físicas aún** hacia `postulaciones` ni `becas` (tablas aún inexistentes en `main`); sí se mantienen FKs físicas hacia las tablas semilla existentes (`usuarios` y `periodos_academicos`).
  - Se crea una migración EF Core con trigger SQL `BEFORE UPDATE OR DELETE ON registros_auditoria FOR EACH ROW` que lanza `P0001` (`RF-35-HU-3`) y **NO** bloquea `TRUNCATE`, preservando intacto el reset dinámico de `AscensoApiFactory` sobre `ascenso_test`.
- **API REST (`Ascenso.Api`):**
  - Se expone únicamente `GET /api/v1/postulaciones/{id}/auditoria` (sin endpoints `POST`, `PUT`, `PATCH` ni `DELETE`), protegido con JWT Bearer y RBAC estricto (`CoordinadorDePrograma` y `DireccionFundacion`; `401` sin sesión; `403` para `Postulante`, `Evaluador` y `AdministradorFinanciero`; `400` para UUID inválido o vacío).
- **Frontend Cliente Delgado (`web/`):**
  - Se crea el componente desacoplado y reutilizable `AuditTimeline` (`web/src/components/auditoria/AuditTimeline.tsx`), listo para usarse en `P-14` y posteriormente incrustarse en `P-07` (`/coordinador/postulaciones/[id]`).
  - Se implementa la pantalla `P-14` (`/direccion/auditoria`) en modo 100 % solo lectura para `DireccionFundacion`, con búsqueda por `postulacionId` (UUID), skeleton de carga, estado vacío controlado, formato de fechas en `America/Caracas (UTC-4)` y cero controles de edición o eliminación.
- **Pruebas Automatizadas (`tests/`):**
  - Unitarias en `Ascenso.Domain.Tests`: `CP-U-51`, `CP-U-52`, `CP-U-53` y cobertura de `JustificacionDecision` (`CP-U-06` parcial).
  - Integración y seguridad en `Ascenso.Integration.Tests` contra `ascenso_test`: `CP-I-11` (rollback atómico vía `IUnitOfWork`/`TransactionBehavior`, bloqueo SQL `UPDATE`/`DELETE` por trigger *append-only*, compatibilidad `TRUNCATE` y rechazo HTTP `PUT`/`PATCH`/`DELETE`) y cobertura RBAC `CP-I-08` para este endpoint.

## Capabilities

### New Capabilities
- `auditoria-decisiones`: Creación inmutable y validación de registros de auditoría de decisiones, persistencia *append-only* en PostgreSQL con trigger `BEFORE UPDATE OR DELETE`, consulta cronológica REST restringida por rol (`GET /api/v1/postulaciones/{id}/auditoria`), componente reutilizable `AuditTimeline` y pantalla `P-14` (`/direccion/auditoria`).

### Modified Capabilities
- Ninguna (es el primer cambio OpenSpec de capacidad funcional tras `chore/setup-base`).

## Impact

- **Backend:** nuevos archivos en `src/Ascenso.Domain/Auditoria/`, `src/Ascenso.Domain/Enums/`, `src/Ascenso.Domain/ValueObjects/`, `src/Ascenso.Domain/Repositories/`, `src/Ascenso.Application/Auditoria/`, `src/Ascenso.Infrastructure/Persistence/` (configuración, repositorio y migración SQL) y `src/Ascenso.Api/Controllers/AuditoriaController.cs`.
- **Base de datos:** nueva tabla `registros_auditoria` con trigger `trg_registros_auditoria_append_only` y función `fn_bloquear_mutacion_registros_auditoria()` en PostgreSQL (`ascenso` y `ascenso_test`).
- **Frontend:** nuevos componentes/páginas en `web/src/components/auditoria/AuditTimeline.tsx` y `web/src/app/direccion/auditoria/page.tsx`, más tipos y función cliente en `web/src/lib/`.
- **Pruebas:** nuevas pruebas unitarias (`CP-U-51..53`) y de integración/seguridad (`CP-I-11`, `CP-I-08`) ejecutadas en `dotnet test` contra `ascenso_test`.
- **Desbloqueo paralelo:** prepara el contrato exacto de dominio y repositorio que consumirán `RF-15` y `RF-16` en sus servicios de dominio y pruebas.
