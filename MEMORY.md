# MEMORY — Estado Vivo del Proyecto ASCENSO (Nivel A)

> **Regla obligatoria para agentes de IA:** Lee este archivo al iniciar cualquier sesión para conocer el estado real del repositorio sin recorrer todo el árbol de archivos. Al cerrar un hito, cambio OpenSpec o historia de usuario, actualiza este tablero antes del commit final.

## 1. Ficha del Proyecto
- **Proyecto:** ASCENSO — Plataforma de Becas y Ayudas Estudiantiles (UCAB, *Desarrollo de Software*)
- **Equipo (2 integrantes):** Jesús Mora y Ramsés González
- **Alcance oficial:** **Nivel A** (`15 RF` / `50 HU` / `8 agregados` / `5 servicios` / `14 pantallas` / `66 casos de prueba` / `186 pts Fibonacci`)
- **Rama base protegida:** `main` (ramas de trabajo cortas `chore/...`, `feat/rf-XX-...` y cierre `test/e2e-flujo-completo`)
- **Stack cerrado:** `.NET 8 LTS` (Monolito Modular Clean/Hexagonal + DDD + MediatR + FluentValidation + EF Core 8 Npgsql `xmin` + `xUnit`) · `Next.js` App Router + TypeScript + Tailwind CSS + `shadcn/ui` (`web/`) · `PostgreSQL 16` (+ BD dedicada `ascenso_test`) · `Firebase Storage Emulator` · `Mailpit` · `JWT Bearer` (sin 2FA) · `OpenSpec`

---

## 2. Estado de Infraestructura, Documentación y Base

### Fases 1–3 (Documentos Base Oficiales)
- [x] Catálogo consolidado de **50 HU** auditado (`docs/historias_usuario/historias_de_usuario_consolidadas_ascenso.md`)
- [x] **ERS v1.0** congelado (`docs/analisis_y_diseno/ERS_ASCENSO_Nivel_A.md`)
- [x] **Modelo de Dominio (DDD) v1.0** congelado (`docs/analisis_y_diseno/Modelo_Dominio_DDD_ASCENSO_Nivel_A.md`)
- [x] **DAS v1.0** congelado (`docs/analisis_y_diseno/DAS_ASCENSO_Nivel_A.md`)
- [x] **GUI v1.0** congelada (`docs/analisis_y_diseno/GUI_ASCENSO_Nivel_A.md` — Azul `#1C4587`, `RoleLayout`, `shadcn/ui`, 14 pantallas)
- [x] **Plan y Especificación de Casos de Prueba v1.0** (`docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md` — `PTP-ASCENSO-NA-2026-001`: 53 `CP-U-*`, 12 `CP-I-*`, 1 `CP-E2E-01` = **66 casos**)

### Fase 4.0 — Arnés de IA y OpenSpec (Rama `chore/setup-arnes`, completada)
- [x] `AGENTS.md` (reglas maestras de Antigravity, jerarquía de fuentes incluyendo `Pruebas_ASCENSO_Nivel_A.md`, recortes Nivel A, pruebas junto a cada RF y cierre E2E)
- [x] `MEMORY.md` (este tablero de estado vivo)
- [x] `docs/git-workflow.md` (flujo sobre `main` con compuerta unificada `dotnet test` + lint/build y cierre `test/e2e-flujo-completo`)
- [x] `docs/architecture/hexagonal-conventions.md` (guía técnica Clean/Hexagonal, `xmin`, `ValueGeneratedNever`, `ascenso_test`, `CP-U-*`/`CP-I-*`/`CP-E2E-01` y cliente delgado)
- [x] `docs/contracts/error-codes.md` (estándar `ProblemDetails` RFC 7807 `400/401/403/404/409/422/500` y códigos Nivel A)
- [x] `docs/contracts/catalogo-eventos.md` (2 eventos in-process con dueño único)
- [x] `openspec/config.yaml` y `openspec/project.md` (OpenSpec `spec-driven` alineado a `Pruebas_ASCENSO_Nivel_A.md`)
- [x] `prompts/auditar-pr.md` (auditoría unificada contra `main` validando `CP-U-*`/`CP-I-*` en cada PR y `CP-E2E-01` al cierre)
- [x] `.gitignore` y `README.md` actualizados

