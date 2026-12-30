# Convenciones de Arquitectura Clean / Hexagonal y Persistencia — ASCENSO (Nivel A)

Guía operativa para implementar el **Monolito Modular** definido en `docs/analisis_y_diseno/DAS_ASCENSO_Nivel_A.md`, `docs/analisis_y_diseno/Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` y `docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md` (`PTP-ASCENSO-NA-2026-001`, 66 casos), incorporando las prácticas validadas en nuestro proyecto piloto.

---

## 1. Estructura de la Solución `.NET 8 LTS` y Regla de Dependencia

Las dependencias apuntan **estrictamente hacia adentro**:

```text
src/
├── Ascenso.Domain/              # 0 dependencias externas (C# puro)
├── Ascenso.Application/         # Depende SOLO de Ascenso.Domain (+ MediatR, FluentValidation)
├── Ascenso.Infrastructure/      # Depende de Ascenso.Application y Ascenso.Domain (EF Core 8, Npgsql, Firebase, MailKit)
└── Ascenso.Api/                 # Depende de Ascenso.Application y Ascenso.Infrastructure (ASP.NET Core, JWT, ProblemDetails)
tests/
├── Ascenso.Domain.Tests/        # Depende EXCLUSIVAMENTE de Ascenso.Domain (xUnit puro, sin BD ni red; 53 casos CP-U-01..53 junto a cada RF)
└── Ascenso.Integration.Tests/   # Depende de Ascenso.Api/Infrastructure/Application/Domain (WebApplicationFactory + PostgreSQL ascenso_test; 12 casos CP-I-01..12 junto a cada RF + CP-E2E-01 al cierre)
web/                             # Cliente delgado Next.js (App Router, TypeScript, Tailwind CSS, shadcn/ui)
```

### Organización interna por módulos de dominio
Dentro de `Ascenso.Domain` y `Ascenso.Application`, agrupar en los 5 módulos cohesivos del DDD:
1. `Programas/` (`RF-11`, `RF-12`, `RF-02`) — `ProgramaDeBeca`, `CicloPostulacion`
2. `Postulaciones/` (`RF-01`, `RF-03`, `RF-04`) — `Postulacion` (+ `DocumentoSoporte`, `AsignacionEvaluador`, `Evaluacion`)
3. `Evaluacion/` (`RF-06`, `RF-07`, `RF-08`, `RF-09`) — `ComiteEvaluador`, `RubricaEvaluacion`
4. `BecasYDesembolsos/` (`RF-15`, `RF-16`, `RF-19`, `RF-20`) — `Beca` (+ `OfertaOtorgamiento`, `CuotaDesembolso`), `VerificacionOtp`
5. `Auditoria/` (`RF-35`) — `RegistroAuditoria`
6. `Common/` y `SeedReferences/` — tipos base, excepciones de dominio, Value Objects compartidos y entidades de referencia de solo lectura (`RF-13`, `RF-14`, `RF-37`, `RF-38`).

---

## 2. Reglas Inquebrantables de `Ascenso.Domain` y `Ascenso.Domain.Tests`

- **Pureza absoluta:** `Ascenso.Domain` tiene **PROHIBIDO** referenciar `Microsoft.EntityFrameworkCore`, `Npgsql`, `Microsoft.AspNetCore.*`, `MediatR`, SDKs de Firebase, `MailKit` o paquetes HTTP.
- **Prueba de pureza obligatoria (`CP-U-01` — desde `chore/setup-base`):** `tests/Ascenso.Domain.Tests/DomainArchitectureTests.cs` debe verificar por reflexión (`Assembly.GetReferencedAssemblies()`) que `Ascenso.Domain` no referencia paquetes de infraestructura ni web. Los casos `CP-U-02`..`CP-U-53` de `docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md` (8 agregados, 13 Value Objects y 5 Servicios de Dominio) se implementan **junto al código de cada RF** con `FakeClock` y *test doubles*.
- **Reloj determinista (`IClock`):** **PROHIBIDO** llamar a `DateTime.UtcNow`, `DateTime.Now` o `DateTimeOffset.UtcNow` dentro de `Ascenso.Domain`. Toda operación dependiente del tiempo recibe `DateTimeOffset ahoraUtc` por parámetro desde `Ascenso.Application` (vía `IClock`).
- **Modelo rico y Lenguaje Ubicuo:**
  - Propiedades con `private set`; constructores privados sin parámetros solo donde EF Core los necesite por reflexión (sin atributos ni paquetes de EF Core).
  - Value Objects como `sealed record` inmutables y autovalidados (`MontoUsd`, `PromedioAcademico`, `PorcentajePeso`, `RangoPuntuacion`, `DuracionMeses`, `CoberturaBeca`, `VentanaCiclo`, `DatosContacto`, `Identificacion`, `TipoDocumentoRequerido`, `DatosSocioeconomicos`, `CondicionesPermanencia`, `JustificacionDecision`).
  - Usar exactamente los nombres del DDD y ERS en español; **no inventar estados del Nivel B**.
