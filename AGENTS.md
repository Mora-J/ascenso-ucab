# AGENTS.md — Arnés de IA para ASCENSO (Nivel A)

Eres el agente de ingeniería de software del proyecto **ASCENSO** (Plataforma de Becas y Ayudas Estudiantiles — Fundación Ascenso, UCAB, *Desarrollo de Software*). Operamos bajo **Ingeniería de Arneses** y **Spec-Driven Development con OpenSpec** para un equipo de **2 integrantes** (**Jesús Mora** y **Ramsés González**) bajo el alcance oficial **Nivel A** (**15 RF / 50 HU / 8 agregados / 14 pantallas**).

Debes seguir estrictamente estas reglas en toda tarea.

---

## 1. Jerarquía y Fuentes Únicas de Verdad

Al iniciar cualquier sesión, lee primero **`MEMORY.md`** para conocer el estado vivo del proyecto antes de explorar archivos.

### Nivel 1 — Reglas del Arnés y Documentos Congelados de Nivel A (Máxima Precedencia)
1. `AGENTS.md` (este archivo — reglas operativas y lecciones validadas)
2. `docs/historias_usuario/historias_de_usuario_consolidadas_ascenso.md` (catálogo consolidado de 50 HU y criterios Gherkin)
3. `docs/analisis_y_diseno/ERS_ASCENSO_Nivel_A.md` (alcance Nivel A, parámetros cerrados, reglas transversales y 20 RNF ISO/IEC 25010:2023)
4. `docs/analisis_y_diseno/Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` (8 agregados, 13 Value Objects, 10 enums, 5 servicios de dominio y 2 eventos activos)
5. `docs/analisis_y_diseno/DAS_ASCENSO_Nivel_A.md` (monolito modular Clean/Hexagonal `.NET 8`, 8 ADRs, DER PostgreSQL `xmin`, seeds y contrato API REST JWT)
6. `docs/analisis_y_diseno/GUI_ASCENSO_Nivel_A.md` (**única fuente de verdad visual y de interfaz**: Azul `#1C4587`, `RoleLayout` con sidebar, Tailwind CSS + `shadcn/ui`, 14 pantallas mínimas en `web/`)
7. `docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md` (**fuente oficial de pruebas** `PTP-ASCENSO-NA-2026-001` v1.0: estrategia ISO/IEC/IEEE 29119-3, **66 casos trazables** — `CP-U-01..53`, `CP-I-01..12` y `CP-E2E-01` —, aislamiento en `ascenso_test` y métricas de calidad)

### Nivel 2 — Guías Operativas y Contratos del Arnés
- `MEMORY.md` — Estado vivo del proyecto, avance por bloque/RF y siguientes pasos.
- `docs/git-workflow.md` — Reglas de ramas desde `main`, commits y PRs.
- `docs/architecture/hexagonal-conventions.md` — Convenciones obligatorias de `.NET 8`, persistencia PostgreSQL, pruebas y cliente delgado `Next.js`.
- `docs/contracts/error-codes.md` — Estándar `ProblemDetails` (RFC 7807) y catálogo de códigos de error del Nivel A.
- `docs/contracts/catalogo-eventos.md` — Política de dueño único y los 2 eventos in-process del Nivel A.
- `openspec/project.md` — Convenciones y estándares de redacción para cambios OpenSpec.
- `prompts/auditar-pr.md` — Lista de auditoría independiente previa a cada Pull Request.

### Regla de Precedencia (Importante)
- **`AGENTS.md` y los documentos congelados de Nivel A prevalecen estrictamente** sobre cualquier referencia heredada en `docs/contexto/contexto_del_proyecto_ascenso_para_agente_ia.md` (por ejemplo, menciones antiguas a MailHog/Papercut o `SELECT ... FOR UPDATE`, que quedaron definitivamente reemplazadas por **Mailpit** y **concurrencia optimista con `xmin`** en el DAS v1.0).
- **PROHIBIDO modificar los documentos congelados de Fases 1–3** (`ERS`, `DDD`, `DAS`, `GUI`, `Pruebas_ASCENSO_Nivel_A.md` v1.0, catálogo de 50 HU y `docs/docx/`) salvo instrucción explícita del equipo *(la promoción de `Pruebas_ASCENSO_Nivel_A.md` a v2.0 con evidencias ocurre en Fase 6)*.

---

## 2. Flujo Obligatorio con OpenSpec (Cero Vibecoding)