### Fase 4.1 / Paso 5.0 — Rama `chore/setup-base` (**COMPLETADA y fusionada en `main` — PR #2**)
- [x] **Excepción de proceso aprobada (M2):** `chore/setup-base` (Bloque 5.0) es *scaffolding* base aprobado, previo a los 15 cambios OpenSpec de los RF. Por eso no tiene cambio en `openspec/changes/` (`openspec validate --all --strict` responde "No items found to validate") y no se crea un cambio OpenSpec retroactivo. Desde el primer RF (`RF-11`) rige el flujo OpenSpec completo de `AGENTS.md` §2.
- [x] **Auditoría independiente (`prompts/auditar-pr.md`) aplicada:** correcciones M1 (CORS antes del middleware `ProblemDetails`, que además preserva cabeceras CORS tras `Response.Clear()`), M3 (sin secretos en `appsettings.json`; arranque *fail-fast* sin `Jwt:Secret`/`ConnectionStrings:Postgres`, valores de desarrollo en `.env` ignorado), M4 (menú por rol solo con rutas de entrada reales, periodo desde `GET /api/v1/catalogos/semilla`, guard por segmento y acentos por rol), M5 (`CP-I-07` por HTTP real; `ArgumentException` genérico ya no se enmascara como `400`; `throw;`), M6 (`ICollectionFixture` + `TRUNCATE` generado desde el modelo EF + guarda de host local) y `AuthorizationBehavior` con `401` (`NotAuthenticatedException`) sin sesión.
- [x] **Scaffolding de código e infraestructura local (rama `chore/setup-base` desde `main`):**
  - [x] `docker-compose.yml` (`postgres:16-alpine` + `mailpit` + `firebase-emulator`) y `.env.example`
  - [x] Solución `.NET 8` (`Ascenso.sln`): `src/Ascenso.Domain`, `src/Ascenso.Application`, `src/Ascenso.Infrastructure`, `src/Ascenso.Api`, `tests/Ascenso.Domain.Tests` (con `DomainArchitectureTests` / `CP-U-01`) y `tests/Ascenso.Integration.Tests` (con `AscensoApiFactory : WebApplicationFactory<Program>` y aislamiento obligatorio en `ascenso_test` + guarda antes de `TRUNCATE`)
  - [x] Núcleo compartido: `IClock`, `IUnitOfWork`, `ProblemDetailsExceptionMiddleware` (`400/401/403/404/409/422/500` seguro — `CP-I-07`), puertos externos (`IDocumentStoragePort`, `IEmailNotificationPort`, `IOtpDeliveryPort`), JWT Bearer (`POST /api/v1/auth/login` — base `CP-I-08`), entidades de referencia y `DatabaseSeeder` idempotente (`RF-13`, `RF-14`, `RF-37`, `RF-38`)
  - [x] Proyecto `web/` (`Next.js` App Router + TypeScript + Tailwind CSS + `shadcn/ui` con tokens de `GUI_ASCENSO_Nivel_A.md`, `apiClient.ts`, `AuthContext` y `RoleLayout`). Verificado: `npm run lint` limpio y `npm run build` con rutas `/`, `/login` y `/_not-found` bajo `Route (app)`; `dotnet test` 9/9 en verde.

### Siguiente Paso Inmediato — Cierre de `RF-35` y Siguientes RF desde `main`
- [x] `chore/setup-base` fusionada en `main` (`PR #2`).
- [x] `RF-35` implementado en `feat/rf-35-auditoria-decisiones`, verificado manualmente en Swagger y navegador (`P-14`), auditado (`prompts/auditar-pr.md`) y corregido (`M1`, `M2`, `m1`–`m4`).
- [ ] Commit final y PR `feat/rf-35-auditoria-decisiones` → `main` (y posterior archivo del cambio OpenSpec `rf-35-auditoria-decisiones`).
- [ ] Continuar con los siguientes cambios OpenSpec del catálogo de 15 RF (`RF-11` y bloque `4–5B`), deteniéndose para aprobación humana antes de implementar.

---

## 3. Progreso de los 15 RF del Nivel A (Código + Pruebas `CP-U-*` / `CP-I-*` Junto a Cada RF)

> **Fuente oficial de casos:** `docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md` (`CP-U-01..53` y `CP-I-01..12`).
> **Compuerta obligatoria por cada PR (`feat/rf-XX-... → main`):** `openspec validate --all --strict`, `dotnet test` **100 % verde** contra `ascenso_test`, `cd web && npm run lint`, `cd web && npm run build`, verificación manual (Swagger/UI) y `prompts/auditar-pr.md`.

