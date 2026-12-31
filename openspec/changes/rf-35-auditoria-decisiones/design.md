# Diseño Técnico: RF-35 — Trazabilidad y Auditoría de Decisiones

## Context

`RF-35` (`RF-35-HU-1`, `RF-35-HU-2`, `RF-35-HU-3`) provee el módulo transversal `Auditoria` del Nivel A de ASCENSO: un registro *append-only* e inmutable de todas las decisiones de estado relevantes sobre postulaciones y becas (`Otorgamiento`, `RechazoNoSeleccion`, `AceptacionOferta`, `RechazoOferta`, `VencimientoAutomatico`).

Este cambio se desarrolla en paralelo con `RF-11`, `RF-01`, `RF-15` y `RF-16` sobre la base establecida en `chore/setup-base` (tablas semilla `donantes`, `periodos_academicos`, `universidades_aliadas`, `carreras_elegibles`, `usuarios`, pipeline MediatR con `Logging -> Authorization -> Validation -> Transaction`, `ProblemDetailsExceptionMiddleware` y `AscensoApiFactory` sobre `ascenso_test`).

## Goals / Non-Goals

### Goals
- Implementar en `Ascenso.Domain` puro (sin dependencias externas ni llamadas al reloj del sistema) el agregado `RegistroAuditoria`, el *Value Object* `JustificacionDecision`, las enumeraciones `TipoDecisionAuditoria` y `TipoActorAuditoria`, y la interfaz *append-only* `IRegistroAuditoriaRepository`.
- Exponer el caso de uso de consulta cronológica `GetHistorialAuditoriaQuery` y el único endpoint REST `GET /api/v1/postulaciones/{id}/auditoria` protegido por JWT y RBAC (`CoordinadorDePrograma` y `DireccionFundacion`).
- Persistir `registros_auditoria` en PostgreSQL 16 mediante migración EF Core con `ValueGeneratedNever()`, `CHECK (LENGTH(TRIM(justificacion)) > 0)`, índices de consulta y trigger `BEFORE UPDATE OR DELETE` que lanza `P0001`.
- Proveer el componente desacoplado `AuditTimeline` (reutilizable en `P-07`) y la pantalla `P-14` (`/direccion/auditoria`) en modo 100 % solo lectura.
- Cubrir desde este PR los casos trazables `CP-U-51`, `CP-U-52`, `CP-U-53`, `CP-I-11` y cobertura RBAC `CP-I-08` en `dotnet test` contra `ascenso_test`.

### Non-Goals
- **Sin endpoints de escritura ni mutación HTTP sobre auditoría:** no se crean endpoints `POST`, `PUT`, `PATCH` ni `DELETE` para `registros_auditoria`; los registros los generan únicamente los casos de uso/servicios de dominio integrados (`RF-15`, `RF-16`) dentro de su propia transacción atómica.
- **Sin claves foráneas físicas todavía hacia `postulaciones` ni `becas`:** al desarrollarse en paralelo antes de existir esas tablas en `main`, `postulacion_id` y `beca_id` se modelan por ahora como columnas `uuid` indexadas sin FK física; dichas FKs se incorporarán en la migración correspondiente cuando ambas tablas existan en `main`.
- **Sin trigger sobre `TRUNCATE`:** el trigger *append-only* bloquea exclusivamente `BEFORE UPDATE OR DELETE` para no romper `AscensoApiFactory.ResetDatabaseAsync()` (`TRUNCATE TABLE ... RESTART IDENTITY CASCADE`) en `ascenso_test`.
- **Sin listado global/selector de postulaciones todavía en `P-14`:** mientras no existan los endpoints de `RF-01` (`postulaciones`), `P-14` ofrece búsqueda directa por `postulacionId` (UUID) manteniendo `AuditTimeline` listo para conectarse a `P-07` y a un selector de postulaciones cuando `RF-01` se integre.
- **Recortes permanentes del Nivel A (prohibidos):** sin eventos de `Suspension`, `Revocacion` ni `Renovacion`; sin estados prohibidos (`Retirada`, `Renovada`, `Suspendida`, `Revocada`, `Concluida`, `Anulada`, `Cancelada`); sin 2FA, sin SignalR, sin colas ni tareas masivas en segundo plano (Hangfire/RabbitMQ/MassTransit).
- **Alcance parcial de `CP-I-11(a)` hasta integración de `RF-15`:** en esta rama `CP-I-11(a)` verifica el rollback atómico real de PostgreSQL mediante `IUnitOfWork` / `TransactionBehavior` ante fallo al insertar en `registros_auditoria`; cuando `RF-15` integre `POST /api/v1/postulaciones/{id}/otorgar`, extenderá `CP-I-11(a)` sobre ese endpoint específico.

