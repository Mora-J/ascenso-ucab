# Contexto del Proyecto — ASCENSO (Nivel A · OpenSpec)

## 1. Propósito y Alcance Oficial
**ASCENSO** es la Plataforma de Becas y Ayudas Estudiantiles de la Fundación Ascenso (UCAB, *Desarrollo de Software*). Este repositorio implementa estrictamente el **Nivel A** para un equipo de **2 integrantes** (**Jesús Mora** y **Ramsés González**): **15 Requerimientos Funcionales** (`RF-11`, `RF-12`, `RF-02`, `RF-01`, `RF-03`, `RF-04`, `RF-06`, `RF-07`, `RF-08`, `RF-09`, `RF-15`, `RF-16`, `RF-19`, `RF-20`, `RF-35`), **50 Historias de Usuario**, **8 agregados DDD** y **14 pantallas mínimas**.

## 2. Fuentes Únicas de Verdad (Orden de Precedencia)
1. `AGENTS.md` (reglas del arnés y lecciones operativas)
2. `docs/historias_usuario/historias_de_usuario_consolidadas_ascenso.md` (50 HU / Gherkin)
3. `docs/analisis_y_diseno/ERS_ASCENSO_Nivel_A.md` (reglas transversales, parámetros cerrados, 20 RNF)
4. `docs/analisis_y_diseno/Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` (8 agregados, 13 VO, 10 enums, 5 servicios, 2 eventos)
5. `docs/analisis_y_diseno/DAS_ASCENSO_Nivel_A.md` (Clean/Hexagonal `.NET 8`, 8 ADRs, DER PostgreSQL `xmin`, API REST JWT)
6. `docs/analisis_y_diseno/GUI_ASCENSO_Nivel_A.md` (única fuente de verdad UI: Azul `#1C4587`, `RoleLayout` sidebar, `shadcn/ui`, 14 pantallas en `web/`)
7. `docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md` (Plan y Especificación de Casos de Prueba `PTP-ASCENSO-NA-2026-001` v1.0: **66 casos** — `CP-U-01..53`, `CP-I-01..12` y `CP-E2E-01` — sobre `ascenso_test`)
8. `docs/architecture/hexagonal-conventions.md`, `docs/contracts/error-codes.md`, `docs/contracts/catalogo-eventos.md`, `docs/git-workflow.md`

*(Los documentos anteriores prevalecen sobre cualquier mención heredada en `docs/contexto/contexto_del_proyecto_ascenso_para_agente_ia.md`.)*

## 3. Stack Tecnológico Cerrado
- **Backend / Dominio / Pruebas:** C# / `.NET 8 LTS` (Monolito Modular Clean/Hexagonal + DDD + MediatR + FluentValidation), `EF Core 8 (Npgsql)`, `xUnit`.
- **Persistencia:** PostgreSQL 16 (Docker local, puerto `5432`) con concurrencia optimista `xmin` (`VersionConcurrencia` + `IsRowVersion()`) y BD dedicada `*_test` (`ascenso_test`) para `Ascenso.Integration.Tests`.
- **Puertos Externos:** Firebase Storage Emulator (`:9199`, descarga mediada por backend + limpieza compensatoria), Mailpit (`SMTP :1025` / Web UI `:8025`, correo post-commit no bloqueante en `RF-15` y canal OTP en `RF-20`).
- **Autenticación:** `JWT Bearer` simple (`POST /api/v1/auth/login`) sobre cuentas semilla `RF-37` (sin 2FA).
- **Frontend (`web/`):** React 18+ / Next.js (App Router, TypeScript) + Tailwind CSS + `shadcn/ui` como cliente delgado.
- **Convenciones de formato:** Moneda USD (`$`, 2 decimales, `numeric(18,2)` con tope de validación `999_999_999_999.99m`); fechas almacenadas en `UTC` (`timestamptz`) y mostradas en `America/Caracas (UTC-4)`.
- **Git:** Rama base protegida **`main`**; ramas cortas `chore/...` y `feat/rf-XX-...`.

## 4. Reglas Obligatorias para Redactar Cambios OpenSpec
Todo cambio en `openspec/changes/<nombre-del-cambio>/` debe incluir `proposal.md`, `specs/<capacidad>/spec.md`, `design.md` y `tasks.md`, pasar **`openspec validate --strict`** y **detenerse para aprobación humana** antes de codificar:

1. **Separación sin ambigüedad de códigos HTTP (`ProblemDetails` RFC 7807):**
   - `400 Bad Request`: validaciones de formato/entrada, incluyendo límites superiores acordes a `numeric(18,2)` (`<= 999_999_999_999.99m`), escala `0–20`, tamaño `<= 5 MB`, etc.
   - `401 Unauthorized`: sin JWT válido o credenciales inválidas.
   - `403 Forbidden`: rol no autorizado, titularidad ajena o datos socioeconómicos restringidos.
   - `404 Not Found`: recurso inexistente.
   - `409 Conflict`: exclusivamente conflictos de unicidad (incluyendo `PostgresException 23505`) y concurrencia optimista (`xmin`).
   - `422 Unprocessable Entity`: violaciones de reglas de negocio e invariantes de dominio.
   - `500 Internal Server Error`: respuesta genérica segura sin exponer errores crudos de PostgreSQL.
2. **Un escenario Gherkin por camino:** cada caso feliz, borde o error lleva su propio `#### Scenario:` con `GIVEN / WHEN / THEN`; **PROHIBIDO** combinar dos caminos o códigos de estado distintos con `"o"` en un mismo escenario.
3. **Sección explícita `Non-Goals` obligatoria:** todo `design.md` debe listar explícitamente qué queda fuera del cambio, respetando los recortes globales del Nivel A.
4. **Criterios verificables en `tasks.md` (pruebas junto al código + cierre E2E):**
   - **Cambios por RF (`openspec/changes/rf-XX-.../tasks.md`):** cada `tasks.md` debe cubrir `Domain` puro (`IClock`), `Application` (validadores con topes `numeric(18,2)` y handlers), migraciones SQL explícitas (`ValueGeneratedNever()`, `LOWER(...)`, `CHECK`, `xmin`), endpoints `Api` (`ProblemDetails`), frontend cliente delgado `web/` con retención de formularios, y **obligatoriamente la implementación y verificación en verde de los casos `CP-U-*` y `CP-I-*` trazados al RF en `docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md`**, cerrando con `openspec validate --all --strict`, `dotnet test` al 100 % contra `ascenso_test`, `cd web && npm run lint`, `cd web && npm run build` y verificación manual.
   - **Cambio de cierre E2E (tras completar los 15 RF — rama `test/e2e-flujo-completo`):** implementar `CP-E2E-01` (`tests/Ascenso.Integration.Tests/E2E/FlujoCompletoNivelAE2ETests.cs`) recorriendo las 6 etapas HTTP `/api/v1/*` del Nivel A en `ascenso_test` dentro de `dotnet test` (**66/66 casos en verde**, densidad de fallas `0.000`), más el ensayo manual en navegador de la Demo E2E.

## 5. Recortes Globales Obligatorios del Nivel A (`Non-Goals` Permanentes)
Quedan estrictamente fuera de alcance en todas las especificaciones OpenSpec del proyecto:
- **Sin 2FA** al iniciar sesión (login simple sobre cuentas semilla `RF-37`).
- **Sin SignalR** ni actualizaciones en tiempo real entre usuarios.
- **Sin tareas masivas en segundo plano** (sin Hangfire, RabbitMQ ni MassTransit).
- **OTP únicamente al confirmar desembolsos (`RF-20`)** mediante puerto simulable (`IOtpDeliveryPort`).
- **Sin lista de espera** (`RF-10`, `RF-15`, `RF-16`).
- **Sin conflicto de interés ni excepciones de comité** (`RF-06`, `RF-39`).
- **Sin anulación manual de elegibilidad** (`RF-04`).
- **Sin gestión de visibilidad ni ocultamiento cruzado de puntuaciones entre evaluadores** (`RF-08`).
- **Sin marca de discrepancias grandes** en el ranking (`RF-09`).
- **Sin rechazo individual ni recarga posterior de documentos** (`RF-03`).
- **Sin aportes separados por donante ni condiciones/presupuesto de renovaciones** (`RF-11`, `RF-12`).
- **Solo calendario mensual** de desembolsos (`RF-19`).
- **Sin CRUD para `RF-13`, `RF-14`, `RF-37` y `RF-38`:** se cargan únicamente como datos semilla idempotentes.
- **Estados prohibidos:** `Retirada`, `Renovada`, `Suspendida`, `Revocada`, `Concluida`, `Anulada`, `Cancelada`.
