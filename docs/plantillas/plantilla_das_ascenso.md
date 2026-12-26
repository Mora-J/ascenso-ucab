# Documento de Arquitectura de Software (DAS / SAD)
## `<Nombre del Sistema — ej. ASCENSO: Plataforma de Becas y Ayudas Estudiantiles>`

| Campo | Valor |
| :--- | :--- |
| **Institución** | Universidad Católica Andrés Bello (UCAB) — Escuela de Ingeniería Informática |
| **Materia / Profesor** | Desarrollo de Software — Prof. `<Nombre del Profesor>` |
| **Versión del Documento** | `<1.0>` |
| **Fecha de Emisión** | `<DD/MM/AAAA>` |
| **Alcance Oficial** | `<Nivel A — Equipos de 2 integrantes (15 RF / 50 HU)>` |
| **Autores / Equipo** | `<González, Ramsés; Mora, Jesús>` |
| **Documentos Base** | `<ERS_ASCENSO_Nivel_A.md (v1.0) y Modelo_Dominio_DDD_ASCENSO_Nivel_A.md (v1.0)>` |
| **Estado** | `<Borrador / En revisión / Aprobado>` |

---

## Historia de Revisiones

| Fecha | Versión | Descripción | Autor(es) |
| :--- | :---: | :--- | :--- |
| `<DD/MM/AAAA>` | `<1.0>` | `<Definición inicial de la arquitectura (Parte I: C4 y ADRs; Parte II: Puertos/Adaptadores, Datos/Concurrencia, Contrato API y Frontend Next.js)>` | `<Autor(es)>` |

---