| Bloque | RF | Descripción | Dueño sugerido | OpenSpec | Backend / Tests (`CP-U` / `CP-I`) | Frontend (`web/`) |
| :---: | :---: | :--- | :---: | :---: | :--- | :---: |
| **`4–5A`** | `RF-11` | Programas de beca e inmutabilidad de equidad (`HU-1..3`) | Jesús | Pendiente | Pendiente (`CP-U-02,04,07..09`; `CP-I-05,06`) | Pendiente (`P-02`, `P-12`) |
| **`4–5A`** | `RF-12` | Saldos/cupos y concurrencia `xmin` en otorgamiento (`HU-1..3`) | Jesús | Pendiente | Pendiente (`CP-U-10,11`; `CP-I-01,02`) | Pendiente (`P-02`, `P-06`, `P-12`) |
| **`4–5A`** | `RF-02` | Publicación, consulta y edición de convocatorias (`HU-1..4`) | Jesús | Pendiente | Pendiente (`CP-U-03,05,12..15`) | Pendiente (`P-03`, `P-08`) |
| **`4–5A`** | `RF-01` | Registro de postulantes y confidencialidad (`HU-1..3`) | Jesús | Pendiente | Pendiente (`CP-U-06,16,17`; `CP-I-09`) | Pendiente (`P-07`, `P-08`, `P-09`) |
| **`4–5A`** | `RF-03` | Carga/descarga mediada Firebase y envío a verificación (`HU-1..3`) | Jesús | Pendiente | Pendiente (`CP-U-18..20`; `CP-I-09,10`) | Pendiente (`P-07`, `P-09`) |
| **`4–5A`** | `RF-04` | Verificación automática síncrona de elegibilidad (`HU-1..3`) | Jesús | Pendiente | Pendiente (`CP-U-21..24`) | Pendiente (`P-07`, `P-09`) |
| **`4–5B`** | `RF-35` | Auditoría inmutable *append-only* (`HU-1..3`) | Ramsés | Aprobado (`openspec/changes/rf-35-auditoria-decisiones`) | Completado (`CP-U-51..53`, `CP-U-06` parcial, `CP-I-11` parcial, `CP-I-08` parcial RBAC) | Completado (`AuditTimeline` reutilizable + `P-14` `/direccion/auditoria`; `P-07` al integrar `RF-01`) |
| **`4–5B`** | `RF-06` | Comité evaluador y doble evaluación (`HU-1..4`) | Ramsés | Pendiente | Pendiente (`CP-U-25..27`) | Pendiente (`P-04`) |
| **`4–5B`** | `RF-07` | Rúbrica configurable 100 % e inmutabilidad (`HU-1..5`) | Ramsés | Pendiente | Pendiente (`CP-U-03,28..30`; `CP-I-08`) | Pendiente (`P-05`) |
| **`4–5B`** | `RF-08` | Expediente, descarga Firebase y calificación (`HU-1..3`) | Ramsés | Pendiente | Pendiente (`CP-U-31,32`; `CP-I-04,09`) | Pendiente (`P-11`) |
| **`4–5B`** | `RF-09` | Consolidación `0–100` y ranking con corte (`HU-1..2`) | Ramsés | Pendiente | Pendiente (`CP-U-33..35`) | Pendiente (`P-06`) |
| **`4–5B`** | `RF-15` | Carta de otorgamiento, correo post-commit y rechazos (`HU-1..4`) | Jesús | Pendiente | Pendiente (`CP-U-36..38`; `CP-I-12`) | Pendiente (`P-06`, `P-10`) |
| **`4–5B`** | `RF-16` | Aceptación (`Activa`), rechazo y vencimiento idempotente (`HU-1..3`) | Jesús | Pendiente | Pendiente (`CP-U-39..42,50`; `CP-I-03`) | Pendiente (`P-06`, `P-10`) |
| **`4–5C`** | `RF-19` | Calendario mensual de desembolsos (`HU-1..3`) | Ramsés | Pendiente | Pendiente (`CP-U-43,44`) | Pendiente (`P-10`, `P-13`) |
| **`4–5C`** | `RF-20` | Desembolsos con OTP, concurrencia `xmin` e incidencias (`HU-1..4`) | Ramsés | Pendiente | Pendiente (`CP-U-45..49`; `CP-I-04,12`) | Pendiente (`P-13`) |

