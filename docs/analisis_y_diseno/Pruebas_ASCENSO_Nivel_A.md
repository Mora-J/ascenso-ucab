| UNIVERSIDAD CATÓLICA ANDRÉS BELLO • ESCUELA DE INGENIERÍA INFORMÁTICA |
| :--- |

# PROYECTO ASCENSO — NIVEL A
## Plan y Especificación de Casos de Prueba (Unitarias, Integración/Concurrencia y E2E)
### Estrategia ISO/IEC/IEEE 29119-3, Catálogo Completo de Casos de Prueba (`xUnit` C#) y Trazabilidad contra ISO/IEC 25010:2023

| Campo | Valor |
| :--- | :--- |
| **Institución** | Universidad Católica Andrés Bello (UCAB) — Escuela de Ingeniería Informática |
| **Materia / Profesor** | Desarrollo de Software — Prof. Bismarck Ponce |
| **Identificador del Documento** | `PTP-ASCENSO-NA-2026-001` |
| **Versión del Documento** | 1.0 |
| **Fecha de Emisión** | 30/12/2026 |
| **Fecha Objetivo de Entrega** | 07/01/2027 |
| **Alcance Oficial** | Nivel A — Equipos de 2 integrantes (15 RF / 50 HU / 8 Agregados / 5 Servicios de Dominio) |
| **Autores / Equipo** | González, Ramsés; Mora, Jesús |
| **Documentos Base** | `ERS_ASCENSO_Nivel_A.md` (v1.0), `Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` (v1.0), `DAS_ASCENSO_Nivel_A.md` (v1.0), `GUI_ASCENSO_Nivel_A.md` (v1.0) y Catálogo Consolidado (50 HU) |
| **Estado** | Versión 1.0 — Lista para implementación junto a cada RF vía OpenSpec |

> **Resumen Ejecutivo:** Este documento unifica el **Plan de Pruebas** (estrategia, riesgos, técnicas de diseño, entorno `*_test`, criterios de finalización y métricas) y la **Especificación Detallada de Casos de Prueba** (53 casos unitarios de dominio puro, 12 casos de integración/seguridad/concurrencia real sobre PostgreSQL 16 y 1 caso E2E HTTP automatizado de punta a punta) para el Proyecto **ASCENSO (Nivel A)** en C# (.NET 8 / `xUnit`).

---

## Histórico de Revisiones

| Fecha | Versión | Descripción | Autor(es) |
| :--- | :---: | :--- | :--- |
| 30/12/2026 | 1.0 | Emisión inicial del Plan y Especificación de Casos de Prueba para ASCENSO Nivel A: estrategia de pirámide de pruebas (`xUnit` + `WebApplicationFactory` + PostgreSQL `*_test`), registro de riesgos, catálogo completo de 66 casos trazables (`CP-U-01` a `CP-U-53`, `CP-I-01` a `CP-I-12` y `CP-E2E-01`), matriz de cobertura ISO/IEC 25010:2023 y puente hacia OpenSpec. | González, Ramsés; Mora, Jesús |

---

## Tabla de Contenido

| Sección | Título y Alcance |
| :---: | :--- |
| **1.** | **Propósito, Alcance y Referencias Normativas** — *Parte I • Frontera del plan, estándares ISO/IEC 29119 y 25010:2023, exclusiones Nivel A* |
| **2.** | **Contexto de las Pruebas y Registro de Riesgos** — *Parte I • Ítems bajo prueba (`Ascenso.Domain`, `Api`, PostgreSQL) y mitigación de riesgos críticos* |
| **3.** | **Estrategia, Técnicas de Diseño y Entorno de Pruebas** — *Parte I • Pirámide de pruebas, técnicas ISO 29119-4, *test doubles*, `IClock` y BD dedicada `*_test`* |
| **4.** | **Criterios de Finalización y Métricas de Calidad** — *Parte I • Compuertas por RF/PR, cierre E2E e indicadores verificables* |
| **5.** | **Especificación de Casos de Prueba Unitarios (`Ascenso.Domain.Tests`)** — *Parte II • 53 casos (`CP-U-01` a `CP-U-53`) cubriendo los 8 agregados, 13 VOs y 5 servicios* |
| **6.** | **Especificación de Casos de Integración, Seguridad y Concurrencia (`Ascenso.Integration.Tests`)** — *Parte II • 12 casos (`CP-I-01` a `CP-I-12`) sobre PostgreSQL `*_test`, `xmin`, `23505`, `ProblemDetails` y RBAC* |
| **7.** | **Especificación de Prueba E2E Automatizada Completa (`CP-E2E-01`)** — *Parte II • Recorrido HTTP `/api/v1/*` de punta a punta (convocatoria $\to$ desembolso $\to$ auditoría)* |
| **8.** | **Resumen de Cobertura y Matriz de Trazabilidad** — *Parte III • Relación `CP` $\leftrightarrow$ `Agregado/Componente` $\leftrightarrow$ `RF/HU/RNF` $\leftrightarrow$ `Prioridad`* |
| **9.** | **Integración con OpenSpec y Espacio Reservado para Evidencia Final (v2.0)** — *Parte III • Ejecución junto a cada RF y anexos de reporte `dotnet test` (Fase 6)* |

---

# PARTE I — PLAN DE PRUEBAS, ESTRATEGIA Y ENTORNO

## 1. Propósito, Alcance y Referencias Normativas

### 1.1 Propósito del Documento
Este documento establece la estrategia oficial de verificación y especifica caso por caso las **pruebas unitarias**, **pruebas de integración/concurrencia** y la **prueba E2E automatizada** que el equipo de desarrollo debe implementar y ejecutar sobre el backend C# (.NET 8) de la plataforma **ASCENSO (Nivel A)**. No contiene código fuente ni resultados de ejecución: describe con precisión qué componente probar, qué precondiciones fijar, qué acción ejecutar y qué resultado observable validar, permitiendo a cualquiera de los dos integrantes implementar sus pruebas junto a cada Requerimiento Funcional (RF) mediante **OpenSpec**.

### 1.2 Alcance de las Pruebas
- **Incluido:**
  - **Nivel Unitario (`tests/Ascenso.Domain.Tests`):** Pureza arquitectónica de `Ascenso.Domain`, los **8 agregados**, **13 *Value Objects*** y **5 Servicios de Dominio**, ejecutados 100 % en memoria sin base de datos ni red externa, inyectando `FakeClock` (`IClock`) y *test doubles*.
  - **Nivel de Integración y Concurrencia (`tests/Ascenso.Integration.Tests`):** Contratos HTTP REST (`/api/v1/*`), autenticación JWT y autorización RBAC (`401`/`403`), confidencialidad socioeconómica, formato `ProblemDetails` (RFC 7807) para `400`/`404`/`409`/`422`/`500` seguro, unicidad en PostgreSQL (`23505`), concurrencia optimista (`xmin` con `Barrier`), atomicidad/inmutabilidad *append-only* de auditoría (`RF-35`) y puertos externos (Firebase Storage Emulator, Mailpit, OTP) sobre una **base de datos dedicada de pruebas (`ascenso_test`)**.
  - **Nivel de Sistema / E2E Automatizado (`CP-E2E-01`):** Recorrido HTTP completo de los 15 RF del Nivel A ejecutado dentro de `dotnet test` vía `WebApplicationFactory`, complementado por el ensayo manual en navegador sobre la GUI Next.js (Demo E2E).
- **Excluido explícitamente (Nivel A):** Pruebas de carga masiva/estrés, pruebas de funcionalidades recortadas del Nivel B (`2FA`, `SignalR`, `Hangfire`, `RabbitMQ`, lista de espera, conflicto de interés, suspensiones, revocaciones, renovaciones) y pruebas automatizadas de navegador con Playwright/Cypress.

### 1.3 Referencias Normativas y de Proyecto
- **ISO/IEC/IEEE 29119-3:** Documentación de pruebas (estructura de Plan y Especificación de Casos).
- **ISO/IEC/IEEE 29119-4:** Técnicas de diseño de pruebas.
- **ISO/IEC 25010:2023:** Modelo de calidad del producto (Adecuación Funcional, Fiabilidad, Seguridad, Mantenibilidad, Protección).
- **Documentos congelados del proyecto:** `ERS_ASCENSO_Nivel_A.md` (v1.0), `Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` (v1.0), `DAS_ASCENSO_Nivel_A.md` (v1.0), `GUI_ASCENSO_Nivel_A.md` (v1.0) y `historias_de_usuario_consolidadas_ascenso.docx` (50 HU).

---

## 2. Contexto de las Pruebas y Registro de Riesgos

