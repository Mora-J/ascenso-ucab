# Contexto Maestro del Proyecto — ASCENSO
> **Propósito de este documento:** Proveer a un agente de IA (Antigravity) todo el contexto funcional, técnico, arquitectónico, de entregables y de proceso del proyecto **ASCENSO** para trabajar con precisión bajo **Spec-Driven Development (OpenSpec)** sin introducir funcionalidades fuera de alcance ni romper acuerdos del equipo.

---

## 1. Identidad del Proyecto, Entorno Académico y Reglas Administrativas
- **Nombre del sistema:** ASCENSO — Plataforma de Becas y Ayudas Estudiantiles.
- **Cliente simulado:** Fundación Ascenso (administra 12 programas de becas activos, más de 800 becarios en 6 universidades aliadas, con un equipo de 9 personas que actualmente opera con hojas de cálculo y correo electrónico).
- **Contexto académico:** Proyecto semestral de la materia *Desarrollo de Software* (Escuela de Ingeniería Informática, UCAB — Prof. Bismarck Ponce).
- **Equipo de desarrollo:** Equipo reducido de **2 integrantes** (**Jesús Mora** y **Ramsés González**).
- **Alcance oficial:** **Nivel A (Equipos de 2 personas — 15 Requerimientos Funcionales)**, definido en `ASCENSO_Alcance_Minimo_Equipos_Reducidos_UCAB.docx`. Sustituye al catálogo completo de 40 RF del PRD y cubre un flujo completo de punta a punta: *configurar programa → publicar convocatoria → postular y cargar documentos → verificar elegibilidad → conformar comité, rúbrica, evaluar y rankear → otorgar y aceptar/rechazar beca → programar y confirmar desembolsos → auditar decisiones*.
- **Reglas administrativas del acuerdo (Nivel A):**
  - El alcance del Nivel A equivale al **100 % de lo evaluado** (con los mismos criterios de calidad del curso, aplicados a estos 15 RF).
  - **Confirmación formal del nivel y stack (obligatorio):** El equipo debe confirmar formalmente el Nivel A ante el profesor, reportando los integrantes actuales y los requerimientos/avances ya construidos. Como `ASCENSO_Alcance_Minimo_Equipos_Reducidos_UCAB.docx` indica textualmente *"Todo el código es en C#"*, en esa misma confirmación conviene dejar validado el visto bueno expreso del profesor al frontend desacoplado en React + Next.js (manteniendo 100 % del dominio, puertos/adaptadores, casos de uso y pruebas unitarias en C#).
  - Todo lo construido por encima del Nivel A cuenta como extra (no obligatorio).

### Mapa de Archivos del Repositorio
| Archivo | Descripción |
| :--- | :--- |
| `README.md` | Portada del repositorio `ascenso-ucab` con índice navegable de entregables. |
| `ROADMAP_ASCENSO_Nivel_A.md` | Roadmap maestro del proyecto con avance real (hecho vs. pendiente), entregables oficiales, reparto de equipo y riesgos hasta el `07/01/2027`. |
| `docs/contexto/PRD_ASCENSO_UCAB_DesarrolloSoftware.docx` | PRD original completo del cliente (40 RF, referencia de negocio y RNF). |
| `docs/contexto/ASCENSO_Alcance_Minimo_Equipos_Reducidos_UCAB.docx` | Acuerdo oficial del Nivel A (15 RF, recortes, restricciones y entregables mínimos). |
| `docs/contexto/contexto_del_proyecto_ascenso_para_agente_ia.md` | Este documento maestro de contexto para el agente IA. |
| `docs/historias_usuario/historias_de_usuario_consolidadas_ascenso.md` (`docs/docx/*.docx`) | **Catálogo consolidado unificado (Anexo A del ERS):** 15 RF, **50 HU** (186 pts Fibonacci) ordenadas de punta a punta. |
| `docs/historias_usuario/historias_de_usuario_ascenso.md` (`docs/docx/*.docx`) | Módulo individual (parte 1): 8 RF, **26 HU** redactadas y auditadas (98 pts Fibonacci). |
| `docs/historias_usuario/historias_de_usuario_ramses.md` (`docs/docx/*.docx`) | Módulo individual (parte 2): 7 RF, **24 HU** alineadas a IDs de HU, contabilidad y auditoría (88 pts Fibonacci). |
| `docs/analisis_y_diseno/ERS_ASCENSO_Nivel_A.md` (`docs/docx/ERS_ASCENSO_Nivel_A.docx`) | **ERS v1.0 completo (06/12/2026):** alcance Nivel A, marco de trabajo (`01/12/2026 → 07/01/2027`), matriz de 50 HU, 20 RNF (ISO/IEC 25010:2023) y parámetros de dominio cerrados. |
| `docs/analisis_y_diseno/Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` (`docs/docx/Modelo_Dominio_DDD_ASCENSO_Nivel_A.docx`) | **Modelo de Dominio DDD v1.0 (08/12/2026):** 8 agregados (`VersionConcurrencia` en `ProgramaDeBeca`, `Beca`, `Postulacion`), 13 *value objects*, 10 enums, 5 servicios de dominio, 2 eventos activos de dueño único, fórmula normalizada `0–100` y matriz de pruebas unitarias. |
| `docs/analisis_y_diseno/DAS_ASCENSO_Nivel_A.md` (`docs/docx/DAS_ASCENSO_Nivel_A.docx`) | **DAS v1.0 completo (10/12/2026):** 8 ADRs cerrados (`xmin`, `.NET 8 LTS + EF Core 8 + xUnit`, `JWT Bearer`, `Mailpit`, descarga mediada Firebase, AOP MediatR + `ProblemDetails`), diagramas C4 (Niveles 1–3), DER PostgreSQL 16 + *seeds*, Contrato API REST (15 RF) y arquitectura Next.js (14 pantallas). |
| `docs/plantillas/plantilla_ers_ascenso.md` y `docs/plantillas/plantilla_das_ascenso.md` | Plantillas reutilizables de ERS y DAS del equipo. |
| `docs/plantillas/Guia para separar Requerimientos en HU.pdf` y `Plantilla para redactar historias de usuario.pdf` | Guía y plantilla internas del equipo para desglose (*slicing*) e INVEST. |

---

## 2. Entregables Mínimos Oficiales Evaluados (Nivel A)
Según el documento oficial `ASCENSO_Alcance_Minimo_Equipos_Reducidos_UCAB.docx`, los **6 entregables mínimos obligatorios** son:

1. **Historias de usuario de los 15 RF del Nivel A** *(completado: 50 HU = 26 del usuario + 24 de Ramsés)*.
2. **Modelo de dominio (DDD) de lo incluido:** agregados con sus raíces y fronteras transaccionales, entidades, *value objects*, servicios de dominio, eventos de dominio y máquina de estados del Nivel A.
3. **Arquitectura con Puertos y Adaptadores (Clean / Hexagonal)** para todos los servicios externos exigidos: **Firebase**, **correo electrónico** y **envío de OTP**.
4. **Pruebas unitarias** de las reglas principales (invariantes) de cada agregado, utilizando *test doubles* para los puertos externos y prácticas de TDD/refactoring, más la demostración de **al menos un caso real de consistencia bajo concurrencia**.
5. **Kit de IA y OpenSpec:** **una especificación formal por cada uno de los 15 RF incluidos** (`proposal.md`, `specs/`, `design.md`, `tasks.md` siguiendo el flujo `explorar → proponer → implementar → validar → archivar`) junto con **reglas, agentes y skills** configuradas en el repositorio reflejando el dominio de ASCENSO.
6. **Demostración del recorrido completo (E2E):** flujo operativo de punta a punta en Nivel A, **desde la convocatoria hasta el desembolso** (incluyendo consulta de auditoría).

### Artefactos de soporte y coordinación (esbeltos, sin duplicar OpenSpec)
Para coordinar un equipo de 2 personas sin caer en cascada pesada ni repetir información que vivirá en OpenSpec:
- **ERS / SRS esbelto:** índice maestro con alcance Nivel A, glosario, matriz de trazabilidad `RF ↔ HU`, máquina de estados y RNF aplicables.
- **DAS ligero + Diagramas:** arquitectura Clean/Hexagonal, diagramas C4/capas e interfaces de puertos.
- **Esquema PostgreSQL + Script reproducible de Datos Semilla (`seeds`):** definición del modelo relacional, estrategia de concurrencia atómica y carga reproducible para `RF-13`, `RF-14`, `RF-37` y `RF-38`.
- **Wireframes rápidos de flujo + Contrato de API (OpenAPI/Swagger o documento ligero):** endpoints, DTOs, códigos de error y mecanismo de identificación del usuario/rol precargado entre Backend `.NET Core` y Frontend `Next.js`.
- **Plan de pruebas de concurrencia y guion de demostración E2E.**

---

## 3. Metodología, Ciclo de Vida y Ruta de Ejecución (Cascada Iterativa con Reducción de Riesgos)

> **Horizonte de entrega:** `01/12/2026 → 07/01/2027` (~5 semanas posteriores al acuerdo oficial del 30/11/2026). Por el plazo acotado y el alcance cerrado (50 HU auditadas sin ciclos), se adopta **Cascada Iterativa con Reducción de Riesgos** (recorrido lineal sin ceremonias de Sprint, con retrocesos controlados ante errores).

### Mapa de Fases, Artefactos y Estado
| Fase | Artefacto / Paso | Estado actual | Enfoque para equipo de 2 |
| :--- | :--- | :--- | :--- |
| **1. Inicio** | Confirmación formal del Nivel A ante el profesor | Pendiente verificar | Reportar integrantes actuales (2), alcance Nivel A (15 RF), avance y confirmar visto bueno explícito al frontend en React/Next.js con 100 % de dominio/pruebas en C#. |
| **2. Análisis** | PRD + **50 HU** consolidadas (`Anexo A`) | Completado y auditado | Catálogo único (`historias_de_usuario_consolidadas_ascenso.md`/`.docx`), 0 ciclos, 0 macros residuales, contabilidad de dos saldos y auditoría sincronizadas. |
| **2. Análisis** | **ERS v1.0** (`ERS_ASCENSO_Nivel_A.md`/`.docx`) | **Completado** | Alcance Nivel A, Cascada Iterativa, actores, glosario, RNT, máquina de estados, matriz de 50 HU, 20 RNF (ISO/IEC 25010) y parámetros de dominio cerrados. |
| **3. Diseño** | **Modelo de Dominio (DDD)** | **Completado** | `Modelo_Dominio_DDD_ASCENSO_Nivel_A.md`/`.docx` (8 agregados, 13 VO, 10 enums, 5 servicios, 2 eventos de dueño único, máquina de estados y matriz de pruebas unitarias). |
| **3. Diseño** | **DAS v1.0** + BD/Seeds + Contrato API + Catálogo UI | **Completado** | `DAS_ASCENSO_Nivel_A.md`/`.docx` (C4 Niveles 1–3, Clean/Hexagonal `.NET 8`, Puertos Externos e Internos, AOP MediatR, DER PostgreSQL + `xmin` + *seeds*, Contrato API JWT y 14 pantallas Next.js). |
| **4. Especificación IA** | Kit de IA y OpenSpec (15 RF) | Pendiente (Siguiente paso) | Configurar repositorio, `docker-compose.yml`, reglas/agentes/skills del Kit de IA y crear los 15 cambios OpenSpec (`proposal.md`, `specs/`, `design.md`, `tasks.md`) antes de codificar. |
| **5–6. Implementación, Pruebas y Demo E2E** | Código C# + Next.js + Unit Tests + Concurrencia + Demo | Pendiente | Ejecución lineal por etapas del flujo de negocio (`Etapas 1–2` → `Etapas 3–4` → `Etapa 5 + Concurrencia` → `Ensayo Demo E2E`) con retrocesos controlados hasta el **07/01/2027**. |

### Decisiones Operativas y de Dominio Cerradas (ERS v1.0 — Sección 7.2)
- **Moneda oficial única:** `USD ($)` con precisión fija a 2 decimales (`decimal(18,2)`).
- **Zona horaria y reloj oficial:** almacenamiento en `UTC`; evaluación y visualización en hora local institucional `America/Caracas` (`UTC-4`).
- **Unidad y fórmula de matrícula de referencia (`RF-14`):** por **periodo académico completo** de duración `D` meses:
  - **`total` (precedencia explícita):** si el programa define un monto referencial total, **prevalece ese tope**; en caso contrario, `100 % × matrícula de referencia` de la universidad/carrera del postulante (`RF-14`).
  - **`parcial`:** `(porcentaje / 100) × matrícula de referencia` (`RF-14`).
  - **`monto fijo`:** `monto mensual referencial × D`.
- **Acceso con usuarios precargados (`RF-37` sin 2FA):** **login simple (correo + contraseña)** contra las cuentas semilla precargadas con su rol (sin 2FA ni pantallas CRUD de internos).
- **Decisiones Arquitectónicas Cerradas (DAS v1.0 — Sección 4, ADRs):**
  - **Concurrencia (`ADR-02`):** **Optimistic Concurrency uniforme con columna `xmin` de PostgreSQL** (`IsRowVersion()` en EF Core 8) + `409 Conflict` (`ProblemDetails`) en `programas_beca`, `becas` y `postulaciones`.
  - **Stack exacto (`ADR-01`):** Backend/Dominio/Pruebas en **`.NET 8 LTS` + `EF Core 8 (Npgsql)` + `xUnit`**; Frontend en **React 18+ / Next.js (App Router + TypeScript)** con CORS explícito.
  - **Autenticación y sesión (`ADR-04`):** **JWT Bearer** (`POST /api/v1/auth/login` → `Authorization: Bearer <token>`) con políticas RBAC en backend.
  - **Correo local y OTP (`ADR-03`):** **Mailpit** en Docker Compose (`SMTP :1025` + bandeja web `:8025`) vía `MailKit` + *test doubles* en xUnit; descarga de documentos Firebase **mediada por backend (`DownloadStreamAsync`)** + limpieza compensatoria (*best-effort delete*) (`ADR-07`).
  - **Aspectos transversales / AOP (`ADR-08`):** `MediatR` (`LoggingBehavior → AuthorizationBehavior → ValidationBehavior → TransactionBehavior` sobre `IUnitOfWork`) + middleware global `ProblemDetails` (RFC 7807).

### Reglas Estrictas para el Agente IA
- **Spec-Driven Development (OpenSpec) obligatorio:** No generar código de implementación sin una especificación OpenSpec aprobada previamente para el RF correspondiente (`explorar → proponer → implementar → validar → archivar`). El *vibecoding* y las herramientas No-Code/Low-Code están prohibidos.
- **Respetar estrictamente el Nivel A:** Nunca implementar requerimientos excluidos, estados de Nivel B ni comodidades recortadas (filtros avanzados, exportaciones, vistas secundarias).
- **Evitar duplicación documental:** Mantener ERS y DAS concisos y estructurados como fuente directa de `specs/` y `design.md` en OpenSpec.
- **Toda la lógica de dominio en C#:** Las invariantes de negocio, agregados, puertos/adaptadores y pruebas unitarias residen exclusivamente en el backend `.NET Core (C#)`, nunca duplicadas ni delegadas al frontend.
- **No inventar reglas de negocio:** Si falta un detalle técnico o de negocio no documentado aquí, preguntar o marcarlo explícitamente antes de asumirlo.
- **Calidad de ingeniería:** Aplicar OO, SOLID, Clean/Hexagonal Architecture, DDD (agregados, entidades, *value objects*, servicios de dominio, eventos), *test doubles*, TDD y refactoring.

---

## 4. Stack Tecnológico, Puertos/Adaptadores y Restricciones Técnicas

### Stack del Proyecto
- **Capa Transaccional / Dominio / Pruebas (Obligatorio en C#):** `.NET 8 LTS` (C#), `EF Core 8 (Npgsql)`, `MediatR` + `FluentValidation`, `xUnit`.
- **Capa Web (Frontend):** React + Next.js (App Router, TypeScript) *(arquitectura desacoplada frontend/backend acordada: 100 % del dominio, puertos/adaptadores, casos de uso y pruebas unitarias residen en C# / .NET 8)*.
- **Base de Datos e Infraestructura Local (Docker Compose):** PostgreSQL 16, Firebase Storage Emulator (`:9199`), Mailpit (`SMTP :1025` / Web UI `:8025`).
- **Flujo asistido por IA:** OpenSpec + Kit de IA del repositorio (reglas, agentes y skills).

### Herramientas Recomendadas por la Cátedra (Uso opcional / solo si aporta valor real)
- RabbitMQ, MassTransit, Hangfire, SignalR, Keycloak / Active Directory / LDAP.
- *Importante:* En el **Nivel A**, varias capacidades que motivarían estas herramientas están **exentas** (ver tabla abajo). No sobre-ingenierizar agregando infraestructura innecesaria.

### Puertos y Adaptadores Obligatorios + Restricciones Técnicas (Nivel A)
| Componente / Restricción | Exigencia en Nivel A | Implementación acordada |
| :--- | :--- | :--- |
| **Puerto de Almacenamiento — Firebase (`RF-03`)** | **OBLIGATORIO** | Puerto (ej. `IDocumentStoragePort`) + Adaptador Firebase Storage (se acepta el emulador de Firebase). Sin almacenamientos paralelos. |
| **Puerto de Correo Electrónico** | **OBLIGATORIO** *(exigido en Entregables Mínimos Nivel A, pág. 6)* | Puerto (ej. `IEmailNotificationPort`) + Adaptador simulado (log/consola o SMTP de prueba como MailHog/Papercut). Se usa para despachar el OTP o notificar la carta de otorgamiento (`RF-15`) sin reimplementar `RF-29`. **Regla transaccional en `RF-15-HU-1`:** la notificación por correo debe ser **post-commit / no bloqueante** (un fallo del adaptador de correo registra advertencia pero **NO** revierte el otorgamiento ni su auditoría; a diferencia de `RF-35-HU-1`, cuya falla **SÍ** revierte la transacción atómica). |
| **Puerto de Envío de OTP (`RF-20`)** | **OBLIGATORIO** solo al confirmar desembolsos | Puerto (ej. `IOtpDeliveryPort`) + Adaptador simulado (puede apoyarse en el puerto de correo). Exige validación de código vigente de un solo uso antes de pasar a `"Pagado"`. |
| **Consistencia bajo concurrencia** | **OBLIGATORIO** demostrar al menos un caso real | Definir en Ciclo 0/DAS una **única** estrategia en PostgreSQL sobre `ProgramaDeBeca` (*optimistic concurrency* con token de versión o bloqueo pesimista `SELECT ... FOR UPDATE` en transacción) cubriendo `RF-12-HU-3` (otorgamiento) y/o `RF-20-HU-2` (desembolso). |
| **Verificación en dos pasos (2FA) al iniciar sesión** | **EXENTO** en Nivel A | No implementar. Usar usuarios precargados de `RF-37` con mecanismo simple acordado en el Contrato de API. |
| **Actualizaciones en tiempo real (ej. SignalR)** | **EXENTO** en Nivel A | No implementar. |
| **Procesamiento en segundo plano de tareas masivas** | **EXENTO** en Nivel A | No implementar. Elegibilidad (`RF-04`) es síncrona; vencimiento (`RF-15`/`RF-16`) es determinista contra fecha/hora oficial del servidor. |

### Requerimientos No Funcionales Aplicables al Nivel A (del PRD)
- **Confidencialidad:** datos socioeconómicos (`RF-01`: ingreso y composición familiar) visibles únicamente para el postulante titular y roles autorizados para evaluar/decidir.
- **Trazabilidad inmutable:** toda decisión relevante queda registrada en `RF-35` (*append-only*, sin edición ni borrado silencioso).
- **Consistencia bajo concurrencia:** operaciones simultáneas sobre presupuesto/cupos no pueden generar saldos negativos ni datos contradictorios.
- **Protección de datos personales, disponibilidad y accesibilidad básica** en flujos de postulación y evaluación.

### Fuera de Alcance del Proyecto Completo (Prohibido implementar)
- Procesamiento de pagos bancarios en línea (los desembolsos solo se registran).
- Portal de autoservicio para donantes.
- Integración automática en tiempo real con sistemas académicos de universidades.
- Aplicación móvil nativa.

---

## 5. Glosario de Negocio, Actores y Datos Semilla (Nivel A)

### Actores Activos
- **Postulante:** Estudiante que aplica a un `Programa de beca`.
- **Becario/a:** Postulante aprobado con una beca en estado `"Activa"`.
- **Coordinador de programa:** Configura programas, publica convocatorias, conforma comités, define rúbricas, revisa rankings y emite cartas de otorgamiento/rechazos.
- **Miembro del comité evaluador:** Revisa expedientes asignados y registra puntuaciones y comentarios.
- **Administrador financiero:** Programa calendarios mensuales de desembolsos y registra/confirma pagos (con OTP) o incidencias bancarias.
- **Dirección de la Fundación:** Supervisa y consulta el historial de auditoría de decisiones (`RF-35-HU-2` / `RF-35-HU-3`).

### Datos Semilla (Script reproducible obligatorio — NO construir pantallas CRUD)
Los siguientes requerimientos están excluidos del Nivel A y se precargan mediante un **script reproducible de *seed data*** en PostgreSQL:
- **`RF-13`:** Lista de donantes (ej. al menos 2–3 patrocinadores precargados).
- **`RF-14`:** Universidades aliadas y carreras elegibles **con su matrícula de referencia** (necesaria para calcular cortes presupuestarios de cobertura `total` y `parcial` en `RF-11`/`RF-09`). *Decisión por confirmar en Ciclo 0:* definir la unidad de la matrícula de referencia (se recomienda **por periodo académico completo** de duración `D` meses) y fijar la fórmula única de costo referencial por becario según cobertura (`total`: `100 % × matrícula del periodo` o monto referencial total; `parcial`: `porcentaje × matrícula del periodo`; `monto fijo`: `monto mensual referencial × duración en meses`) para garantizar consistencia entre `RF-09-HU-2`, `RF-15-HU-1` y `RF-19-HU-1`.
- **`RF-37`:** Usuarios internos y externos con su rol precargado (mínimos para soportar doble evaluación, postulaciones paralelas, aislamiento de privacidad y concurrencia de `RF-12-HU-3` y `RF-20-HU-2`):
  - **2+ Coordinadores de programa** (necesarios para probar otorgamientos concurrentes en `RF-12-HU-3`).
  - **2+ Administradores financieros** (necesarios para probar desembolsos concurrentes en `RF-20-HU-2`).
  - **2+ Evaluadores distintos** (necesarios para doble evaluación en `RF-06-HU-2`).
  - **1 Dirección de la Fundación** (auditoría `RF-35-HU-2`/`HU-3`).
  - **2+ Postulantes** (para probar postulaciones paralelas, aislamiento de privacidad y múltiples candidatos en ranking).
- **`RF-38`:** Periodo académico actual vigente.

---

## 6. Máquina de Estados Válida (Estricta para Nivel A)

### Postulación (transiciones explícitas permitidas)
- `Recibida → En verificación` (`RF-03-HU-2`, al completar 100 % de documentos obligatorios).
- `En verificación → No elegible` (`RF-04-HU-2`, **terminal**).
- `En verificación → En evaluación` (`RF-06-HU-2`, solo si aprobó verificación automática de elegibilidad).
- `En evaluación → Otorgada` (`RF-15-HU-1`).
- `En evaluación → Rechazada` (`RF-15-HU-4`, **terminal**).
- `Otorgada → Rechazada` (`RF-16-HU-2` por rechazo formal del postulante o `RF-16-HU-3` por vencimiento automático, **terminal**).
- *(En `RF-16-HU-1`, al aceptar la oferta, la Postulación permanece en `Otorgada` y la Beca pasa de `Otorgada → Activa`.)*
- **Regla transversal:** Prohibido saltarse etapas (ej. no puede pasar de `Recibida` a `Otorgada` sin evaluación).
- **Estados PROHIBIDOS en Nivel A:** `Retirada`, `Renovada`.

### Beca y Oferta de Otorgamiento (diseño recomendado para C#)
- **`EstadoBeca` (estrictamente Nivel A):** `Otorgada → Activa`.
- **Estados PROHIBIDOS en `EstadoBeca` en Nivel A:** `Suspendida`, `Revocada`, `Concluida`, `Renovada` *(y no inventar enums como `Anulada` o `Cancelada` en `EstadoBeca`)*.
- **Modelado de la oferta "anulada / cerrada sin activar" (`RF-16-HU-2` / `RF-16-HU-3`):** el estado `{ Vigente, Aceptada, Rechazada, Vencida }` vive en la entidad **`OfertaOtorgamiento` / `CartaOtorgamiento`**. Cuando una oferta pasa a `Rechazada` o `Vencida`, la `Postulación` pasa a `Rechazada` y **`EstadoBeca` no sale de los estados válidos del Nivel A** (la oferta queda cerrada sin activar).
- **Regla crítica de consulta presupuestaria y de cupo:** El cálculo de `PresupuestoComprometido` y `CupoOcupado` **excluye** toda beca en `Otorgada` cuya oferta asociada ya esté `Rechazada` o `Vencida` (contabilizando únicamente becas `Activa` y becas `Otorgada` con oferta `Vigente`).

---

## 7. Alcance Funcional: Los 15 RF del Nivel A (50 HU) y Reparto del Equipo

### A. Módulo del Usuario (8 RF — 26 Historias de Usuario redactadas y auditadas)
1. **`RF-11` — Registro y configuración de programas de becas** (`RF-11-HU-1` a `HU-3`)
   - *Incluye:* Nombre único por periodo, donante(s) (`RF-13`), presupuesto total (`> 0`), tipo de cobertura (`total`, `parcial`, `monto fijo`) con parámetro referencial, cupo (`> 0`), universidades/carreras elegibles (`RF-14`) y duración en meses. Invariante: el total otorgado nunca supera el presupuesto.
   - *Recortado:* Aportes individuales separados por donante; condiciones de renovación.
2. **`RF-12` — Gestión de presupuesto y disponibilidad de cupos** (`RF-12-HU-1` a `HU-3`)
   - *Incluye:* Consulta en cualquier momento de presupuesto y cupos disponibles; validación obligatoria antes de otorgar; consistencia atómica bajo concurrencia.
   - *Recortado:* Presupuesto comprometido en renovaciones pendientes.
3. **`RF-02` — Publicación de convocatorias** (`RF-02-HU-1` a `HU-4`)
   - *Incluye:* Ciclo único por programa/periodo con 4 marcas temporales (`apertura < cierre postulación < inicio evaluación < cierre evaluación`), documentos obligatorios, cupo y 1 criterio adicional configurable (promedio mínimo en escala 0–20). Bloqueo fuera de ventana.
   - *Recortado:* Múltiples criterios adicionales simultáneos.
4. **`RF-01` — Registro de postulantes** (`RF-01-HU-1` a `HU-3`)
   - *Incluye:* 7 campos mínimos (`identificación`, `contacto` [correo + teléfono], `universidad`, `carrera`, `periodo académico actual`, `ingreso familiar declarado`, `composición familiar` [entero `> 0`]), estatus de matrícula/admisión y promedio (0–20). Validación de universidad aliada (`RF-14`) y bloqueo si ya posee beca `"Activa"` en el periodo. Confidencialidad de datos socioeconómicos.
   - *Recortado:* Acumulación de becas; módulo de historial (`RF-18`).
5. **`RF-03` — Carga de documentos de soporte** (`RF-03-HU-1` a `HU-3`)
   - *Incluye:* Carga en Firebase (Puerto/Adaptador) de archivos `PDF`/`JPG`/`PNG` de hasta 5 MB; reemplazo voluntario solo en `"Recibida"` con ciclo abierto; transición a `"En verificación"` solo con 100 % de documentos obligatorios.
   - *Recortado:* Rechazo administrativo individual de documento con recarga posterior.
6. **`RF-04` — Verificación automática de elegibilidad básica** (`RF-04-HU-1` a `HU-3`)
   - *Incluye:* Disparo inmediato y síncrono al entrar en `"En verificación"`. Evalúa universidad/carrera del programa, 100 % documentos, promedio mínimo y revalidación de no beca activa. Si falla, pasa a `"No elegible"` con motivo visible para el postulante. Si aprueba, queda en `"En verificación"` habilitada para que `RF-06-HU-2` la pase a `"En evaluación"`.
   - *Recortado:* Anulación manual por el coordinador.
7. **`RF-15` — Emisión de carta de otorgamiento** (`RF-15-HU-1` a `HU-4`)
   - *Incluye:* Oferta formal estructurada e inmutable (sin PDF obligatorio en Firebase) con monto, duración, condiciones de permanencia, fecha límite y justificación obligatoria (`RF-35-HU-1`). Vencimiento determinista por fecha/hora oficial. Rechazo con justificación de evaluados no seleccionados (`En evaluación → Rechazada`).
   - *Recortado:* Lista de espera.
8. **`RF-16` — Aceptación o rechazo formal de la beca** (`RF-16-HU-1` a `HU-3`)
   - *Incluye:* Aceptar convierte en `Becario/a` y pasa beca de `"Otorgada"` a `"Activa"` (revalidando atómicamente no doble beca activa). Rechazar o vencer cierra la postulación en `"Rechazada"`, anula la oferta sin activar y libera cupo y presupuesto en `RF-12` de forma idempotente.
   - *Recortado:* Lista de espera.

### B. Módulo de Ramsés (7 RF — 24 Historias de Usuario ya redactadas)
- **`RF-06` (`HU-1` a `HU-4`):** Conformación de comité por programa y asignación de doble evaluación independiente (transita postulaciones elegibles a `"En evaluación"`). *Recortado: excepciones y conflicto de interés.*
- **`RF-07` (`HU-1` a `HU-5`):** Rúbrica configurable por programa (suma estricta de pesos `= 100 %`, inmutable al iniciar evaluación).
- **`RF-08` (`HU-1` a `HU-3`):** Visualización de expediente y documentos desde Firebase; registro de puntuaciones en rango y comentarios; validación de evaluación completa (valor `0` válido si está en rango). *Recortado en Nivel A: visibilidad entre evaluadores.*
- **`RF-09` (`HU-1` a `HU-2`):** Cálculo automático de puntuación consolidada al completar 100 % de evaluadores; ranking descendente con línea de corte por cupo y presupuesto. *Recortado en Nivel A: marca de diferencias grandes.*
- **`RF-19` (`HU-1` a `HU-3`):** Programación, consulta y modificación de calendario **mensual** de desembolsos sobre becas `"Activa"` (tope estricto `=` monto aprobado en oferta). *Recortado: otros tipos de calendario.*
- **`RF-20` (`HU-1` a `HU-4`):** Registro y confirmación de desembolsos con **OTP** (destinatario becario o universidad), validación presupuestaria bajo concurrencia, marcado y resolución de desembolsos fallidos/devueltos.
- **`RF-35` (`HU-1` a `HU-3`):** Auditoría inmutable (*append-only*, sin edición ni borrado) de decisiones (aprobación, rechazo, otorgamiento) con quién, cuándo y por qué.

---

## 8. Decisiones de Dominio, Contratos Cerrados y Alineaciones Pendientes con Ramsés

### Contratos de Dominio Cerrados (Fuente de Verdad)
1. **Modelo Contable Único sin Doble Descuento (`RF-11`, `RF-12`, `RF-15`, `RF-16`, `RF-20`):**
   - Invariante del agregado `ProgramaDeBeca`:
     $$\text{PresupuestoDesembolsado} \le \text{PresupuestoComprometido} \le \text{PresupuestoTotal}$$
   - **Presupuesto disponible para otorgar** $= \text{PresupuestoTotal} - \text{PresupuestoComprometido}$ (reservado en `RF-15`, liberado en `RF-16`, usado en `RF-09` y `RF-12`).
   - **Saldo pendiente por desembolsar** $= \text{PresupuestoTotal} - \text{PresupuestoDesembolsado}$ (actualizado en `RF-20` al confirmar o devolver pagos, **sin volver a descontar** del presupuesto disponible para otorgar).
   - **Doble tope validado en `RF-20-HU-2`:** al confirmar un desembolso por `monto`, deben cumplirse simultáneamente el **techo global del programa** (`PresupuestoDesembolsado + monto <= PresupuestoTotal`) y el **techo individual de la beca** (`DesembolsadoDelBecario + monto <= MontoOfertaAprobado`).
   - **Fórmula de costo referencial (`RF-11` / `RF-14` / `RF-09-HU-2`):** debe confirmarse en Ciclo 0 la unidad de la matrícula de referencia de `RF-14` (recomendado: por periodo académico completo) y la fórmula unificada por cobertura (`total`, `parcial` × porcentaje, `monto fijo` mensual × duración en meses) para evitar desajustes entre `RF-09-HU-2`, `RF-15-HU-1` y `RF-19-HU-1`.
2. **Inmutabilidad de Equidad (`RF-11-HU-3`):** Con una convocatoria abierta o postulaciones registradas, se bloquea la edición de `tipo de cobertura`, `duración` y `universidades/carreras elegibles`. Solo se permiten ajustes de `presupuesto total` y `cupo` (sin bajar de lo comprometido/ocupado) y datos descriptivos.
3. **Postulaciones Paralelas e Independencia entre Programas (`RF-01-HU-1`, `RF-16-HU-1`):** Un estudiante solo puede postular una vez por ciclo de un mismo programa, pero sí en paralelo a programas distintos. Al aceptar y activar una beca, **no** se cancelan en cascada ofertas paralelas en otros programas; la segunda oferta queda bloqueada para activación y libera sus recursos por rechazo manual o vencimiento.
4. **Actores de Auditoría (`RF-35` + `RF-15`/`RF-16`):** Además del `Coordinador de programa` (otorgamientos y rechazos en `RF-15`), los eventos de `RF-16` registran como actor ejecutante a `Postulante` (aceptación/rechazo, con motivo estándar si el rechazo omite texto) y a `"Sistema (Vencimiento automático)"` ante expiración del plazo.
5. **Sin tareas en segundo plano (`RF-15-HU-3`, `RF-16-HU-3`, `RF-04-HU-1`):** La verificación de elegibilidad es síncrona al completar documentos; el vencimiento de ofertas se evalúa de forma determinista contra la fecha/hora oficial del servidor y su liberación de recursos es estrictamente **idempotente**.

### Estado de Alineación entre Paquetes de HU (Resuelto en `historias_de_usuario_ramses.md`/`.docx`)
Los siguientes puntos fueron detectados en la auditoría del PDF original de Ramsés y **ya quedaron corregidos y sincronizados** en `historias_de_usuario_ramses.md` y `historias_de_usuario_ramses.docx`:
1. **Dependencias a nivel de HU:** Todas las referencias macro (`RF-01`, `RF-02`, `RF-03`, `RF-04`, `RF-09`, `RF-11`, `RF-12`, `RF-15`, `RF-16`, `RF-20`) se normalizaron a IDs exactos `RF-XX-HU-Y`, manteniendo `RF-13`, `RF-14`, `RF-37` y `RF-38` identificados explícitamente como datos semilla (0 referencias rotas).
2. **`RF-20-HU-1` a `HU-4` (Contabilidad sin doble descuento):** Alineados explícitamente al invariante `PresupuestoDesembolsado <= PresupuestoComprometido <= PresupuestoTotal`, actualizando exclusivamente `PresupuestoDesembolsado` y `Saldo pendiente por desembolsar` (sin alterar ni descontar doblemente el `Presupuesto disponible para otorgar`), más el tope acumulado de la oferta individual.
3. **`RF-35-HU-1` y `RF-35-HU-2` (Actores de auditoría):** Extendidos para registrar y mostrar también decisiones emitidas por `Postulante` (`RF-16-HU-1`, `RF-16-HU-2`, con motivo estándar si el rechazo omite texto) y por `"Sistema (Vencimiento automático)"` (`RF-15-HU-3`, `RF-16-HU-3`).
4. **`RF-09-HU-2` (Corte presupuestario del ranking):** Aclarado que usa `Presupuesto disponible para otorgar` (`PresupuestoTotal - PresupuestoComprometido`), el tipo de cobertura/parámetro de `RF-11-HU-1` y la matrícula de referencia precargada en `RF-14`.

---

## 9. Plan de Pruebas, Concurrencia y Guion de Demostración E2E

### Estrategia de Pruebas
- **Pruebas unitarias de dominio (C#):** Cubrir las invariantes principales de cada agregado (presupuesto/cupo, ventanas temporales, elegibilidad, suma 100 % e inmutabilidad de rúbrica, doble evaluación, corte de ranking, transiciones válidas de estado, vencimiento idempotente, tope de calendario mensual, OTP, inmutabilidad de auditoría).
- ***Test doubles*:** Sustituir los puertos externos (`IDocumentStoragePort`, `IEmailNotificationPort`, `IOtpDeliveryPort`) por *fakes/stubs/mocks* en pruebas unitarias y de aplicación.
- **Prueba real de consistencia bajo concurrencia:** Test de integración concurrente contra PostgreSQL demostrando que dos solicitudes simultáneas sobre un último cupo/saldo en `RF-12-HU-3` (otorgamiento) y/o dos confirmaciones simultáneas en `RF-20-HU-2` (desembolso) solo permiten éxito a una y rechazan la otra sin saldo negativo ni inconsistencias.

### Guion de Demostración E2E (Nivel A: De la Convocatoria al Desembolso)
1. **Preparación:** Base de datos PostgreSQL inicializada con el script de *seeds* (`RF-13`, `RF-14`, `RF-37`, `RF-38`) y emulador de Firebase activo.
2. **Programas y Convocatoria (`Coordinador`):** Crear programa (`RF-11`), verificar saldo/cupo inicial (`RF-12`) y publicar ciclo de postulación con documentos obligatorios y promedio mínimo (`RF-02`).
3. **Postulación y Documentos (`Postulante`):** Registrar perfil y postulación (`RF-01`), subir documentos a Firebase vía adaptador (`RF-03`) y disparar verificación automática de elegibilidad (`RF-04`) — mostrar también un caso `"No elegible"` con motivo visible.
4. **Comité, Rúbrica y Evaluación (`Coordinador` + 2 `Evaluadores`):** Conformar comité y asignar doble evaluación (`RF-06`), configurar rúbrica que sume 100 % (`RF-07`), registrar evaluaciones completas de ambos evaluadores (`RF-08`) y generar consolidación/ranking con línea de corte (`RF-09`).
5. **Emitir carta y aceptar/rechazar (`Coordinador` + `Postulante`):** Emitir carta de otorgamiento con justificación (`RF-15` + validación `RF-12` + notificación **post-commit / no bloqueante** vía puerto de correo) y aceptar oferta pasando la beca a `"Activa"` (`RF-16`). Demostrar también un rechazo o vencimiento liberando cupo/presupuesto.
6. **Desembolso y Concurrencia (`Administrador financiero`):** Programar calendario mensual (`RF-19`), solicitar OTP vía puerto simulado y confirmar desembolso (`RF-20`), mostrar manejo de desembolso fallido/devuelto y ejecutar el caso de consistencia bajo concurrencia.
7. **Auditoría (`Dirección` / `Coordinador`):** Consultar el historial inmutable de decisiones (`RF-35`) verificando quién, cuándo, qué y por qué, y el bloqueo de edición/eliminación.

---

## 10. Estado Actual del Proyecto y Próximos Pasos Inmediatos
- **Completado:**
  - Análisis del PRD y del Alcance Mínimo (Nivel A).
  - Redacción, auditoría y consolidación de las **50 Historias de Usuario** (`historias_de_usuario_consolidadas_ascenso.md`/`.docx` — 186 pts Fibonacci, 0 ciclos).
  - Redacción formal del **ERS v1.0** (`ERS_ASCENSO_Nivel_A.md` y `Docs_y_pdfs/ERS_ASCENSO_Nivel_A.docx`) con parámetros de dominio cerrados (`USD $`, `UTC → America/Caracas`, matrícula por periodo completo, login simple sobre seeds `RF-37`).
  - Diseño formal del **Modelo de Dominio (DDD) v1.0** (`Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` y `Docs_y_pdfs/Modelo_Dominio_DDD_ASCENSO_Nivel_A.docx`).
  - Diseño formal del **Documento de Arquitectura de Software (DAS) v1.0** (`DAS_ASCENSO_Nivel_A.md` y `Docs_y_pdfs/DAS_ASCENSO_Nivel_A.docx` — 21 págs., 4 diagramas C4/DER 300 DPI, 8 ADRs cerrados, Puertos Externos e Internos, AOP, PostgreSQL `xmin` + *seeds*, Contrato API JWT y catálogo de 14 pantallas Next.js).
- **Siguientes pasos inmediatos (hacia el 07/01/2027):**
  1. Confirmar formalmente el **Nivel A** ante el profesor (reportando integrantes, alcance, avance y visto bueno al frontend React/Next.js con 100 % de dominio/pruebas en C#).
  2. Inicializar el repositorio de código (`docker-compose.yml` + solución `.NET 8` + `web/`), construir el **Kit de IA** y configurar **OpenSpec** (15 cambios).
  3. Implementar por bloques incrementales (`4–5A` → `4–5B` → `4–5C`) con pruebas unitarias, concurrencia real en PostgreSQL y ensayo del guion E2E.