---

## 4. Cierre E2E — Rama `test/e2e-flujo-completo` (Tras Completar los 15 RF)

> **Compuerta de cierre final (Fase 6):** `openspec validate --all --strict`, `dotnet test` con **66/66 casos en verde** (`CP-U-01..53` + `CP-I-01..12` + `CP-E2E-01`, densidad de fallas `0.000`), `cd web && npm run lint`, `cd web && npm run build` y ensayo manual exitoso de la Demo E2E.

- [ ] **`CP-E2E-01` (Automatizada en `dotnet test`):** implementar `tests/Ascenso.Integration.Tests/E2E/FlujoCompletoNivelAE2ETests.cs` (`xUnit` + `WebApplicationFactory<Program>` sobre `ascenso_test` + *seeds* `RF-13/14/37/38`) encadenando las 6 etapas HTTP `/api/v1/*` del Nivel A (programa/saldos/convocatoria → 2 postulantes + Firebase + elegibilidad/`NoElegible` → comité/rúbrica/doble evaluación/ranking → otorgamiento/aceptación → calendario mensual/OTP/desembolso sin doble descuento → auditoría inmutable `RF-35` como Dirección).
- [ ] **Demo E2E manual en navegador:** ensayo completo sobre Docker Compose (PostgreSQL + Firebase Emulator + Mailpit + API + `web/`), capturas finales y promoción de `Pruebas_ASCENSO_Nivel_A.md` a **v2.0** con reporte `dotnet test --verbosity normal`.

---

## 5. Contratos y Capacidades Ya Implementadas

- **Endpoints `/api/v1/*` implementados (5):**
  - `GET /api/v1/health` (anónimo; estado de BD y hora UTC / `America/Caracas`)
  - `POST /api/v1/auth/login` (anónimo; JWT Bearer sin 2FA sobre cuentas semilla `RF-37`)
  - `GET /api/v1/auth/me` (JWT; perfil autenticado)
  - `GET /api/v1/catalogos/semilla` (JWT; solo lectura de `RF-13/14/38` y evaluadores `RF-37` solo para Coordinador)
  - `GET /api/v1/postulaciones/{id}/auditoria` (JWT; `CoordinadorDePrograma` y `DireccionFundacion`; historial cronológico inmutable `RF-35`, sin `POST`/`PUT`/`PATCH`/`DELETE`)
  - El resto de endpoints queda pendiente de cada RF.
- **Migraciones EF Core aplicadas (2):**
  - `20261230204920_InitialSeedCatalogs` (tablas `donantes`, `periodos_academicos`, `universidades_aliadas`, `usuarios`, `carreras_elegibles`; `CHECK`s, índice único `ux_periodos_academicos_codigo` e índice funcional `ux_usuarios_correo_lower` en SQL explícito con `Down()`). Los *seeds* `RF-13/14/37/38` los carga `DatabaseSeeder` idempotente (GUID fijos); no hay migración de datos.
  - `20261231024734_AddRegistrosAuditoria` (tabla `registros_auditoria` con `CHECK`s Nivel A, FKs a `usuarios`/`periodos_academicos`, `postulacion_id`/`beca_id` como `uuid` indexados sin FK física temporal en desarrollo paralelo, y trigger SQL `trg_registros_auditoria_append_only` `BEFORE UPDATE OR DELETE` con `P0001` compatible con `TRUNCATE` en `ascenso_test`, con reversión en `Down()`).
- **Cambios OpenSpec activos (`openspec/changes/`):** `rf-35-auditoria-decisiones` (validado en modo `--strict`, implementado, verificado manualmente en Swagger/navegador y auditado en `feat/rf-35-auditoria-decisiones`; listo para PR hacia `main` y archivo).
- **Cambios OpenSpec archivados (`openspec/changes/archive/`):** *Ninguno aún.*
- **Progreso del catálogo de pruebas (`Pruebas_ASCENSO_Nivel_A.md`):** `4/53` `CP-U-*` completos (`CP-U-01`, `CP-U-51`, `CP-U-52`, `CP-U-53`) + `CP-U-06` parcial (`JustificacionDecision`) · `1/12` `CP-I-*` completos (`CP-I-07` por HTTP real) + `CP-I-11` parcial (rollback `IUnitOfWork`, trigger *append-only* `P0001` y RBAC `403` completos; falta extensión sobre `/otorgar` al integrar `RF-15`) + `CP-I-08` parcial (401/403 RBAC verificado en `RF-35`) · `0/1` `CP-E2E-01` (`5/66` completos). Suite actual: `dotnet test` **58/58** en verde (36 `Ascenso.Domain.Tests` + 22 `Ascenso.Integration.Tests` contra `ascenso_test`).

