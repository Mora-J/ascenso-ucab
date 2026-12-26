# Modelo de Dominio (DDD) — Proyecto ASCENSO (Nivel A)
## Diseño Táctico: Agregados, Entidades, *Value Objects*, Servicios y Eventos de Dominio

| Campo | Valor |
| :--- | :--- |
| **Institución** | Universidad Católica Andrés Bello (UCAB) — Escuela de Ingeniería Informática |
| **Materia / Profesor** | Desarrollo de Software — Prof. Bismarck Ponce |
| **Versión del Documento** | 1.0 |
| **Fecha de Emisión** | 08/12/2026 |
| **Alcance Oficial** | Nivel A — Equipos de 2 integrantes (15 RF / 50 HU) |
| **Autores / Equipo** | González, Ramsés; Mora, Jesús |
| **Documento Base** | `ERS_ASCENSO_Nivel_A.md` (v1.0) y Anexo A (`historias_de_usuario_consolidadas_ascenso.md`) |
| **Lenguaje Objetivo** | C# (.NET Core) — 100 % de las invariantes en la capa `Ascenso.Domain` |

---

## Histórico de Revisiones

| Fecha | Versión | Descripción | Autor(es) |
| :--- | :---: | :--- | :--- |
| 08/12/2026 | 1.0 | Definición formal del Modelo de Dominio táctico (DDD) para los 15 RF del Nivel A: 8 agregados, entidades internas, 13 *value objects*, 10 enums, 5 servicios de dominio, eventos de dueño único, fronteras de concurrencia e invariantes de prueba. | González, Ramsés; Mora, Jesús |

---