## Tabla de Contenido
- **Parte I — Arquitectura Global y Decisiones**
  1. [Restricciones de Diseño y Stack Tecnológico](#1-restricciones-de-diseño-y-stack-tecnológico)
  2. [Resumen del Modelo de Dominio (Referencia DDD)](#2-resumen-del-modelo-de-dominio-referencia-ddd)
  3. [Características de Calidad de la Arquitectura](#3-características-de-calidad-de-la-arquitectura)
  4. [Registro de Decisiones Arquitectónicas (ADRs)](#4-registro-de-decisiones-arquitectónicas-adrs)
  5. [Estructura de Componentes — Modelo C4 (Niveles 1, 2 y 3)](#5-estructura-de-componentes--modelo-c4-niveles-1-2-y-3)
- **Parte II — Diseño Técnico Detallado (Pre-Implementación OpenSpec)**
  6. [Arquitectura Clean / Hexagonal: Solución C#, Puertos y Adaptadores](#6-arquitectura-clean--hexagonal-solución-c-puertos-y-adaptadores)
  7. [Vista de Datos (PostgreSQL), Estrategia de Concurrencia y *Seed Data*](#7-vista-de-datos-postgresql-estrategia-de-concurrencia-y-seed-data)
  8. [Contrato de API REST (Backend `.NET Core` ↔ Frontend `Next.js`)](#8-contrato-de-api-rest-backend-net-core--frontend-nextjs)
  9. [Arquitectura Frontend (React + Next.js) y Árbol de Componentes](#9-arquitectura-frontend-react--nextjs-y-árbol-de-componentes)
  10. [Estrategia de Pruebas, Despliegue Local y Puente hacia OpenSpec](#10-estrategia-de-pruebas-despliegue-local-y-puente-hacia-openspec)

---

# Parte I — Arquitectura Global y Decisiones

## 1. Restricciones de Diseño y Stack Tecnológico

> *Instrucción: Documentar las restricciones técnicas del entorno, el estilo arquitectónico principal (Clean / Hexagonal) y las reglas de codificación y uso de IA que condicionan toda la solución.*

### 1.1 Estilo y Patrón Arquitectónico
- **Estilo general:** `<Ej. Monolito Modular con Arquitectura Clean / Hexagonal (Puertos y Adaptadores) + DDD táctico en C# (.NET Core), consumido por una SPA/App desacoplada en React + Next.js.>`
- **Regla de dependencias:** `<Las capas externas (API, Persistencia PostgreSQL, Adaptadores externos) dependen de Aplicación y Dominio; el Dominio no tiene ninguna dependencia a frameworks ni infraestructura.>`

### 1.2 Stack, Ambientes y Estándares de Ingeniería
| Dimensión | Tecnología / Estándar elegido | Restricción o propósito |
| :--- | :--- | :--- |
| **Backend / Dominio / Pruebas** | `<C# / .NET Core (versión LTS)>` | `<100 % de reglas de negocio, puertos/adaptadores y pruebas unitarias>` |
| **Frontend (Capa Web)** | `<React + Next.js + TypeScript>` | `<Capa de presentación desacoplada vía HTTP/JSON>` |
| **Base de Datos** | `<PostgreSQL (versión)>` | `<Persistencia relacional ACID + control de concurrencia>` |
| **Almacenamiento de Archivos** | `<Firebase Storage / Firebase Emulator>` | `<Obligatorio en RF-03 sin almacenamientos paralelos>` |
| **Pruebas Automatizadas** | `<xUnit / NUnit + Test Doubles + pruebas de integración>` | `<Cobertura de invariantes + prueba real de concurrencia>` |
| **Desarrollo Asistido por IA** | `<OpenSpec (15 cambios) + Kit de IA del repo>` | `<Prohibido vibecoding o generar código sin spec aprobada>` |
| **Estándares de Codificación** | `<SOLID, OO, convenciones C# / ESLint, nombres en Lenguaje Ubicuo>` | `<Mantenibilidad y legibilidad>` |

---

## 2. Resumen del Modelo de Dominio (Referencia DDD)

> *Instrucción: En lugar de duplicar el documento DDD completo, presentar una síntesis visual/conceptual de los agregados clave y enlazar formalmente al artefacto `Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` / `.docx`.*

- **Artefacto detallado de referencia:** `<Modelo_Dominio_DDD_ASCENSO_Nivel_A.md / Docs_y_pdfs/Modelo_Dominio_DDD_ASCENSO_Nivel_A.docx>`
- **Síntesis de módulos y raíces:** `<Tabla compacta de los 5 módulos, 8 raíces de agregado y 4 fronteras críticas de concurrencia/atomicidad.>`

---

## 3. Características de Calidad de la Arquitectura

> *Instrucción: Derivar las cualidades arquitectónicas directamente desde los 20 RNF (ISO/IEC 25010:2023) congelados en el ERS v1.0, indicando la táctica arquitectónica concreta que las satisface.*

| Característica (ISO/IEC 25010:2023) | RNF del ERS asociados | Táctica arquitectónica concreta en el DAS |
| :--- | :---: | :--- |
| **Fiabilidad (Atomicidad y Concurrencia)** | `<RNF-08, RNF-09, RNF-10>` | `<Transacciones ACID + estrategia única de concurrencia PostgreSQL + flag idempotente>` |
| **Seguridad y Confidencialidad** | `<RNF-11..RNF-14>` | `<Auth JWT/sesión simple + políticas RBAC en backend + DTOs segregados + tabla append-only + OTP>` |
| **Mantenibilidad y Testabilidad** | `<RNF-15, RNF-16>` | `<Separación Clean/Hexagonal + reloj IClock + Test Doubles + OpenSpec>` |
| **Flexibilidad y Compatibilidad** | `<RNF-04, RNF-17, RNF-18>` | `<Inversión de dependencias (Puertos/Adaptadores intercambiables) + UI responsiva>` |
| **Eficiencia y Protección** | `<RNF-01, RNF-02, RNF-19, RNF-20>` | `<Validación temprana de 5 MB, índices PostgreSQL y bloqueos en dominio + UI>` |

---

## 4. Registro de Decisiones Arquitectónicas (ADRs)

> *Instrucción: Registrar las decisiones clave que fijan el rumbo técnico del equipo para que ni los desarrolladores ni Antigravity improvisen en implementación.*

| ID | Fecha | Decisión Arquitectónica | Alternativa descartada | Justificación e Impacto |
| :---: | :---: | :--- | :--- | :--- |
| `ADR-01` | `<DD/MM/AA>` | `<Ej. Monolito Modular Clean/Hexagonal en C#>` | `<Microservicios>` | `<Equipo de 2 personas y plazo acotado; cero overhead distribuido.>` |
| `ADR-02` | `<DD/MM/AA>` | `<Estrategia única de concurrencia en PostgreSQL>` | `<Alternativa no elegida>` | `<Fija cómo se protegen ProgramaDeBeca, Beca y Postulacion.>` |
| `ADR-03` | `<DD/MM/AA>` | `<Puertos y Adaptadores para Firebase, Correo y OTP>` | `<Acoplamiento directo a SDKs>` | `<Entregable obligatorio Nivel A + testabilidad con test doubles.>` |
| `ADR-04` | `<DD/MM/AA>` | `<Autenticación simple única (JWT Bearer o cookie HttpOnly — elegir UNA) sobre seeds RF-37>` | `<Keycloak / 2FA>` | `<2FA y CRUD RF-37 exentos en Nivel A; validación RBAC real en backend.>` |
| `ADR-05` | `<DD/MM/AA>` | `<Despacho in-process de 2 eventos + correo post-commit>` | `<RabbitMQ / MassTransit>` | `<Exento en Nivel A; evita doble ejecución y no revierte RF-15 si falla correo.>` |
| `ADR-06` | `<DD/MM/AA>` | `<Almacenamiento UTC y evaluación en America/Caracas (UTC-4)>` | `<Hora local del servidor sin TZ>` | `<Evita desfases en RF-02-HU-3, RF-15-HU-3 y RF-16-HU-3.>` |

---

## 5. Estructura de Componentes — Modelo C4 (Niveles 1, 2 y 3)

> *Instrucción: Representar los tres niveles del Modelo C4 exigidos por las plantillas de la cátedra, diferenciando visualmente cada nivel y manteniendo consistencia con los actores del ERS y los agregados del DDD.*

### 5.1 Diagrama de Contexto (C4 — Nivel 1)
`<Diagrama Mermaid / gráfico embebido mostrando los 6 roles activos interactuando con el sistema ASCENSO y sus 3 sistemas externos: Firebase Storage, Servicio de Correo y Proveedor OTP.>`

### 5.2 Diagrama de Contenedores (C4 — Nivel 2)
`<Diagrama mostrando los contenedores desplegables: Aplicación Web (Next.js/React), API Backend (.NET Core C#), Base de Datos Relacional (PostgreSQL), Firebase Storage / Emulador y Adaptador SMTP/Simulado, con sus protocolos (HTTPS/REST JSON, SQL/TCP, SDK Firebase).>`

### 5.3 Diagrama de Componentes (C4 — Nivel 3)
`<Diagrama del interior del Backend .NET Core (Presentation/Endpoints → Application Use Cases + Domain Services → Domain Aggregates → Ports → Infrastructure Adapters: EF Core/Npgsql, FirebaseAdapter, EmailAdapter, OtpAdapter).>`

---

# Parte II — Diseño Técnico Detallado (Pre-Implementación OpenSpec)

## 6. Arquitectura Clean / Hexagonal: Solución C#, Puertos y Adaptadores

### 6.1 Estructura de Proyectos de la Solución `.NET Core`
```text
<Árbol limpio de proyectos:
  src/Ascenso.Domain/
  src/Ascenso.Application/
  src/Ascenso.Infrastructure/
  src/Ascenso.Api/
  tests/Ascenso.Domain.Tests/
  tests/Ascenso.Integration.Tests/
  web/ (Next.js + React)>
```

### 6.2 Contratos de Puertos Externos y Puertos Internos de Aplicación

#### A. Puertos Externos del Cliente (Entregable Obligatorio Nivel A)
> *Instrucción: Definir las firmas exactas de los 3 puertos externos exigidos por Fundación Ascenso, su adaptador concreto para ejecución/demo y su test double para pruebas unitarias.*

| Puerto (`Ascenso.Application.Ports`) | Firma / Operaciones clave | Adaptador Concreto (`Infrastructure`) | *Test Double* (`Tests`) | Política Transaccional / Seguridad |
| :--- | :--- | :--- | :--- | :--- |
| **`IDocumentStoragePort`** | `<UploadAsync, DownloadStreamAsync, DeleteAsync>` | `<FirebaseStorageAdapter (Emulador/Cloud)>` | `<InMemoryDocumentStorageFake>` | `<Subida síncrona antes de guardar metadatos; descarga mediada por backend tras validar sesión/rol/titularidad (sin exponer enlaces públicos directos a constancias de ingresos); limpieza compensatoria best-effort delete si falla PostgreSQL>` |
| **`IEmailNotificationPort`** | `<SendAwardNotificationAsync, SendGenericEmailAsync>` | `<SimulatedEmailAdapter / SmtpTestAdapter>` | `<SpyEmailNotificationPort>` | `<Post-commit / No bloqueante en RF-15 (su fallo registra advertencia pero NO revierte el otorgamiento ni la auditoría)>` |
| **`IOtpDeliveryPort`** | `<DeliverOtpAsync>` | `<SimulatedOtpDeliveryAdapter (vía correo/log)>` | `<StubOtpDeliveryPort>` | `<Emisión previa a confirmar RF-20; invalida OTP previo no usado>` |

#### B. Puertos Internos de Soporte de Aplicación (Aislamiento Clean / Hexagonal)
> *Instrucción: Evitan filtrar `DbContext` de EF Core, criptografía o contexto HTTP dentro de `Ascenso.Application` y garantizan pruebas unitarias 100 % aisladas.*

| Puerto (`Ascenso.Application.Abstractions`) | Responsabilidad clave | Implementación (`Infrastructure` / `Api`) | *Test Double* (`Tests`) |
| :--- | :--- | :--- | :--- |
| **`IUnitOfWork`** | `<CommitAsync / ExecuteInTransactionAsync: garantiza rollback atómico entre ProgramaDeBeca, Beca, Postulacion y RegistroAuditoria>` | `<EfCoreUnitOfWork>` | `<InMemoryUnitOfWorkFake>` |
| **`IClock`** | `<UtcNow, LocalNowCaracas (America/Caracas, UTC-4)>` | `<SystemClockAdapter>` | `<FakeClock>` |
| **`IPasswordHasher`** | `<Hash, Verify sobre contraseñas de usuarios semilla RF-37>` | `<BcryptPasswordHasher / ASP.NET PasswordHasher>` | `<PlainTestPasswordHasher>` |
| **`ITokenService`** | `<Generación y validación del token/sesión con claims sub, role, name>` | `<JwtTokenService>` | `<StubTokenService>` |
| **`ICurrentUserService`** | `<Expone UserId y RolUsuario autenticados al caso de uso>` | `<HttpContextCurrentUserService>` | `<FakeCurrentUserService>` |

### 6.3 Mapeo de Casos de Uso por Módulo (`Ascenso.Application`)
| Etapa / Módulo | Casos de Uso (Commands / Queries) | RFs cubiertos |
| :--- | :--- | :---: |
| `<Módulo>` | `<Lista concisa de comandos y consultas principales>` | `<RF-XX>` |

### 6.4 Patrones de Diseño y Aspectos Transversales (AOP)
> *Instrucción: Documentar de forma concisa (~media página) los patrones aplicados y cómo `.NET Core` resuelve los aspectos transversales sin repetir código en los casos de uso.*

- **Patrones de diseño principales:** `<Repository, Unit of Work, Ports & Adapters (Hexagonal), Domain Services, Value Object, Strategy (CoberturaBeca), Factory Methods en agregados.>`
- **Aspectos transversales (AOP en `.NET Core`):**
  - **Manejo global de excepciones:** `<Middleware global que traduce DomainException, ConcurrencyException, UnauthorizedAccessException y errores de validación a ProblemDetails (RFC 7807) con códigos HTTP 400/401/403/404/409/422.>`
  - **Pipeline Behaviors / Decoradores de casos de uso:** `<Cadena declarativa para (1) Validación de entrada, (2) Autorización por rol precargado, (3) Logging estructurado con correlación y (4) Gestión transaccional / IUnitOfWork con rollback automático ante excepción.>`

---

## 7. Vista de Datos (PostgreSQL), Estrategia de Concurrencia y *Seed Data*

### 7.1 Modelo Entidad-Relación (DER)
`<Diagrama ER en Mermaid / gráfico embebido con tablas principales, claves primarias/foráneas y tablas semilla.>`

### 7.2 Especificación de Tablas, Restricciones e Índices Críticos
> *Instrucción: Incluir solo las restricciones estructurales que blindan invariantes en base de datos (`CHECK`, `UNIQUE`, índices parciales, tokens de concurrencia y protección append-only).*

| Tabla PostgreSQL | Agregado / Seed | Columnas clave y restricciones críticas (`UNIQUE`, `CHECK`, `INDEX`, Concurrencia) |
| :--- | :--- | :--- |
| **`programas_beca`** | `ProgramaDeBeca` | `UNIQUE(periodo_id, LOWER(nombre))`; `CHECK(presupuesto_desembolsado <= presupuesto_comprometido AND presupuesto_comprometido <= presupuesto_total)`; `CHECK(cupo_ocupado <= cupo_total)`; `VersionConcurrencia` |
| **`ciclos_postulacion`** | `CicloPostulacion` | `UNIQUE(programa_id, periodo_id)`; `CHECK(apertura < cierre_postulacion AND cierre_postulacion < inicio_evaluacion AND inicio_evaluacion < cierre_evaluacion)`; `CHECK(promedio_minimo > 0 AND promedio_minimo <= 20)` |
| **`postulaciones`** | `Postulacion` | `UNIQUE(postulante_id, ciclo_postulacion_id)`; `VersionConcurrencia` (serializa doble evaluación concurrente `RF-08`/`RF-09-HU-1`) |
| **`becas`** | `Beca` | **Índice único parcial** `UNIQUE(estudiante_id, periodo_id) WHERE estado = 'Activa'`; `VersionConcurrencia` (blinda carrera aceptar vs. vencer idempotente `RF-16-HU-1`/`HU-3`); `universidad_id` copiado desde `Postulacion` |
| **`cuotas_desembolso`** | `CuotaDesembolso` | `UNIQUE(beca_id, ano, mes)` (periodicidad mensual sin meses duplicados `RF-19-HU-1`); `CHECK(monto > 0)`; `universidad_destinataria_id` nullable coherente con `tipo_destinatario` |
| **`registros_auditoria`** | `RegistroAuditoria` | **Append-only:** sin métodos `Update`/`Delete` en repositorio + trigger/permisos restrictivos en PostgreSQL (`RF-35-HU-3`) |
| **`<Resto de tablas>`** | `<Comite, Rubrica, Docs, Evaluaciones, Oferta, Incidencias, OTP, Seeds>` | `<FKs, restricciones de unicidad y CHECK correspondientes>` |

### 7.3 Estrategia Única de Concurrencia en PostgreSQL
> *Instrucción: Fijar UNA sola estrategia clara y consistente para `ProgramaDeBeca` (`RF-12-HU-3`, `RF-20-HU-2`), `Beca` (`RF-16-HU-1`/`HU-3`) y `Postulacion` (`RF-08`/`RF-09-HU-1`), detallando el comportamiento ante conflicto (ej. `409 Conflict` o serialización atómica).*

- **Mecanismo seleccionado:** `<Elegir y detallar: Optimistic Concurrency (xmin / RowVersion) o Pessimistic Locking (SELECT ... FOR UPDATE en transacción Read Committed)>`
- **Flujo bajo contención en `RF-12-HU-3` y `RF-20-HU-2`:** `<Paso a paso de cómo dos solicitudes simultáneas garantizan exactamente 1 éxito y 1 rechazo limpio.>`

### 7.4 Especificación del Script Reproducible de *Seed Data* (`RF-13`, `RF-14`, `RF-37`, `RF-38`)
- **Ubicación y ejecución idempotente:** `<Ej. Ascenso.Infrastructure/Persistence/Seeds/DatabaseSeeder.cs ejecutado al iniciar en entorno dev/demo sin duplicar filas.>`
- **Conjunto mínimo precargado:** `<Detalle exacto de donantes, universidades/carreras con matrícula USD por periodo, 2+ coordinadores, 2+ financieros, 2+ evaluadores, 1 dirección, 2+ postulantes y periodo académico vigente.>`

---

## 8. Contrato de API REST (Backend `.NET Core` ↔ Frontend `Next.js`)

### 8.1 Convenciones Transversales, Autenticación y Errores
- **Base URL y formato:** `<Ej. /api/v1/*, JSON camelCase, montos numéricos USD a 2 decimales, fechas ISO-8601 UTC.>`
- **Autenticación y RBAC (`RF-37` sin 2FA):** `<Fijar UN solo mecanismo (ej. JWT Bearer) emitido por POST /api/v1/auth/login (correo + contraseña sobre seeds) con claims (sub, role, name); middleware de autorización por rol en cada endpoint.>`
- **Política de confidencialidad en DTOs (`RF-01-HU-3`, `RF-08-HU-1`):** `<DTOs diferenciados: los campos socioeconómicos solo se serializan para Postulante titular, Coordinador y Evaluador asignado.>`
- **Estándar de respuestas de error (`ProblemDetails` RFC 7807):**
  - `400 Bad Request`: formato/validación de entrada inválida.
  - `401 Unauthorized` / `403 Forbidden`: sin sesión o rol/titularidad no autorizada.
  - `404 Not Found`: recurso inexistente.
  - `409 Conflict`: conflicto de concurrencia, unicidad (nombre/ciclo duplicado) o estado incompatible.
  - `422 Unprocessable Entity`: violación de regla de negocio del dominio (saldo insuficiente, suma ≠ 100 %, OTP inválido/expirado).

### 8.2 Catálogo de Endpoints por Etapa del Flujo
| Etapa / RF | Método y Ruta | Roles autorizados | Resumen Request / Response |
| :--- | :--- | :--- | :--- |
| `<Auth>` | `<POST /api/v1/auth/login>` | `<Público (seeds RF-37)>` | `<Correo+password → JWT + perfil/rol>` |
| `<RF-XX>` | `<GET/POST/PUT /api/v1/...>` | `<Roles>` | `<DTO entrada / salida clave>` |

---

## 9. Arquitectura Frontend (React + Next.js) y Árbol de Componentes

> *Instrucción: Mantener esta sección **deliberadamente compacta** (rutas, árbol de componentes y catálogo de pantallas mínimas, sin wireframes detallados) para proteger el cronograma hacia el `07/01/2027` y dejar espacio reservado para capturas finales en la Fase 6.*

### 9.1 Organización de Rutas y Reglas del Cliente
- **Principio de cliente delgado:** `<Toda regla de negocio se valida y ejecuta en C#; Next.js realiza validaciones básicas de UX (ej. suma visual 100 % en RF-07-HU-2, tamaño 5 MB en RF-03-HU-1) y consume exclusivamente el Contrato API.>`
- **Rutas por rol:** `<Mapa de rutas /login, /postulante/*, /coordinador/*, /evaluador/*, /finanzas/*, /direccion/*>`

### 9.2 Árbol de Componentes Frontend (`web/src/`)
`<Árbol conciso de componentes principales (Layouts por rol, tablas, formularios, cargador Firebase, visor de carta, modal OTP, línea de tiempo de auditoría) y su trazabilidad a las HU.>`

### 9.3 Catálogo de Pantallas Mínimas (Capturas Finales en Fase 6)
| Pantalla | Ruta | Rol(es) | RFs / HUs cubiertas | Estado |
| :--- | :--- | :--- | :--- | :---: |
| `<Nombre de pantalla>` | `</ruta>` | `<Rol>` | `<RF-XX-HU-Y>` | `<Pendiente / Captura en Fase 6>` |

---

## 10. Estrategia de Pruebas, Despliegue Local y Puente hacia OpenSpec

### 10.1 Pirámide de Pruebas y Demostración de Concurrencia
- **Pruebas unitarias (`Ascenso.Domain.Tests`):** `<xUnit sobre las invariantes de los 8 agregados y 5 servicios usando FakeClock y test doubles.>`
- **Pruebas de integración y concurrencia (`Ascenso.Integration.Tests`):** `<PostgreSQL real ejecutando tareas paralelas (Task.WhenAll) sobre RF-12-HU-3 (dos coordinadores) y RF-20-HU-2 (dos administradores financieros) verificando exactamente 1 confirmación y 1 rechazo sin sobregiro.>`

### 10.2 Arquitectura de Ejecución Local, CORS y Variables de Entorno (Demo E2E)
- **Servicios locales:** `<Docker Compose (PostgreSQL) + Firebase Storage Emulator + Backend .NET Core (ej. https://localhost:5001) + Frontend Next.js (http://localhost:3000) + script de seeds automático.>`
- **Configuración de CORS:** `<Política explícita en .NET Core permitiendo el origen local de Next.js (http://localhost:3000), métodos GET/POST/PUT/PATCH/DELETE y cabecera Authorization / Content-Type.>`
- **Variables de entorno mínimas (`.env` / `appsettings.Development.json`):** `<ConnectionStrings__Postgres, Jwt__Secret, Jwt__Issuer, Firebase__EmulatorHost, Firebase__Bucket, Email__Mode (Simulated|Smtp), NEXT_PUBLIC_API_URL.>`

### 10.3 Puente hacia OpenSpec (`design.md`)
| Sección del DAS | Alimenta directamente a |
| :--- | :--- |
| **Secciones 4, 5 y 6 (ADRs, C4, Puertos/Adaptadores)** | `design.md` global y por RF en `openspec/changes/` + reglas del Kit de IA. |
| **Sección 7 (DER, Concurrencia PostgreSQL, Seeds)** | Migraciones EF Core / SQL y `DatabaseSeeder` en `Ascenso.Infrastructure`. |
| **Secciones 8 y 9 (Contrato API + Árbol Frontend)** | Desarrollo paralelo sin bloqueos entre Backend `.NET Core` y Frontend `Next.js`. |