---

## Decisions

### 1. Diseño del Dominio (`Ascenso.Domain`)

#### Enumeraciones (en `src/Ascenso.Domain/Enums/`)
- `TipoDecisionAuditoria`:
  - `Otorgamiento`
  - `RechazoNoSeleccion`
  - `AceptacionOferta`
  - `RechazoOferta`
  - `VencimientoAutomatico`
- `TipoActorAuditoria`:
  - `CoordinadorDePrograma`
  - `Postulante`
  - `SistemaVencimientoAutomatico`

#### Value Object `JustificacionDecision` (en `src/Ascenso.Domain/ValueObjects/JustificacionDecision.cs`)
- `public sealed record JustificacionDecision` con propiedad `public string Texto { get; }`.
- Longitud máxima recomendada compatible con PostgreSQL: `2000` caracteres (`MaximoCaracteres = 2000`).
- Fábrica `JustificacionDecision.Crear(string? texto)`:
  - Rechaza `null`, vacío o solo espacios lanzando `DomainRuleViolationException(ErrorCodes.JustificacionObligatoria, "La justificación de la decisión es obligatoria y no puede estar vacía.")`.
  - Recorta espacios sobrantes (`texto.Trim()`).
  - Si excede `MaximoCaracteres`, lanza `DomainRuleViolationException(ErrorCodes.ValidacionEntrada, ...)`.
- Constantes estándar listas para `RF-15` y `RF-16` (DDD §5.1):
  - `AceptacionEstandar` → `"El postulante aceptó formalmente la oferta de beca."`
  - `RechazoPostulanteEstandar` → `"El postulante rechazó formalmente la oferta de beca sin indicar un motivo adicional."`
  - `VencimientoAutomaticoEstandar` → `"La oferta de beca venció automáticamente al superarse la fecha límite de aceptación."`

#### Agregado Raíz Inmutable `RegistroAuditoria` (en `src/Ascenso.Domain/Auditoria/RegistroAuditoria.cs`)
- Hereda de `AggregateRoot` (`Id` tiene `protected set` heredado de `Entity`; `RegistroAuditoria` no añade ningún setter público ni método mutador).
- Constante `public const string EtiquetaSistemaVencimientoAutomatico = "Sistema (Vencimiento automático)";`.
- Todas sus propiedades se declaran con `{ get; private init; }` (inmutables incluso internamente tras la construcción; `SetMethod.IsPublic == false` para reflexión en `CP-U-53`):
  - `Guid PostulacionId`
  - `Guid? BecaId`
  - `Guid EstudianteId`
  - `Guid PeriodoAcademicoId`
  - `TipoDecisionAuditoria TipoDecision`
  - `string EstadoAnterior`
  - `string EstadoNuevo`
  - `Guid? ActorId`
  - `TipoActorAuditoria ActorTipo`
  - `string ActorEtiqueta`
  - `DateTimeOffset FechaHoraUtc`
  - `JustificacionDecision Justificacion`
- Constructor `private RegistroAuditoria()` exclusivo para materialización EF Core.
- Única fábrica pública `RegistroAuditoria.Crear(...)`:
  - Valida `postulacionId != Guid.Empty`, `estudianteId != Guid.Empty`, `periodoAcademicoId != Guid.Empty`.
  - Si `becaId.HasValue`, exige `becaId.Value != Guid.Empty`.
  - Valida `Enum.IsDefined(tipoDecision)` y `Enum.IsDefined(actorTipo)`.
  - Valida `estadoAnterior` y `estadoNuevo` no vacíos (trimmed, `<= 50` chars) y rechaza explícitamente los 7 estados prohibidos del Nivel B (`Retirada`, `Renovada`, `Suspendida`, `Revocada`, `Concluida`, `Anulada`, `Cancelada`).
  - Valida coherencia actor–identificador:
    - Si `actorTipo == TipoActorAuditoria.SistemaVencimientoAutomatico`: exige `actorId is null`.
    - Si `actorTipo` es `CoordinadorDePrograma` o `Postulante`: exige `actorId.HasValue && actorId.Value != Guid.Empty`.
  - Valida `actorEtiqueta` no vacía (trimmed, `<= 200` chars).
  - Valida `fechaHoraUtc != default` y almacena `fechaHoraUtc.ToUniversalTime()`.
  - Valida `justificacion is not null` (si viene nula, lanza `DomainRuleViolationException(ErrorCodes.JustificacionObligatoria, ...)`).
  - Genera `Guid.NewGuid()` para `Id` (consistente con `ValueGeneratedNever()`).