### 2.1 Ítems Bajo Prueba
| Componente / Proyecto | Responsabilidad bajo verificación |
| :--- | :--- |
| **`src/Ascenso.Domain`** | Agregados (`ProgramaDeBeca`, `CicloPostulacion`, `ComiteEvaluador`, `RubricaEvaluacion`, `Postulacion`, `Beca`, `VerificacionOtp`, `RegistroAuditoria`), *Value Objects* y Servicios de Dominio. |
| **`src/Ascenso.Application`** | Comandos/Consultas, validadores `FluentValidation` (incluyendo límites superiores `numeric(18,2)`) y orquestación de casos de uso. |
| **`src/Ascenso.Infrastructure`** | Configuración EF Core + PostgreSQL 16 (`ValueGeneratedNever()`, `IsRowVersion()` sobre `xmin`, índices funcionales `LOWER(...)`, índice parcial de beca activa, trigger *append-only* `RF-35`) y adaptadores de puertos (Firebase, Mailpit, OTP). |
| **`src/Ascenso.Api`** | Controladores `/api/v1/*`, políticas JWT/RBAC y `ProblemDetailsExceptionMiddleware`. |

### 2.2 Registro de Riesgos y Mitigación mediante Pruebas

| Riesgo | Tipo | Impacto | Mitigación directa en este Plan |
| :--- | :--- | :---: | :--- |
| **Condiciones de carrera en presupuesto y cupos** (dos coordinadores otorgando o dos financieros desembolsando al mismo tiempo). | Producto | **Alta** | Pruebas determinísticas con `Barrier` y `xmin` sobre PostgreSQL real (`CP-I-01`, `CP-I-02`, `CP-I-03`, `CP-I-04`). |
| **Doble descuento presupuestario** (descontar un desembolso del `PresupuestoDisponibleParaOtorgar` en lugar de actualizar solo `SaldoPendientePorDesembolsar`). | Producto | **Alta** | Verificación explícita del invariante `$PresupuestoDesembolsado \le PresupuestoComprometido \le PresupuestoTotal$` (`CP-U-11`, `CP-U-46`, `CP-U-48`). |
| **Doble beca activa simultánea** por postulaciones paralelas a programas distintos. | Producto | **Alta** | Revalidación atómica en dominio + índice único parcial en PostgreSQL (`CP-U-39`, `CP-I-03`). |
| **Fuga de datos socioeconómicos o acceso cruzado entre roles** (`RF-01-HU-3`, `RF-08-HU-1`). | Producto | **Alta** | Pruebas de autorización RBAC y titularidad en API (`CP-I-09`, `CP-I-10`). |
| **Alteración retroactiva o pérdida de auditoría (`RF-35`)** ante fallos técnicos o peticiones directas. | Producto | **Alta** | Prueba de rollback atómico y trigger *append-only* (`CP-U-51` a `CP-U-53`, `CP-I-11`). |
| **Desbordamiento `numeric(18,2)` o fuga de errores internos SQL en `500`**. | Producto | **Media** | Validación de tope superior `400` (`CP-I-06`) y `ProblemDetails` genérico en `500` (`CP-I-07`). |
| **Corrupción de la base de datos de desarrollo al correr `dotnet test`**. | Proyecto | **Media** | Aislamiento estricto en BD dedicada `ascenso_test` con limpieza determinista por prueba. |

---

## 3. Estrategia, Técnicas de Diseño y Entorno de Pruebas

### 3.1 Pirámide de Pruebas y Modalidad de Ejecución
Las pruebas unitarias y de integración **se implementan junto al código de cada RF** (no al final), dejando únicamente la prueba E2E completa (`CP-E2E-01`) para la rama de cierre tras completar los 15 RF:

1. **Base — Pruebas Unitarias (`Ascenso.Domain.Tests`, ~80 %):** Ejecutadas con `xUnit` puro en milisegundos, sin PostgreSQL ni red. Referencian **exclusivamente** `Ascenso.Domain`. Verifican pureza arquitectónica (`DomainArchitectureTests`), invariantes de cada agregado, *Value Objects* y Servicios de Dominio usando `FakeClock`.
2. **Centro — Pruebas de Integración y Concurrencia (`Ascenso.Integration.Tests`, ~18 %):** Ejecutadas con `xUnit` + `WebApplicationFactory<Program>` contra PostgreSQL 16 en BD dedicada `ascenso_test`. Validan contratos HTTP, `ProblemDetails`, seguridad JWT/RBAC, migraciones SQL, concurrencia optimista `xmin` (`Barrier`) y adaptadores externos.
3. **Cima — Prueba E2E HTTP Automatizada (`CP-E2E-01`, ~2 %):** Ejecutada dentro de `dotnet test` al cerrar los 15 RF, encadenando de punta a punta la API real `/api/v1/*` con todos los roles precargados. Se complementa con la Demo E2E manual en navegador sobre `web/`.

### 3.2 Técnicas de Diseño de Pruebas Aplicadas (ISO/IEC/IEEE 29119-4)
- **Partición de Equivalencia y Valores Límite:** Montos USD (`$0$`, negativos, `$0.01$`, tope `$999{,}999{,}999{,}999.99$`), promedios académicos (`$0$`, `$0.01$`, `$15.00$`, `$20.00$`, `$20.01$`), pesos de rúbrica (`$0\%$`, `$99.99\%$`, `$100\%$`, `$100.01\%$`), archivos (`$5\text{ MB}$` exacto vs. `$5\text{ MB} + 1\text{ byte}$`), puntaje `$0$` válido cuando `Minimo == 0`.
- **Prueba de Transición de Estados:** Máquinas de estado de `Postulacion` (6 estados), `Beca` (2 estados), `OfertaOtorgamiento` (4 estados) y `CuotaDesembolso` (3 estados), bloqueando saltos ilegales y estados prohibidos del Nivel B.
- **Tabla de Decisión / Cobertura de Ramas:** Elegibilidad automática (`RF-04`), cálculo de costo referencial con precedencia en cobertura `Total` (`RF-09`/`RF-11`), línea de corte por cupo vs. presupuesto y permisos por rol (`RF-37`).
- **Adivinanza de Errores (*Error Guessing*) y Concurrencia:** Carreras simultáneas sincronizadas con `Barrier`, invocaciones repetidas de vencimiento (idempotencia), reutilización de OTP, unicidad insensible a mayúsculas (`LOWER(...)`) y guardado tardío al cruzar la hora exacta de cierre.

### 3.3 Entorno de Pruebas y Preparación de Datos Semilla (`ascenso_test`)
- **Infraestructura local:** Docker Compose con PostgreSQL 16 (`:5432`), Mailpit (`:1025` / `:8025`) y Firebase Storage Emulator (`:9199`).
- **Aislamiento de BD:** `AscensoApiFactory` deriva automáticamente la base de datos de pruebas (`ascenso_test`) a partir de la cadena de conexión local, aplica migraciones EF Core y ejecuta `TRUNCATE ... RESTART IDENTITY CASCADE` + recarga determinista de **datos semilla** antes de cada prueba de integración:
  - **`RF-13` (Donantes):** 3 donantes activos precargados.
  - **`RF-14` (Universidades y Carreras):** 3 universidades aliadas activas (ej. UCAB, USB, UCV) con carreras elegibles y `MatriculaReferenciaPeriodo` en USD.
  - **`RF-37` (Usuarios con rol):** 2 Coordinadores de programa, 2 Administradores financieros, 3 Evaluadores distintos, 1 miembro de Dirección y 3 Postulantes (con contraseñas hasheadas).
  - **`RF-38` (Periodo):** 1 periodo académico actual activo (`2026-2`).

---

## 4. Criterios de Finalización y Métricas de Calidad

### 4.1 Criterios de Finalización (Compuertas)
- **Por cada RF / Pull Request hacia `main` (`feat/rf-XX-...`):**
  1. Especificación OpenSpec validada (`openspec validate --all --strict`).
  2. `dotnet test` al **100 % en verde** (incluyendo los `CP-U-*` y `CP-I-*` asociados al RF sin tocar la BD de desarrollo).
  3. Frontend compilando sin errores (`cd web && npm run build` y `npm run lint`).
  4. Auditoría independiente de PR (`prompts/auditar-pr.md`) con **0 hallazgos críticos**.
- **Cierre del Proyecto (Fase 6 — Entrega Final):**
  1. Los **66 casos de prueba** (`CP-U-01..53`, `CP-I-01..12`, `CP-E2E-01`) ejecutándose en verde bajo `dotnet test` (**Densidad de fallas = 0.000**).
  2. Ensayo manual exitoso del guion Demo E2E en navegador sobre Docker Compose.