## Tabla de Contenidos
1. [Propósito, Contexto Delimitado y Módulos de Dominio](#1-propósito-contexto-delimitado-y-módulos-de-dominio)
2. [Mapa General de Agregados y Fronteras Transaccionales](#2-mapa-general-de-agregados-y-fronteras-transaccionales)
3. [Especificación Detallada de Agregados y Entidades](#3-especificación-detallada-de-agregados-y-entidades)
4. [Entidades de Referencia de Solo Lectura (Datos Semilla)](#4-entidades-de-referencia-de-solo-lectura-datos-semilla)
5. [Catálogo de *Value Objects* y Enumeraciones](#5-catálogo-de-value-objects-y-enumeraciones)
6. [Servicios de Dominio y Contratos de Coordinación](#6-servicios-de-dominio-y-contratos-de-coordinación)
7. [Eventos de Dominio y Políticas Transaccionales (Dueño Único por Efecto)](#7-eventos-de-dominio-y-políticas-transaccionales-dueño-único-por-efecto)
8. [Máquina de Estados del Dominio](#8-máquina-de-estados-del-dominio)
9. [Contratos de Repositorio y Matriz de Pruebas Unitarias](#9-contratos-de-repositorio-y-matriz-de-pruebas-unitarias)

---

## 1. Propósito, Contexto Delimitado y Módulos de Dominio

### 1.1 Propósito
Este documento constituye uno de los **6 entregables mínimos obligatorios** del Nivel A y traduce los requisitos congelados en `ERS_ASCENSO_Nivel_A.md` (v1.0) a un **Modelo de Dominio táctico bajo Domain-Driven Design (DDD)** listo para ser implementado en **C# (.NET Core)** dentro de una arquitectura Clean / Hexagonal. El modelo define con precisión qué invariantes protege cada agregado, cómo se evita la duplicación de descuentos presupuestarios y qué operaciones requieren coordinación entre agregados o control de concurrencia.

### 1.2 Contexto Delimitado Único (*Bounded Context*) y Módulos Internos
Para un equipo de 2 integrantes con 15 RF y entrega el `07/01/2027`, todo el núcleo de negocio vive en un **único Contexto Delimitado modular** (`Ascenso.Domain`) libre de acoplamiento a infraestructura (sin dependencias a EF Core, PostgreSQL, Firebase, HTTP ni Next.js), organizado en **5 módulos cohesivos**:

| Módulo (`Ascenso.Domain.*`) | RFs cubiertos | Agregados principales | Responsabilidad central |
| :--- | :--- | :--- | :--- |
| **`Programas`** | `RF-11`, `RF-12`, `RF-02` | `ProgramaDeBeca`, `CicloPostulacion` | Configuración de fondos, invariante contable de dos saldos, cupos, concurrencia presupuestaria y ventanas de convocatoria. |
| **`Postulaciones`** | `RF-01`, `RF-03`, `RF-04` | `Postulacion` | Registro de postulantes, confidencialidad socioeconómica, documentos en Firebase y elegibilidad básica síncrona. |
| **`Evaluacion`** | `RF-06`, `RF-07`, `RF-08`, `RF-09` | `ComiteEvaluador`, `RubricaEvaluacion` *(y entidades en `Postulacion`)* | Comités, rúbricas 100 % inmutables, doble evaluación independiente, consolidación y ranking con corte. |
| **`BecasYDesembolsos`** | `RF-15`, `RF-16`, `RF-19`, `RF-20` | `Beca`, `VerificacionOtp` | Ofertas formales inmutables, aceptación/rechazo/vencimiento idempotente, calendario mensual y desembolsos con OTP. |
| **`Auditoria`** | `RF-35` | `RegistroAuditoria` | Trazabilidad inmutable (*append-only*) de decisiones con autor, reloj oficial y justificación obligatoria. |

### 1.3 Reglas de Diseño Táctico Aplicadas en C#
- **Agregados pequeños y cohesivos:** las referencias entre distintos agregados se realizan estrictamente **por identificador fuertemente tipado** (`ProgramaId`, `PostulacionId`, `BecaId`, etc.), nunca navegando grafos mutables entre raíces.
- **Invariantes encapsuladas:** ningún estado ni monto se muta mediante `public set`; toda transición pasa por métodos de comportamiento con validación explícita que lanzan excepciones de dominio (`DomainException`) o retornan `Result` tipado.
- **Reloj determinista:** el dominio nunca invoca `DateTime.UtcNow` directamente; recibe `DateTimeOffset ahoraUtc` como parámetro explícito (inyectado desde la capa de aplicación vía `IClock`), facilitando pruebas unitarias deterministas de ventanas (`RF-02`) y vencimientos (`RF-15`/`RF-16`).
- **Independencia de infraestructura:** Firebase (`RF-03`), correo electrónico y OTP (`RF-20`) son **contratos externos** definidos en el DAS (Puertos y Adaptadores); el dominio solo conoce los datos resultantes (ej. `StoragePathFirebase`, validación de `VerificacionOtp` y publicación de eventos).

---

## 2. Mapa General de Agregados y Fronteras Transaccionales

```mermaid
flowchart TB
    subgraph SEEDS["Datos Semilla de Solo Lectura (RF-13, RF-14, RF-37, RF-38)"]
        S1["DonanteRef (RF-13)"]
        S2["UniversidadAliadaRef +\nCarreraElegibleRef + Matrícula (RF-14)"]
        S3["UsuarioRef + Rol (RF-37)"]
        S4["PeriodoAcademicoRef (RF-38)"]
    end

    subgraph CORE["Agregados del Dominio (Ascenso.Domain)"]
        A1["ProgramaDeBeca\n(Raíz — Presupuesto y Cupos)\nRF-11, RF-12"]
        A2["CicloPostulacion\n(Raíz — Ventana y Requisitos)\nRF-02"]
        A3["ComiteEvaluador\n(Raíz — Miembros)\nRF-06"]
        A4["RubricaEvaluacion\n(Raíz — Criterios 100%)\nRF-07"]
        A5["Postulacion\n(Raíz + Docs + Asignaciones + Evaluaciones)\nRF-01, RF-03, RF-04, RF-08, RF-09"]
        A6["Beca\n(Raíz + OfertaOtorgamiento + CuotasDesembolso)\nRF-15, RF-16, RF-19, RF-20"]
        A7["VerificacionOtp\n(Raíz — Código 1 Uso)\nRF-20"]
        A8["RegistroAuditoria\n(Raíz — Append-Only)\nRF-35"]
    end

    A2 -->|ProgramaId| A1
    A3 -->|ProgramaId| A1
    A4 -->|ProgramaId| A1
    A5 -->|CicloPostulacionId / ProgramaId| A2
    A6 -->|PostulacionId / ProgramaId| A5
    A6 -.->|Compromete / Libera / Desembolsa| A1
    A7 -->|CuotaId| A6
    A8 -.->|PostulacionId / BecaId| A6
```

### Fronteras de Concurrencia y Transacción
- **Frontera crítica 1 — `ProgramaDeBeca` (`RF-12-HU-3`, `RF-20-HU-2`):** concentra `PresupuestoComprometido`, `PresupuestoDesembolsado` y `CupoOcupado` con `VersionConcurrencia` / control explícito de concurrencia en PostgreSQL (estrategia única definida en el DAS).
- **Frontera crítica 2 — `Beca` (`RF-16-HU-1` vs. `RF-16-HU-3`):** cuenta con `VersionConcurrencia` para impedir que dos invocaciones simultáneas a `VencerOfertaIdempotente` —o una carrera entre aceptación del postulante y cierre de vencidas— lean `RecursosLiberados == false` y liberen el presupuesto/cupo dos veces. Adicionalmente, la activación garantiza atómicamente que un `EstudianteId` no active dos becas simultáneas en el mismo `PeriodoAcademicoId` (respaldado por índice único parcial en PostgreSQL sobre `(EstudianteId, PeriodoAcademicoId) WHERE Estado = 'Activa'`).
- **Frontera crítica 3 — `Postulacion` (`RF-08`, `RF-09-HU-1`):** cuenta con `VersionConcurrencia` para serializar envíos simultáneos de dos evaluadores calificando la misma postulación al mismo tiempo (escenario explícito del PRD), evitando sobrescrituras perdidas y garantizando la detección exacta del 100 % de evaluaciones para calcular `PuntuacionConsolidada`.
- **Frontera crítica 4 — Persistencia atómica de auditoría (`RF-35-HU-1`):** toda operación de otorgamiento, rechazo, aceptación o vencimiento persiste la modificación de `Postulacion`/`Beca`/`ProgramaDeBeca` junto con el `RegistroAuditoria` en una **única transacción de base de datos**.

---

## 3. Especificación Detallada de Agregados y Entidades

### 3.1 Agregado `ProgramaDeBeca` (`RF-11`, `RF-12`)
- **Raíz:** `ProgramaDeBeca` *(sin entidades hijas mutables; mantiene colecciones de IDs de donantes y referencias de carreras elegibles).*
- **Identidad:** `ProgramaId` (`Guid`).
- **Atributos:**
  - `PeriodoAcademicoId` (`PeriodoId`, `RF-38`)
  - `Nombre` (`NombrePrograma` — único insensible a mayúsculas/minúsculas dentro del periodo)
  - `DonanteIds` (`IReadOnlyCollection<DonanteId>`, mínimo 1 desde `RF-13`; sin desglose de aportes)
  - `PresupuestoTotal` (`MontoUsd > 0`)
  - `PresupuestoComprometido` (`MontoUsd`, inicia en `0.00`)
  - `PresupuestoDesembolsado` (`MontoUsd`, inicia en `0.00`)
  - `Cobertura` (`CoberturaBeca`: `Total`, `Parcial` o `MontoFijo` + parámetro referencial)
  - `CupoTotal` (`int > 0`)
  - `CupoOcupado` (`int`, inicia en `0`)
  - `CarrerasElegibles` (`IReadOnlyCollection<CarreraElegibleId>`, mínimo 1 desde `RF-14`)
  - `DuracionMeses` (`DuracionMeses > 0`)
  - `VersionConcurrencia` (`uint` / token)
- **Propiedades derivadas:**
  - `PresupuestoDisponibleParaOtorgar = PresupuestoTotal - PresupuestoComprometido`
  - `SaldoPendientePorDesembolsar = PresupuestoTotal - PresupuestoDesembolsado`
  - `CupoDisponible = CupoTotal - CupoOcupado`
- **Comportamientos e invariantes:**
  - `Crear(...)`: valida campos obligatorios, `PresupuestoTotal > 0`, `CupoTotal > 0`, `DuracionMeses > 0`, `DonanteIds.Count >= 1`, `CarrerasElegibles.Count >= 1`, e inicializa comprometido/desembolsado/ocupado en `0`.
  - `ModificarConfiguracion(..., bool tieneConvocatoriaAbiertaOPostulaciones)`:
    - Rechaza `nuevoPresupuesto < PresupuestoComprometido` (`RF-11-HU-3`).
    - Rechaza `nuevoCupo < CupoOcupado` (`RF-11-HU-3`).
    - Si `tieneConvocatoriaAbiertaOPostulaciones == true`, bloquea cualquier alteración de `Cobertura`, `DuracionMeses` y `CarrerasElegibles` (inmutabilidad de equidad); solo permite ajustar `PresupuestoTotal`, `CupoTotal`, `Nombre` y `DonanteIds`.
  - `ComprometerRecursos(MontoUsd monto)`: exige `CupoDisponible >= 1` y `PresupuestoDisponibleParaOtorgar >= monto`; suma `monto` a `PresupuestoComprometido` y `+1` a `CupoOcupado` (`RF-12-HU-2`/`HU-3`).
  - `LiberarRecursosComprometidos(MontoUsd monto)`: resta `monto` de `PresupuestoComprometido` y `-1` de `CupoOcupado`, validando que ninguno quede `< 0` (`RF-16-HU-2`/`HU-3`).
  - `RegistrarDesembolsoConfirmado(MontoUsd monto)`: exige simultáneamente `PresupuestoDesembolsado + monto <= PresupuestoComprometido` y `PresupuestoDesembolsado + monto <= PresupuestoTotal` (blindando el invariante completo `RNT-02` dentro de la propia raíz del agregado); suma `monto` a `PresupuestoDesembolsado` **sin alterar `PresupuestoComprometido` ni `PresupuestoDisponibleParaOtorgar`** (`RF-20-HU-1`/`HU-2`).
  - `RestituirDesembolsoDevuelto(MontoUsd monto)`: exige `PresupuestoDesembolsado >= monto`; resta `monto` de `PresupuestoDesembolsado` **sin alterar `PresupuestoComprometido`** (`RF-20-HU-3`).

### 3.2 Agregado `CicloPostulacion` (`RF-02`)
- **Raíz:** `CicloPostulacion` *(1 único ciclo por `(ProgramaId, PeriodoAcademicoId)`).*
- **Identidad:** `CicloPostulacionId` (`Guid`).
- **Atributos:** `ProgramaId`, `PeriodoAcademicoId`, `Ventana` (`VentanaCiclo`), `DocumentosObligatorios` (`IReadOnlyCollection<TipoDocumentoRequerido>`, mínimo 1), `CupoPublicado` (`int > 0`), `PromedioMinimo` (`PromedioAcademico`, estrictamente `> 0` y `<= 20`).
- **Comportamientos e invariantes:**
  - `Publicar(..., PeriodoAcademicoRef periodo, int cupoDisponiblePrograma)`: exige `CupoPublicado <= cupoDisponiblePrograma`, al menos 1 documento obligatorio, `PromedioMinimo > 0`, cronología estricta `Apertura < CierrePostulacion < InicioEvaluacion < CierreEvaluacion` y que las 4 marcas temporales caigan dentro de `[periodo.FechaInicio, periodo.FechaFin]` (`RF-02-HU-1`).
  - `EstaAbiertoParaPostulacion(DateTimeOffset ahoraUtc)`: `ahoraUtc >= Apertura && ahoraUtc <= CierrePostulacion` (`RF-02-HU-3`).
  - `EstaAbiertoParaEvaluacion(DateTimeOffset ahoraUtc)`: `ahoraUtc >= InicioEvaluacion && ahoraUtc <= CierreEvaluacion` (`RF-08-HU-2`).
  - `YaInicioEvaluacion(DateTimeOffset ahoraUtc)`: `ahoraUtc >= InicioEvaluacion` (referencia autoritativa para bloqueos en `RF-06` y `RF-07`).
  - `Modificar(..., PeriodoAcademicoRef periodo, DateTimeOffset ahoraUtc, int cupoDisponiblePrograma)`: estrictamente bloqueado si `ahoraUtc >= Ventana.AperturaPostulacionUtc` (`RF-02-HU-4`); revalida que `CupoPublicado <= cupoDisponiblePrograma`, las 4 fechas sigan dentro de `[periodo.FechaInicio, periodo.FechaFin]` y el resto de invariantes de creación.

### 3.3 Agregado `ComiteEvaluador` (`RF-06`)
- **Raíz:** `ComiteEvaluador` *(1 por `ProgramaId`).*
- **Entidad interna:** `MiembroComite` (`UsuarioId EvaluadorId`, `DateTimeOffset FechaVinculacionUtc`).
- **Comportamientos e invariantes:**
  - `Conformar(ProgramaId, IEnumerable<UsuarioRef> evaluadores)`: exige que todos tengan `Rol == Evaluador` y al menos 1 miembro (`RF-06-HU-1`).
  - `AgregarMiembro(UsuarioRef evaluador, bool periodoEvaluacionIniciado)`: bloqueado si `periodoEvaluacionIniciado == true`, exige `Rol == Evaluador` y evita duplicados (`RF-06-HU-1`).
  - `ValidarAptoParaDobleEvaluacion()`: exige `Miembros.Count >= 2` (si tiene `< 2`, bloquea la asignación en `RF-06-HU-2`).
  - `RemoverMiembro(UsuarioId evaluadorId, bool periodoEvaluacionIniciado, bool tieneAsignacionesSinReemplazo)`: bloqueado si `periodoEvaluacionIniciado`, si es el último miembro del comité o si deja alguna postulación con `< 2` evaluadores distintos (`RF-06-HU-4`). *(Nota de coordinación: cuando el evaluador removido ya tiene postulaciones asignadas —`RF-06-HU-4` Escenario 2—, el caso de uso atómico coordina `ComiteEvaluador` + las `Postulacion` afectadas dentro de una misma transacción exigiendo reasignar un reemplazo distinto del comité antes de confirmar.)*

### 3.4 Agregado `RubricaEvaluacion` (`RF-07`)
- **Raíz:** `RubricaEvaluacion` *(1 por `ProgramaId`).*
- **Entidad interna:** `CriterioRubrica` (`CriterioId`, `Nombre`, `Descripcion`, `Peso` [`PorcentajePeso` en `(0, 100]`], `Rango` [`RangoPuntuacion`]).
- **Comportamientos e invariantes:**
  - `Configurar(...)` / `Editar(..., bool periodoEvaluacionIniciado)` / `EliminarCriterio(..., bool periodoEvaluacionIniciado)`:
    - Bloqueados totalmente si `periodoEvaluacionIniciado == true` (`RF-07-HU-3`).
    - Exigen al menos 1 criterio (prohibido guardar rúbrica vacía, `RF-07-HU-5`).
    - Exigen `Criterios.Sum(c => c.Peso.Valor) == 100.00m` exactamente (`RF-07-HU-2`) y ningún peso `<= 0`.
  - `CalcularPuntajePonderado(IReadOnlyCollection<PuntuacionCriterio> puntuaciones)`: normaliza cada criterio `[min_i, max_i]` a escala `0–100`, aplica su peso porcentual y redondea a **2 decimales** (escala resultante `0.00–100.00`; alinear explícitamente en el spec OpenSpec de `RF-09-HU-1`):
    - Fórmula cerrada: `PuntajePonderado = Round(Sum_i(((puntaje_i - min_i) / (max_i - min_i)) * 100 * (peso_i / 100)), 2)`

### 3.5 Agregado `Postulacion` (`RF-01`, `RF-03`, `RF-04`, `RF-06-HU-2/3`, `RF-08`, `RF-09-HU-1`)
- **Raíz:** `Postulacion`.
- **Identidad:** `PostulacionId` (`Guid`).
- **Atributos:** `CicloPostulacionId`, `ProgramaId`, `PeriodoAcademicoId`, `PostulanteId` (`UsuarioId`), `Identificacion` (`Identificacion`), `Contacto` (`DatosContacto`), `UniversidadId`, `CarreraId`, `EstatusMatricula` (`EstatusMatricula`), `Promedio` (`PromedioAcademico`), `DatosSocioeconomicos` (`DatosSocioeconomicos` — confidencial), `Estado` (`EstadoPostulacion`), `ElegibilidadAprobada` (`bool`), `MotivoNoElegibilidad` (`string?`), `PuntuacionConsolidada` (`decimal?`), `FechaRegistroUtc`, `VersionConcurrencia` (`uint` / token).
- **Entidades internas:**
  1. **`DocumentoSoporte` (`RF-03`):** `DocumentoId`, `TipoDocumento`, `NombreArchivo`, `TipoContenido` (`PDF`/`JPG`/`PNG`), `TamanoBytes` (`1..5_242_880`), `StoragePathFirebase`, `FechaCargaUtc`.
  2. **`AsignacionEvaluador` (`RF-06-HU-2/3`):** `AsignacionId`, `EvaluadorId` (único por postulación), `FechaAsignacionUtc`.
  3. **`Evaluacion` (`RF-08`):** `EvaluacionId`, `EvaluadorId`, `FechaEnvioUtc`, `Puntuaciones` (`IReadOnlyCollection<PuntuacionCriterio>` con `CriterioId`, `Puntaje`, `Comentario` no vacío).
- **Comportamientos e invariantes:**
  - `Registrar(...)`: exige ventana abierta (`RF-02-HU-3`), universidad aliada válida (`RF-14`), ausencia de beca `"Activa"` en el periodo (`RF-01-HU-2`) y los 7 campos mínimos obligatorios; nace en `Estado = Recibida`.
  - `CargarOReemplazarDocumento(...)`: solo en `Estado == Recibida` y con ciclo abierto; valida extensión `PDF`/`JPG`/`PNG` y `<= 5 MB` (`RF-03-HU-1`).
  - `EnviarAVerificacion(IReadOnlyCollection<TipoDocumentoRequerido> obligatorios)`: solo desde `Recibida`; exige 100 % de obligatorios cargados; transita a `EnVerificacion` y emite `PostulacionEnviadaAVerificacion` (`RF-03-HU-2`).
  - `AplicarResultadoElegibilidad(ResultadoElegibilidad resultado)`: solo en `EnVerificacion`; si `!resultado.EsElegible` → `Estado = NoElegible` (terminal) + `MotivoNoElegibilidad`; si `resultado.EsElegible` → `ElegibilidadAprobada = true` (`RF-04-HU-1`/`HU-2`).
  - `AsignarEvaluadores(IReadOnlyCollection<UsuarioId> evaluadores, ComiteEvaluador comite, bool periodoEvaluacionIniciado)`: exige `Estado == EnVerificacion && ElegibilidadAprobada` (o `Estado == EnEvaluacion` para edición `RF-06-HU-3`), `!periodoEvaluacionIniciado`, mínimo 2 evaluadores distintos y todos pertenecientes al `comite`; transita `EnVerificacion → EnEvaluacion` (`RF-06-HU-2`).
  - `RegistrarEvaluacion(UsuarioId evaluadorId, RubricaEvaluacion rubrica, IReadOnlyCollection<PuntuacionCriterio> puntuaciones, bool periodoEvaluacionAbierto, DateTimeOffset ahoraUtc)`: exige `Estado == EnEvaluacion`, `periodoEvaluacionAbierto`, `evaluadorId` asignado, sin evaluación previa enviada (inmutable), 100 % de criterios puntuados en rango (`0` válido si pertenece al rango) y comentarios completos (`RF-08-HU-2`/`HU-3`). Si ya evaluó el 100 % de los asignados, calcula y persiste `PuntuacionConsolidada` (promedio entre evaluadores, `RF-09-HU-1`).
  - `MarcarOtorgada()` (`EnEvaluacion → Otorgada`, exige `PuntuacionConsolidada != null`), `MarcarRechazadaNoSeleccionada()` (`EnEvaluacion → Rechazada`), `MarcarRechazadaPorOferta()` (`Otorgada → Rechazada`).

### 3.6 Agregado `Beca` (`RF-15`, `RF-16`, `RF-19`, `RF-20`)
- **Raíz:** `Beca`.
- **Identidad:** `BecaId` (`Guid`).
- **Atributos:** `PostulacionId`, `ProgramaId`, `PeriodoAcademicoId`, `EstudianteId`, `UniversidadId` *(copiado desde `Postulacion` al otorgar, para vincular pagos directos a la universidad aliada sin consultas cruzadas)*, `Estado` (`EstadoBeca`: exclusivamente **`Otorgada`** o **`Activa`**), `VersionConcurrencia` (`uint` / token).
- **Entidades internas:**
  1. **`OfertaOtorgamiento` (1:1 inmutable — `RF-15`, `RF-16`):** `OfertaId`, `MontoTotalAprobado` (`MontoUsd > 0`), `DuracionMeses`, `Condiciones` (`CondicionesPermanencia`), `FechaEmisionUtc`, `FechaLimiteAceptacionUtc` (`> FechaEmisionUtc`), `EstadoOferta` (`Vigente`, `Aceptada`, `Rechazada`, `Vencida`), `RecursosLiberados` (`bool` — garantía de idempotencia protegida junto con `VersionConcurrencia`).
  2. **`CuotaDesembolso` (colección mensual — `RF-19`, `RF-20`):** `CuotaId`, `NumeroCuota`, `FechaPrevista`, `Monto` (`MontoUsd > 0`), `EstadoCuota` (`Pendiente`, `Pagado`, `FallidoDevuelto`), `FechaPagoEfectiva?`, `MetodoPago?`, `Destinatario` (`TipoDestinatario?`: `Becario` | `UniversidadAliada`), `UniversidadDestinatariaId?` *(obligatoriamente igual a `Beca.UniversidadId` cuando `Destinatario == UniversidadAliada`; `null` si `Destinatario == Becario`)*, `Incidencias` (`IReadOnlyCollection<IncidenciaDesembolso>` — *append-only* con `MotivoFallo`, `FechaFalloUtc`, `NotaResolucion?`, `FechaResolucionUtc?`).
- **Propiedades derivadas:**
  - `OcupaCompromisoYCupo => Estado == EstadoBeca.Activa || (Estado == EstadoBeca.Otorgada && Oferta.EstadoOferta == EstadoOferta.Vigente)` *(garantiza que las ofertas `Rechazada`/`Vencida` nunca se sigan descontando)*.
  - `TotalDesembolsado => Cuotas.Where(c => c.EstadoCuota == EstadoCuota.Pagado).Sum(c => c.Monto)`
- **Comportamientos e invariantes:**
  - `EmitirConOferta(...)`: crea `Beca` en `EstadoBeca.Otorgada` copiando `UniversidadId` de la postulación, con `OfertaOtorgamiento` en `EstadoOferta.Vigente` y `RecursosLiberados = false` (`RF-15-HU-1`).
  - `AceptarOferta(DateTimeOffset ahoraUtc, bool estudianteYaTieneBecaActiva)`: exige `Estado == Otorgada`, `Oferta.EstadoOferta == Vigente`, `ahoraUtc <= Oferta.FechaLimiteAceptacionUtc` y `!estudianteYaTieneBecaActiva` → `Oferta.EstadoOferta = Aceptada; Estado = EstadoBeca.Activa` (`RF-16-HU-1`).
  - `RechazarOferta(DateTimeOffset ahoraUtc)`: exige `Estado == Otorgada`, `Oferta.EstadoOferta == Vigente`, `ahoraUtc <= Oferta.FechaLimiteAceptacionUtc` → `Oferta.EstadoOferta = Rechazada; Oferta.RecursosLiberados = true` (`RF-16-HU-2`).
  - `VencerOfertaIdempotente(DateTimeOffset ahoraUtc)`: protegido por `VersionConcurrencia`; si `Estado == Otorgada && Oferta.EstadoOferta == Vigente && ahoraUtc > Oferta.FechaLimiteAceptacionUtc && !Oferta.RecursosLiberados` → marca `EstadoOferta = Vencida`, `RecursosLiberados = true` y retorna `true`; en cualquier invocación repetida retorna `false` sin efectos secundarios (`RF-15-HU-3`, `RF-16-HU-3`).
  - `ProgramarCalendarioMensual(cuotas, PeriodoAcademicoRef periodo)`: exige `Estado == Activa`, rechaza si ya existe calendario (`Cuotas.Any()` — para editar usar `RF-19-HU-3`), exige `1 <= cuotas.Count <= Oferta.DuracionMeses`, sin meses `(Año, Mes)` duplicados, fechas dentro de `[periodo.FechaInicio, periodo.FechaFin]`, montos `> 0` y `cuotas.Sum(c => c.Monto) <= Oferta.MontoTotalAprobado` (`RF-19-HU-1`).
  - `ModificarCalendarioMensual(cuotasActualizadas, PeriodoAcademicoRef periodo)`: solo permite editar cuotas en `Pendiente` (bloquea `Pagado` y `FallidoDevuelto`), mantiene periodicidad mensual sin meses duplicados y exige `Cuotas.Sum(c => c.Monto) <= Oferta.MontoTotalAprobado` sobre **todos los estados** (`Pagado + Pendiente + FallidoDevuelto`) para evitar exceder el tope al resolver cuotas fallidas (`RF-19-HU-3`).
  - `ConfirmarDesembolso(CuotaId, DateOnly fechaPago, MontoUsd monto, string metodo, TipoDestinatario destinatario)`: exige `Estado == Activa`, cuota en `Pendiente`, **`monto == cuota.Monto`** *(para pagar un monto distinto debe editarse primero la cuota pendiente en `RF-19-HU-3`)*, campos obligatorios válidos y **techo individual** `TotalDesembolsado + monto <= Oferta.MontoTotalAprobado`; si `destinatario == UniversidadAliada`, asigna `UniversidadDestinatariaId = Beca.UniversidadId`; transita cuota a `Pagado` (inmutable, `RF-20-HU-1`/`HU-2`).
  - `MarcarDesembolsoFallidoODevuelto(CuotaId, string motivo, DateTimeOffset ahoraUtc)`: exige cuota en `Pendiente` o `Pagado` y motivo no vacío; agrega `IncidenciaDesembolso` inmutable; transita a `FallidoDevuelto` y retorna `bool requiereRestitucionAlPrograma` (`true` si venía de `Pagado`, `RF-20-HU-3`).
  - `ResolverIncidenciaDesembolso(CuotaId, string notaResolucion, DateTimeOffset ahoraUtc)`: exige cuota en `FallidoDevuelto` y nota no vacía; registra resolución preservando la evidencia del fallo y devuelve la cuota a `Pendiente` sin contabilizar pago (`RF-20-HU-4`).

### 3.7 Agregado `RegistroAuditoria` (`RF-35`)
- **Raíz:** `RegistroAuditoria` *(inmutable / append-only; sin métodos de modificación ni borrado).*
- **Identidad:** `AuditoriaId` (`Guid`).
- **Atributos (`init`-only):** `PostulacionId`, `BecaId?`, `EstudianteId`, `PeriodoAcademicoId`, `TipoDecision` (`TipoDecisionAuditoria`), `EstadoAnterior`, `EstadoNuevo`, `ActorId?`, `ActorTipo` (`TipoActorAuditoria`), `ActorEtiqueta`, `FechaHoraUtc`, `Justificacion` (`JustificacionDecision` no vacía).
- **Invariantes:** Creación única mediante `RegistroAuditoria.Crear(...)`; cualquier intento de actualización o eliminación física/lógica está prohibido por diseño en dominio, repositorio y permisos de BD (`RF-35-HU-3`).

### 3.8 Agregado `VerificacionOtp` (`RF-20-HU-1`)
- **Raíz:** `VerificacionOtp`.
- **Identidad:** `OtpId` (`Guid`).
- **Atributos:** `CuotaId`, `AdministradorFinancieroId` (`UsuarioId`), `CodigoHash` (`string`), `FechaCreacionUtc`, `FechaExpiracionUtc`, `Usado` (`bool`).
- **Comportamientos e invariantes:** `Generar(CuotaId, UsuarioId, codigoHash, ahoraUtc, ttl)` *(al emitir un nuevo código, el caso de uso invalida/revoca previamente cualquier OTP activo no usado del mismo `(CuotaId, AdministradorFinancieroId)` para impedir la reutilización de códigos antiguos, `RF-20-HU-1` Escenario 3)* y `ValidarYConsumir(codigoHashIngresado, ahoraUtc)` (rechaza si `Usado == true`, si `ahoraUtc > FechaExpiracionUtc` o si el hash no coincide; al validar marca `Usado = true`).

---

## 4. Entidades de Referencia de Solo Lectura (Datos Semilla)
Estas estructuras no tienen operaciones CRUD ni invariantes de mutación en el Nivel A; se precargan mediante el script reproducible de *seed data* en PostgreSQL y se consultan en modo de solo lectura desde el dominio:

| Tipo de Referencia | RF Semilla | Atributos mínimos | Uso en el dominio |
| :--- | :---: | :--- | :--- |
| **`DonanteRef`** | `RF-13` | `DonanteId`, `Nombre`, `Activo` | Vinculación 1..N en `ProgramaDeBeca` (`RF-11-HU-1`). |
| **`UniversidadAliadaRef` / `CarreraElegibleRef`** | `RF-14` | `UniversidadId`, `Nombre`, `ConvenioActivo`; `CarreraId`, `UniversidadId`, `Nombre`, `MatriculaReferenciaPeriodo` (`MontoUsd`) | Validación de elegibilidad (`RF-01`, `RF-04`), configuración de programa (`RF-11`), destinatario universidad (`RF-20`) y cálculo de costo referencial (`RF-09-HU-2`). |
| **`UsuarioRef`** | `RF-37` | `UsuarioId`, `Correo`, `PasswordHash`, `NombreCompleto`, `Rol` (`RolUsuario`) | Login simple (correo + contraseña sin 2FA), control de acceso en todos los RF, conformación de comité (`RF-06`) y autoría de auditoría (`RF-35`). |
| **`PeriodoAcademicoRef`** | `RF-38` | `PeriodoId`, `Codigo`, `FechaInicio`, `FechaFin`, `EsActual` | Contexto temporal obligatorio de programas, ciclos, postulaciones, becas y cuotas mensuales. |

---

## 5. Catálogo de *Value Objects* y Enumeraciones

### 5.1 *Value Objects* (C# `sealed record` inmutables y autovalidados)
| *Value Object* | Estructura / Restricción invariante | RFs donde aplica |
| :--- | :--- | :--- |
| **`MontoUsd`** | `decimal Valor` (escala 2 decimales, USD `$`). Fábricas `De(valor)` (`>= 0`) y `Positivo(valor)` (`> 0`). Operadores `+`, `-` (prohíbe resultado `< 0`). | `RF-11`, `RF-12`, `RF-09`, `RF-15`, `RF-16`, `RF-19`, `RF-20` |
| **`PromedioAcademico`** | `decimal Valor` en `[0.00m, 20.00m]`. Variante `UmbralMinimo` exige `(0.00m, 20.00m]`. | `RF-01`, `RF-02`, `RF-04`, `RF-15` |
| **`PorcentajePeso`** | `decimal Valor` en `(0.00m, 100.00m]`. | `RF-07`, `RF-09` |
| **`RangoPuntuacion`** | `decimal Minimo`, `decimal Maximo` (`Minimo >= 0 && Minimo < Maximo`). Método `Contiene(decimal puntaje)` (acepta `0` si `Minimo == 0`). | `RF-07`, `RF-08` |
| **`DuracionMeses`** | `int Valor` (`>= 1`). | `RF-11`, `RF-15`, `RF-19` |
| **`CoberturaBeca`** | `TipoCobertura Tipo`, `decimal? ParametroReferencial`. Reglas: `Total` (monto referencial total opcional `> 0`), `Parcial` (`0 < % < 100`), `MontoFijo` (monto mensual `> 0`). Método `CalcularCostoReferencial(MontoUsd matriculaPeriodo, DuracionMeses duracion)` aplica la **precedencia cerrada en ERS 7.2**: en `Total`, si existe monto referencial total configurado prevalece ese tope; si no, `100 % × matriculaPeriodo`. | `RF-11`, `RF-09`, `RF-15` |
| **`VentanaCiclo`** | 4 `DateTimeOffset` (persistidos en UTC, evaluados/mostrados en `America/Caracas`, `UTC-4`) cumpliendo `AperturaPostulacion < CierrePostulacion < InicioEvaluacion < CierreEvaluacion`. | `RF-02`, `RF-03`, `RF-06`, `RF-07`, `RF-08` |
| **`DatosContacto`** | `CorreoElectronico` (formato RFC válido) + `Telefono` (no vacío). | `RF-01` |
| **`Identificacion`** | `string Valor` normalizado (trimmed, sin espacios sobrantes, no vacío; ej. cédula/documento del postulante). | `RF-01` |
| **`TipoDocumentoRequerido`** | `string Nombre` normalizado (trimmed, no vacío, comparación insensible a mayúsculas/minúsculas dentro del ciclo). | `RF-02`, `RF-03`, `RF-04` |
| **`DatosSocioeconomicos`** | `MontoUsd IngresoFamiliar` (`>= 0`) + `int ComposicionFamiliar` (`> 0`). Marcado como dato confidencial (nunca expuesto en DTOs sin rol autorizado). | `RF-01`, `RF-08` |
| **`CondicionesPermanencia`** | `PromedioAcademico PromedioMinimo`, `int? HorasServicio` (`>= 0`), `string ReportesExigidos` (no vacío). | `RF-15` |
| **`JustificacionDecision`** | `string Texto` (trimmed, no vacío). Constantes estándar: `AceptacionEstandar`, `RechazoPostulanteEstandar`, `VencimientoAutomaticoEstandar`. | `RF-15`, `RF-16`, `RF-35` |

### 5.2 Enumeraciones Oficiales del Dominio (Estrictamente Nivel A)
| Enum | Valores permitidos | Valores PROHIBIDOS en Nivel A |
| :--- | :--- | :--- |
| **`RolUsuario`** | `Postulante`, `CoordinadorDePrograma`, `Evaluador`, `AdministradorFinanciero`, `DireccionFundacion` | *(Becario/a es un Postulante con beca `Activa`)* |
| **`TipoCobertura`** | `Total`, `Parcial`, `MontoFijo` | — |
| **`EstatusMatricula`** | `Matriculado`, `Admitido` | — |
| **`EstadoPostulacion`** | `Recibida`, `EnVerificacion`, `NoElegible`, `EnEvaluacion`, `Otorgada`, `Rechazada` | `Retirada`, `Renovada` |
| **`EstadoBeca`** | `Otorgada`, `Activa` | `Suspendida`, `Revocada`, `Concluida`, `Renovada`, `Anulada`, `Cancelada` |
| **`EstadoOferta`** | `Vigente`, `Aceptada`, `Rechazada`, `Vencida` | — |
| **`EstadoCuota`** | `Pendiente`, `Pagado`, `FallidoDevuelto` | — |
| **`TipoDestinatario`** | `Becario`, `UniversidadAliada` | — |
| **`TipoDecisionAuditoria`** | `Otorgamiento`, `RechazoNoSeleccion`, `AceptacionOferta`, `RechazoOferta`, `VencimientoAutomatico` | `Suspension`, `Revocacion`, `Renovacion` |
| **`TipoActorAuditoria`** | `CoordinadorDePrograma`, `Postulante`, `SistemaVencimientoAutomatico` | — |

---

## 6. Servicios de Dominio y Contratos de Coordinación

Los **5 Servicios de Dominio** encapsulan reglas puras de negocio que involucran múltiples agregados, manteniendo las entidades libres de dependencias a repositorios:

| Servicio de Dominio | Agregados / Datos coordinados | Responsabilidad e invariante clave | RFs |
| :--- | :--- | :--- | :---: |
| **`ServicioElegibilidadBasica`** | `Postulacion` + `CicloPostulacion` + `ProgramaDeBeca` + `bool tieneBecaActiva` | Evalúa de forma síncrona y determinista universidad/carrera elegible del programa, 100 % de documentos obligatorios, `Promedio >= Ciclo.PromedioMinimo` y `!tieneBecaActiva`, produciendo `ResultadoElegibilidad` con los motivos detallados de rechazo si falla. | `RF-04` |
| **`ServicioConsolidacionYRanking`** | Lista de `Postulacion` (consolidadas en `EnEvaluacion`) + `ProgramaDeBeca` + mapa de `MatriculaReferenciaPeriodo` (`RF-14`) | Ordena descendentemente por `PuntuacionConsolidada`, calcula el costo referencial de cada candidato vía `Programa.Cobertura.CalcularCostoReferencial(...)` y determina la **línea de corte exacta** según la primera restricción alcanzada entre `CupoDisponible` y `PresupuestoDisponibleParaOtorgar`. | `RF-09` |
| **`ServicioOtorgamientoBeca`** | `Postulacion` + `ProgramaDeBeca` + `Beca` (nueva) + `RegistroAuditoria` | **Otorgamiento (`RF-15-HU-1`):** verifica que la postulación esté en `EnEvaluacion` sobre la línea de corte y sin beca activa; ejecuta `Programa.ComprometerRecursos(monto)` (bajo concurrencia); transita `Postulacion → Otorgada`; crea `Beca` (`Otorgada`) + `OfertaOtorgamiento` (`Vigente`) y genera `RegistroAuditoria` (`Otorgamiento`, `CoordinadorDePrograma`).<br>**Rechazo de evaluados no seleccionados (`RF-15-HU-4`):** ejecuta `Postulacion.MarcarRechazadaNoSeleccionada()` (sin impacto presupuestario) y genera su `RegistroAuditoria` (`RechazoNoSeleccion`, `CoordinadorDePrograma`) dentro de la **misma transacción atómica**. | `RF-12`, `RF-15`, `RF-35` |
| **`ServicioFormalizacionYVencimientoBeca`** | `Beca` + `Postulacion` + `ProgramaDeBeca` + `RegistroAuditoria` | Orquesta los tres desenlaces de oferta:<br>• **Aceptación (`RF-16-HU-1`):** revalida no doble beca activa, activa `Beca` (`Otorgada → Activa`) y audita bajo `Postulante`.<br>• **Rechazo (`RF-16-HU-2`):** rechaza oferta, pasa `Postulacion` a `Rechazada`, libera presupuesto y cupo en `ProgramaDeBeca` y audita bajo `Postulante`.<br>• **Vencimiento idempotente (`RF-15-HU-3`, `RF-16-HU-3`):** solo si `Beca.VencerOfertaIdempotente(ahoraUtc)` retorna `true`, pasa `Postulacion` a `Rechazada`, libera recursos exactamente una vez y audita bajo `"Sistema (Vencimiento automático)"`. | `RF-15`, `RF-16`, `RF-35` |
| **`ServicioDesembolsoFinanciero`** | `VerificacionOtp` + `Beca` + `ProgramaDeBeca` | **Confirmación (`RF-20-HU-1`/`HU-2`):** valida y consume `VerificacionOtp`, valida techo individual en `Beca.ConfirmarDesembolso(...)` y techo global en `ProgramaDeBeca.RegistrarDesembolsoConfirmado(monto)` (bajo concurrencia, **sin tocar `PresupuestoComprometido`**).<br>**Fallo/Devolución (`RF-20-HU-3`):** marca `FallidoDevuelto` y, si venía de `Pagado`, invoca `ProgramaDeBeca.RestituirDesembolsoDevuelto(monto)`. | `RF-20` |

---

## 7. Eventos de Dominio y Políticas Transaccionales (Dueño Único por Efecto)

En el Nivel A (sin RabbitMQ ni tareas masivas en segundo plano), se aplica una **regla estricta de dueño único por efecto** para eliminar cualquier riesgo de doble auditoría o doble actualización presupuestaria:
- **Mutaciones atómicas directas (ejecutadas por los Servicios de Dominio de la Sección 6):** todas las actualizaciones sobre `ProgramaDeBeca` (`ComprometerRecursos`, `LiberarRecursosComprometidos`, `RegistrarDesembolsoConfirmado`, `RestituirDesembolsoDevuelto`) y la creación/persistencia de `RegistroAuditoria` (`RF-35-HU-1`) las ejecutan **directamente** los Servicios de Dominio dentro de la misma transacción atómica (si falla auditoría, rollback).
- **Eventos de Dominio con manejadores activos (despacho in-process):** reservados **exclusivamente** para las **2 reacciones desacopladas reales** del sistema *(el cálculo de `PuntuacionConsolidada` al completarse el 100 % de evaluadores ocurre directamente dentro de `Postulacion.RegistrarEvaluacion` donde ya se dispone de `RubricaEvaluacion` en memoria)*:

| Evento de Dominio | Emisor | Manejador único activo (sin solapamiento) | Política transaccional |
| :--- | :--- | :--- | :--- |
| **`PostulacionEnviadaAVerificacion`** | `Postulacion` | Invoca `ServicioElegibilidadBasica` (`RF-04-HU-1`/`HU-2`) para evaluar elegibilidad y marcar `NoElegible` o `ElegibilidadAprobada`. | **Síncrono / Misma transacción** |
| **`BecaOtorgada`** | `Beca` | Envía la notificación de carta de otorgamiento mediante el Puerto de Correo (definido en el DAS). *No crea auditoría ni toca presupuesto (ya ejecutados atómicamente por `ServicioOtorgamientoBeca`).* | **Post-commit / No bloqueante** *(si falla el correo, registra advertencia pero NO revierte)* |

- *Eventos meramente informativos / de observabilidad (sin manejadores mutantes):* `EvaluacionEnviada`, `BecaActivada`, `OfertaRechazadaYLiberada`, `OfertaVencidaYLiberada`, `DesembolsoConfirmado` y `DesembolsoDevuelto` pueden registrarse para trazabilidad técnica/logs, pero **tienen prohibido** recalcular consolidaciones o duplicar auditorías de `RF-35` y mutaciones presupuestarias ya ejecutadas directamente por las raíces y Servicios de Dominio.

---

## 8. Máquina de Estados del Dominio

```mermaid
stateDiagram-v2
    direction LR
    [*] --> Recibida : RF-01-HU-1
    Recibida --> EnVerificacion : RF-03-HU-2 (100% docs)
    EnVerificacion --> NoElegible : RF-04-HU-2 (Terminal)
    EnVerificacion --> EnEvaluacion : RF-06-HU-2 (2+ evaluadores)
    EnEvaluacion --> Rechazada : RF-15-HU-4 (Terminal)
    EnEvaluacion --> Otorgada : RF-15-HU-1 (Oferta Vigente + Beca Otorgada)
    Otorgada --> Rechazada : RF-16-HU-2 / HU-3 (Rechazo o Vencimiento)
```

- **Ciclo paralelo de `Beca` y `OfertaOtorgamiento` (al llegar a `Otorgada`):**
  - `RF-15-HU-1`: `Beca = Otorgada`, `Oferta = Vigente` *(ocupa presupuesto y cupo)*.
  - `RF-16-HU-1` *(Aceptar)*: `Beca: Otorgada → Activa`, `Oferta: Vigente → Aceptada`, `Postulacion` permanece en `Otorgada` *(mantiene presupuesto y cupo)*.
  - `RF-16-HU-2` *(Rechazar)*: `Oferta: Vigente → Rechazada`, `Postulacion: Otorgada → Rechazada`, `Beca` queda cerrada sin activar *(libera presupuesto y cupo)*.
  - `RF-15-HU-3` / `RF-16-HU-3` *(Vencer)*: `Oferta: Vigente → Vencida`, `Postulacion: Otorgada → Rechazada`, `Beca` queda cerrada sin activar *(libera presupuesto y cupo de forma idempotente)*.
- **Ciclo de `CuotaDesembolso` (solo sobre `Beca.Estado == Activa`):**
  - `Pendiente → Pagado` (`RF-20-HU-1`/`HU-2`, con OTP y doble tope; inmutable ante edición).
  - `Pendiente | Pagado → FallidoDevuelto` (`RF-20-HU-3`, motivo obligatorio; restituye saldo si venía de `Pagado`).
  - `FallidoDevuelto → Pendiente` (`RF-20-HU-4`, nota obligatoria; habilita nueva confirmación con OTP).

---

## 9. Contratos de Repositorio y Matriz de Pruebas Unitarias

### 9.1 Contratos de Repositorio del Dominio (Interfaces en `Ascenso.Domain.Repositories`)
Cada raíz de agregado cuenta con su interfaz de repositorio pura (implementada en `Ascenso.Infrastructure` con PostgreSQL):
- `IProgramaDeBecaRepository` (incluye verificación de unicidad de nombre por periodo y lectura con control de concurrencia).
- `ICicloPostulacionRepository` (unicidad `(ProgramaId, PeriodoId)`).
- `IComiteEvaluadorRepository` y `IRubricaEvaluacionRepository` (1 por `ProgramaId`).
- `IPostulacionRepository` (unicidad `(PostulanteId, CicloId)`, consultas por evaluador asignado y listado consolidado para ranking).
- `IBecaRepository` (verificación `ExisteBecaActivaEnPeriodoAsync(estudianteId, periodoId)` y consulta de ofertas vencidas pendientes de cierre).
- `IRegistroAuditoriaRepository` (**únicamente `AddAsync` y `GetByPostulacionAsync`** — sin métodos `Update` ni `Delete`).
- `IVerificacionOtpRepository` (último OTP activo por cuota y usuario).
- `ICatalogosSemillaRepository` (solo lectura sobre `RF-13`, `RF-14`, `RF-37`, `RF-38`).

### 9.2 Matriz de Pruebas Unitarias Obligatorias por Agregado (Entregable Nivel A)
Todas las pruebas se ejecutan en **C# (`Ascenso.Domain.Tests`)** usando ***test doubles*** para puertos externos y reloj `IClock` determinista:

| Agregado / Servicio | Invariantes obligatorias a probar unitariamente | Tipo de prueba |
| :--- | :--- | :--- |
| **`ProgramaDeBeca`** | Creación válida/inválida; no bajar presupuesto bajo comprometido ni cupo bajo ocupado; bloqueo de equidad con convocatoria abierta; invariante completo `Desembolsado <= Comprometido <= Total` en `RegistrarDesembolsoConfirmado` (sin doble descuento); cálculo de `CoberturaBeca` con precedencia en `Total`. | Unitaria + **Integración Concurrencia (`RF-12-HU-3`)** |
| **`CicloPostulacion`** | Orden estricto de las 4 fechas dentro de `[periodo.FechaInicio, periodo.FechaFin]`; promedio `(0, 20]`; bloqueo fuera de ventana; bloqueo de edición tras apertura. | Unitaria (`IClock` fake) |
| **`ComiteEvaluador`** | Solo rol `Evaluador`; prohibido comité vacío; `AgregarMiembro` bloqueado tras inicio; exigencia `>= 2` para asignar; bloqueo de remoción tras inicio o sin reasignación atómica. | Unitaria |
| **`RubricaEvaluacion`** | Suma estricta `== 100 %`; rechazo de peso `<= 0` o rúbrica vacía; fórmula exacta normalizada `0–100` (2 decimales) con rangos heterogéneos; inmutabilidad total tras inicio de evaluación. | Unitaria |
| **`Postulacion` + `ServicioElegibilidadBasica`** | 7 campos mínimos; postulaciones paralelas y bloqueo por beca activa; carga `PDF`/`JPG`/`PNG <= 5 MB` solo en `Recibida`; 100 % documentos para `EnVerificacion`; marcado automático `NoElegible` con motivo; doble evaluación distinta; puntaje `0` válido en rango; consolidación automática y `VersionConcurrencia` ante evaluadores simultáneos. | Unitaria + Concurrencia `RF-08` |
| **`ServicioConsolidacionYRanking`** | Orden descendente; corte por cupo vs. corte anticipado por presupuesto disponible para otorgar; disponibilidad cero; precedencia en cobertura `Total`. | Unitaria |
| **`Beca` + `ServicioOtorgamientoBeca` + `ServicioFormalizacionYVencimientoBeca`** | Emisión copiando `UniversidadId`; aceptación pasando a `Activa` y bloqueo por segunda beca activa paralela; rechazo liberando recursos; vencimiento determinista e **idempotencia bajo `VersionConcurrencia`** (carrera aceptar vs. vencer); programación única sin meses duplicados (`1..DuracionMeses`); modificación validando `Cuotas.Sum <= MontoTotalAprobado` incluyendo `FallidoDevuelto`. | Unitaria (`IClock` fake) + Concurrencia `RF-16` |
| **`VerificacionOtp` + `ServicioDesembolsoFinanciero`** | OTP válido, inválido, expirado, reutilizado e **invalidación de OTP previo** al generar uno nuevo; `monto == cuota.Monto` y `UniversidadDestinatariaId`; doble tope (global + individual); restitución por devolución sin tocar lo comprometido; resolución devolviendo a `Pendiente` sin contabilizar pago. | Unitaria + **Integración Concurrencia (`RF-20-HU-2`)** |
| **`RegistroAuditoria`** | Creación con todos los campos obligatorios; rechazo de justificación vacía; soporte a los 3 tipos de actor (`Coordinador`, `Postulante`, `Sistema`); inmutabilidad (ausencia de mutación/borrado). | Unitaria + Integración rollback |