#### Repositorio *Append-Only* (`src/Ascenso.Domain/Repositories/IRegistroAuditoriaRepository.cs`)
```csharp
public interface IRegistroAuditoriaRepository
{
    Task AddAsync(RegistroAuditoria registro, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RegistroAuditoria>> GetByPostulacionIdAsync(
        Guid postulacionId,
        CancellationToken cancellationToken = default);
}
```
No define `Update`, `Delete`, `Remove` ni variantes (garantizado por `CP-U-53`).

#### Códigos de Error (`src/Ascenso.Domain/Common/ErrorCodes.cs`)
Agregar:
- `public const string JustificacionObligatoria = "JUSTIFICACION_OBLIGATORIA";`
- `public const string AuditoriaInmutable = "AUDITORIA_INMUTABLE";`

---

### 2. Capa de Aplicación (`Ascenso.Application/Auditoria/`)

- **`GetHistorialAuditoriaQuery(Guid PostulacionId) : IQuery<HistorialAuditoriaDto>`**
  - Decorado con `[AuthorizeRoles(RolUsuario.CoordinadorDePrograma, RolUsuario.DireccionFundacion)]` para defensa en profundidad dentro del pipeline MediatR (`AuthorizationBehavior`).
- **`GetHistorialAuditoriaQueryValidator : AbstractValidator<GetHistorialAuditoriaQuery>`**
  - `RuleFor(x => x.PostulacionId).NotEmpty().WithMessage("El identificador de la postulación es obligatorio y debe ser un UUID válido.");` → mapeado a `400 Bad Request` (`ValidationProblemDetails`, `code: "VALIDACION_ENTRADA"`).
- **`GetHistorialAuditoriaQueryHandler`**
  - Consulta `_repository.GetByPostulacionIdAsync(request.PostulacionId, ct)`.
  - Proyecta cada `RegistroAuditoria` a `RegistroAuditoriaDto` serializando `TipoDecision` y `ActorTipo` como nombres exactos del enum (`"Otorgamiento"`, `"CoordinadorDePrograma"`, etc.) y `FechaHoraUtc` en ISO-8601 UTC.
  - Retorna `HistorialAuditoriaDto(request.PostulacionId, Inmutable: true, Registros)`.

---

### 3. Persistencia PostgreSQL 16 (`Ascenso.Infrastructure`)

#### Esquema de tabla `registros_auditoria`
| Columna | Tipo PostgreSQL | Restricciones |
| :--- | :--- | :--- |
| `id` | `uuid` | `PK`, `ValueGeneratedNever()` |
| `postulacion_id` | `uuid` | `NOT NULL` *(sin FK física aún; indexada)* |
| `beca_id` | `uuid` | `NULL` *(sin FK física aún; indexada)* |
| `estudiante_id` | `uuid` | `NOT NULL`, `FK -> usuarios(id)` `ON DELETE RESTRICT` |
| `periodo_id` | `uuid` | `NOT NULL`, `FK -> periodos_academicos(id)` `ON DELETE RESTRICT` |
| `tipo_decision` | `varchar(50)` | `NOT NULL`, `CHECK (tipo_decision IN ('Otorgamiento','RechazoNoSeleccion','AceptacionOferta','RechazoOferta','VencimientoAutomatico'))` |
| `estado_anterior` | `varchar(50)` | `NOT NULL`, `CHECK (LENGTH(TRIM(estado_anterior)) > 0)` |
| `estado_nuevo` | `varchar(50)` | `NOT NULL`, `CHECK (LENGTH(TRIM(estado_nuevo)) > 0)` |
| `actor_id` | `uuid` | `NULL`, `FK -> usuarios(id)` `ON DELETE RESTRICT` |
| `actor_tipo` | `varchar(50)` | `NOT NULL`, `CHECK (actor_tipo IN ('CoordinadorDePrograma','Postulante','SistemaVencimientoAutomatico'))` |
| `actor_etiqueta` | `varchar(200)` | `NOT NULL`, `CHECK (LENGTH(TRIM(actor_etiqueta)) > 0)` |
| `fecha_hora_utc` | `timestamptz` | `NOT NULL` |
| `justificacion` | `text` | `NOT NULL`, `CHECK (LENGTH(TRIM(justificacion)) > 0)` |