### 4.2 Métricas de Seguimiento
| Métrica | Fórmula / Verificación | Meta Nivel A |
| :--- | :--- | :---: |
| **Tasa de Éxito Unitaria** | `(Tests Ascenso.Domain.Tests aprobados / Total) * 100` | `100 %` |
| **Cobertura de Agregados y Servicios** | `Agregados y Servicios con tests / (8 agregados + 5 servicios)` | `100 %` (13/13) |
| **Tasa de Éxito Integración y Concurrencia** | `(Tests Ascenso.Integration.Tests aprobados / Total) * 100` | `100 %` |
| **Aprobación E2E Automatizada** | Resultado de `CP-E2E-01` (flujo completo 15 RF) | `PASS` |
| **Pureza de Dominio** | Resultado de `DomainArchitectureTests` (0 dependencias prohibidas) | `PASS` |

---

# PARTE II — ESPECIFICACIÓN DE CASOS DE PRUEBA

> **Convención de identificadores:** `CP-U-XX` = Prueba Unitaria (`Ascenso.Domain.Tests`); `CP-I-XX` = Prueba de Integración / Seguridad / Concurrencia (`Ascenso.Integration.Tests`); `CP-E2E-01` = Prueba End-to-End HTTP Automatizada.

## 5. Casos de Prueba Unitarios — Núcleo de Dominio (`Ascenso.Domain.Tests`)

### 5.1 Pureza Arquitectónica y *Value Objects*

- **CP-U-01 | Pureza estricta del ensamblado `Ascenso.Domain`** — *Prioridad: Alta*
  - **Componente:** `DomainArchitectureTests` (`Ascenso.Domain`)
  - **Escenario:** Inspeccionar las referencias del ensamblado `Ascenso.Domain`. No debe existir ninguna dependencia hacia `Microsoft.EntityFrameworkCore`, `Npgsql`, `Microsoft.AspNetCore` ni librerías de infraestructura, y el dominio no debe invocar reloj de sistema directamente.
  - **Resultado esperado:** Cero referencias prohibidas detectadas.

- **CP-U-02 | Precisión y no negatividad en `MontoUsd`** — *Prioridad: Alta*
  - **Componente:** `MontoUsd` (`RF-11`, `RF-12`, `RF-15`, `RF-19`, `RF-20`)
  - **Escenario:** Probar `MontoUsd.Positivo(0)` y `MontoUsd.Positivo(-10)` (deben fallar); `MontoUsd.De(0)` (válido); suma exacta `$10.05 + $5.06 = $15.11` sin error de redondeo binario; y resta `$100.00 - $150.00` (debe lanzar `DomainException` impidiendo saldo negativo).
  - **Resultado esperado:** Exactitud decimal a 2 decimales y rechazo de montos negativos o cero donde se exige positividad.

- **CP-U-03 | Rangos válidos e inválidos en `PromedioAcademico`, `PorcentajePeso`, `RangoPuntuacion` y `DuracionMeses`** — *Prioridad: Alta*
  - **Componente:** *Value Objects* de evaluación y convocatoria (`RF-01`, `RF-02`, `RF-07`, `RF-08`, `RF-11`)
  - **Escenario:** Probar `PromedioAcademico` en límites `$-0.01$` (falla), `$0.00$` (válido general, inválido como `UmbralMinimo`), `$15.00$` y `$20.00$` (válidos), `$20.01$` (falla); `PorcentajePeso` en `$0$` y `$100.01$` (fallan); `RangoPuntuacion` con `Minimo >= Maximo` (falla) y `Contiene(0)` cuando `Minimo == 0` (retorna `true`); `DuracionMeses(0)` (falla).
  - **Resultado esperado:** Cada VO rechaza valores fuera de dominio y acepta exactamente sus límites válidos.

- **CP-U-04 | Cálculo de costo referencial y precedencia en `CoberturaBeca`** — *Prioridad: Alta*
  - **Componente:** `CoberturaBeca.CalcularCostoReferencial` (`RF-11`, `RF-09`, `ERS 7.2`)
  - **Escenario:** Evaluar los 4 casos: (a) `Total` con monto referencial configurado `$1,800` y matrícula `$2,500` $\to$ prevalece `$1,800`; (b) `Total` sin tope y matrícula `$2,500` $\to$ `$2,500`; (c) `Parcial` `$50\%$` sobre matrícula `$2,000` $\to$ `$1,000` (y rechazar `$0\%$` o `$100\%$`); (d) `MontoFijo` `$300/mes` $\times$ `6` meses $\to$ `$1,800` (y rechazar monto `$\le 0$`).
  - **Resultado esperado:** Cálculo exacto respetando la regla de precedencia cerrada en `ERS 7.2`.

- **CP-U-05 | Cronología estricta en `VentanaCiclo`** — *Prioridad: Alta*
  - **Componente:** `VentanaCiclo` (`RF-02-HU-1`)
  - **Escenario:** Construir ventanas donde `CierrePostulacion <= AperturaPostulacion`, `InicioEvaluacion <= CierrePostulacion`, o `CierreEvaluacion <= InicioEvaluacion`; y construir una ventana estrictamente ordenada.
  - **Resultado esperado:** Rechazo de toda inversión o igualdad de fechas; aceptación únicamente con orden estricto.

- **CP-U-06 | Validación de `DatosContacto`, `Identificacion`, `DatosSocioeconomicos`, `CondicionesPermanencia` y `JustificacionDecision`** — *Prioridad: Media*
  - **Componente:** *Value Objects* de perfil y auditoría (`RF-01`, `RF-15`, `RF-35`)
  - **Escenario:** Probar correo mal formado, teléfono vacío, identificación vacía/espacios, ingreso familiar negativo (`$-1$`), composición familiar `$\le 0$`, reportes exigidos vacíos y justificación vacía o solo espacios `"   "`.
  - **Resultado esperado:** Rechazo con `DomainException` en cada caso inválido; normalización *trimmed* en casos válidos.

---

### 5.2 Módulo `Programas`: `ProgramaDeBeca` y `CicloPostulacion`

- **CP-U-07 | Creación válida e inválida de `ProgramaDeBeca`** — *Prioridad: Alta*
  - **Componente:** `ProgramaDeBeca.Crear` (`RF-11-HU-1`)
  - **Escenario:** Crear un programa con nombre, 1+ donante, presupuesto `> 0`, cobertura válida, cupo `> 0`, 1+ carrera elegible y duración `> 0`. Probar omisión de donantes o carreras elegibles.
  - **Resultado esperado:** En creación válida, `PresupuestoComprometido = 0`, `PresupuestoDesembolsado = 0`, `CupoOcupado = 0` y `PresupuestoDisponibleParaOtorgar == PresupuestoTotal`. En inválidos, lanza `DomainException`.

- **CP-U-08 | Modificación de `ProgramaDeBeca` respetando pisos de presupuesto y cupo** — *Prioridad: Alta*
  - **Componente:** `ProgramaDeBeca.ModificarConfiguracion` (`RF-11-HU-3`)
  - **Escenario:** Con `$6,000` comprometidos y `5` cupos ocupados, intentar bajar presupuesto a `$5,000` (debe fallar), bajar cupo a `4` (debe fallar) y ajustar a `$8,000` / `8` cupos (debe aprobar).
  - **Resultado esperado:** Rechazo estricto bajo lo comprometido/ocupado y recálculo coherente cuando es válido.

- **CP-U-09 | Bloqueo de equidad en `ProgramaDeBeca` con convocatoria abierta o postulaciones** — *Prioridad: Alta*
  - **Componente:** `ProgramaDeBeca.ModificarConfiguracion` (`RF-11-HU-3`, `RNT-03`)
  - **Escenario:** Con `tieneConvocatoriaAbiertaOPostulaciones = true`, intentar modificar `Cobertura`, `DuracionMeses` o `CarrerasElegibles` (debe bloquear); luego modificar únicamente `Nombre`, `DonanteIds`, `PresupuestoTotal` o `CupoTotal` dentro de pisos (debe permitir).
  - **Resultado esperado:** Inmutabilidad estricta de los 3 parámetros de equidad.

- **CP-U-10 | Compromiso y liberación de recursos en `ProgramaDeBeca` (incluyendo borde a cero)** — *Prioridad: Alta*
  - **Componente:** `ProgramaDeBeca.ComprometerRecursos` / `LiberarRecursosComprometidos` (`RF-12-HU-2`, `RF-16-HU-2`)
  - **Escenario:** Comprometer `$1,200` sobre `$3,000` y `2` cupos; intentar comprometer `$2,000` con `$1,800` disponibles (falla); intentar comprometer con `0` cupos (falla); comprometer exactamente el último saldo y último cupo llegando a `$0` y `0`; liberar recursos y rechazar liberación que deje saldo `< 0`.
  - **Resultado esperado:** Cero sobregiros, cero cupos negativos y manejo exacto del borde `$0`/`0`.