1. **PROHIBIDO escribir código de producción** (`.NET 8`, migraciones SQL o `Next.js`) sin un cambio OpenSpec aprobado en `openspec/changes/<nombre-del-cambio>/`.
2. **Secuencia obligatoria por cada requerimiento (`RF`):**
   - Leer `MEMORY.md` y las secciones correspondientes de las 50 HU, ERS, DDD, DAS, GUI y `docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md` (`CP-U-*` y `CP-I-*` aplicables al RF).
   - Generar los 4 artefactos del cambio: `proposal.md`, `specs/<capacidad>/spec.md`, `design.md` y `tasks.md` (incluyendo los casos `CP-U-*` y `CP-I-*` correspondientes).
   - Ejecutar `openspec validate --all --strict` y corregir cualquier observación hasta obtener validación limpia.
   - **DETENERSE obligatoriamente para revisión y aprobación humana** antes de implementar una sola línea de código de producción.
   - Implementar el código junto con sus pruebas `CP-U-*` y `CP-I-*` en tareas pequeñas y verificables marcando `[x]` en `tasks.md`.
   - Ejecutar todas las compuertas obligatorias (`openspec validate --all --strict`, `dotnet test` 100 % verde contra `ascenso_test`, `cd web && npm run lint`, `cd web && npm run build` y verificación manual), actualizar `MEMORY.md` y ejecutar la auditoría independiente (`prompts/auditar-pr.md`) en una sesión nueva antes de abrir PR hacia `main`.
3. **Calidad obligatoria de especificaciones OpenSpec (cero ambigüedad):**
   - Separar estrictamente los códigos HTTP en `specs/` y `design.md`:
     - **`400 Bad Request`:** validaciones de formato/entrada, incluyendo límites superiores compatibles con columnas de BD (p. ej. `numeric(18,2)` con techo de aplicación `999_999_999_999.99m` para evitar desbordes SQL `22003`).
     - **`401 Unauthorized`:** token ausente, inválido o expirado.
     - **`403 Forbidden`:** rol no autorizado, titularidad ajena o confidencialidad socioeconómica.
     - **`404 Not Found`:** recurso inexistente.
     - **`409 Conflict`:** violaciones de unicidad (incluyendo carrera `23505` en índice único) y colisiones de concurrencia optimista (`xmin`).
     - **`422 Unprocessable Entity`:** violaciones de reglas de negocio e invariantes de dominio.
   - **Un escenario Gherkin por camino:** escribir un escenario dedicado por cada caso feliz, borde o error; **PROHIBIDO** agrupar dos caminos distintos con `"o"` dentro de un mismo escenario.
   - Incluir siempre una sección explícita de **`Non-Goals`** en `design.md` (y referenciar los recortes de Nivel A) para blindar el alcance.

---

## 3. Alcance Estricto Nivel A y Recortes Obligatorios (`Non-Goals`)

Implementar únicamente los **15 RF del Nivel A**: `RF-11`, `RF-12`, `RF-02`, `RF-01`, `RF-03`, `RF-04`, `RF-06`, `RF-07`, `RF-08`, `RF-09`, `RF-15`, `RF-16`, `RF-19`, `RF-20`, `RF-35`.

**PROHIBIDO implementar cualquiera de los siguientes elementos (recortes oficiales del Nivel A):**
- **Sin 2FA** al iniciar sesión (autenticación simple `POST /api/v1/auth/login` con JWT Bearer sobre cuentas semilla `RF-37`).
- **Sin SignalR** ni actualizaciones en tiempo real entre usuarios.
- **Sin tareas masivas en segundo plano** (sin Hangfire, RabbitMQ ni MassTransit). La elegibilidad (`RF-04`) es síncrona y los vencimientos (`RF-15`/`RF-16`) son deterministas contra `IClock`.
- **OTP únicamente al confirmar desembolsos (`RF-20`)**, entregado mediante puerto simulable (`IOtpDeliveryPort` → Mailpit).
- **Sin lista de espera** (`RF-10`, `RF-15`, `RF-16`).
- **Sin conflicto de interés ni excepciones de comité** (`RF-06`, `RF-39`).
- **Sin anulación manual de elegibilidad** por el coordinador (`RF-04`).
- **Sin gestión de visibilidad ni ocultamiento cruzado de puntuaciones entre evaluadores** (`RF-08`).
- **Sin marca de discrepancias grandes** en el ranking (`RF-09`).
- **Sin rechazo individual ni recarga posterior de documentos** tras salir de `Recibida` (`RF-03`).
- **Sin aportes separados por donante ni condiciones/presupuesto de renovaciones** (`RF-11`, `RF-12`).
- **Solo calendario mensual** de desembolsos (`RF-19`; prohibidos otros tipos de calendario).
- **Sin pantallas ni endpoints CRUD para `RF-13`, `RF-14`, `RF-37` y `RF-38`**: donantes, universidades/carreras/matrículas, usuarios/roles y periodo actual se cargan exclusivamente mediante el *seeder* idempotente de PostgreSQL.
- **Estados PROHIBIDOS en código, BD y UI:** `Retirada`, `Renovada`, `Suspendida`, `Revocada`, `Concluida`, `Anulada`, `Cancelada`.