- **Índices:**
  - `ix_registros_auditoria_postulacion_fecha` sobre `(postulacion_id, fecha_hora_utc, id)` para consultas cronológicas deterministas.
  - `ix_registros_auditoria_beca_id` sobre `(beca_id)` para trazabilidad futura desde `Beca`.
  - Índices sobre FKs (`estudiante_id`, `periodo_id`, `actor_id`).
- **Mapeo de `JustificacionDecision`:** conversión de valor (`HasConversion(j => j.Texto, v => JustificacionDecision.Crear(v))`) sobre la columna `justificacion` (`text`), manteniendo `RegistroAuditoria` simple y consultable en SQL.
- **Orden de consulta en `RegistroAuditoriaRepository.GetByPostulacionIdAsync`:** `.AsNoTracking().Where(r => r.PostulacionId == postulacionId).OrderBy(r => r.FechaHoraUtc).ThenBy(r => r.Id).ToListAsync(ct)`.
- **`RegistroAuditoriaRepository.AddAsync`:** añade al `DbContext` con `await _dbContext.RegistrosAuditoria.AddAsync(registro, ct)` **sin** llamar `SaveChangesAsync()` por cuenta propia, delegando el commit atómico a `IUnitOfWork` / `TransactionBehavior` (para que cualquier fallo en `CommitAsync` o en el caso de uso revierta la transacción completa).

#### Trigger SQL *Append-Only* Compatible con `ascenso_test`
En la migración `Up()`:
```sql
CREATE OR REPLACE FUNCTION fn_bloquear_mutacion_registros_auditoria()
RETURNS trigger AS $$
BEGIN
    RAISE EXCEPTION 'AUDITORIA_INMUTABLE: Los registros de auditoria son append-only y no pueden modificarse ni eliminarse.'
        USING ERRCODE = 'P0001';
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_registros_auditoria_append_only
BEFORE UPDATE OR DELETE ON registros_auditoria
FOR EACH ROW
EXECUTE FUNCTION fn_bloquear_mutacion_registros_auditoria();
```
En `Down()`:
```sql
DROP TRIGGER IF EXISTS trg_registros_auditoria_append_only ON registros_auditoria;
DROP FUNCTION IF EXISTS fn_bloquear_mutacion_registros_auditoria();
```
**Por qué es compatible con `ascenso_test`:** PostgreSQL ejecuta los triggers `BEFORE UPDATE OR DELETE` únicamente ante sentencias `UPDATE` y `DELETE`, nunca ante `TRUNCATE TABLE ... RESTART IDENTITY CASCADE`. Así `AscensoApiFactory.ResetDatabaseAsync()` sigue limpiando todas las tablas mapeadas en `AppDbContext.Model` sin excepciones ni código especial.

---

### 4. Contrato API REST (`Ascenso.Api`)

#### `AuditoriaController` (`src/Ascenso.Api/Controllers/AuditoriaController.cs`)
- Ruta base: `[Route("api/v1/postulaciones")]`
- Acción única:
  - `[HttpGet("{id}/auditoria")]`
  - `[Authorize(Roles = $"{nameof(RolUsuario.CoordinadorDePrograma)},{nameof(RolUsuario.DireccionFundacion)}")]`
  - Sin parámetro constraint `:guid` en el template de ruta para que los valores no-UUID pasen por model binding (`InvalidModelStateResponseFactory`) y devuelvan **`400 Bad Request` (`ValidationProblemDetails`, `code: "VALIDACION_ENTRADA"`)** en lugar de `404` vacío.
  - Al aplicar `[Authorize(Roles = ...)]` en el endpoint, las peticiones sin token reciben `401` (`OnChallenge`) y los roles no autorizados (`Postulante`, `Evaluador`, `AdministradorFinanciero`) reciben `403` (`OnForbidden`) en formato `application/problem+json` antes de validar el `id`.
  - No se declaran acciones `POST`, `PUT`, `PATCH` ni `DELETE`; cualquier intento HTTP sobre `/api/v1/postulaciones/{id}/auditoria` recibe `405 Method Not Allowed`.