- **CP-U-11 | Modelo contable de dos saldos sin doble descuento en `ProgramaDeBeca`** — *Prioridad: Alta*
  - **Componente:** `ProgramaDeBeca.RegistrarDesembolsoConfirmado` / `RestituirDesembolsoDevuelto` (`RF-12-HU-1`, `RF-20-HU-1..3`, `RNT-02`)
  - **Escenario:** Programa con `Total = $10,000`, `Comprometido = $4,000` (`DisponibleOtorgar = $6,000`), `Desembolsado = $1,000`. Registrar desembolso de `$500` $\to$ `Desembolsado = $1,500`, `SaldoPendienteDesembolsar = $8,500`, `DisponibleOtorgar` **permanece en `$6,000`**. Restituir devolución de `$500` $\to$ `Desembolsado = $1,000`, `DisponibleOtorgar` sigue en `$6,000`. Intentar desembolsar por encima de `Comprometido` o `Total` $\to$ rechazado.
  - **Resultado esperado:** Se preserva en todo momento `$PresupuestoDesembolsado \le PresupuestoComprometido \le PresupuestoTotal$` sin doble descuento.

- **CP-U-12 | Publicación válida e inválida de `CicloPostulacion`** — *Prioridad: Alta*
  - **Componente:** `CicloPostulacion.Publicar` (`RF-02-HU-1`)
  - **Escenario:** Publicar con 4 fechas dentro de `[periodo.FechaInicio, periodo.FechaFin]`, cupo `<= cupoDisponiblePrograma`, promedio en `(0, 20]` y 1+ documento obligatorio. Probar fallo por fechas fuera del periodo, `CupoPublicado > cupoDisponible`, 0 documentos obligatorios o promedio `$0$`.
  - **Resultado esperado:** Creación únicamente cuando se cumplen todas las invariantes.

- **CP-U-13 | Evaluación de ventanas de postulación y evaluación en `CicloPostulacion` (con `FakeClock`)** — *Prioridad: Alta*
  - **Componente:** `CicloPostulacion.EstaAbiertoParaPostulacion` / `EstaAbiertoParaEvaluacion` / `YaInicioEvaluacion` (`RF-02-HU-3`)
  - **Escenario:** Probar 1 segundo antes de apertura (`false`), en el instante exacto de apertura (`true`), en el instante exacto de cierre (`true`) y 1 segundo después del cierre (`false`).
  - **Resultado esperado:** Ventanas inclusivas exactas y deterministas contra `ahoraUtc`.

- **CP-U-14 | Modificación de `CicloPostulacion` permitida solo pre-apertura** — *Prioridad: Alta*
  - **Componente:** `CicloPostulacion.Modificar` (`RF-02-HU-4`)
  - **Escenario:** Invocar `Modificar` con `ahoraUtc < AperturaPostulacionUtc` (aprueba si revalida cupo/fechas) y con `ahoraUtc >= AperturaPostulacionUtc` (rechaza con `DomainException`).
  - **Resultado esperado:** Inmutabilidad estricta al alcanzarse la fecha de apertura.

- **CP-U-15 | Rechazo de modificación de `CicloPostulacion` con parámetros inválidos pre-apertura** — *Prioridad: Media*
  - **Componente:** `CicloPostulacion.Modificar` (`RF-02-HU-4`)
  - **Escenario:** Antes de apertura, intentar guardar eliminando todos los documentos obligatorios o superando el cupo disponible del programa.
  - **Resultado esperado:** Bloqueo conservando el estado previo del ciclo.

---

### 5.3 Módulo `Postulaciones`: `Postulacion` y `ServicioElegibilidadBasica`

- **CP-U-16 | Registro de `Postulacion` en estado inicial `Recibida`** — *Prioridad: Alta*
  - **Componente:** `Postulacion.Registrar` (`RF-01-HU-1`, `RF-01-HU-2`)
  - **Escenario:** Registrar con los 7 campos mínimos, estatus `Matriculado` o `Admitido`, promedio en `[0, 20]`, ciclo abierto, universidad/carrera aliada válida y `tieneBecaActiva = false`.
  - **Resultado esperado:** Nace estrictamente en `EstadoPostulacion.Recibida` sin saltar etapas.

- **CP-U-17 | Bloqueo de registro de `Postulacion` por ciclo cerrado, universidad no aliada o beca activa previa** — *Prioridad: Alta*
  - **Componente:** `Postulacion.Registrar` (`RF-01-HU-2`, `RF-02-HU-3`)
  - **Escenario:** Ejecutar `Registrar` en 3 casos separados: (a) ciclo cerrado; (b) universidad/carrera fuera de convenio; (c) `tieneBecaActiva = true` en el mismo periodo.
  - **Resultado esperado:** Cada caso lanza `DomainException` impidiendo crear la postulación.

- **CP-U-18 | Carga y reemplazo voluntario de `DocumentoSoporte` en `Postulacion`** — *Prioridad: Alta*
  - **Componente:** `Postulacion.CargarOReemplazarDocumento` (`RF-03-HU-1`)
  - **Escenario:** Cargar archivo `PDF` de `$5{,}242{,}880$` bytes exactos (`5 MB`) en estado `Recibida` con ciclo abierto (válido); reemplazar ese mismo tipo de documento por una nueva versión `PNG` (actualiza referencia manteniendo estado `Recibida`).
  - **Resultado esperado:** Carga y reemplazo exitosos sin duplicar el tipo de documento en la lista.

- **CP-U-19 | Rechazo de `DocumentoSoporte` por formato, tamaño `> 5 MB`, ciclo cerrado o estado posterior a `Recibida`** — *Prioridad: Alta*
  - **Componente:** `Postulacion.CargarOReemplazarDocumento` (`RF-03-HU-1`)
  - **Escenario:** Intentar cargar archivo `.docx`, archivo `PDF` de `$5{,}242{,}881$` bytes, archivo válido con ciclo cerrado, o archivo válido cuando la postulación ya está en `EnVerificacion`.
  - **Resultado esperado:** Rechazo en todos los casos sin alterar documentos previos.

- **CP-U-20 | Confirmación de completitud documental (100 %) y transición `Recibida -> EnVerificacion`** — *Prioridad: Alta*
  - **Componente:** `Postulacion.EnviarAVerificacion` (`RF-03-HU-2`)
  - **Escenario:** Con 3 documentos obligatorios cargados al 100 % en ciclo abierto, invocar `EnviarAVerificacion`. Verificar que transita a `EnVerificacion` y emite `PostulacionEnviadaAVerificacion`. Probar con solo 2 de 3 documentos (falla indicando el faltante) y reconfirmación cuando ya está en `EnVerificacion` (falla).
  - **Resultado esperado:** Solo avanza con el 100 % de obligatorios; nunca salta a `EnEvaluacion`.

- **CP-U-21 | Verificación automática aprobada en `ServicioElegibilidadBasica` (incluyendo valor límite exacto)** — *Prioridad: Alta*
  - **Componente:** `ServicioElegibilidadBasica` + `Postulacion.AplicarResultadoElegibilidad` (`RF-04-HU-1`)
  - **Escenario:** Postulación en `EnVerificacion` con universidad/carrera del programa, 100 % docs, `tieneBecaActiva = false` y promedio exacto igual al umbral (`$15.00 == 15.00$`).
  - **Resultado esperado:** Retorna `EsElegible = true`, marca `ElegibilidadAprobada = true` y mantiene `Estado = EnVerificacion` lista para comité.

- **CP-U-22 | Marcado automático `NoElegible` con motivo único y con múltiples motivos acumulados** — *Prioridad: Alta*
  - **Componente:** `ServicioElegibilidadBasica` + `Postulacion.AplicarResultadoElegibilidad` (`RF-04-HU-2`)
  - **Escenario:** Probar: (a) promedio bajo el mínimo; (b) beca activa sobrevenida; (c) carrera no elegible para el programa + promedio bajo simultáneamente.
  - **Resultado esperado:** Transita a `Estado = NoElegible` (terminal) y registra **todos** los motivos de incumplimiento detectados.

- **CP-U-23 | Inmutabilidad de `NoElegible` y prohibición de paso a evaluación** — *Prioridad: Alta*
  - **Componente:** `Postulacion.AsignarEvaluadores` / `AplicarResultadoElegibilidad` (`RF-04-HU-2`)
  - **Escenario:** Sobre una postulación en `NoElegible`, intentar reevaluar elegibilidad o asignarla a evaluadores.
  - **Resultado esperado:** Lanza `DomainException`; estado `NoElegible` y motivos quedan inalterados.