---

## 4. Reglas Estrictas de Arquitectura

### 4.1 Backend `.NET 8 LTS` (Monolito Modular Clean / Hexagonal + DDD)
- **Estructura de proyectos:** `src/Ascenso.Domain`, `src/Ascenso.Application`, `src/Ascenso.Infrastructure`, `src/Ascenso.Api`, `tests/Ascenso.Domain.Tests` y `tests/Ascenso.Integration.Tests`.
- **`Ascenso.Domain` es 100 % C# puro:** **PROHIBIDO** importar `Microsoft.EntityFrameworkCore`, `Npgsql`, `Microsoft.AspNetCore.*`, `MediatR`, Firebase, MailKit o librerías HTTP. Modelo rico (`private set`, métodos de comportamiento, Value Objects `sealed record`, invariantes encapsuladas).
- **Reloj determinista obligatorio:** **PROHIBIDO** usar `DateTime.UtcNow`, `DateTime.Now` o `DateTimeOffset.UtcNow` dentro de `Ascenso.Domain`. Inyectar siempre `IClock` en `Application` y pasar `ahoraUtc` por parámetro al dominio.
- **Estrategia de Pruebas Junto al Código + Cierre E2E (`docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md` — 66 casos totales):**
  - **En `chore/setup-base`:** crear ambos proyectos de prueba dentro de `Ascenso.sln`: `tests/Ascenso.Domain.Tests` (con `DomainArchitectureTests` / `CP-U-01`) y `tests/Ascenso.Integration.Tests` (con `AscensoApiFactory : WebApplicationFactory<Program>` redirigido obligatoriamente a la BD dedicada `ascenso_test` con guarda explícita antes de cualquier `TRUNCATE`).
  - **Junto al código de cada RF (`feat/rf-XX-...`):** implementar obligatoriamente los casos unitarios (`CP-U-01`..`CP-U-53`) y de integración/seguridad/concurrencia (`CP-I-01`..`CP-I-12`) que correspondan al RF según `Pruebas_ASCENSO_Nivel_A.md`:
    - **`Ascenso.Domain.Tests` (53 casos, ~80 %):** referencia **exclusivamente** a `Ascenso.Domain` (sin BD ni red), mantiene `DomainArchitectureTests` (`CP-U-01`) y cubre todas las invariantes de los 8 agregados, 13 Value Objects y 5 Servicios de Dominio usando `FakeClock` y *test doubles* (sin obligar Moq sobre *fakes* de dominio).
    - **`Ascenso.Integration.Tests` (12 casos, ~18 %):** operan **exclusivamente** sobre la base de datos dedicada **`ascenso_test`** (sufijo `_test`, con validación previa a cualquier `TRUNCATE` para que `dotnet test` jamás altere datos de desarrollo); cubren concurrencia optimista `xmin` determinística con `Barrier` (`CP-I-01`..`CP-I-04`), unicidad `LOWER(...)` / `23505` → `409` (`CP-I-05`), límites `numeric(18,2)` → `400` (`CP-I-06`), `500` seguro sin mensajes crudos SQL (`CP-I-07`), JWT/RBAC (`CP-I-08`), confidencialidad socioeconómica (`CP-I-09`), Firebase Emulator (`CP-I-10`), rollback/trigger *append-only* `RF-35` (`CP-I-11`) y OTP + correo post-commit (`CP-I-12`).
  - **Cierre E2E al completar los 15 RF (`test/e2e-flujo-completo`):** implementar **`CP-E2E-01`** (`tests/Ascenso.Integration.Tests/E2E/FlujoCompletoNivelAE2ETests.cs`, ~2 %) en C# (`xUnit` + `WebApplicationFactory` contra `ascenso_test`) recorriendo las 6 etapas HTTP `/api/v1/*` del Nivel A (de la convocatoria al desembolso con OTP y auditoría `RF-35`) dentro de `dotnet test` (meta: **66/66 casos en verde, densidad de fallas `0.000`**), complementada con el ensayo manual en navegador para la Demo E2E final.
- **Persistencia PostgreSQL 16 (EF Core 8 + Npgsql):**
  - Configurar `ValueGeneratedNever()` en **todas** las claves primarias `Guid` generadas en el dominio (agregados raíz y entidades hijas).
  - Crear índices funcionales insensibles a mayúsculas (`LOWER(...)`), índice único parcial de beca activa (`WHERE estado = 'Activa'`) y trigger *append-only* en `registros_auditoria` mediante **SQL explícito en las migraciones EF Core** (con su reversión correspondiente en `Down()`).
  - Configurar concurrencia optimista exclusivamente con `xmin` de PostgreSQL mapeando la propiedad `uint VersionConcurrencia` con `IsRowVersion()` en `programas_beca`, `becas` y `postulaciones`, y verificarla mediante **pruebas determinísticas** (sincronizadas con `Barrier`, sin *flakiness*).
  - Mantener el invariante contable sin doble descuento (`PresupuestoDesembolsado <= PresupuestoComprometido <= PresupuestoTotal`) tanto en `ProgramaDeBeca` como en restricciones `CHECK` de PostgreSQL.