- **Aislamiento de `Ascenso.Domain.Tests`:** este proyecto referencia **solo** `Ascenso.Domain` (sin `Application`, `Infrastructure` ni `PostgreSQL`). Las pruebas de casos de uso y de infraestructura viven en `Ascenso.Integration.Tests` (o usando *test doubles* simples como `FakeClock`, `InMemoryDocumentStorageFake`, `SpyEmailNotificationPort`, `StubOtpDeliveryPort`).

---

## 3. Reglas de `Ascenso.Application` (Casos de Uso, Validación y AOP)

- **Pipeline MediatR (`IPipelineBehavior`):** `LoggingBehavior` (sin loggear contraseñas, OTP ni datos socioeconómicos) → `AuthorizationBehavior` (RBAC vía `ICurrentUserService`) → `ValidationBehavior` (`FluentValidation` → `400`) → `TransactionBehavior` (`IUnitOfWork` con commit atómico y despacho **post-commit** del evento `BecaOtorgada`).
- **Límites superiores de validación acordes a PostgreSQL:**
  - Todo monto mapeado a `numeric(18,2)` debe validar un techo explícito en `Application` (ej. `MontoLimites.MaximoUsd = 999_999_999_999.99m`) para devolver **`400 Bad Request`** legible y evitar desbordes SQL `22003` (`500`).
  - Lo mismo aplica a promedios (`[0.00, 20.00]` o `(0.00, 20.00]` en umbrales), pesos porcentuales (`(0.00, 100.00]`), enteros positivos (`cupo`, `duracionMeses`, `composicionFamiliar`) y tamaños de archivo (`<= 5_242_880` bytes en `RF-03`).
- **Separación estricta de excepciones (ver `docs/contracts/error-codes.md`):**
  - `ValidationException` → `400`
  - `UnauthorizedAccessException` / `ForbiddenException` → `403`
  - `NotFoundException` → `404`
  - `ConflictException` → `409`
  - `DomainRuleViolationException` → `422`
- **Puertos externos e internos:**
  - Externos (`Ascenso.Application.Ports`): `IDocumentStoragePort`, `IEmailNotificationPort`, `IOtpDeliveryPort`.
  - Internos (`Ascenso.Application.Abstractions`): `IUnitOfWork`, `IClock`, `IPasswordHasher`, `ITokenService`, `ICurrentUserService`.
  - Repositorios (`Ascenso.Domain.Repositories`): interfaces puras; `IRegistroAuditoriaRepository` expone **únicamente** inserción y lectura (jamás `Update` ni `Delete`).

---

## 4. Reglas de Persistencia PostgreSQL 16 (`Ascenso.Infrastructure`)

- **`ValueGeneratedNever()` obligatorio:** configurar `.ValueGeneratedNever()` en **todas** las claves primarias `Guid` generadas en el dominio (raíces y entidades hijas como `DocumentoSoporte`, `AsignacionEvaluador`, `Evaluacion`, `PuntuacionCriterio`, `OfertaOtorgamiento`, `CuotaDesembolso`, `IncidenciaDesembolso`), para impedir que EF Core marque entidades hijas nuevas como `Modified` en lugar de `INSERT`.
- **Concurrencia optimista uniforme con `xmin`:**
  - Declarar la propiedad `public uint VersionConcurrencia { get; private set; }` en las tres raíces concurrentes: **`ProgramaDeBeca`**, **`Beca`** y **`Postulacion`**.
  - Mapearla en `IEntityTypeConfiguration<T>` exclusivamente con:
    ```csharp
    builder.Property(x => x.VersionConcurrencia).IsRowVersion();
    ```
  - No crear columnas manuales de versión ni usar `SELECT ... FOR UPDATE`.