---

## 6. Decisiones Recientes Cerradas (Bitácora del Arnés)
- **30/12/2026 (`chore/setup-arnes`):** Se adopta `GUI_ASCENSO_Nivel_A.md` (Azul `#1C4587`, `RoleLayout` sidebar, `shadcn/ui`, 14 pantallas en `web/`) como única fuente de verdad UI; se consolida `AGENTS.md` incorporando las lecciones validadas de `beca-express-demo`.
- **30/12/2026 (`chore/setup-arnes` — actualización definitiva de pruebas):** Se incorpora `docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md` (`PTP-ASCENSO-NA-2026-001` v1.0, **66 casos**: `CP-U-01..53`, `CP-I-01..12` y `CP-E2E-01`) como fuente oficial de pruebas. Se fija definitivamente el enfoque de **pruebas junto al código en cada RF** (`CP-U-*` y `CP-I-*` con `dotnet test` 100 % verde contra `ascenso_test` en cada PR `feat/rf-XX-*`), reservando únicamente el cierre E2E (`CP-E2E-01` + Demo E2E manual) para la rama final `test/e2e-flujo-completo` al completar los 15 RF.
- **30/12/2026 (`chore/setup-base` — cierre):** Rama completada: infraestructura Docker, solución `.NET 8` (`dotnet test` 9/9 en verde) y scaffolding `web/` (`layout.tsx`, `globals.css` con tokens GUI, `page.tsx`, `login/page.tsx` P-01 sin 2FA, `apiClient.ts` con `ProblemDetails` RFC 7807, `AuthContext`, `RoleLayout` con sidebar por rol y componentes base `Button`/`Input`/`Card`/`AlertBanner`). Sin elementos del Nivel B. Pendiente: commit, auditoría y PR.
- **30/12/2026 (`chore/setup-base` — auditoría y correcciones):** Auditoría independiente (veredicto: aprobado con observaciones, 0 críticos) y aplicación de M1–M6 + menores en la misma rama, sin tocar migraciones existentes ni crear cambio OpenSpec retroactivo (M2 registrado como excepción de *scaffolding* base). Decisiones: los secretos de desarrollo viven solo en `.env` (copiar de `.env.example`); las pruebas de integración usan `[Collection("Integration")]` con una única `AscensoApiFactory`, `TRUNCATE` derivado del modelo EF y guardas `_test` + host local; el login ya no muestra el periodo porque `/catalogos/semilla` requiere JWT. Pendiente: commit y PR hacia `main`.
- **31/12/2026 (`feat/rf-35-auditoria-decisiones` — cierre y auditoría):** Cambio OpenSpec `openspec/changes/rf-35-auditoria-decisiones/` aprobado, implementado, verificado manualmente en Swagger/navegador (`P-14`) y auditado (`prompts/auditar-pr.md`, `0 Críticos`, correcciones `M1`, `M2` y `m1`–`m4` aplicadas): `RegistroAuditoria` (inmutable `{ get; private init; }`, guarda defensiva contra estados Nivel B), `JustificacionDecision` (`VALIDACION_ENTRADA` si excede 2000 chars), enums Nivel A, `IRegistroAuditoriaRepository` *append-only*, `GetHistorialAuditoriaQuery`, `AuditoriaController` (`GET /api/v1/postulaciones/{id}/auditoria`), migración `AddRegistrosAuditoria` con trigger `BEFORE UPDATE OR DELETE` (`P0001`, compatible con `TRUNCATE` en `ascenso_test`) y sin FKs físicas aún a `postulaciones`/`becas`, componente reutilizable `AuditTimeline` y pantalla `P-14` (`/direccion/auditoria` con `AbortController`). Compuertas en verde: `openspec validate --all --strict`, `dotnet build`, `dotnet test` 58/58 contra `ascenso_test`, `npm run lint` y `npm run build`. Pendiente: commit final y PR hacia `main`.
