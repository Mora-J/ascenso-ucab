# Documento de Arquitectura de Software (DAS / SAD)
## ASCENSO — Plataforma de Becas y Ayudas Estudiantiles

| Campo | Valor |
| :--- | :--- |
| **Institución** | Universidad Católica Andrés Bello (UCAB) — Escuela de Ingeniería Informática |
| **Materia / Profesor** | Desarrollo de Software — Prof. Bismarck Ponce |
| **Versión del Documento** | 1.0 |
| **Fecha de Emisión** | 10/12/2026 |
| **Alcance Oficial** | Nivel A — Equipos de 2 integrantes (15 RF / 50 HU) |
| **Autores / Equipo** | González, Ramsés; Mora, Jesús |
| **Documentos Base** | `ERS_ASCENSO_Nivel_A.md` (v1.0) y `Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` (v1.0) |
| **Estado** | Versión 1.0 — Lista para Kit de IA, OpenSpec e Implementación |

---

## Historia de Revisiones

| Fecha | Versión | Descripción | Autor(es) |
| :--- | :---: | :--- | :--- |
| 10/12/2026 | 1.0 | Definición formal de la arquitectura (Parte I: ADRs y Modelo C4 Niveles 1–3; Parte II: Clean/Hexagonal .NET 8 LTS, Puertos/Adaptadores, DER PostgreSQL + concurrencia `xmin` + *seeds*, Contrato API REST JWT, Frontend Next.js y estrategia de pruebas/despliegue local). | González, Ramsés; Mora, Jesús |

---