- **CP-U-24 | Transiciones ilegales de `Postulacion` (saltos de etapa)** — *Prioridad: Alta*
  - **Componente:** `Postulacion` (`RNT-01`, `RF-15-HU-1`, `RF-15-HU-4`)
  - **Escenario:** Intentar `MarcarOtorgada()` desde `Recibida`, `EnVerificacion`, o `EnEvaluacion` sin `PuntuacionConsolidada`; intentar `MarcarRechazadaNoSeleccionada()` desde `Otorgada` o `NoElegible`.
  - **Resultado esperado:** Todas las transiciones ilegales son rechazadas por el dominio.

---

### 5.4 Módulo `Evaluacion`: `ComiteEvaluador`, `RubricaEvaluacion` y `ServicioConsolidacionYRanking`

- **CP-U-25 | Conformación de `ComiteEvaluador`: solo rol `Evaluador` y prohibición de comité vacío** — *Prioridad: Alta*
  - **Componente:** `ComiteEvaluador.Conformar` / `AgregarMiembro` (`RF-06-HU-1`)
  - **Escenario:** Conformar con lista vacía (falla); intentar agregar usuario con rol `AdministradorFinanciero` o `CoordinadorDePrograma` (falla); agregar evaluadores válidos sin duplicados (aprueba); intentar agregar miembro con `periodoEvaluacionIniciado = true` (falla).
  - **Resultado esperado:** Comité siempre con `$\ge 1$` evaluador válido y bloqueado post-inicio.

- **CP-U-26 | Regla de mínimo 2 evaluadores distintos y remoción protegida en `ComiteEvaluador`** — *Prioridad: Alta*
  - **Componente:** `ComiteEvaluador.ValidarAptoParaDobleEvaluacion` / `RemoverMiembro` (`RF-06-HU-2`, `RF-06-HU-4`)
  - **Escenario:** Comité con 1 miembro falla `ValidarAptoParaDobleEvaluacion()`; remover el último miembro falla; remover con `periodoEvaluacionIniciado = true` falla; remover con `tieneAsignacionesSinReemplazo = true` falla; remover miembro sin carga quedando `$\ge 1$` miembro pre-inicio aprueba.
  - **Resultado esperado:** Protección integral del comité y de la doble evaluación.

- **CP-U-27 | Asignación y modificación de doble evaluación en `Postulacion`** — *Prioridad: Alta*
  - **Componente:** `Postulacion.AsignarEvaluadores` (`RF-06-HU-2`, `RF-06-HU-3`)
  - **Escenario:** Asignar 2 evaluadores distintos del comité a una postulación `EnVerificacion` con `ElegibilidadAprobada = true` $\to$ transita a `EnEvaluacion`. Probar fallos: solo 1 evaluador, mismo evaluador repetido dos veces, evaluador fuera del comité, o `periodoEvaluacionIniciado = true`.
  - **Resultado esperado:** Solo admite `$\ge 2$` evaluadores distintos del comité antes del inicio de evaluación.

- **CP-U-28 | Configuración y validación estricta de suma `$100\%$` en `RubricaEvaluacion`** — *Prioridad: Alta*
  - **Componente:** `RubricaEvaluacion.Configurar` / `Editar` (`RF-07-HU-1`, `RF-07-HU-2`, `RF-07-HU-4`)
  - **Escenario:** Configurar criterios sumando `$100\%$` (aprueba); probar suma `$90\%$`, `$110\%$`, criterio con peso `$0\%$`, peso negativo (`$60\% + 50\% - 10\% = 100\%$`), nombre vacío o rango `Min >= Max` (todos deben fallar).
  - **Resultado esperado:** Solo se acepta una rúbrica con todos los pesos `$> 0$` sumando exactamente `$100.00\%$`.

- **CP-U-29 | Inmutabilidad post-inicio y prohibición de rúbrica vacía en `RubricaEvaluacion`** — *Prioridad: Alta*
  - **Componente:** `RubricaEvaluacion.Editar` / `EliminarCriterio` (`RF-07-HU-3`, `RF-07-HU-5`)
  - **Escenario:** Con `periodoEvaluacionIniciado = true`, intentar editar o eliminar criterio (falla). En periodo inactivo, eliminar un criterio reajustando los restantes al `$100\%$` (aprueba); intentar eliminar el último criterio restante (falla).
  - **Resultado esperado:** Bloqueo total post-inicio y mínimo 1 criterio activo.

- **CP-U-30 | Fórmula exacta de normalización `$0\text{--}100$` en `RubricaEvaluacion`** — *Prioridad: Alta*
  - **Componente:** `RubricaEvaluacion.CalcularPuntajePonderado` (`RF-09-HU-1`, `DDD 3.4`)
  - **Escenario:** Rúbrica con 3 criterios de rangos heterogéneos: Mérito (`40%`, `[0, 20]`, nota `18`), Socioeconómico (`35%`, `[0, 10]`, nota `8`), Ensayo (`25%`, `[0, 100]`, nota `80`). Calcular puntaje ponderado: `$((18/20)\times 100 \times 0.40) + ((8/10)\times 100 \times 0.35) + ((80/100)\times 100 \times 0.25) = 36 + 28 + 20 = 84.00$`. Probar también redondeo exacto a 2 decimales.
  - **Resultado esperado:** Resultado exacto `$84.00$` en escala `0.00–100.00`.

- **CP-U-31 | Registro válido de evaluación e inmutabilidad post-envío en `Postulacion`** — *Prioridad: Alta*
  - **Componente:** `Postulacion.RegistrarEvaluacion` (`RF-08-HU-2`, `RF-08-HU-3`)
  - **Escenario:** Evaluador asignado envía 100 % de criterios dentro de rango (incluyendo valor `$0$` válido en criterio con `Minimo == 0`) y comentarios no vacíos dentro de la ventana de evaluación. Luego el mismo evaluador intenta reenviar una segunda calificación.
  - **Resultado esperado:** Primera calificación persistida con `Evaluacion` inmutable; segundo intento rechazado con `DomainException`.

- **CP-U-32 | Rechazo de evaluación incompleta, fuera de rango, ventana cerrada o evaluador no asignado** — *Prioridad: Alta*
  - **Componente:** `Postulacion.RegistrarEvaluacion` (`RF-08-HU-2`, `RF-08-HU-3`)
  - **Escenario:** Probar 5 rechazos independientes: (a) falta 1 criterio; (b) puntaje fuera de `[Min, Max]`; (c) comentario vacío; (d) `periodoEvaluacionAbierto = false`; (e) `evaluadorId` no asignado al caso.
  - **Resultado esperado:** Todos los intentos inválidos lanzan `DomainException`.

- **CP-U-33 | Consolidación automática únicamente al completarse el `$100\%$` de evaluadores** — *Prioridad: Alta*
  - **Componente:** `Postulacion.RegistrarEvaluacion` (`RF-09-HU-1`)
  - **Escenario:** Postulación asignada a 2 evaluadores. Tras enviar Evaluador 1 (ponderado `$80.00$`), verificar que `PuntuacionConsolidada == null`. Tras enviar Evaluador 2 (ponderado `$90.00$`), verificar cálculo automático del promedio: `PuntuacionConsolidada == 85.00m`.
  - **Resultado esperado:** Sin cálculo parcial; consolidación exacta al cerrar el último evaluador.

- **CP-U-34 | Ranking descendente con corte por cupo vs. corte anticipado por presupuesto** — *Prioridad: Alta*
  - **Componente:** `ServicioConsolidacionYRanking` (`RF-09-HU-2`)
  - **Escenario:** (a) 6 elegibles consolidados con cupo `5` y presupuesto suficiente $\to$ corte tras puesto #5; (b) cupo `10`, costo referencial `$1,000` c/u y `PresupuestoDisponibleParaOtorgar = $3,500` $\to$ corte anticipado tras puesto #3; excluir postulaciones `NoElegible` o sin consolidar.
  - **Resultado esperado:** Orden descendente exacto y línea de corte en la primera restricción alcanzada.

- **CP-U-35 | Ranking con disponibilidad cero (cupo `0` o presupuesto `$0`)** — *Prioridad: Media*
  - **Componente:** `ServicioConsolidacionYRanking` (`RF-09-HU-2`)
  - **Escenario:** Ejecutar ranking con candidatos consolidados cuando `CupoDisponible == 0` o `PresupuestoDisponibleParaOtorgar == 0`.
  - **Resultado esperado:** Lista ordenada completa con línea de corte en posición `0` (todos bajo corte).

---

### 5.5 Módulo `BecasYDesembolsos`: `Beca`, `VerificacionOtp` y Servicios de Coordinación