- **Índices funcionales, índices parciales y triggers mediante SQL explícito en migraciones:**
  - Índices insensibles a mayúsculas (`LOWER(...)`) como `UNIQUE (periodo_id, LOWER(nombre))` en `programas_beca`, `UNIQUE (postulacion_id, LOWER(tipo_documento))` en `documentos_soporte` y `UNIQUE (LOWER(correo))` en `usuarios` deben declararse con `migrationBuilder.Sql("CREATE UNIQUE INDEX ...")` en `Up()` y su `DROP INDEX` en `Down()`, verificando su existencia real en PostgreSQL.
  - Índice único parcial de no doble beca activa:
    `CREATE UNIQUE INDEX ux_becas_una_activa_por_periodo ON becas (estudiante_id, periodo_id) WHERE estado = 'Activa';`
  - Protección *append-only* en `registros_auditoria`: trigger `BEFORE UPDATE OR DELETE` en migración SQL lanzando excepción `P0001`.
- **Restricciones `CHECK` obligatorias en tablas:** reflejar las invariantes críticas en PostgreSQL (`presupuesto_desembolsado >= 0 AND presupuesto_desembolsado <= presupuesto_comprometido AND presupuesto_comprometido <= presupuesto_total`, `cupo_ocupado >= 0 AND cupo_ocupado <= cupo_total`, `estado IN ('Otorgada', 'Activa')`, orden de 4 fechas en `ciclos_postulacion`, `tamano_bytes <= 5242880`, `LENGTH(TRIM(justificacion)) > 0`).
- **Descarga mediada y compensación en Firebase (`RF-03` / `RF-08`):**
  - Nunca exponer URLs públicas de Firebase Storage; descargar siempre mediante `DownloadStreamAsync` autenticado por backend.
  - Si `UploadAsync` tiene éxito pero falla el commit en PostgreSQL, ejecutar `DeleteAsync` compensatorio (*best-effort*) para evitar archivos huérfanos.
- **Seeder idempotente (`DatabaseSeeder.cs`):** verificar existencia por clave natural antes de insertar `RF-13`, `RF-14`, `RF-37` y `RF-38`.

---

## 5. Reglas de Pruebas de Integración, Concurrencia y E2E (`Ascenso.Integration.Tests` — `Pruebas_ASCENSO_Nivel_A.md`)

> **Modalidad de ejecución:** `tests/Ascenso.Integration.Tests` (con `AscensoApiFactory`) se inicializa en `chore/setup-base`; los **12 casos `CP-I-01`..`CP-I-12`** se implementan **junto al código de cada RF** en su rama `feat/rf-XX-...`, y el caso **`CP-E2E-01`** se implementa en la rama de cierre **`test/e2e-flujo-completo`** tras integrar los 15 RF en `main`.

- **Aislamiento estricto en BD dedicada `ascenso_test` (sufijo `_test`):**
  - `AscensoApiFactory : WebApplicationFactory<Program>` deriva automáticamente la cadena de conexión añadiendo el sufijo `_test` (`ascenso_test`) a `ConnectionStrings:Postgres`, aplica migraciones EF Core y recarga los *seeds* deterministas (`RF-13/14/37/38`) antes de cada prueba.
  - Antes de ejecutar cualquier `TRUNCATE ... RESTART IDENTITY CASCADE` en `InitializeAsync`/`DisposeAsync`, **validar explícitamente** que el nombre de la BD termina en `_test`; si no, lanzar `InvalidOperationException` abortando la limpieza. Así `dotnet test` jamás puede borrar datos de desarrollo.
- **Concurrencia real `xmin` probada de forma determinística (`CP-I-01`..`CP-I-04`, sin *flakiness*):**
  - No depender únicamente de `Task.WhenAll` esperando que dos hilos coincidan por azar.
  - Usar un decorador de repositorio sincronizado con **`System.Threading.Barrier(2)`** (verificando `SignalAndWait` con timeout de seguridad) para garantizar que ambas solicitudes HTTP lean el mismo `xmin` antes de ejecutar `SaveChangesAsync()`.
  - Verificar exactamente **1 éxito (`200`/`201`) + 1 rechazo (`409 Conflict` `application/problem+json`)**, saldos/cupos consistentes sin negativos y exactamente **1 `RegistroAuditoria`** donde aplique.
  - Casos obligatorios trazados: `CP-I-01` y `CP-I-02` (`RF-12-HU-3` otorgamiento simultáneo por presupuesto y por último cupo), `CP-I-03` (`RF-16` doble beca activa con índice único parcial + idempotencia de vencimiento) y `CP-I-04` (`RF-20-HU-2` desembolso simultáneo + `RF-08` evaluadores simultáneos).