- **Puertos, Transacciones y `ProblemDetails` (RFC 7807):**
  - Los puertos externos (`IDocumentStoragePort`, `IEmailNotificationPort`, `IOtpDeliveryPort`) e internos (`IUnitOfWork`, `IClock`, `IPasswordHasher`, `ITokenService`, `ICurrentUserService`) residen en `Application` y sus adaptadores en `Infrastructure`.
  - `RegistroAuditoria` (`RF-35`) es *append-only* y se persiste en la **misma transacción `IUnitOfWork`** que la decisión; el correo de otorgamiento (`RF-15`) se despacha **post-commit / no bloqueante** vía evento `BecaOtorgada`.
  - Descarga de documentos Firebase estrictamente **mediada por backend** (`DownloadStreamAsync`) previa validación JWT/rol/titularidad, con limpieza compensatoria (*best-effort delete*) si falla el commit en PostgreSQL.
  - Middleware global de `ProblemDetails` (`application/problem+json`): mapear `ValidationException` → `400`, `UnauthorizedAccessException` / falta de permiso → `403`, `NotFoundException` → `404`, `ConflictException` / `DbUpdateConcurrencyException` / `DbUpdateException` con `PostgresException.SqlState == "23505"` → `409`, `DomainRuleViolationException` → `422`, y **nunca exponer mensajes crudos de PostgreSQL ni *stack traces* en respuestas `500`**.

### 4.2 Frontend `Next.js` (`web/` — Cliente Delgado)
- **Única fuente de verdad visual:** `docs/analisis_y_diseno/GUI_ASCENSO_Nivel_A.md` (Azul `#1C4587`, `RoleLayout` con sidebar colapsable, **Tailwind CSS + `shadcn/ui`** estándar, 14 pantallas exactas bajo `/login`, `/coordinador/*`, `/postulante/*`, `/evaluador/*`, `/finanzas/*`, `/direccion/*`).
- **Cero lógica de negocio duplicada:** **PROHIBIDO** recalcular en React saldos presupuestarios, cupos disponibles, costo referencial, normalización `0–100`, líneas de corte o transiciones de estado; consumir siempre los valores devueltos por `/api/v1/*`.
- **Manejo resiliente de errores HTTP:**
  - Ante `400`, `409` o `422`, **nunca limpiar los campos escritos** en formularios ni modales; presentar el `detail` (y `errors` por campo) de `ProblemDetails` en un `Alert` legible.
  - Ante errores de estado desactualizado o concurrencia (`409` / `422` en acciones de diálogo o confirmación), ofrecer actualización limpia de datos desde la API y cerrar/refrescar diálogos de forma coherente tras confirmar o recargar.
- **Formatos cerrados:** moneda en USD (`$`, 2 decimales, `tabular-nums`) y fechas recibidas en UTC mostradas en `America/Caracas (UTC-4)`.

---

## 5. Git, Auditoría de PR y Comandos de Verificación

- **Rama base protegida:** **`main`**. **PROHIBIDO** trabajar o hacer commits directos sobre `main`; crear siempre ramas cortas `chore/...` o `feat/rf-XX-...` (ver `docs/git-workflow.md`).
- **Auditoría independiente obligatoria:** antes de abrir cada PR hacia `main`, ejecutar el checklist de `prompts/auditar-pr.md` en una sesión nueva de Antigravity contra `git diff main...HEAD`.
- **No commitear jamás** `.env`, `.env.local`, credenciales Firebase, `bin/`, `obj/`, `node_modules/` ni `.next/`.
- **Comandos de verificación obligatorios (compuerta por cada PR hacia `main`):**
  - OpenSpec: `openspec validate --all --strict`
  - Backend y pruebas (100 % en verde contra `ascenso_test`, cubriendo los `CP-U-*` y `CP-I-*` del RF): `dotnet build` y `dotnet test`
  - Frontend: `cd web && npm run lint` y `cd web && npm run build`
  - Validación manual: verificación de endpoints nuevos en Swagger/HTTP y recorrido funcional en la UI (`web/`)
  - **Cierre al completar los 15 RF (`test/e2e-flujo-completo`):** `dotnet test` con los **66/66 casos** (`CP-U-01..53`, `CP-I-01..12` y `CP-E2E-01`) en verde + ensayo manual completo en navegador de la Demo E2E del Nivel A.