- **CP-U-36 | Emisión exitosa de oferta formal y auditoría atómica en `ServicioOtorgamientoBeca`** — *Prioridad: Alta*
  - **Componente:** `ServicioOtorgamientoBeca` + `Beca.EmitirConOferta` (`RF-15-HU-1`, `RF-12-HU-2`, `RF-35-HU-1`)
  - **Escenario:** Postulación `EnEvaluacion` consolidada sobre línea de corte, programa con saldo/cupo suficiente, sin beca activa, fecha límite `> ahoraUtc` y justificación válida.
  - **Resultado esperado:** `Postulacion -> Otorgada`, `Beca -> Otorgada` (copiando `UniversidadId`), `Oferta -> Vigente`, `Programa` compromete monto y 1 cupo, y genera `RegistroAuditoria` (`Otorgamiento`, `CoordinadorDePrograma`).

- **CP-U-37 | Bloqueo de otorgamiento por precondiciones inválidas o fecha límite pasada** — *Prioridad: Alta*
  - **Componente:** `ServicioOtorgamientoBeca` (`RF-15-HU-1`)
  - **Escenario:** Intentar emitir oferta para: (a) postulación bajo línea de corte o sin consolidar; (b) estudiante con beca activa sobrevenida; (c) fecha límite `<= ahoraUtc`; (d) justificación vacía.
  - **Resultado esperado:** Rechazo sin mutar `Postulacion` ni `ProgramaDeBeca`.

- **CP-U-38 | Rechazo justificado de postulación evaluada no seleccionada sin impacto presupuestario** — *Prioridad: Alta*
  - **Componente:** `ServicioOtorgamientoBeca` (`RF-15-HU-4`, `RF-35-HU-1`)
  - **Escenario:** Rechazar postulación `EnEvaluacion` consolidada con justificación válida. Probar también justificación vacía (falla).
  - **Resultado esperado:** `Postulacion -> Rechazada`, cero alteración en presupuesto/cupo y `RegistroAuditoria` (`RechazoNoSeleccion`, `CoordinadorDePrograma`).

- **CP-U-39 | Aceptación formal de oferta vigente pasando `Beca` a `Activa` y bloqueo de doble beca activa** — *Prioridad: Alta*
  - **Componente:** `ServicioFormalizacionYVencimientoBeca` + `Beca.AceptarOferta` (`RF-16-HU-1`)
  - **Escenario:** (a) Aceptar con `ahoraUtc <= FechaLimite` y `tieneBecaActiva = false` $\to$ `Beca -> Activa`, `Oferta -> Aceptada`, `Postulacion` sigue `Otorgada`, auditoría bajo `Postulante` con constancia estándar, sin doble descuento en `Programa`; (b) intentar aceptar con `tieneBecaActiva = true` $\to$ rechazado sin cancelar ofertas paralelas.
  - **Resultado esperado:** Activación única por estudiante/periodo y trazabilidad automática.

- **CP-U-40 | Rechazo formal de oferta vigente (con motivo personalizado y sin motivo) liberando recursos** — *Prioridad: Alta*
  - **Componente:** `ServicioFormalizacionYVencimientoBeca` + `Beca.RechazarOferta` (`RF-16-HU-2`)
  - **Escenario:** Rechazar oferta vigente de `$1,200` primero omitiendo motivo (asigna constancia estándar) y en otro caso con motivo personalizado. Probar bloqueo al intentar rechazar una beca ya `Activa`.
  - **Resultado esperado:** `Oferta -> Rechazada`, `Postulacion -> Rechazada`, `Programa` libera `$1,200` y `1` cupo, y genera `RegistroAuditoria` bajo `Postulante`.

- **CP-U-41 | Vencimiento determinista e idempotencia estricta en `Beca.VencerOfertaIdempotente`** — *Prioridad: Alta*
  - **Componente:** `ServicioFormalizacionYVencimientoBeca` + `Beca.VencerOfertaIdempotente` (`RF-15-HU-3`, `RF-16-HU-3`)
  - **Escenario:** Con `FakeClock` en `ahoraUtc > FechaLimite`: primera ejecución vence oferta (`Oferta -> Vencida`, `Postulacion -> Rechazada`, libera monto y 1 cupo en `Programa`, audita bajo `"Sistema (Vencimiento automático)"` y retorna `true`). Segunda ejecución repetida sobre la misma beca retorna `false` sin liberar recursos ni duplicar auditoría.
  - **Resultado esperado:** Liberación ejecutada exactamente una vez; ofertas ya `Aceptada` jamás se marcan vencidas.

- **CP-U-42 | Bloqueo de aceptación tardía cuando `ahoraUtc > FechaLimite`** — *Prioridad: Alta*
  - **Componente:** `Beca.AceptarOferta` (`RF-15-HU-3`, `RF-16-HU-1`)
  - **Escenario:** Invocar `AceptarOferta` 1 segundo después de `FechaLimiteAceptacionUtc`.
  - **Resultado esperado:** Lanza `DomainException`; la beca permanece sin activar.

- **CP-U-43 | Programación de calendario mensual único en `Beca` (`RF-19-HU-1`)** — *Prioridad: Alta*
  - **Componente:** `Beca.ProgramarCalendarioMensual` (`RF-19-HU-1`)
  - **Escenario:** Sobre beca `Activa` (oferta `$2,000`, `4` meses), programar 4 cuotas mensuales de `$500` dentro del periodo $\to$ nacen en `Pendiente`. Probar rechazos: beca en `Otorgada`, segundo calendario cuando ya existe uno, suma `> $2,000`, meses `(Año, Mes)` duplicados, `cuotas.Count > DuracionMeses`, cuota `<= 0` o fecha fuera de periodo.
  - **Resultado esperado:** Solo acepta un calendario mensual válido acotado a la oferta y duración.

- **CP-U-44 | Modificación de calendario mensual protegiendo `Pagado` y `FallidoDevuelto` (`RF-19-HU-3`)** — *Prioridad: Alta*
  - **Componente:** `Beca.ModificarCalendarioMensual` (`RF-19-HU-3`)
  - **Escenario:** Con 1 cuota `Pagado` (`$500`), 1 `FallidoDevuelto` (`$500`) y 2 `Pendiente` (`$500` c/u) sobre oferta `$2,000`: editar una cuota `Pendiente` sin exceder `$2,000` considerando **todos los estados** (`Pagado + Pendiente + FallidoDevuelto`) aprueba; intentar editar cuota `Pagado` o `FallidoDevuelto`, o superar `$2,000` en la suma total, falla.
  - **Resultado esperado:** Cuotas no pendientes inmutables y techo de oferta blindado.

- **CP-U-45 | Ciclo de vida y seguridad de `VerificacionOtp`** — *Prioridad: Alta*
  - **Componente:** `VerificacionOtp` (`RF-20-HU-1`)
  - **Escenario:** Generar OTP con TTL de 5 minutos. Probar: (a) código válido dentro de TTL $\to$ aprueba y marca `Usado = true`; (b) reutilizar mismo código $\to$ falla; (c) código incorrecto $\to$ falla; (d) `FakeClock` tras TTL expirado $\to$ falla.
  - **Resultado esperado:** Código estrictamente de un solo uso y expiración determinista.

- **CP-U-46 | Confirmación de desembolso a `Becario` y a `UniversidadAliada` con OTP** — *Prioridad: Alta*
  - **Componente:** `ServicioDesembolsoFinanciero` + `Beca.ConfirmarDesembolso` (`RF-20-HU-1`)
  - **Escenario:** Confirmar cuota `Pendiente` con OTP válido, `monto == cuota.Monto`, primero con `Destinatario = Becario` (`UniversidadDestinatariaId == null`) y luego con `Destinatario = UniversidadAliada` (`UniversidadDestinatariaId == Beca.UniversidadId`). Probar rechazo si `monto != cuota.Monto`.
  - **Resultado esperado:** Cuota pasa a `Pagado`, `PresupuestoDesembolsado` aumenta y `PresupuestoDisponibleParaOtorgar` queda intacto.

- **CP-U-47 | Bloqueo de desembolso por tope global del programa o tope individual de la oferta** — *Prioridad: Alta*
  - **Componente:** `ServicioDesembolsoFinanciero` (`RF-20-HU-2`)
  - **Escenario:** (a) Programa con `SaldoPendientePorDesembolsar = $500` e intento de confirmar `$800` $\to$ falla; (b) becario con oferta `$1,000`, `$800` ya pagados e intento de confirmar `$300` $\to$ falla.
  - **Resultado esperado:** Cuota permanece `Pendiente` y ningún saldo del programa se altera.