#### Ejemplo de respuesta `200 OK`
```json
{
  "postulacionId": "3fa85f64-5717-452c-b3fc-2c963f66afa6",
  "inmutable": true,
  "registros": [
    {
      "id": "8f3c6a7a-1b2c-4d5e-8f90-1234567890ab",
      "postulacionId": "3fa85f64-5717-452c-b3fc-2c963f66afa6",
      "becaId": "11111111-2222-3333-4444-555555555555",
      "estudianteId": "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee",
      "periodoAcademicoId": "99999999-8888-7777-6666-555555555555",
      "tipoDecision": "Otorgamiento",
      "estadoAnterior": "EnEvaluacion",
      "estadoNuevo": "Otorgada",
      "actorId": "77777777-6666-5555-4444-333333333333",
      "actorTipo": "CoordinadorDePrograma",
      "actorEtiqueta": "Coordinador 1 (Coordinador de Programa)",
      "fechaHoraUtc": "2026-12-30T20:00:00Z",
      "justificacion": "Otorgada por mérito académico y disponibilidad presupuestaria."
    }
  ]
}
```

---

### 5. Frontend Cliente Delgado (`web/`)

- **Tipos (`web/src/lib/types.ts`):**
  - `TipoDecisionAuditoria`, `TipoActorAuditoria`, `RegistroAuditoriaItem`, `HistorialAuditoriaResponse`.
- **Cliente API (`web/src/lib/auditoriaApi.ts`):**
  - `getHistorialAuditoria(postulacionId: string, signal?: AbortSignal): Promise<HistorialAuditoriaResponse>` invocando `apiClient.get('/postulaciones/${encodeURIComponent(postulacionId)}/auditoria')`.
- **Componente Reutilizable `AuditTimeline` (`web/src/components/auditoria/AuditTimeline.tsx`):**
  - Props desacopladas: `registros: RegistroAuditoriaItem[]`, `isLoading?: boolean`, `error?: string | null`, `onRetry?: () => void`, `emptyMessage?: string`.
  - Muestra:
    - Encabezado con badge `"Registro Append-Only — Solo Lectura"` (ícono de candado/escudo).
    - Skeleton vertical durante `isLoading`.
    - Alerta legible ante `error` (con botón `"Reintentar"` opcional).
    - Estado vacío controlado (`"Aún no existen decisiones registradas para este estudiante."`).
    - Línea de tiempo cronológica vertical: badge de tipo de decisión legible en español, transición `EstadoAnterior → EstadoNuevo`, etiqueta de actor + badge de rol/sistema (`Coordinador de Programa`, `Postulante`, `Sistema (Vencimiento automático)`), fecha/hora vía `formatCaracasDateTime(item.fechaHoraUtc)` (`America/Caracas`, `UTC-4`) con `tabular-nums`, y caja con la justificación completa.
    - **Cero** botones, menús o enlaces de edición, creación o eliminación (`RF-35-HU-3`).
- **Pantalla `P-14` (`web/src/app/direccion/auditoria/page.tsx`):**
  - Envuelta en `<RoleLayout>` (resguarda acceso exclusivo bajo `/direccion` para `DireccionFundacion` con acento institucional púrpura).
  - Buscador por `postulacionId` (UUID): valida formato UUID en cliente antes de consultar (conservando siempre el texto ingresado ante error de formato o error HTTP `400`/`403`/`500`), permite consultar el historial e invoca `<AuditTimeline />`.
  - Al integrar `RF-01` posteriormente, `P-14` podrá añadir un selector de postulaciones del periodo sin cambiar `<AuditTimeline />` ni el endpoint de auditoría.

---

## Risks / Trade-offs

- **Ausencia temporal de FKs físicas hacia `postulaciones` y `becas`:** al no existir aún esas tablas en `main`, PostgreSQL no valida referencialmente `postulacion_id` ni `beca_id` en esta etapa. *Mitigación:* columnas `uuid` tipadas e indexadas + invariantes de dominio (`!= Guid.Empty`) + compromiso explícito de añadir las FKs cuando `RF-01` y `RF-15` creen sus tablas.
- **Verificación de rollback en `CP-I-11(a)` antes de `RF-15`:** `POST /api/v1/postulaciones/{id}/otorgar` todavía no existe en esta rama. *Mitigación:* probar hoy el rollback atómico real contra `ascenso_test` usando `IUnitOfWork` + `TransactionBehavior` con un caso de uso de prueba que combina una escritura previa + fallo en `registros_auditoria`, y documentar la extensión sobre `/otorgar` en `RF-15`.
- **Diferencia entre `init` y `private init` en reflexión (`CP-U-53`):** en C#, `public T Prop { get; init; }` marca `SetMethod.IsPublic == true` a nivel de metadata IL. *Mitigación:* usar `{ get; private init; }` en `RegistroAuditoria` para que `SetMethod.IsPublic` sea estrictamente `false` y siga siendo inmutable incluso internamente tras la construcción.
