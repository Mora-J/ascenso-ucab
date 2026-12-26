# ROADMAP del Proyecto — ASCENSO (Nivel A)
> **Propósito:** Tablero maestro de seguimiento del proyecto **ASCENSO** (Plataforma de Becas y Ayudas Estudiantiles — UCAB, *Desarrollo de Software*, Prof. Bismarck Ponce). Resume **qué ya está completado**, **qué falta por hacer**, el reparto sugerido entre ambos integrantes y el camino crítico hasta la entrega final del **07/01/2027**.

---

## 1. Ficha de Control y Avance Global

| Campo | Valor |
| :--- | :--- |
| **Equipo (2 integrantes)** | Jesús Mora y Ramsés González |
| **Alcance Oficial** | **Nivel A** — 15 Requerimientos Funcionales / 50 Historias de Usuario / 186 pts Fibonacci |
| **Marco de Trabajo** | Cascada Iterativa con Reducción de Riesgos (incrementos funcionales verificables en `4–5A`, `4–5B` y `4–5C`) |
| **Stack Oficial** | Backend/Dominio/Pruebas: **C# (.NET 8 LTS + EF Core 8 + xUnit)** • Frontend: **React + Next.js** • BD: **PostgreSQL 16 (`xmin`)** • Correo/OTP: **Mailpit** • Auth: **JWT Bearer** • IA: **OpenSpec** |
| **Fecha Objetivo de Entrega** | **07/01/2027** |
| **Estado Actual** | **Fase 3 (Diseño) completada (100 %)** — HU, ERS, DDD y **DAS v1.0** congelados; sigue **Fase 4 (Repo + Kit de IA + OpenSpec)** |
| **Conversación de Referencia** | [Sesión Análisis, HU, ERS y DDD (Antigravity)](conversation://43dc880a-e276-46b9-838a-58102ab48327) — Transcript local: `C:\Users\yeshu\.gemini\antigravity\brain\43dc880a-e276-46b9-838a-58102ab48327\.system_generated\logs\transcript.jsonl` |

### Estado de los 6 Entregables Mínimos Oficiales Evaluados (Nivel A)
| # | Entregable Mínimo Oficial (Acuerdo Nivel A, pág. 6) | Estado | Evidencia / Artefacto |
| :-: | :--- | :---: | :--- |
| **1** | **Historias de Usuario de los 15 RF del Nivel A** | **Completado (100 %)** | `docs/historias_usuario/historias_de_usuario_consolidadas_ascenso.md` y `docs/docx/historias_de_usuario_consolidadas_ascenso.docx` (50 HU, 0 ciclos, 0 macros) |
| **2** | **Modelo de Dominio (DDD) de lo incluido** | **Completado (100 %)** | `docs/analisis_y_diseno/Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` y `docs/docx/Modelo_Dominio_DDD_ASCENSO_Nivel_A.docx` (8 agregados, 13 VO, 10 enums, 5 servicios, 2 eventos) |
| **3** | **Arquitectura con Puertos y Adaptadores (`Firebase`, `Correo`, `OTP`)** | **En progreso (50 %)** | **DAS v1.0 congelado** (`docs/analisis_y_diseno/DAS_ASCENSO_Nivel_A.md` y `docs/docx/DAS_ASCENSO_Nivel_A.docx`, 21 págs., C4 + DER + Puertos + AOP + API); falta implementar solución C# |
| **4** | **Pruebas unitarias de cada agregado + caso real de concurrencia** | **Pendiente (0 %)** | Matriz de pruebas definida en DDD Secc. 9.2; falta codificar `Ascenso.Domain.Tests` y `Ascenso.Integration.Tests` |
| **5** | **Kit de IA y OpenSpec (15 specs + reglas, agentes y skills)** | **Pendiente (0 %)** | Pendiente inicializar repositorio, Kit de IA y 15 cambios en `openspec/changes/` |
| **6** | **Demostración E2E completa (de la convocatoria al desembolso)** | **Pendiente (0 %)** | Guion definido en `Contexto_proyecto/contexto_del_proyecto_ascenso_para_agente_ia.md`; falta ejecutar sobre el sistema operativo |

---

## 2. Roadmap Detallado por Fase

### Fase 1 — Inicio y Mitigación de Riesgos
- [x] Análisis del PRD original (`docs/contexto/PRD_ASCENSO_UCAB_DesarrolloSoftware.docx`).
- [x] Análisis del Acuerdo de Alcance Mínimo (`docs/contexto/ASCENSO_Alcance_Minimo_Equipos_Reducidos_UCAB.docx`).
- [x] Definición de guía y plantilla interna de HU del equipo (`docs/plantillas/Guia para separar Requerimientos en HU.pdf`, `docs/plantillas/Plantilla para redactar historias de usuario.pdf`).
- [x] Creación y actualización continua del Contexto Maestro para el agente IA (`docs/contexto/contexto_del_proyecto_ascenso_para_agente_ia.md`).
- [ ] **Administrativo (obligatorio):** Confirmar formalmente el **Nivel A** ante el Prof. Bismarck Ponce (reportando los 2 integrantes, los 15 RF, el avance actual y validando el visto bueno al frontend en React/Next.js con 100 % del dominio/pruebas en C#).

---

### Fase 2 — Análisis *(Completada — 100 %)*
- [x] Redacción y auditoría de las 26 HU de Jesús (`RF-11`, `RF-12`, `RF-02`, `RF-01`, `RF-03`, `RF-04`, `RF-15`, `RF-16`).
- [x] Extracción, normalización a IDs de HU y alineación contable/auditoría de las 24 HU de Ramsés (`RF-06`, `RF-07`, `RF-08`, `RF-09`, `RF-19`, `RF-20`, `RF-35`).
- [x] Auditoría global de las 50 HU: **0 ciclos de dependencias (DAG limpio)**, **0 referencias macro**, **0 referencias rotas**, **300/300 `☑` INVEST**.
- [x] Generación del **Catálogo Consolidado de 50 HU (Anexo A)** en `.md` y `.docx` (222 págs., verificado en LibreOffice).
- [x] Creación de plantilla ERS (`docs/plantillas/plantilla_ers_ascenso.md`) y redacción del **ERS v1.0 congelado** (`docs/analisis_y_diseno/ERS_ASCENSO_Nivel_A.md` y `docs/docx/ERS_ASCENSO_Nivel_A.docx`, 28 págs., 20 RNF bajo **ISO/IEC 25010:2023**, CVDS y 4 parámetros cerrados: `USD $`, `UTC → America/Caracas`, matrícula `RF-14` por periodo con precedencia en `total`, login simple sobre seeds `RF-37`).

---

### Fase 3 — Diseño Técnico *(Completada — 100 %)*
- [x] Diseño y congelamiento del **Modelo de Dominio (DDD) v1.0** (`docs/analisis_y_diseno/Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` y `docs/docx/Modelo_Dominio_DDD_ASCENSO_Nivel_A.docx`, 19 págs., 2 diagramas 300 DPI, 8 agregados, `VersionConcurrencia` en `ProgramaDeBeca`/`Beca`/`Postulacion`, 13 VO, 10 enums, 5 servicios de dominio, 2 eventos activos de dueño único, fórmula normalizada `0–100`).
- [x] Evaluación de referencias UCAB (`DAS_referencias/`) y creación de la plantilla del DAS (`docs/plantillas/plantilla_das_ascenso.md`, con puertos internos/externos, AOP, descarga mediada Firebase, restricciones PostgreSQL completas y alcance Frontend compacto).
- [x] **Cerrar decisiones técnicas del DAS:**
  - [x] Estrategia única de concurrencia en PostgreSQL (`ADR-02`): **Optimistic Concurrency uniforme con `xmin`** (`IsRowVersion()`) + `409 Conflict` en `programas_beca`, `becas` y `postulaciones`.
  - [x] Stack exacto (`ADR-01`): **`.NET 8 LTS` + `EF Core 8 (Npgsql)` + `xUnit`**.
  - [x] Sesión y correo (`ADR-03`, `ADR-04`): **JWT Bearer** (`Authorization: Bearer <token>`) y **Mailpit** (`SMTP :1025` + Web UI `:8025`) en Docker Compose.
- [x] **Redactar y generar el DAS v1.0** (`docs/analisis_y_diseno/DAS_ASCENSO_Nivel_A.md` y `docs/docx/DAS_ASCENSO_Nivel_A.docx`, 21 págs. verificadas en LibreOffice con 4 diagramas 300 DPI):
  - [x] Parte I: Restricciones, resumen DDD, cualidades arquitectónicas, 8 ADRs y **Diagramas C4 (Contexto, Contenedores y Componentes)**.
  - [x] Parte II: Solución Clean/Hexagonal C#, contratos de **Puertos Externos (`IDocumentStoragePort` mediado, `IEmailNotificationPort`, `IOtpDeliveryPort`) e Internos (`IUnitOfWork`, `IClock`, `IPasswordHasher`, `ITokenService`, `ICurrentUserService`)**, **AOP (`MediatR` + `ProblemDetails`)**, **DER PostgreSQL + restricciones `CHECK`/índice único parcial/trigger append-only**, concurrencia `xmin`, especificación de ***seed data*** (`RF-13/14/37/38`), **Contrato API REST (15 RF)**, **Árbol Next.js + catálogo de 14 pantallas mínimas**, Docker Compose, CORS y variables `.env`.

---

### Fase 4 — Configuración del Repositorio, Kit de IA y OpenSpec *(Siguiente Paso Inmediato — Obligatorio antes de codificar)*
- [ ] Inicializar repositorio Git con la estructura definida en el DAS (`src/Ascenso.Domain`, `Ascenso.Application`, `Ascenso.Infrastructure`, `Ascenso.Api`, `tests/Ascenso.Domain.Tests`, `tests/Ascenso.Integration.Tests`, `web/`).
- [ ] Configurar entorno local reproducible (`docker-compose.yml` con **PostgreSQL** + **Firebase Storage Emulator** + opcional SMTP de prueba).
- [ ] Construir el **Kit de IA** del repositorio (entregable evaluado):
  - [ ] Reglas de proyecto (invariantes Nivel A, prohibición de estados Nivel B, Clean/Hexagonal, dueño único en eventos, OpenSpec obligatorio).
  - [ ] Agentes y *skills* adaptados al dominio ASCENSO (ej. *domain-auditor*, *openspec-implementer*, *concurrency-tester*).
- [ ] Inicializar **OpenSpec** y crear las **15 especificaciones formales** (`proposal.md`, `specs/`, `design.md`, `tasks.md` — una por cada RF del Nivel A, siguiendo `explorar → proponer → implementar → validar → archivar` progresivamente por bloque):
  - [ ] Bloque `4–5A` (6 specs): `rf-11`, `rf-12`, `rf-02`, `rf-01`, `rf-03`, `rf-04`.
  - [ ] Bloque `4–5B` (7 specs): `rf-06`, `rf-07`, `rf-08`, `rf-09`, `rf-15`, `rf-16`, `rf-35`.
  - [ ] Bloque `4–5C` (2 specs): `rf-19`, `rf-20`.

---

### Fase 5 — Implementación y Pruebas *(3 Bloques Incrementales Verificables)*

#### Paso 5.0 — Núcleo Compartido (Base común antes de dividir trabajo)
- [ ] Crear solución C# (.NET Core) y proyecto Next.js base compilando ambos sin errores.
- [ ] Implementar entidades de referencia de solo lectura (`RF-13/14/37/38`), `IClock`, tipos base DDD (`Entity`, `AggregateRoot`, `DomainException`), *Value Objects* compartidos (`MontoUsd`, `PromedioAcademico`, etc.) y `EstadoBeca` (incluyendo índice único parcial en PostgreSQL).
- [ ] Implementar migración inicial de PostgreSQL y **script idempotente de *seed data*** (`RF-13`: 3+ donantes; `RF-14`: 3+ universidades + carreras con matrícula USD; `RF-37`: 2+ Coordinadores, 2+ Financieros, 2+ Evaluadores, 1 Dirección, 2+ Postulantes; `RF-38`: periodo actual).
- [ ] Implementar `POST /api/v1/auth/login` (login simple con hash + JWT/RBAC) y los 3 contratos de puertos (`IDocumentStoragePort`, `IEmailNotificationPort`, `IOtpDeliveryPort`) + sus adaptadores base y *test doubles*.

#### Bloque `4–5A` — Etapas 1 y 2: Programas, Convocatorias, Postulación y Elegibilidad
- [ ] **`RF-11`** — Crear, consultar y modificar programas de beca (inmutabilidad de equidad).
- [ ] **`RF-12`** — Consulta de dos saldos/cupos + validación previa al otorgamiento + control de concurrencia base.
- [ ] **`RF-02`** — Publicación, consulta, bloqueo fuera de ventana y edición pre-apertura de convocatorias.
- [ ] **`RF-01`** — Registro de postulantes (7 campos), validación universidad aliada / no beca activa y confidencialidad socioeconómica en DTOs.
- [ ] **`RF-03`** — Carga/reemplazo (`PDF`/`JPG`/`PNG <= 5 MB`) en **Firebase Storage Emulator** y avance al 100 % a `EnVerificacion`.
- [ ] **`RF-04`** — Disparo síncrono (`PostulacionEnviadaAVerificacion` → `ServicioElegibilidadBasica`), marcado `NoElegible` con motivo y consulta.
- [ ] Pruebas unitarias verdes (`Ascenso.Domain.Tests`) + pantallas Next.js navegables para este tramo.

#### Bloque `4–5B` — Etapas 3, 4 y 6: Evaluación, Ranking, Otorgamiento, Formalización y Auditoría
- [ ] **`RF-35`** — Servicio transversal `RegistroAuditoria` *append-only* (sin `Update`/`Delete`), consulta restringida a Coordinador y Dirección, y prueba de rollback atómico.
- [ ] **`RF-06`** — Conformación de comité, `AgregarMiembro`, asignación de doble evaluación (`>= 2` distintos) y remoción con reasignación atómica.
- [ ] **`RF-07`** — Rúbrica configurable con suma estricta 100 % e inmutabilidad post-inicio de evaluación.
- [ ] **`RF-08`** — Consulta de expediente y documentos desde Firebase (solo asignados), registro de puntajes en rango (`0` válido) y `VersionConcurrencia` en `Postulacion`.
- [ ] **`RF-09`** — Consolidación automática normalizada `0–100` (2 decimales) y ranking descendente con línea de corte por cupo y `PresupuestoDisponibleParaOtorgar`.
- [ ] **`RF-15`** — Emisión de carta inmutable con reserva atómica (`RF-12`), auditoría atómica (`RF-35`), correo **post-commit no bloqueante** (`BecaOtorgada`), vencimiento determinista y rechazo justificado de no seleccionados.
- [ ] **`RF-16`** — Aceptación (`Otorgada → Activa` con bloqueo atómico de doble beca activa), rechazo y vencimiento **idempotente** (`VersionConcurrencia` + `RecursosLiberados`) liberando presupuesto y cupo.
- [ ] Pruebas unitarias verdes + pantallas Next.js navegables para este tramo.

#### Bloque `4–5C` — Etapa 5 y Concurrencia Real: Calendario Mensual y Desembolsos con OTP
- [ ] **`RF-19`** — Programación, consulta y modificación del calendario mensual sobre becas `"Activa"` (`Cuotas.Sum <= MontoTotalAprobado` incluyendo `FallidoDevuelto`, sin meses duplicados).
- [ ] **`RF-20`** — Generación/invalidación de OTP (`VerificacionOtp` + `IOtpDeliveryPort`), confirmación con `monto == cuota.Monto`, doble tope sin doble descuento, destinatario `Becario`/`UniversidadAliada`, marcado `FallidoDevuelto` con restitución de saldo y resolución devolviendo a `Pendiente`.
- [ ] **Prueba automatizada de consistencia bajo concurrencia real en PostgreSQL (`Ascenso.Integration.Tests`):**
  - [ ] `RF-12-HU-3`: 2 coordinadores otorgando simultáneamente sobre el último saldo/cupo → exactamente 1 éxito y 1 rechazo limpio sin saldo negativo.
  - [ ] `RF-20-HU-2`: 2 administradores financieros confirmando simultáneamente sobre el último saldo pendiente por desembolsar → exactamente 1 éxito y 1 rechazo limpio sin sobregiro.
- [ ] Suite completa `dotnet test` verde (todos los agregados y servicios cubiertos con *test doubles*) + pantallas Next.js completas.

---

### Fase 6 — Validación, Cierre OpenSpec y Demostración E2E *(Entrega 07/01/2027)*
- [ ] Validar y **archivar** los 15 cambios completados en OpenSpec (`openspec/changes/archive/`).
- [ ] Ejecutar ensayo completo del **Guion de Demostración E2E** (sin errores):
  1. Arranque limpio con PostgreSQL + *seeds* + Firebase Emulator.
  2. `Coordinador`: crear programa (`RF-11`), verificar saldo (`RF-12`) y publicar convocatoria (`RF-02`).
  3. `Postulante`: postular (`RF-01`), subir documentos en Firebase (`RF-03`), ver aprobación de elegibilidad (`RF-04`) y mostrar un segundo caso `"No elegible"` con motivo visible.
  4. `Coordinador` + 2 `Evaluadores`: crear comité y asignar doble evaluación (`RF-06`), configurar rúbrica 100 % (`RF-07`), evaluar ambos (`RF-08`) y consultar ranking con corte (`RF-09`).
  5. `Coordinador` + `Postulante`: emitir carta con correo no bloqueante (`RF-15`), aceptar beca pasando a `"Activa"` (`RF-16`) y mostrar un rechazo o vencimiento liberando recursos.
  6. `Administrador financiero`: programar calendario mensual (`RF-19`), confirmar pago con OTP (`RF-20`), mostrar fallo/devolución + resolución y ejecutar la **prueba de concurrencia**.
  7. `Dirección`: consultar el historial cronológico inmutable de decisiones (`RF-35`) y demostrar el bloqueo de edición/borrado.
- [ ] Actualizar capturas finales en el DAS (opcional) y verificar que todos los `.docx`/`.md` entregables estén listos y consistentes.

---

## 3. Reparto Sugerido para Trabajo en Paralelo (2 Integrantes)

| Bloque | Jesús Mora (8 RF base) | Ramsés González (7 RF base) | Trabajo conjunto |
| :--- | :--- | :--- | :--- |
| **Diseño y Base** | Contrato API + esquema BD módulos propios | DER módulos propios + árbol Next.js | **DAS v1.0**, solución base C#/Next.js, *seeds*, login simple, Kit de IA |
| **Bloque `4–5A`** | `RF-11`, `RF-12`, `RF-02`, `RF-01`, `RF-03` (Firebase), `RF-04` | Preparar specs OpenSpec y dominio de `RF-35`, `RF-06`, `RF-07` | Integración BD + pruebas unitarias del tramo |
| **Bloque `4–5B`** | `RF-15` (Correo post-commit), `RF-16` | `RF-35`, `RF-06`, `RF-07`, `RF-08`, `RF-09` | Pruebas integradas ranking → otorgamiento → auditoría |
| **Bloque `4–5C`** | Prueba de concurrencia `RF-12-HU-3` + ajustes UI/E2E | `RF-19`, `RF-20` (OTP) + prueba de concurrencia `RF-20-HU-2` | Ensayo completo Demo E2E + archivo de 15 specs OpenSpec |

---

## 4. Riesgos Activos a Vigilar hasta el 07/01/2027

1. **Riesgo de tiempo (entrega 07/01/2027):** con Análisis (HU + ERS) y Diseño (DDD + DAS) 100 % congelados, pasar de inmediato a inicializar el repositorio, Kit de IA y OpenSpec sin abrir nuevos documentos previos.
2. **Riesgo de burocracia OpenSpec:** redactar los 15 cambios OpenSpec de forma esbelta apoyándose directamente en el ERS, DDD y DAS ya congelados (sin reescribir desde cero).
3. **Riesgo de integración Frontend ↔ Backend:** respetar estrictamente el **Contrato de API** del DAS desde el día 1 y levantar Swagger/OpenAPI en `.NET Core` para que Next.js consuma endpoints reales en cada bloque.
4. **Riesgo administrativo:** confirmar cuanto antes el **Nivel A** y el frontend en React/Next.js ante el Prof. Bismarck Ponce para evitar sorpresas en la evaluación final.