- **CP-U-48 | Marcado de desembolso `Fallido` (desde `Pendiente`) y `Devuelto` (desde `Pagado`)** — *Prioridad: Alta*
  - **Componente:** `ServicioDesembolsoFinanciero` + `Beca.MarcarDesembolsoFallidoODevuelto` (`RF-20-HU-3`)
  - **Escenario:** (a) Marcar cuota `Pendiente` con motivo válido $\to$ pasa a `FallidoDevuelto`, `requiereRestitucion = false`, saldos intactos; (b) marcar cuota `Pagado` con motivo válido $\to$ pasa a `FallidoDevuelto`, `requiereRestitucion = true`, `Programa` restituye `PresupuestoDesembolsado` sin alterar `PresupuestoComprometido`; (c) motivo vacío $\to$ falla.
  - **Resultado esperado:** Evidencia de incidencia *append-only* y restitución contable exacta sin doble descuento.

- **CP-U-49 | Resolución de desembolso `FallidoDevuelto` devolviendo a `Pendiente` sin contabilizar pago** — *Prioridad: Media*
  - **Componente:** `Beca.ResolverIncidenciaDesembolso` (`RF-20-HU-4`)
  - **Escenario:** Resolver cuota `FallidoDevuelto` con nota válida $\to$ pasa a `Pendiente`, conserva incidencia previa, `TotalDesembolsado` no cambia. Probar nota vacía o intentar resolver cuota `Pagado`/`Pendiente` (deben fallar).
  - **Resultado esperado:** Habilita nueva confirmación con OTP preservando historial de fallos.

- **CP-U-50 | Propiedad `OcupaCompromisoYCupo` en `Beca`** — *Prioridad: Media*
  - **Componente:** `Beca.OcupaCompromisoYCupo` (`RF-12-HU-1`, `RF-16`)
  - **Escenario:** Verificar que retorna `true` solo para `(Activa)` y `(Otorgada + Oferta Vigente)`, y `false` para `(Otorgada + Oferta Rechazada/Vencida)`.
  - **Resultado esperado:** Coherencia exacta con el cálculo de recursos comprometidos.

---

### 5.6 Módulo `Auditoria`: `RegistroAuditoria`

- **CP-U-51 | Creación válida de `RegistroAuditoria` para los 3 tipos de actor** — *Prioridad: Alta*
  - **Componente:** `RegistroAuditoria.Crear` (`RF-35-HU-1`)
  - **Escenario:** Crear registros válidos para `CoordinadorDePrograma`, `Postulante` y `SistemaVencimientoAutomatico` con transición, marca temporal UTC y justificación.
  - **Resultado esperado:** Instancia inmutable (`init`-only) con todos los campos completos.

- **CP-U-52 | Rechazo de `RegistroAuditoria` con justificación vacía o datos obligatorios faltantes** — *Prioridad: Alta*
  - **Componente:** `RegistroAuditoria.Crear` (`RF-35-HU-1`)
  - **Escenario:** Invocar `Crear` con justificación vacía `"   "`, `PostulacionId` vacío o `ActorEtiqueta` vacía.
  - **Resultado esperado:** Lanza `DomainException` impidiendo registrar auditorías incompletas.

- **CP-U-53 | Inmutabilidad estructural de `RegistroAuditoria` e `IRegistroAuditoriaRepository`** — *Prioridad: Alta*
  - **Componente:** `RegistroAuditoria` / `IRegistroAuditoriaRepository` (`RF-35-HU-3`)
  - **Escenario:** Verificar mediante reflexión que `RegistroAuditoria` no expone propiedades con `set` público ni métodos mutadores, y que `IRegistroAuditoriaRepository` no define métodos `Update` ni `Delete`.
  - **Resultado esperado:** Diseño *append-only* garantizado por contrato en compilación y dominio.

---

## 6. Casos de Prueba de Integración, Seguridad y Concurrencia (`Ascenso.Integration.Tests`)

> Todos los casos se ejecutan contra PostgreSQL 16 en la base de datos dedicada **`ascenso_test`** vía `WebApplicationFactory<Program>`.

- **CP-I-01 | Concurrencia optimista (`xmin`) en otorgamiento por presupuesto limitado (`RF-12-HU-3`)** — *Prioridad: Alta*
  - **Escenario:** Programa con `$1,000` disponibles y `3` cupos. Dos coordinadores lanzan simultáneamente (sincronizados con `Barrier`, verificando `SignalAndWait`) `POST /api/v1/postulaciones/{id}/otorgar` por `$700` cada uno.
  - **Resultado esperado:** Exactamente 1 responde `201 Created` (saldo queda en `$300` y `2` cupos) y el otro responde `409 Conflict` (`ProblemDetails`) sin alterar la segunda postulación.

- **CP-I-02 | Concurrencia optimista (`xmin`) en otorgamiento por último cupo (`RF-12-HU-3`)** — *Prioridad: Alta*
  - **Escenario:** Programa con `$4,000` disponibles y `1` cupo. Dos solicitudes simultáneas con `Barrier` otorgan `$1,000` cada una.
  - **Resultado esperado:** 1 responde `201` (cupo `0`, saldo `$3,000`) y 1 responde `409 Conflict`.

- **CP-I-03 | Concurrencia en activación de doble beca e idempotencia de vencimiento (`RF-16-HU-1` / `RF-16-HU-3`)** — *Prioridad: Alta*
  - **Escenario:** (a) Un estudiante con 2 ofertas vigentes en programas distintos lanza simultáneamente `POST /api/v1/becas/{id}/aceptar` sobre ambas $\to$ el índice único parcial en PostgreSQL garantiza que solo 1 activa (`200`) y la otra falla (`409`/`422`); (b) dos invocaciones simultáneas a `procesar-vencidas` sobre la misma oferta vencida liberan el saldo exactamente una vez.
  - **Resultado esperado:** Cero dobles becas activas y cero liberaciones duplicadas.

- **CP-I-04 | Concurrencia optimista (`xmin`) en confirmación de desembolsos (`RF-20-HU-2`) y evaluaciones simultáneas (`RF-08`)** — *Prioridad: Alta*
  - **Escenario:** (a) Dos administradores financieros confirman simultáneamente con `Barrier` dos cuotas válidas de `$700` sobre un programa con `$1,000` de saldo pendiente por desembolsar $\to$ 1 responde `200`, 1 responde `409`, saldo queda en `$300` y `DisponibleOtorgar` intacto; (b) dos evaluadores envían simultáneamente su calificación sobre la misma postulación $\to$ sin pérdida de actualizaciones y `PuntuacionConsolidada` calculada correctamente.
  - **Resultado esperado:** Consistencia estricta bajo concurrencia real en PostgreSQL.

- **CP-I-05 | Unicidad funcional insensible a mayúsculas (`LOWER(...)` $\to$ `23505` $\to$ `409 Conflict`)** — *Prioridad: Alta*
  - **Escenario:** Crear programa `"Beca Excelencia"` y luego intentar crear `"beca excelencia"` en el mismo periodo (`POST /api/v1/programas`).
  - **Resultado esperado:** Respuesta `409 Conflict` (`application/problem+json`) con mensaje claro indicando nombre duplicado (incluso ante condición de carrera capturando `PostgresException 23505`).

- **CP-I-06 | Validación `400 Bad Request` en límites superiores de `numeric(18,2)`** — *Prioridad: Alta*
  - **Escenario:** Enviar `presupuestoTotal = 1e16` (`10000000000000000`) o monto negativo en `POST /api/v1/programas`.
  - **Resultado esperado:** Respuesta `400 Bad Request` (`ValidationProblemDetails`) y **nunca** `500 Internal Server Error` por `numeric field overflow`.

- **CP-I-07 | Respuesta `500 Internal Server Error` segura sin fuga de excepciones internas/SQL** — *Prioridad: Alta*
  - **Escenario:** Provocar una excepción no controlada en infraestructura y revisar el JSON `ProblemDetails` retornado por `ProblemDetailsExceptionMiddleware`.
  - **Resultado esperado:** Código `500` con mensaje genérico al cliente; cero nombres de tablas, códigos SQL (`28P01`, `23505`) ni *stack traces* en el body HTTP.

- **CP-I-08 | Autenticación JWT (`401`) y barreras RBAC (`403`) en endpoints protegidos** — *Prioridad: Alta*
  - **Escenario:** Invocar endpoints sin token (`401`), con token de `Postulante` hacia `POST /api/v1/programas` (`403`), `Evaluador` hacia `POST /api/v1/cuotas/{id}/confirmar` (`403`) y `AdministradorFinanciero` hacia `PUT /api/v1/programas/{id}/rubrica` (`403`).
  - **Resultado esperado:** Bloqueo estricto en backend antes de ejecutar lógica de negocio.