## Tabla de Contenido
- **Parte I — Arquitectura Global y Decisiones**
  1. [Restricciones de Diseño y Stack Tecnológico](#1-restricciones-de-diseño-y-stack-tecnológico)
  2. [Resumen del Modelo de Dominio (Referencia DDD)](#2-resumen-del-modelo-de-dominio-referencia-ddd)
  3. [Características de Calidad de la Arquitectura](#3-características-de-calidad-de-la-arquitectura)
  4. [Registro de Decisiones Arquitectónicas (ADRs)](#4-registro-de-decisiones-arquitectónicas-adrs)
  5. [Estructura de Componentes — Modelo C4 (Niveles 1, 2 y 3)](#5-estructura-de-componentes--modelo-c4-niveles-1-2-y-3)
- **Parte II — Diseño Técnico Detallado (Pre-Implementación OpenSpec)**
  6. [Arquitectura Clean / Hexagonal: Solución C#, Puertos, Adaptadores y AOP](#6-arquitectura-clean--hexagonal-solución-c-puertos-adaptadores-y-aop)
  7. [Vista de Datos (PostgreSQL), Estrategia de Concurrencia y *Seed Data*](#7-vista-de-datos-postgresql-estrategia-de-concurrencia-y-seed-data)
  8. [Contrato de API REST (Backend `.NET 8` ↔ Frontend `Next.js`)](#8-contrato-de-api-rest-backend-net-8--frontend-nextjs)
  9. [Arquitectura Frontend (React + Next.js) y Árbol de Componentes](#9-arquitectura-frontend-react--nextjs-y-árbol-de-componentes)
  10. [Estrategia de Pruebas, Despliegue Local y Puente hacia OpenSpec](#10-estrategia-de-pruebas-despliegue-local-y-puente-hacia-openspec)

---

# Parte I — Arquitectura Global y Decisiones

## 1. Restricciones de Diseño y Stack Tecnológico

### 1.1 Estilo y Patrón Arquitectónico
- **Estilo general:** **Monolito Modular** con **Arquitectura Clean / Hexagonal (Puertos y Adaptadores)** y **DDD táctico** en el backend transaccional (**C# / .NET 8 LTS**), consumido vía **API REST JSON** por una capa web desacoplada en **React + Next.js (App Router, TypeScript)**.
- **Regla de dependencia estricta:** `Ascenso.Api` y `Ascenso.Infrastructure` dependen hacia adentro de `Ascenso.Application` y `Ascenso.Domain`. La capa `Ascenso.Domain` es C# puro sin dependencias a EF Core, Npgsql, Firebase, MailKit, HTTP ni ASP.NET Core.
- **Toda la lógica de negocio en C#:** El 100 % de las invariantes de dominio, validaciones normativas, cálculos presupuestarios, control de concurrencia y pruebas unitarias residen en el backend `.NET 8`; Next.js actúa estrictamente como cliente delgado de presentación.

### 1.2 Stack, Ambientes y Estándares de Ingeniería
| Dimensión | Tecnología / Estándar fijado | Restricción o propósito |
| :--- | :--- | :--- |
| **Backend / Dominio / Pruebas** | **C# / .NET 8 LTS** (ASP.NET Core Web API) | Soporte LTS estable; 100 % del dominio, puertos/adaptadores y pruebas en C#. |
| **Persistencia y ORM** | **PostgreSQL 16** + **Entity Framework Core 8 (`Npgsql.EntityFrameworkCore.PostgreSQL`)** | Persistencia ACID, restricciones `CHECK`, índice único parcial y `xmin` nativo para concurrencia optimista. |
| **Frontend (Capa Web)** | **React 18+ / Next.js (App Router) + TypeScript** | Interfaz web desacoplada por rol consumiendo `/api/v1/*`. |
| **Almacenamiento de Archivos** | **Firebase Storage Emulator** *(compatible con Firebase Cloud Storage)* | Restricción obligatoria en `RF-03` sin almacenamientos paralelos. |
| **Correo Local y Demo OTP** | **Mailpit** (`SMTP :1025` + Web UI `:8025` en Docker) + `MailKit` | Permite inspeccionar en vivo cartas de otorgamiento (`RF-15`) y códigos OTP (`RF-20`) durante la demo E2E. |
| **AOP / Pipeline y Validación** | **MediatR (`IPipelineBehavior`) + FluentValidation + Middleware `ProblemDetails`** | Separación limpia de validación, autorización, logging, transacciones y manejo de errores RFC 7807. |
| **Pruebas Automatizadas** | **xUnit** + *Test Doubles* + pruebas de integración contra PostgreSQL | Cobertura unitaria de los 8 agregados y demostración real de concurrencia (`RF-12-HU-3`, `RF-20-HU-2`). |
| **Flujo Asistido por IA** | **OpenSpec** (15 cambios) + Kit de IA del repositorio | Prohibido *vibecoding* o codificar sin especificación OpenSpec aprobada. |

---

## 2. Resumen del Modelo de Dominio (Referencia DDD)
El diseño táctico completo reside en el documento formal **`Modelo_Dominio_DDD_ASCENSO_Nivel_A.md`** (`Docs_y_pdfs/Modelo_Dominio_DDD_ASCENSO_Nivel_A.docx`, v1.0). El DAS lo materializa respetando sus fronteras exactas:

| Módulo (`Ascenso.Domain.*`) | Raíces de Agregado | Frontera crítica que materializa el DAS |
| :--- | :--- | :--- |
| **`Programas`** (`RF-11`, `RF-12`, `RF-02`) | `ProgramaDeBeca`, `CicloPostulacion` | Concurrencia `xmin` en `programas_beca` + `CHECK` de dos saldos sin doble descuento + `UNIQUE(programa_id, periodo_id)`. |
| **`Postulaciones`** (`RF-01`, `RF-03`, `RF-04`) | `Postulacion` *(+ `DocumentoSoporte`, `AsignacionEvaluador`, `Evaluacion`)* | Concurrencia `xmin` en `postulaciones` (evaluadores simultáneos) + descarga mediada desde Firebase + disparo síncrono `RF-04`. |
| **`Evaluacion`** (`RF-06`, `RF-07`, `RF-08`, `RF-09`) | `ComiteEvaluador`, `RubricaEvaluacion` | Fórmula normalizada `0–100` (2 decimales) + bloqueo temporal por `IClock` + cálculo de corte usando matrícula `RF-14`. |
| **`BecasYDesembolsos`** (`RF-15`, `RF-16`, `RF-19`, `RF-20`) | `Beca` *(+ `OfertaOtorgamiento`, `CuotaDesembolso`)*, `VerificacionOtp` | Concurrencia `xmin` en `becas` + índice único parcial `WHERE estado = 'Activa'` + `UNIQUE(beca_id, ano, mes)` + OTP 1 uso. |
| **`Auditoria`** (`RF-35`) | `RegistroAuditoria` | Tabla estrictamente *append-only* (sin `Update`/`Delete` + trigger protector en PostgreSQL) dentro de la misma transacción UoW. |

---

## 3. Características de Calidad de la Arquitectura
Derivadas directamente de los **20 RNF (ISO/IEC 25010:2023)** congelados en `ERS_ASCENSO_Nivel_A.md` (Sección 6):

| Característica (ISO/IEC 25010:2023) | RNF del ERS | Táctica arquitectónica concreta en este DAS |
| :--- | :---: | :--- |
| **Fiabilidad (Atomicidad y Concurrencia)** | `RNF-08`, `RNF-09`, `RNF-10` | Transacciones ACID vía `IUnitOfWork`; **Optimistic Concurrency (`xmin`)** uniforme en `ProgramaDeBeca`, `Beca` y `Postulacion` mapeada a `409 Conflict`; flag `RecursosLiberados` idempotente. |
| **Seguridad y Confidencialidad** | `RNF-11`..`RNF-14` | Autenticación **JWT Bearer** con políticas RBAC en backend; DTOs segregados que omiten datos socioeconómicos; descarga mediada autenticada (`DownloadStreamAsync`) sin enlaces públicos de Firebase; OTP hasheado de 1 uso; tabla `registros_auditoria` *append-only* con trigger bloqueante. |
| **Mantenibilidad y Testabilidad** | `RNF-15`, `RNF-16` | Capas Clean/Hexagonal sin dependencias hacia afuera; `IClock` inyectado; puertos externos e internos sustituibles por *test doubles* en `xUnit`; AOP vía MediatR + middleware global; OpenSpec 1:1 por RF. |
| **Flexibilidad y Compatibilidad** | `RNF-03`, `RNF-04`, `RNF-17`, `RNF-18` | Inversión de dependencias (DI en `Ascenso.Infrastructure`) permitiendo cambiar Firebase Emulador ↔ Cloud o Mailpit ↔ SMTP real por configuración; Next.js responsivo compatible con Chrome/Firefox/Edge. |
| **Eficiencia y Protección** | `RNF-01`, `RNF-02`, `RNF-19`, `RNF-20` | Validación temprana de formato y `<= 5 MB` antes de tocar Firebase; índices B-Tree en claves de búsqueda; validaciones dobles (UX en Next.js + dominio en C#). |

---

## 4. Registro de Decisiones Arquitectónicas (ADRs)

| ID | Fecha | Decisión Arquitectónica | Alternativa descartada | Justificación e Impacto |
| :---: | :---: | :--- | :--- | :--- |
| **`ADR-01`** | 10/12/2026 | **Monolito Modular Clean / Hexagonal en `.NET 8 LTS` + EF Core 8 (Npgsql) + xUnit** | Microservicios / Dapper puro | Equipo de 2 personas y entrega `07/01/2027`: evita latencia distribuida, maximiza productividad con migraciones EF Core y mantiene 100 % de las invariantes en C# puro. |
| **`ADR-02`** | 10/12/2026 | **Optimistic Concurrency uniforme con `xmin` nativo de PostgreSQL + `409 Conflict`** | Bloqueo pesimista `SELECT ... FOR UPDATE` | `xmin` es mantenido automáticamente por PostgreSQL sin columnas manuales extra ni riesgo de *deadlocks*; protege uniformemente `ProgramaDeBeca`, `Beca` y `Postulacion` y permite demostrar concurrencia real con `Task.WhenAll`. |
| **`ADR-03`** | 10/12/2026 | **Puertos y Adaptadores para Firebase (Emulator), Correo (Mailpit SMTP) y OTP (simulado vía Mailpit)** | Acoplamiento directo a SDKs o logs solo en consola | Cumple el entregable obligatorio Nivel A; Mailpit provee bandeja web (`localhost:8025`) para mostrar cartas `RF-15` y códigos OTP `RF-20` en vivo durante la demo, usando *test doubles* en `xUnit`. |
| **`ADR-04`** | 10/12/2026 | **Autenticación única con `JWT Bearer` sobre cuentas semilla `RF-37` (sin 2FA)** | Cookie `HttpOnly` / Keycloak | Elimina fricción de cookies `SameSite`/`Secure` entre `localhost:3000` (Next.js) y `localhost:5001` (.NET 8), garantizando RBAC real en cada endpoint sin sobre-ingenierizar `RF-37`. |
| **`ADR-05`** | 10/12/2026 | **Dueño único por efecto: Servicios de Dominio atómicos + 2 eventos in-process (`PostulacionEnviadaAVerificacion` y `BecaOtorgada` post-commit)** | RabbitMQ / MassTransit / múltiples suscriptores mutantes | Evita duplicación de auditorías o doble descuento; el correo de `RF-15-HU-1` corre **post-commit / no bloqueante** para que un fallo SMTP nunca revierta un otorgamiento persistido. |
| **`ADR-06`** | 10/12/2026 | **Persistencia en `UTC` (`timestamptz`) y evaluación/visualización en `America/Caracas` (`UTC-4`) vía `IClock`** | Hora local sin zona horaria | Garantiza determinismo en tests (`FakeClock`) y evita desfases horarios en cierres de convocatoria (`RF-02`) y vencimientos (`RF-15`/`RF-16`). |
| **`ADR-07`** | 10/12/2026 | **Descarga mediada autenticada (`DownloadStreamAsync`) + limpieza compensatoria en Firebase** | URLs públicas directas de Firebase | Resguarda la confidencialidad de constancias de ingresos (`RF-03`/`RF-08`/`RNF-12`), funciona de forma idéntica en Firebase Emulator y evita archivos huérfanos si falla PostgreSQL. |
| **`ADR-08`** | 10/12/2026 | **Aspectos transversales (AOP) mediante MediatR `IPipelineBehavior` + Middleware global `ProblemDetails` (RFC 7807)** | Validación/try-catch/logging manual por controlador | Aplica DRY y SOLID; estandariza respuestas de error (`400/401/403/404/409/422`) y transacciones UoW en toda la aplicación. |

---

## 5. Estructura de Componentes — Modelo C4 (Niveles 1, 2 y 3)

### 5.1 Diagrama de Contexto (C4 — Nivel 1)
```mermaid
flowchart TB
    U1["Postulante / Becario"] --> SYS["Sistema ASCENSO\n(Plataforma de Becas — Nivel A)"]
    U2["Coordinador de Programa"] --> SYS
    U3["Miembro Comité Evaluador"] --> SYS
    U4["Administrador Financiero"] --> SYS
    U5["Dirección de la Fundación"] --> SYS

    SYS --> EXT1["Firebase Storage\n(Documentos RF-03)"]
    SYS --> EXT2["Servidor de Correo / Mailpit\n(Cartas RF-15 y canal OTP)"]
    SYS --> EXT3["Proveedor OTP Simulado\n(Confirmación RF-20)"]
```

### 5.2 Diagrama de Contenedores (C4 — Nivel 2)
```mermaid
flowchart LR
    USR["Usuarios\n(Navegador Web)"] -->|"HTTPS / UI"| WEB["Aplicación Web\nNext.js + React + TS\n(localhost:3000)"]
    WEB -->|"REST JSON + JWT Bearer"| API["API Backend\nASP.NET Core .NET 8\n(localhost:5001)"]
    API -->|"EF Core 8 / Npgsql (TCP 5432)"| DB[("PostgreSQL 16\nBD Relacional + xmin")]
    API -->|"HTTP/SDK (Puerto 9199)"| FB["Firebase Storage Emulator\n(Documentos PDF/JPG/PNG)"]
    API -->|"SMTP (Puerto 1025)"| MAIL["Mailpit\n(SMTP + Web UI :8025)"]
```

### 5.3 Diagrama de Componentes (C4 — Nivel 3 — Backend `.NET 8`)
```mermaid
flowchart TB
    subgraph API_LAYER["Ascenso.Api (Presentación HTTP)"]
        CTRL["Endpoints REST /api/v1/*\n(Auth, Programas, Convocatorias, Postulaciones,\nEvaluación, Ranking, Ofertas, Becas, Desembolsos, Auditoría)"]
        MW["Middleware Global\nProblemDetails RFC 7807 + JWT RBAC + CORS"]
    end

    subgraph APP_LAYER["Ascenso.Application (Casos de Uso + AOP + Puertos)"]
        PIPE["Pipeline AOP (MediatR Behaviors)\nValidation -> Authorization -> Logging -> Transaction(UoW)"]
        UC["Command & Query Handlers\n(15 RF / 50 HU)"]
        PORTS["Puertos Externos & Internos\nIDocumentStoragePort | IEmailNotificationPort | IOtpDeliveryPort\nIUnitOfWork | IClock | IPasswordHasher | ITokenService | ICurrentUserService"]
    end

    subgraph DOM_LAYER["Ascenso.Domain (C# Puro — Sin Frameworks)"]
        AGG["8 Agregados + 13 Value Objects + 10 Enums"]
        DSVC["5 Servicios de Dominio + 2 Eventos Activos"]
        REPI["Interfaces de Repositorio"]
    end

    subgraph INF_LAYER["Ascenso.Infrastructure (Adaptadores Concretos)"]
        EFC["EF Core 8 + Npgsql\nRepositorios + UoW + xmin + DatabaseSeeder"]
        AFB["FirebaseStorageAdapter"]
        AMAIL["MailpitEmailAdapter"]
        AOTP["SimulatedOtpDeliveryAdapter"]
        ASEC["JwtTokenService + PasswordHasher + SystemClock"]
    end

    CTRL --> MW --> PIPE --> UC
    UC --> DOM_LAYER
    UC --> PORTS
    EFC -.-> REPI
    EFC -.-> PORTS
    AFB -.-> PORTS
    AMAIL -.-> PORTS
    AOTP -.-> PORTS
    ASEC -.-> PORTS
```

---

# Parte II — Diseño Técnico Detallado (Pre-Implementación OpenSpec)

## 6. Arquitectura Clean / Hexagonal: Solución C#, Puertos, Adaptadores y AOP

### 6.1 Estructura de Proyectos de la Solución
```text
ascenso/
├── docker-compose.yml            # PostgreSQL 16 + Firebase Emulator + Mailpit
├── openspec/                     # Kit de IA + 15 especificaciones formales (1 por RF)
├── src/
│   ├── Ascenso.Domain/           # C# puro: Programas/, Postulaciones/, Evaluacion/,
│   │                             #   BecasYDesembolsos/, Auditoria/, Common/, Services/
│   ├── Ascenso.Application/      # Commands/Queries (15 RF), DTOs, Validators, AOP,
│   │                             #   Ports/ (externos) y Abstractions/ (internos)
│   ├── Ascenso.Infrastructure/   # Persistence/ (DbContext, Migrations, Repos, Seeds),
│   │                             #   Adapters/ (Firebase, Mailpit, Otp, Clock, Auth)
│   └── Ascenso.Api/              # Program.cs, Endpoints, ProblemDetails, Auth, Swagger
├── tests/
│   ├── Ascenso.Domain.Tests/     # xUnit: invariantes de 8 agregados, 5 servicios y VOs
│   └── Ascenso.Integration.Tests/# xUnit + PostgreSQL: concurrencia RF-12-HU-3 / RF-20
└── web/                          # Next.js (App Router) + React + TypeScript
```

### 6.2 Contratos de Puertos Externos y Puertos Internos de Aplicación

#### A. Puertos Externos del Cliente (Entregable Obligatorio Nivel A)
| Puerto (`Ascenso.Application.Ports`) | Firma / Operaciones clave | Adaptador Concreto (`Infrastructure`) | *Test Double* (`Tests`) | Política Transaccional y Seguridad |
| :--- | :--- | :--- | :--- | :--- |
| **`IDocumentStoragePort`** | `UploadAsync(stream, fileName, contentType, pathPrefix, ct) -> StoragePath`<br>`DownloadStreamAsync(storagePath, ct) -> (Stream, ContentType, FileName)`<br>`DeleteAsync(storagePath, ct)` | `FirebaseStorageAdapter` (HTTP API de Firebase Storage Emulator en `:9199` / Cloud) | `InMemoryDocumentStorageFake` | Subida síncrona antes de guardar metadatos. **Descarga mediada por backend** tras verificar JWT, rol y titularidad/asignación (jamás se exponen enlaces públicos de constancias de ingresos). **Limpieza compensatoria (best-effort delete):** si `UploadAsync` tiene éxito pero falla el commit en PostgreSQL, se intenta `DeleteAsync` para no dejar huérfanos. |
| **`IEmailNotificationPort`** | `SendAwardNotificationAsync(toEmail, studentName, programName, amountUsd, deadlineCaracas, ct)`<br>`SendOtpEmailAsync(toEmail, recipientName, otpCode, expiresMinutes, ct)` | `MailpitEmailAdapter` (`MailKit` → SMTP `:1025`, bandeja web `:8025`) | `SpyEmailNotificationPort` | En `RF-15-HU-1`, se ejecuta **post-commit / no bloqueante** (un error SMTP se registra como `Warning` estructurado pero **no** revierte el otorgamiento ni su `RegistroAuditoria`). |
| **`IOtpDeliveryPort`** | `DeliverOtpAsync(toEmail, userName, otpCode, cuotaId, expiresAtUtc, ct)` | `SimulatedOtpDeliveryAdapter` (delega envío a `IEmailNotificationPort` hacia Mailpit y registra traza controlada en dev) | `StubOtpDeliveryPort` | Emisión previa a confirmar `RF-20-HU-1`; invalida cualquier OTP activo previo del mismo `(CuotaId, AdministradorFinancieroId)`. |

#### B. Puertos Internos de Soporte de Aplicación (Aislamiento Clean / Hexagonal)
| Puerto (`Ascenso.Application.Abstractions`) | Responsabilidad clave | Implementación (`Infrastructure` / `Api`) | *Test Double* (`Tests`) |
| :--- | :--- | :--- | :--- |
| **`IUnitOfWork`** | `BeginTransactionAsync()`, `SaveChangesAsync(ct)`, `CommitAsync()`, `RollbackAsync()` — garantiza atomicidad entre `ProgramaDeBeca`, `Beca`, `Postulacion`, `VerificacionOtp` y `RegistroAuditoria` sin exponer `DbContext`. | `EfCoreUnitOfWork` | `InMemoryUnitOfWorkFake` |
| **`IClock`** | `DateTimeOffset UtcNow`, `DateTimeOffset NowCaracas` (`America/Caracas`, `UTC-4`). | `SystemClockAdapter` | `FakeClock` |
| **`IPasswordHasher`** | `Hash(string plain)`, `Verify(string plain, string hash)` para contraseñas de usuarios semilla `RF-37`. | `AspNetPasswordHasherAdapter` (PBKDF2) | `PlainTestPasswordHasher` |
| **`ITokenService`** | `GenerateToken(UsuarioRef usuario) -> AuthTokenResult` (JWT firmado HMAC-SHA256 con claims `sub`, `email`, `name`, `role`). | `JwtTokenService` | `StubTokenService` |
| **`ICurrentUserService`** | `Guid UserId`, `RolUsuario Role`, `string FullName`, `bool IsAuthenticated`. | `HttpContextCurrentUserService` | `FakeCurrentUserService` |

### 6.3 Mapeo de Casos de Uso por Módulo (`Ascenso.Application`)
| Módulo | Comandos (Escritura) | Consultas (Lectura) | RFs |
| :--- | :--- | :--- | :---: |
| **`Auth`** | `LoginCommand` | `GetMeQuery` | `RF-37` |
| **`Programas`** | `CrearProgramaCommand`, `ModificarProgramaCommand`, `PublicarConvocatoriaCommand`, `ModificarConvocatoriaCommand` | `ListarProgramasQuery`, `ObtenerProgramaDetalleQuery`, `ConsultarDisponibilidadProgramaQuery`, `ListarConvocatoriasQuery` | `RF-11`, `RF-12`, `RF-02` |
| **`Postulaciones`** | `RegistrarPostulacionCommand`, `CargarDocumentoSoporteCommand`, `EnviarPostulacionAVerificacionCommand` *(dispara `RF-04`)* | `ConsultarPerfilPostulacionQuery` *(DTO segregado)*, `ListarDocumentosPostulacionQuery`, `DescargarDocumentoSoporteQuery`, `ConsultarElegibilidadQuery` | `RF-01`, `RF-03`, `RF-04` |
| **`Evaluacion`** | `ConformarComiteCommand`, `AgregarMiembroComiteCommand`, `RemoverMiembroComiteCommand` *(reasignación atómica)*, `AsignarDobleEvaluacionCommand`, `ModificarAsignacionCommand`, `ConfigurarRubricaCommand`, `EditarRubricaCommand`, `EliminarCriterioRubricaCommand`, `RegistrarEvaluacionCommand` | `ObtenerComiteQuery`, `ObtenerRubricaQuery`, `ListarCasosAsignadosEvaluadorQuery`, `ObtenerExpedienteEvaluadorQuery`, `ConsultarRankingProgramaQuery` | `RF-06`, `RF-07`, `RF-08`, `RF-09` |
| **`BecasYDesembolsos`** | `EmitirCartaOtorgamientoCommand`, `RechazarPostulacionEvaluadaCommand`, `ProcesarVencimientosProgramaCommand`, `AceptarOfertaBecaCommand`, `RechazarOfertaBecaCommand`, `ProgramarCalendarioMensualCommand`, `ModificarCalendarioMensualCommand`, `SolicitarOtpDesembolsoCommand`, `ConfirmarDesembolsoCommand`, `MarcarDesembolsoFallidoODevueltoCommand`, `ResolverIncidenciaDesembolsoCommand` | `ConsultarCartaOtorgamientoQuery`, `ConsultarCalendarioDesembolsosQuery` | `RF-15`, `RF-16`, `RF-19`, `RF-20` |
| **`Auditoria`** | *(Sin comandos públicos; creación interna atómica vía `IRegistroAuditoriaRepository.AddAsync`)* | `ConsultarHistorialDecisionesQuery` | `RF-35` |

### 6.4 Patrones de Diseño y Aspectos Transversales (AOP)
- **Patrones de diseño aplicados:** *Repository*, *Unit of Work*, *Ports & Adapters (Hexagonal)*, *Domain Services*, *Value Object*, *Strategy* (`CoberturaBeca.CalcularCostoReferencial`), *Factory Methods* en agregados y *Mediator* (`MediatR`).
- **Aspectos transversales (AOP en `.NET 8`):**
  1. **Middleware Global de Excepciones (`ExceptionHandlingMiddleware`):** intercepta toda excepción no controlada y la traduce a **`ProblemDetails` (RFC 7807)** con código HTTP determinista (`ValidationException → 400`, `UnauthorizedAccessException → 403`, `NotFoundException → 404`, `ConcurrencyConflictException / DbUpdateConcurrencyException / UniqueConstraintViolation → 409`, `DomainRuleViolationException → 422`).
  2. **Cadena `IPipelineBehavior<TRequest, TResponse>` de MediatR (orden de ejecución):**
     - **`LoggingBehavior`:** registra inicio, duración en ms, `UserId`, rol y resultado (excluyendo contraseñas, códigos OTP y datos socioeconómicos).
     - **`AuthorizationBehavior`:** verifica atributos `[AuthorizeRoles(...)]` contra `ICurrentUserService` antes de tocar repositorios.
     - **`ValidationBehavior`:** ejecuta `FluentValidation` sobre el comando/query y aborta con `400 Bad Request` si falla el formato.
     - **`TransactionBehavior`:** para todo `ICommand`, abre transacción en `IUnitOfWork`, ejecuta el handler, hace `CommitAsync()` y solo **después del commit** despacha eventos post-commit (como `BecaOtorgada` hacia `MailpitEmailAdapter`); ante cualquier excepción hace `RollbackAsync()` automático.

---

## 7. Vista de Datos (PostgreSQL), Estrategia de Concurrencia y *Seed Data*

### 7.1 Modelo Entidad-Relación (DER)
```mermaid
erDiagram
    periodos_academicos ||--o{ programas_beca : "periodo_id"
    programas_beca ||--o{ programa_donantes : "programa_id"
    donantes ||--o{ programa_donantes : "donante_id"
    programas_beca ||--o{ programa_carreras_elegibles : "programa_id"
    universidades_aliadas ||--o{ carreras_elegibles : "universidad_id"
    carreras_elegibles ||--o{ programa_carreras_elegibles : "carrera_id"
    programas_beca ||--o| ciclos_postulacion : "programa_id (único/periodo)"
    programas_beca ||--o| comites_evaluadores : "programa_id"
    comites_evaluadores ||--o{ miembros_comite : "comite_id"
    programas_beca ||--o| rubricas_evaluacion : "programa_id"
    rubricas_evaluacion ||--o{ criterios_rubrica : "rubrica_id"
    ciclos_postulacion ||--o{ postulaciones : "ciclo_postulacion_id"
    usuarios ||--o{ postulaciones : "postulante_id"
    postulaciones ||--o{ documentos_soporte : "postulacion_id"
    postulaciones ||--o{ asignaciones_evaluador : "postulacion_id"
    postulaciones ||--o{ evaluaciones : "postulacion_id"
    evaluaciones ||--o{ puntuaciones_criterio : "evaluacion_id"
    postulaciones ||--o| becas : "postulacion_id"
    becas ||--|| ofertas_otorgamiento : "beca_id"
    becas ||--o{ cuotas_desembolso : "beca_id"
    cuotas_desembolso ||--o{ incidencias_desembolso : "cuota_id"
    cuotas_desembolso ||--o{ verificaciones_otp : "cuota_id"
    postulaciones ||--o{ registros_auditoria : "postulacion_id"
```

### 7.2 Especificación de Tablas, Restricciones e Índices Críticos (PostgreSQL 16)
| Tabla PostgreSQL | Agregado / Seed | Columnas clave y restricciones críticas (`UNIQUE`, `CHECK`, `INDEX`, `xmin`) |
| :--- | :--- | :--- |
| **`programas_beca`** | `ProgramaDeBeca` | `id (PK)`, `periodo_id (FK)`, `nombre`, `presupuesto_total numeric(18,2)`, `presupuesto_comprometido numeric(18,2)`, `presupuesto_desembolsado numeric(18,2)`, `tipo_cobertura`, `parametro_cobertura numeric(18,2)`, `cupo_total int`, `cupo_ocupado int`, `duracion_meses int`, **`xmin` (token concurrencia)**. Restricciones: `UNIQUE(periodo_id, LOWER(nombre))`; `CHECK(presupuesto_total > 0)`; `CHECK(presupuesto_desembolsado >= 0 AND presupuesto_desembolsado <= presupuesto_comprometido AND presupuesto_comprometido <= presupuesto_total)`; `CHECK(cupo_ocupado >= 0 AND cupo_ocupado <= cupo_total)`. |
| **`ciclos_postulacion`** | `CicloPostulacion` | `id (PK)`, `programa_id (FK)`, `periodo_id (FK)`, `apertura_utc timestamptz`, `cierre_postulacion_utc timestamptz`, `inicio_evaluacion_utc timestamptz`, `cierre_evaluacion_utc timestamptz`, `documentos_obligatorios jsonb`, `cupo_publicado int`, `promedio_minimo numeric(4,2)`. Restricciones: **`UNIQUE(programa_id, periodo_id)`**; `CHECK(apertura_utc < cierre_postulacion_utc AND cierre_postulacion_utc < inicio_evaluacion_utc AND inicio_evaluacion_utc < cierre_evaluacion_utc)`; `CHECK(promedio_minimo > 0 AND promedio_minimo <= 20)`. |
| **`comites_evaluadores` / `miembros_comite`** | `ComiteEvaluador` | `UNIQUE(programa_id)` en comité; `UNIQUE(comite_id, evaluador_id)` en miembros. |
| **`rubricas_evaluacion` / `criterios_rubrica`** | `RubricaEvaluacion` | `UNIQUE(programa_id)` en rúbrica; `CHECK(peso_porcentual > 0 AND peso_porcentual <= 100)` y `CHECK(puntaje_minimo >= 0 AND puntaje_minimo < puntaje_maximo)` en criterios. |
| **`postulaciones`** | `Postulacion` | `id (PK)`, `ciclo_postulacion_id (FK)`, `programa_id (FK)`, `periodo_id (FK)`, `postulante_id (FK)`, `identificacion`, `correo`, `telefono`, `universidad_id (FK)`, `carrera_id (FK)`, `estatus_matricula`, `promedio numeric(4,2)`, `ingreso_familiar_usd numeric(18,2)`, `composicion_familiar int`, `estado`, `elegibilidad_aprobada bool`, `motivo_no_elegibilidad`, `puntuacion_consolidada numeric(5,2)`, **`xmin` (token concurrencia)**. Restricciones: **`UNIQUE(postulante_id, ciclo_postulacion_id)`**; `CHECK(promedio >= 0 AND promedio <= 20)`; `CHECK(composicion_familiar > 0)`. |
| **`documentos_soporte` / `asignaciones_evaluador` / `evaluaciones` / `puntuaciones_criterio`** | Entidades internas de `Postulacion` | `UNIQUE(postulacion_id, LOWER(tipo_documento))` (reemplazo limpio en `RF-03`); `CHECK(tamano_bytes > 0 AND tamano_bytes <= 5242880)`; `UNIQUE(postulacion_id, evaluador_id)` tanto en asignaciones como en evaluaciones; `UNIQUE(evaluacion_id, criterio_id)`. |
| **`becas`** | `Beca` | `id (PK)`, `postulacion_id (FK UNIQUE)`, `programa_id (FK)`, `periodo_id (FK)`, `estudiante_id (FK)`, `universidad_id (FK)`, `estado` (`CHECK(estado IN ('Otorgada', 'Activa'))`), **`xmin` (token concurrencia)**. **Índice único parcial crítico:** `CREATE UNIQUE INDEX ux_becas_una_activa_por_periodo ON becas (estudiante_id, periodo_id) WHERE estado = 'Activa';` |
| **`ofertas_otorgamiento`** | `OfertaOtorgamiento` | `id (PK)`, `beca_id (FK UNIQUE)`, `monto_total_aprobado numeric(18,2) CHECK(> 0)`, `duracion_meses int CHECK(> 0)`, `promedio_permanencia numeric(4,2)`, `horas_servicio int`, `reportes_exigidos text`, `fecha_emision_utc timestamptz`, `fecha_limite_utc timestamptz CHECK(> fecha_emision_utc)`, `estado_oferta` (`Vigente`/`Aceptada`/`Rechazada`/`Vencida`), `recursos_liberados bool`. |
| **`cuotas_desembolso` / `incidencias_desembolso`** | `CuotaDesembolso` | `id (PK)`, `beca_id (FK)`, `numero_cuota int`, `ano int`, `mes int CHECK(mes BETWEEN 1 AND 12)`, `fecha_prevista date`, `monto numeric(18,2) CHECK(> 0)`, `estado_cuota` (`Pendiente`/`Pagado`/`FallidoDevuelto`), `fecha_pago_efectiva date`, `metodo_pago`, `tipo_destinatario`, `universidad_destinataria_id (FK nullable)`. Restricción: **`UNIQUE(beca_id, ano, mes)`**. Incidencias: tabla *append-only* vinculada por `cuota_id`. |
| **`verificaciones_otp`** | `VerificacionOtp` | `id (PK)`, `cuota_id (FK)`, `usuario_id (FK)`, `codigo_hash text`, `fecha_creacion_utc timestamptz`, `fecha_expiracion_utc timestamptz`, `usado bool`. Índice `(cuota_id, usuario_id, usado)`. |
| **`registros_auditoria`** | `RegistroAuditoria` | `id (PK)`, `postulacion_id (FK)`, `beca_id (FK nullable)`, `estudiante_id (FK)`, `periodo_id (FK)`, `tipo_decision`, `estado_anterior`, `estado_nuevo`, `actor_id (FK nullable)`, `actor_tipo`, `actor_etiqueta`, `fecha_hora_utc timestamptz`, `justificacion text CHECK(LENGTH(TRIM(justificacion)) > 0)`. **Protección append-only:** trigger `BEFORE UPDATE OR DELETE ON registros_auditoria` que lanza excepción `P0001` prohibiendo modificación/borrado en BD (`RF-35-HU-3`). |
| **`donantes`, `universidades_aliadas`, `carreras_elegibles`, `usuarios`, `periodos_academicos`** | Datos Semilla (`RF-13/14/37/38`) | Tablas de solo lectura en Nivel A; `carreras_elegibles` incluye `matricula_referencia_periodo numeric(18,2) CHECK(> 0)`; `usuarios` incluye `UNIQUE(LOWER(correo))`, `password_hash`, `rol`. |

### 7.3 Estrategia Única de Concurrencia en PostgreSQL (`ADR-02`)
- **Mecanismo único seleccionado:** **Optimistic Concurrency con columna de sistema `xmin` de PostgreSQL**, configurada en EF Core 8 vía `builder.Property<uint>("xmin").IsRowVersion();` sobre las tres fronteras concurrentes: **`programas_beca`**, **`becas`** y **`postulaciones`**.
- **Cómo garantiza consistencia real en `RF-12-HU-3` (otorgamiento concurrente) y `RF-20-HU-2` (desembolso concurrente):**
  1. Dos transacciones concurrentes (`T1` y `T2`, ejecutadas por 2 coordinadores o 2 administradores financieros) leen el mismo registro de `programas_beca` con `xmin = X`.
  2. Ambas validan en memoria que el saldo/cupo alcanza y modifican la entidad.
  3. Al ejecutar `SaveChangesAsync()` dentro de `IUnitOfWork`, EF Core emite `UPDATE programas_beca SET ... WHERE id = @id AND xmin = X`.
  4. PostgreSQL serializa la actualización a nivel de fila: `T1` hace `COMMIT` cambiando `xmin` a `Y` (1 fila afectada); inmediatamente `T2` ve `0` filas afectadas y EF Core lanza `DbUpdateConcurrencyException`.
  5. `TransactionBehavior` revierte completamente `T2` (incluyendo la `Beca`, la `Postulacion` o la cuota y el `RegistroAuditoria` de `T2`) y el middleware retorna **`409 Conflict`** (`ProblemDetails`) indicando que los recursos del programa fueron modificados concurrentemente y deben reconsultarse.
- **Mismo blindaje en `Beca` y `Postulacion`:**
  - Carrera `AceptarOferta` vs. `VencerOfertaIdempotente` (`RF-16-HU-1`/`HU-3`): solo una transacción logra actualizar `becas` con `xmin = X`; la otra recibe `409 Conflict` y jamás se liberan recursos dos veces.
  - Evaluadores simultáneos sobre la misma `Postulacion` (`RF-08`/`RF-09-HU-1`): `xmin` en `postulaciones` evita que dos envíos simultáneos se pisen y asegura que el segundo reintente/recalcule correctamente el 100 % de `PuntuacionConsolidada`.

### 7.4 Especificación del Script Reproducible de *Seed Data* (`RF-13`, `RF-14`, `RF-37`, `RF-38`)
- **Implementación:** `Ascenso.Infrastructure/Persistence/Seeds/DatabaseSeeder.cs` ejecutado de forma **idempotente** al iniciar el entorno local/demo (verifica existencia por clave antes de insertar).
- **Conjunto mínimo precargado (listo para Demo E2E y concurrencia):**
  - **`RF-38` (Periodo actual):** `2026-2` (`01/09/2026` – `31/01/2027`, `EsActual = true`).
  - **`RF-13` (Donantes):** `Fundación Horizonte`, `Egresados UCAB Promoción 2000`, `Alianza Tech Venezuela`.
  - **`RF-14` (Universidades y Carreras con Matrícula por Periodo en USD `$`):**
    - `UCAB`: Ingeniería Informática (`$2,400.00`), Administración (`$2,000.00`).
    - `USB`: Ingeniería de Computación (`$1,800.00`).
    - `UCV`: Economía (`$1,500.00`).
  - **`RF-37` (Usuarios precargados con contraseña hasheada de prueba, ej. `Ascenso2026!`):**
    - **2 Coordinadores:** `coord1@ascenso.org`, `coord2@ascenso.org` *(prueba concurrente `RF-12-HU-3`)*.
    - **2 Administradores financieros:** `finanzas1@ascenso.org`, `finanzas2@ascenso.org` *(prueba concurrente `RF-20-HU-2`)*.
    - **3 Evaluadores distintos:** `eval1@ascenso.org`, `eval2@ascenso.org`, `eval3@ascenso.org` *(doble evaluación y remoción con reemplazo en `RF-06-HU-4`)*.
    - **1 Dirección:** `direccion@ascenso.org` *(supervisión `RF-35`)*.
    - **3 Postulantes:** `postulante1@correo.com`, `postulante2@correo.com`, `postulante3@correo.com` *(ranking con corte, postulaciones paralelas, caso `"No elegible"` y aislamiento de privacidad)*.

---

## 8. Contrato de API REST (Backend `.NET 8` ↔ Frontend `Next.js`)

### 8.1 Convenciones Transversales, Autenticación JWT y Confidencialidad
- **Base URL y serialización:** `/api/v1/*`, JSON `camelCase`, montos USD con 2 decimales, fechas en ISO-8601 UTC (`2026-12-10T18:00:00Z`); el frontend muestra fechas en `America/Caracas` (`UTC-4`).
- **Autenticación única (`ADR-04`):** `POST /api/v1/auth/login` recibe `{ email, password }`, valida contra `usuarios` (semilla `RF-37`) y retorna `{ accessToken, expiresAtUtc, user: { id, fullName, email, role } }`. Todas las rutas protegidas requieren cabecera `Authorization: Bearer <token>`.
- **Confidencialidad socioeconómica (`RF-01-HU-3`, `RF-08-HU-1`):** `PostulacionDetalleDto` únicamente incluye `datosSocioeconomicos` cuando `ICurrentUserService` es el Postulante titular, un Coordinador de programa o un Evaluador asignado a esa postulación; para cualquier otro perfil el endpoint retorna `403 Forbidden` (o utiliza DTOs reducidos sin esos campos).
- **Errores estándar (`ProblemDetails` RFC 7807):** `400` (validación de entrada), `401` (sin token/expirado), `403` (rol o titularidad no autorizada), `404` (no encontrado), `409` (concurrencia `xmin` o unicidad duplicada), `422` (regla de negocio de dominio).

### 8.2 Catálogo de Endpoints por Etapa del Flujo (15 RF)
| Etapa / RF | Método y Ruta | Roles autorizados | Resumen Request / Response |
| :--- | :--- | :--- | :--- |
| **Auth / Seeds** | `POST /api/v1/auth/login`<br>`GET /api/v1/catalogos/semilla` | Público (login)<br>Autenticado | Login → JWT + perfil.<br>Retorna donantes (`RF-13`), universidades/carreras (`RF-14`), periodo actual (`RF-38`) y evaluadores (`RF-37` para Coordinador). |
| **`RF-11`** | `POST /api/v1/programas`<br>`GET /api/v1/programas`<br>`GET /api/v1/programas/{id}`<br>`PUT /api/v1/programas/{id}` | Coordinador (C/U/R)<br>Finanzas (R) | Crear, listar, consultar detalle y modificar programa (validando piso comprometido/ocupado y bloqueo de equidad). |
| **`RF-12`** | `GET /api/v1/programas/{id}/disponibilidad` | Coordinador, Finanzas | Retorna `presupuestoTotal`, `presupuestoComprometido`, `presupuestoDisponibleParaOtorgar`, `presupuestoDesembolsado`, `saldoPendientePorDesembolsar`, `cupoTotal`, `cupoOcupado`, `cupoDisponible`. |
| **`RF-02`** | `POST /api/v1/programas/{id}/convocatoria`<br>`GET /api/v1/convocatorias`<br>`PUT /api/v1/convocatorias/{id}` | Coordinador (C/U/R)<br>Postulante (R) | Publicar ciclo único, listar convocatorias (con estado temporal) y modificar solo antes de apertura. |
| **`RF-01`** | `POST /api/v1/convocatorias/{id}/postulaciones`<br>`GET /api/v1/postulaciones/mias`<br>`GET /api/v1/postulaciones/{id}` | Postulante (C/R propio)<br>Coordinador (R) | Registrar postulación (`Recibida`), consultar propias y ver detalle respetando confidencialidad socioeconómica. |
| **`RF-03`** | `POST /api/v1/postulaciones/{id}/documentos`<br>`GET /api/v1/postulaciones/{id}/documentos`<br>`GET /api/v1/postulaciones/{id}/documentos/{docId}/descargar`<br>`POST /api/v1/postulaciones/{id}/enviar-verificacion` | Postulante titular<br>Coordinador / Eval. asignado (R/descarga) | Subir/reemplazar (`multipart/form-data`, `<= 5 MB`) en Firebase; listar; **descarga mediada (stream)**; enviar a `EnVerificacion` disparando síncronamente `RF-04`. |
| **`RF-04`** | `GET /api/v1/postulaciones/{id}/elegibilidad` | Postulante titular, Coordinador | Resultado de elegibilidad automática y motivo detallado si quedó `NoElegible`. |
| **`RF-06`** | `PUT /api/v1/programas/{id}/comite`<br>`POST /api/v1/programas/{id}/comite/miembros`<br>`DELETE /api/v1/programas/{id}/comite/miembros/{evalId}`<br>`POST /api/v1/programas/{id}/asignaciones`<br>`PUT /api/v1/postulaciones/{id}/asignaciones` | Coordinador | Conformar comité, agregar/remover miembro (con `reemplazoEvaluadorId` atómico si aplica), asignar y modificar doble evaluación (`>= 2` distintos). |
| **`RF-07`** | `PUT /api/v1/programas/{id}/rubrica`<br>`GET /api/v1/programas/{id}/rubrica`<br>`DELETE /api/v1/programas/{id}/rubrica/criterios/{critId}` | Coordinador (C/U/D/R)<br>Evaluador (R) | Configurar/editar criterios sumando 100 %, eliminar criterio en periodo inactivo y consultar rúbrica. |
| **`RF-08`** | `GET /api/v1/evaluaciones/mis-casos`<br>`GET /api/v1/evaluaciones/casos/{postulacionId}`<br>`POST /api/v1/evaluaciones/casos/{postulacionId}` | Evaluador asignado | Listar casos asignados, abrir expediente + documentos Firebase y enviar calificación completa e inmutable (calcula consolidación al 100 %). |
| **`RF-09`** | `GET /api/v1/programas/{id}/ranking` | Coordinador | Listado descendente de elegibles consolidados con `costoReferencialUsd`, línea de corte y motivo de corte (`cupo` / `presupuesto` / `cero`). |
| **`RF-15`** | `POST /api/v1/postulaciones/{id}/otorgar`<br>`POST /api/v1/postulaciones/{id}/rechazar`<br>`POST /api/v1/programas/{id}/ofertas/procesar-vencidas`<br>`GET /api/v1/becas/{becaId}/carta` | Coordinador (acciones)<br>Postulante titular / Coordinador (R carta) | Emitir carta (`RF-12` + `RF-35` + correo post-commit), rechazar no seleccionada con justificación, cerrar vencidas idempotente y consultar carta estructurada. |
| **`RF-16`** | `POST /api/v1/becas/{becaId}/aceptar`<br>`POST /api/v1/becas/{becaId}/rechazar` | Postulante titular | Aceptar oferta (`Otorgada → Activa`, revalidando no doble beca activa) o rechazar (motivo opcional) liberando presupuesto/cupo. |
| **`RF-19`** | `POST /api/v1/becas/{becaId}/calendario`<br>`GET /api/v1/becas/{becaId}/calendario`<br>`PUT /api/v1/becas/{becaId}/calendario` | Finanzas (C/U/R)<br>Becario titular (R) | Programar, consultar y editar cuotas mensuales `Pendiente` respetando `Sum(cuotas) <= MontoTotalAprobado`. |
| **`RF-20`** | `POST /api/v1/cuotas/{cuotaId}/otp`<br>`POST /api/v1/cuotas/{cuotaId}/confirmar`<br>`POST /api/v1/cuotas/{cuotaId}/marcar-incidencia`<br>`POST /api/v1/cuotas/{cuotaId}/resolver-incidencia` | Finanzas | Emitir OTP (hacia Mailpit), confirmar desembolso con OTP + doble tope + `xmin`, marcar `FallidoDevuelto` (restituyendo saldo si estaba pagado) y resolver a `Pendiente`. |
| **`RF-35`** | `GET /api/v1/postulaciones/{id}/auditoria` | Coordinador, Dirección | Historial cronológico inmutable de decisiones (sin endpoints `PUT`, `PATCH` ni `DELETE`). |

---

## 9. Arquitectura Frontend (React + Next.js) y Árbol de Componentes

> *Alcance deliberadamente compacto:* Esta sección define rutas, árbol de componentes y catálogo de pantallas mínimas para habilitar desarrollo rápido en paralelo hacia el `07/01/2027`, reservando el espacio de capturas finales para la Fase 6.

### 9.1 Organización de Rutas y Principio de Cliente Delgado
- **Cliente delgado:** Next.js no duplica reglas de negocio; consume `/api/v1/*` vía cliente HTTP tipado (`lib/apiClient.ts`) adjuntando `Authorization: Bearer <jwt>` y solo ofrece validaciones preventivas de UX (suma visual 100 % en `RF-07`, tamaño 5 MB en `RF-03`, confirmación de acciones irreversibles).
- **Segregación de rutas (App Router):** `/login`, `/coordinador/*`, `/postulante/*`, `/evaluador/*`, `/finanzas/*`, `/direccion/*`, con *guard* de sesión y redirección según el rol del JWT.

### 9.2 Árbol de Componentes Frontend (`web/src/`)
```text
web/src/
├── app/
│   ├── login/page.tsx                          # Login simple (cuentas semilla RF-37)
│   ├── coordinador/
│   │   ├── programas/page.tsx                  # RF-11, RF-12 (listado, alta, saldos)
│   │   ├── programas/[id]/convocatoria/page.tsx# RF-02 (publicar/editar ciclo)
│   │   ├── programas/[id]/comite/page.tsx      # RF-06 (comité y doble evaluación)
│   │   ├── programas/[id]/rubrica/page.tsx     # RF-07 (criterios y suma 100 %)
│   │   ├── programas/[id]/ranking/page.tsx     # RF-09, RF-15 (corte, otorgar/vencidas)
│   │   └── postulaciones/[id]/page.tsx         # RF-01, RF-03, RF-35 (expediente/audit)
│   ├── postulante/
│   │   ├── convocatorias/page.tsx              # RF-02-HU-2, RF-01-HU-1 (postular)
│   │   ├── mis-postulaciones/[id]/page.tsx     # RF-03, RF-04 (Firebase y elegibilidad)
│   │   └── mi-beca/[becaId]/page.tsx           # RF-15, RF-16, RF-19 (carta y cuotas)
│   ├── evaluador/
│   │   └── casos/[postulacionId]/page.tsx      # RF-08 (expediente, docs y rúbrica)
│   ├── finanzas/
│   │   ├── programas/page.tsx                  # RF-11-HU-2, RF-12-HU-1 (saldos)
│   │   └── becas/[becaId]/desembolsos/page.tsx # RF-19, RF-20 (calendario, OTP, fallos)
│   └── direccion/
│       └── auditoria/page.tsx                  # RF-35-HU-2/3 (historial solo lectura)
├── components/                                 # RoleLayout, SaldoCard, DocumentUploader,
│                                               #   RubricWeightEditor, RankingTable,
│                                               #   OfferCardView, OtpConfirmModal, Audit
└── lib/                                        # apiClient.ts, authContext.tsx, formatters
```

### 9.3 Catálogo de Pantallas Mínimas (Capturas Finales en Fase 6)
| # | Pantalla | Ruta | Rol(es) | RFs cubiertos | Estado |
| :-: | :--- | :--- | :--- | :---: | :---: |
| 1 | Inicio de Sesión | `/login` | Todos (`RF-37`) | `RF-37` | Diseñada *(captura Fase 6)* |
| 2 | Gestión y Saldos de Programas | `/coordinador/programas` | Coordinador, Finanzas (R) | `RF-11`, `RF-12` | Diseñada *(captura Fase 6)* |
| 3 | Configuración de Convocatoria | `/coordinador/programas/[id]/convocatoria` | Coordinador | `RF-02` | Diseñada *(captura Fase 6)* |
| 4 | Comité y Asignación Doble | `/coordinador/programas/[id]/comite` | Coordinador | `RF-06` | Diseñada *(captura Fase 6)* |
| 5 | Editor de Rúbrica (100 %) | `/coordinador/programas/[id]/rubrica` | Coordinador | `RF-07` | Diseñada *(captura Fase 6)* |
| 6 | Ranking, Corte y Otorgamiento | `/coordinador/programas/[id]/ranking` | Coordinador | `RF-09`, `RF-15` | Diseñada *(captura Fase 6)* |
| 7 | Expediente y Auditoría del Caso | `/coordinador/postulaciones/[id]` | Coordinador | `RF-01`, `RF-03`, `RF-35` | Diseñada *(captura Fase 6)* |
| 8 | Catálogo de Convocatorias y Postulación | `/postulante/convocatorias` | Postulante | `RF-02`, `RF-01` | Diseñada *(captura Fase 6)* |
| 9 | Carga Documental Firebase y Elegibilidad | `/postulante/mis-postulaciones/[id]` | Postulante | `RF-03`, `RF-04` | Diseñada *(captura Fase 6)* |
| 10 | Carta de Otorgamiento, Formalización y Pagos | `/postulante/mi-beca/[becaId]` | Postulante / Becario | `RF-15`, `RF-16`, `RF-19` | Diseñada *(captura Fase 6)* |
| 11 | Bandeja y Calificación del Evaluador | `/evaluador/casos/[postulacionId]` | Evaluador | `RF-08` | Diseñada *(captura Fase 6)* |
| 12 | Consulta Presupuestaria Financiera | `/finanzas/programas` | Finanzas | `RF-11`, `RF-12` | Diseñada *(captura Fase 6)* |
| 13 | Calendario Mensual, OTP y Desembolsos | `/finanzas/becas/[becaId]/desembolsos` | Finanzas | `RF-19`, `RF-20` | Diseñada *(captura Fase 6)* |
| 14 | Supervisión de Auditoría Inmutable | `/direccion/auditoria` | Dirección | `RF-35` | Diseñada *(captura Fase 6)* |

---

## 10. Estrategia de Pruebas, Despliegue Local y Puente hacia OpenSpec

### 10.1 Pirámide de Pruebas y Demostración de Concurrencia
- **Pruebas unitarias (`tests/Ascenso.Domain.Tests` — xUnit):** prueban las invariantes de los 8 agregados, 13 *Value Objects* y 5 Servicios de Dominio en memoria (cero BD ni red), usando `FakeClock`, `InMemoryDocumentStorageFake`, `SpyEmailNotificationPort` y `StubOtpDeliveryPort`.
- **Pruebas de integración y concurrencia real (`tests/Ascenso.Integration.Tests` — xUnit + PostgreSQL 16):**
  - **`RF-12-HU-3` (Otorgamiento concurrente):** lanza dos `EmitirCartaOtorgamientoCommand` paralelos (`Task.WhenAll`) de `$700` cada uno con dos coordinadores sobre un programa con `$1,000` disponibles → verifica exactamente **1 éxito (`201`)**, **1 rechazo (`409 Conflict`)**, `PresupuestoDisponibleParaOtorgar == $300`, `CupoOcupado == 1` y exactamente **1 `RegistroAuditoria`**.
  - **`RF-20-HU-2` (Desembolso concurrente):** lanza dos `ConfirmarDesembolsoCommand` paralelos de `$700` cada uno con dos administradores financieros sobre un saldo pendiente por desembolsar de `$1,000` → verifica **1 éxito**, **1 rechazo (`409 Conflict`)**, `SaldoPendientePorDesembolsar == $300` y **`PresupuestoDisponibleParaOtorgar` intacto**.
  - **`RF-35-HU-1` / `HU-3`:** verifica rollback atómico ante fallo de auditoría y excepción de PostgreSQL ante intento de `UPDATE`/`DELETE` sobre `registros_auditoria`.

### 10.2 Arquitectura de Ejecución Local, CORS y Variables de Entorno (Demo E2E)
- **Orquestación local (`docker-compose.yml`):**
  1. `postgres` (`postgres:16-alpine`, puerto `5432`) — base de datos con migraciones EF Core + `DatabaseSeeder` idempotente.
  2. `firebase-emulator` (Firebase Storage Emulator, puerto `9199` + UI `:4000`) — almacenamiento de documentos `RF-03`.
  3. `mailpit` (`axllent/mailpit`, SMTP `:1025` + bandeja web `http://localhost:8025`) — visualización en vivo de correos `RF-15` y códigos OTP `RF-20`.
  4. `Ascenso.Api` (`.NET 8`, `http://localhost:5000` / `https://localhost:5001` + Swagger en `/swagger`).
  5. `web` (`Next.js`, `http://localhost:3000`).
- **Configuración explícita de CORS (en `Ascenso.Api/Program.cs`):** política `AscensoWebPolicy` permitiendo exclusivamente los orígenes configurados en `Cors__AllowedOrigins` (`http://localhost:3000`), métodos `GET, POST, PUT, DELETE, OPTIONS` y cabeceras `Authorization, Content-Type` *(no usar `AllowAnyOrigin` en producción)*.
- **Variables de entorno mínimas (`.env` / `appsettings.Development.json`):**
  - Backend: `ConnectionStrings__Postgres`, `Jwt__Secret` (>= 32 chars), `Jwt__Issuer`, `Jwt__Audience`, `Jwt__ExpiresMinutes`, `Cors__AllowedOrigins`, `Firebase__EmulatorHost` (`localhost:9199`), `Firebase__Bucket` (`ascenso-demo.appspot.com`), `Email__SmtpHost` (`localhost`), `Email__SmtpPort` (`1025`), `Email__From` (`notificaciones@ascenso.org`).
  - Frontend (`web/.env.local`): `NEXT_PUBLIC_API_URL=http://localhost:5000/api/v1`.

### 10.3 Puente hacia OpenSpec (`design.md`)
| Sección del DAS | Alimenta directamente a |
| :--- | :--- |
| **Secciones 4, 5 y 6 (ADRs, C4, Puertos/Adaptadores, AOP)** | `design.md` de los 15 cambios en `openspec/changes/` y reglas arquitectónicas del **Kit de IA**. |
| **Sección 7 (DER, Restricciones, `xmin`, `DatabaseSeeder`)** | `AppDbContext`, Fluent API Configurations, migraciones EF Core y script de *seeds*. |
| **Secciones 8, 9 y 10 (Contrato API, Árbol Next.js, CORS, Pruebas)** | Desarrollo paralelo sin bloqueos entre Jesús y Ramsés + ensayo final de la Demo E2E (`07/01/2027`). |