- **Robustez API, seguridad y puertos externos (`CP-I-05`..`CP-I-12`):**
  - `CP-I-05`: unicidad funcional `LOWER(...)` → carrera `PostgresException 23505` → `409 Conflict`.
  - `CP-I-06`: validación `400 Bad Request` (`ValidationProblemDetails`) en límites superiores `numeric(18,2)` (`1e16` nunca devuelve `500`).
  - `CP-I-07`: respuesta `500` segura sin nombres de tablas, códigos SQL ni *stack traces*.
  - `CP-I-08` y `CP-I-09`: autenticación JWT (`401`), barreras RBAC (`403`) y confidencialidad socioeconómica / titularidad.
  - `CP-I-10`: carga, reemplazo y descarga mediada en Firebase Storage Emulator (`RF-03`).
  - `CP-I-11`: rollback atómico ante fallo de `RegistroAuditoria`, bloqueo por trigger *append-only* ante `UPDATE`/`DELETE` SQL y `403` por rol (`RF-35`).
  - `CP-I-12`: invalidación de OTP previo (`RF-20-HU-1`) y correo post-commit no bloqueante (`RF-15-HU-1`).
- **Prueba E2E automatizada completa (`CP-E2E-01` — rama final `test/e2e-flujo-completo` dentro de `dotnet test`):**
  - Implementar `tests/Ascenso.Integration.Tests/E2E/FlujoCompletoNivelAE2ETests.cs` (`xUnit` + `WebApplicationFactory<Program>` sobre `ascenso_test` + *seeds* `RF-13/14/37/38` + puertos externos en emulador/dobles) encadenando las 6 etapas HTTP `/api/v1/*` del Nivel A:
    1. **Programas y Convocatoria (`Coordinador`):** Login JWT → `RF-11` → `RF-12` → `RF-02`.
    2. **Postulación, Firebase y Elegibilidad (`2 Postulantes`):** Postulante A (elegible) y Postulante B (`NoElegible` con motivo visible) en `RF-01` → `RF-03` → `RF-04`.
    3. **Comité, Rúbrica, Doble Evaluación y Ranking (`Coordinador` + `2 Evaluadores`):** `RF-06` → `RF-07` (100 %) → `RF-08` (2 evaluadores distintos) → `RF-09` (consolidación y línea de corte).
    4. **Otorgamiento y Formalización (`Coordinador` + `Postulante A`):** `RF-15` (justificación + correo post-commit) → `RF-16` (`Beca -> Activa`).
    5. **Calendario Mensual y Desembolso con OTP (`Administrador Financiero`):** `RF-19` → `RF-20` (OTP + actualización de `PresupuestoDesembolsado` sin alterar `PresupuestoDisponibleParaOtorgar`).
    6. **Auditoría Inmutable (`Dirección`):** `RF-35` verificando cronológicamente `Otorgamiento` (Coordinador) y `AceptacionOferta` (Postulante) con quién, cuándo y por qué.
  - Se complementa en cierre con el **ensayo manual en navegador** para la Demo E2E final y la promoción de `Pruebas_ASCENSO_Nivel_A.md` a **v2.0** con evidencia de **66/66 casos en verde**.

---

## 6. Reglas de Frontend Cliente Delgado (`web/` — Next.js)

- **Fuente única visual:** `docs/analisis_y_diseno/GUI_ASCENSO_Nivel_A.md` (Azul `#1C4587`, `RoleLayout` con sidebar `240px` colapsable a `Sheet`, Tailwind CSS + `shadcn/ui`, 14 pantallas exactas).
- **Cliente delgado estricto:**
  - Toda llamada pasa por un cliente HTTP tipado (`web/src/lib/apiClient.ts`) adjuntando `Authorization: Bearer <token>` y parseando `ProblemDetails`.
  - Prohibido recalcular saldos, cupos, costos referenciales, puntajes consolidados o cortes en React; mostrar los valores calculados por `/api/v1/*`.
  - Validaciones UX en cliente (`React Hook Form + Zod`) solo son preventivas; el backend es siempre la autoridad.
- **Resiliencia en formularios y diálogos:**
  - Ante `400`, `409` o `422`, **conservar intactos** los campos ingresados por el usuario y renderizar el detalle de `ProblemDetails` en un `Alert` visible.
  - Ante `409 Conflict` o `422` por estado desactualizado dentro de un diálogo o modal de confirmación, ofrecer acción explícita para recargar datos/saldos desde la API y cerrar/actualizar el diálogo de forma limpia sin dejar estado inconsistente en pantalla.
- **Formatos:** `Intl.NumberFormat` en USD (`$`, 2 decimales, `tabular-nums`) y conversión de fechas ISO-8601 UTC a `America/Caracas (UTC-4)`.