- **CP-I-09 | Confidencialidad socioeconómica y aislamiento por titularidad (`RF-01-HU-3`, `RF-03-HU-3`, `RF-08-HU-1`)** — *Prioridad: Alta*
  - **Escenario:** Consultar `GET /api/v1/postulaciones/{id}` y descarga de documentos como: (a) otro Postulante (`403`); (b) Evaluador no asignado (`403`); (c) Administrador Financiero (`403`); (d) Evaluador asignado (`200` con datos socioeconómicos).
  - **Resultado esperado:** Cero exposición de ingresos/composición familiar o archivos a usuarios no autorizados.

- **CP-I-10 | Integración de almacenamiento documental en Firebase Storage Emulator (`RF-03`)** — *Prioridad: Alta*
  - **Escenario:** Subir un `PDF` válido (`<= 5 MB`), descargarlo vía stream autenticado, reemplazarlo en `Recibida` y verificar rechazo `400` para archivo `> 5 MB` o extensión inválida.
  - **Resultado esperado:** Persistencia y descarga mediada operando vía `IDocumentStoragePort`.

- **CP-I-11 | Atomicidad (rollback) y bloqueo *append-only* de `RF-35` en PostgreSQL** — *Prioridad: Alta*
  - **Escenario:** (a) Simular fallo al persistir `RegistroAuditoria` durante `POST /api/v1/postulaciones/{id}/otorgar` $\to$ verificar que `Postulacion`, `Beca` y `ProgramaDeBeca` hacen rollback completo; (b) ejecutar `UPDATE`/`DELETE` SQL directo sobre `registros_auditoria` $\to$ verificar rechazo por trigger *append-only*; (c) verificar `403` al consultar auditoría con rol `Postulante` o `AdministradorFinanciero`.
  - **Resultado esperado:** Cero cambios de estado sin auditoría y registros históricos inalterables.

- **CP-I-12 | Flujo OTP e invalidación de códigos previos (`RF-20-HU-1`) y correo post-commit no bloqueante (`RF-15-HU-1`)** — *Prioridad: Alta*
  - **Escenario:** (a) Solicitar OTP 1, luego solicitar OTP 2 para la misma cuota $\to$ intentar confirmar con OTP 1 debe fallar (`422`) y confirmar con OTP 2 debe aprobar (`200`); (b) simular fallo del adaptador de correo al emitir carta (`RF-15-HU-1`) $\to$ el otorgamiento y su auditoría **se persisten** sin rollback.
  - **Resultado esperado:** Seguridad OTP garantizada y política post-commit respetada.

---

## 7. Especificación de Prueba E2E Automatizada Completa (`CP-E2E-01`)

- **CP-E2E-01 | Recorrido completo Nivel A de punta a punta vía HTTP `/api/v1/*`** — *Prioridad: Alta*
  - **Implementación:** `tests/Ascenso.Integration.Tests/E2E/FlujoCompletoNivelAE2ETests.cs` (`xUnit` + `WebApplicationFactory<Program>` sobre `ascenso_test` + *seeds* `RF-13/14/37/38` + puertos externos en emulador/dobles).
  - **Secuencia obligatoria de 6 etapas encadenadas:**
    1. **Programas y Convocatoria (`Coordinador`):** Login JWT $\to$ `POST /api/v1/programas` (`RF-11`) $\to$ `GET /disponibilidad` (`RF-12`) $\to$ `POST /convocatoria` (`RF-02`).
    2. **Postulación, Firebase y Elegibilidad (`2 Postulantes`):** Postulante A (cumple promedio) y Postulante B (promedio bajo el mínimo) se postulan (`RF-01`), cargan el 100 % de documentos obligatorios (`RF-03`) y ejecutan `enviar-verificacion` (`RF-04`). Verificar que B pasa a `NoElegible` con motivo visible y A queda en `EnVerificacion` elegible.
    3. **Comité, Rúbrica, Doble Evaluación y Ranking (`Coordinador` + `2 Evaluadores`):** Conformar comité (`RF-06`), configurar rúbrica sumando `$100\%$` (`RF-07`), asignar 2 evaluadores distintos a Postulante A (`EnEvaluacion`), registrar ambas calificaciones (`RF-08`) y consultar `GET /ranking` (`RF-09`) comprobando `PuntuacionConsolidada` y posición sobre línea de corte.
    4. **Otorgamiento y Formalización (`Coordinador` + `Postulante A`):** Emitir carta con justificación (`RF-15`) $\to$ verificar descuento en `DisponibleOtorgar` y `CupoDisponible` $\to$ Postulante A consulta su carta y acepta formalmente (`RF-16`) $\to$ `Beca` pasa a `Activa`.
    5. **Calendario Mensual y Desembolso con OTP (`Administrador Financiero`):** Programar calendario mensual (`RF-19`) $\to$ solicitar OTP y confirmar cuota 1 (`RF-20`) $\to$ verificar actualización de `PresupuestoDesembolsado` y `SaldoPendientePorDesembolsar` **sin alterar `PresupuestoDisponibleParaOtorgar`**.
    6. **Auditoría Inmutable (`Dirección`):** Login JWT como Dirección $\to$ `GET /api/v1/postulaciones/{id}/auditoria` (`RF-35`) $\to$ verificar presencia cronológica de los eventos `Otorgamiento` (Coordinador) y `AceptacionOferta` (Postulante) con quién, cuándo y por qué completos.

---

# PARTE III — MATRIZ DE COBERTURA, TRAZABILIDAD Y PUENTE OPENSPEC

## 8. Resumen de Cobertura y Matriz de Trazabilidad

| Bloque / Componente | Casos de Prueba | Total | RFs / RNFs Cubiertos | Prioridad |
| :--- | :--- | :---: | :--- | :---: |
| **Pureza y *Value Objects*** | `CP-U-01` a `CP-U-06` | 6 | `RNF-15`, `RF-01/02/07/08/09/11/15/35` | Alta |
| **`ProgramaDeBeca` y `CicloPostulacion`** | `CP-U-07` a `CP-U-15` | 9 | `RF-11`, `RF-12`, `RF-02`, `RNT-02`, `RNT-03` | Alta |
| **`Postulacion` y `ServicioElegibilidadBasica`** | `CP-U-16` a `CP-U-24` | 9 | `RF-01`, `RF-03`, `RF-04`, `RNT-01`, `RNF-02` | Alta |
| **`ComiteEvaluador`, `RubricaEvaluacion` y `Ranking`** | `CP-U-25` a `CP-U-35` | 11 | `RF-06`, `RF-07`, `RF-08`, `RF-09`, `RNF-20` | Alta |
| **`Beca`, `VerificacionOtp` y Servicios de Desembolso** | `CP-U-36` a `CP-U-50` | 15 | `RF-15`, `RF-16`, `RF-19`, `RF-20`, `RNF-10`, `RNF-13` | Alta |
| **`RegistroAuditoria`** | `CP-U-51` a `CP-U-53` | 3 | `RF-35`, `RNT-07`, `RNF-14` | Alta |
| **Integración, Concurrencia y Seguridad (API + BD `*_test`)** | `CP-I-01` a `CP-I-12` | 12 | `RNF-04`, `RNF-08`, `RNF-09`, `RNF-11`, `RNF-12`, `RNF-14` | Alta |
| **E2E Automatizado Completo (Opción A)** | `CP-E2E-01` | 1 | Flujo completo de los **15 RF** (Nivel A) | Alta |
| **TOTAL GENERAL** | **`CP-U-01..53`, `CP-I-01..12`, `CP-E2E-01`** | **66** | **15/15 RF • 8/8 Agregados • 5/5 Servicios** | **100 %** |

---

## 9. Integración con OpenSpec y Espacio Reservado para Evidencia Final (v2.0)

### 9.1 Reglas de Uso en el Arnés de IA (OpenSpec)
- Cada cambio `openspec/changes/rf-XX-.../tasks.md` debe referenciar explícitamente los identificadores `CP-U-*` y `CP-I-*` que le corresponden de este documento e implementarlos junto al código del RF.
- El caso `CP-E2E-01` se implementa en la rama de cierre `test/e2e-flujo-completo` una vez integrados los 15 RF en `main`.
- Ningún PR puede fusionarse a `main` si `dotnet test` falla o si las pruebas de integración apuntan a la base de datos de desarrollo en lugar de `ascenso_test`.

### 9.2 Espacio Reservado para Evidencia de Ejecución (Versión 2.0 — Fase 6)
> **Nota para Versión 2.0 (Post-Implementación — 07/01/2027):** Al completar los 15 RF y la prueba `CP-E2E-01`, este documento se promoverá a **v2.0** anexando la salida consolidada de `dotnet test --verbosity normal` (66/66 casos en verde, 0 fallos) y las capturas de verificación de la Demo E2E en navegador.