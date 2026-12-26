# Especificación de Requisitos de Software (ERS / SRS)
## ASCENSO — Plataforma de Becas y Ayudas Estudiantiles

| Campo | Valor |
| :--- | :--- |
| **Institución** | Universidad Católica Andrés Bello (UCAB) — Escuela de Ingeniería Informática |
| **Materia / Profesor** | Desarrollo de Software — Prof. Bismarck Ponce |
| **Versión del Documento** | 1.0 |
| **Fecha de Emisión** | 06/12/2026 |
| **Fecha Objetivo de Entrega** | 07/01/2027 |
| **Alcance Oficial** | Nivel A — Equipos de 2 integrantes (15 RF / 50 HU / 186 pts Fibonacci) |
| **Autores / Equipo** | González, Ramsés; Mora, Jesús |
| **Estado** | Versión 1.0 — Congelada y lista para Diseño (DDD / DAS) y OpenSpec |

---

## Histórico de Revisiones

| Fecha | Versión | Descripción | Autor(es) |
| :--- | :---: | :--- | :--- |
| 03/12/2026 | 0.1 | Consolidación y auditoría de las 50 Historias de Usuario del Nivel A (0 ciclos, 0 macros residuales). | Equipo ASCENSO |
| 06/12/2026 | 1.0 | Redacción formal del ERS v1.0 bajo Cascada Iterativa con Reducción de Riesgos, ISO/IEC 25010:2023 y parámetros cerrados de dominio. | González, Ramsés; Mora, Jesús |

---

## Tabla de Contenidos
1. [Introducción, Alcance y Exclusiones](#1-introducción-alcance-y-exclusiones)
2. [Marco de Trabajo (Cascada Iterativa con Reducción de Riesgos)](#2-marco-de-trabajo-cascada-iterativa-con-reducción-de-riesgos)
3. [Actores, Roles Precargados y Lenguaje Ubicuo](#3-actores-roles-precargados-y-lenguaje-ubicuo)
4. [Reglas de Negocio Transversales y Máquina de Estados](#4-reglas-de-negocio-transversales-y-máquina-de-estados)
5. [Especificación Funcional por Etapa del Flujo de Negocio (HU)](#5-especificación-funcional-por-etapa-del-flujo-de-negocio-hu)
6. [Requisitos Suplementarios (ISO/IEC 25010:2023)](#6-requisitos-suplementarios-isoiec-250102023)
7. [Interfaces Externas, Restricciones del Cliente y Parámetros de Dominio](#7-interfaces-externas-restricciones-del-cliente-y-parámetros-de-dominio)
8. [Anexos y Puente hacia Diseño (DDD / DAS) y OpenSpec](#8-anexos-y-puente-hacia-diseño-ddd--das-y-openspec)

---

## 1. Introducción, Alcance y Exclusiones

### 1.1 Propósito del Documento
Esta Especificación de Requisitos de Software (ERS / SRS) formaliza el **qué** debe cumplir la plataforma **ASCENSO** (Fundación Ascenso) dentro del alcance oficial del **Nivel A** para equipos de 2 integrantes. El documento consolida el acuerdo de alcance, el marco de trabajo adoptado, las reglas de negocio transversales, la máquina de estados, la trazabilidad integral de las **50 Historias de Usuario** consolidadas y los **20 Requisitos Suplementarios** estructurados bajo **ISO/IEC 25010:2023** (9 características de calidad en total: *Adecuación Funcional* cubierta por las 50 HU de la Sección 5 y las **8 características no funcionales** restantes detalladas en la Sección 6).

Asimismo, delimita explícitamente su frontera frente al **Documento de Arquitectura de Software (DAS)** —donde residirán los detalles de diseño técnico, capas Clean/Hexagonal, firmas de Puertos y Adaptadores en C# y estrategia de bloqueo en PostgreSQL— y actúa como fuente directa de verdad para el **Modelo de Dominio (DDD)** y las **15 especificaciones formales de OpenSpec**.

### 1.2 Alcance Oficial Incluido
- **Cliente simulado:** Fundación Ascenso (administra 12 programas activos, más de 800 becarios en 6 universidades aliadas y un equipo operativo de 9 personas que actualmente trabaja con hojas de cálculo y correo electrónico).
- **Documento base de negocio:** `Contexto_proyecto/PRD_ASCENSO_UCAB_DesarrolloSoftware.docx`.
- **Acuerdo de alcance vigente:** `Contexto_proyecto/ASCENSO_Alcance_Minimo_Equipos_Reducidos_UCAB.docx` (**Nivel A — Equipos de 2 integrantes**, equivalente al 100 % de lo evaluado).
- **Recorrido de punta a punta cubierto:** *Configuración de programa y saldos → Publicación de convocatoria → Postulación y carga de documentos en Firebase → Verificación automática de elegibilidad → Conformación de comité, rúbrica, doble evaluación y ranking → Emisión de carta de otorgamiento y aceptación/rechazo/vencimiento → Programación de calendario mensual y confirmación de desembolsos con OTP → Auditoría inmutable de decisiones.*
- **Resumen cuantitativo:** **15 Requerimientos Funcionales** | **50 Historias de Usuario** | **186 puntos de esfuerzo (escala Fibonacci)** | **100 % prioridad MoSCoW "Debe tener"**.

### 1.3 Exclusiones Explícitas y Recortes del Alcance
| Categoría | Elementos excluidos / recortados | Motivo / Referencia |
| :--- | :--- | :--- |
| **Fuera de alcance del proyecto completo** | Procesamiento bancario en línea (los desembolsos solo se registran); portal de autoservicio para donantes; integración automática en tiempo real con sistemas académicos universitarios; aplicación móvil nativa. | PRD oficial (Sección *Fuera de alcance*). |
| **Requerimientos excluidos del Nivel A (25 RF)** | Catálogos y reportes (`RF-05`, `RF-13`, `RF-14`, `RF-18`, `RF-23`, `RF-26`, `RF-27`, `RF-30` a `RF-34`, `RF-36`, `RF-38`, `RF-39`, `RF-40`) y módulos exclusivos del Nivel B (`RF-10`, `RF-17`, `RF-21`, `RF-22`, `RF-24`, `RF-25`, `RF-28`, `RF-29`, `RF-37` CRUD). | Acuerdo de Alcance Mínimo (Nivel A). |
| **Recortes funcionales dentro de los 15 RF** | Aportes separados por donante y condiciones de renovación (`RF-11`); renovaciones pendientes (`RF-12`); criterios adicionales múltiples (`RF-02`); acumulación de becas (`RF-01`); rechazo individual de documento con recarga posterior (`RF-03`); anulación manual de elegibilidad (`RF-04`); excepciones y conflicto de interés (`RF-06`); visibilidad entre evaluadores (`RF-08`); marca de diferencias grandes (`RF-09`); lista de espera (`RF-15`/`RF-16`); calendarios no mensuales (`RF-19`); estados `Retirada`, `Renovada`, `Suspendida`, `Revocada`, `Concluida`. | Acuerdo de Alcance Mínimo (Tabla *Profundidad por requerimiento*). |
| **Exenciones técnicas del Nivel A** | Verificación en dos pasos (2FA) al iniciar sesión; actualizaciones en tiempo real entre usuarios (ej. SignalR); procesamiento en segundo plano de tareas masivas. | Acuerdo de Alcance Mínimo (Tabla *Restricciones técnicas*). |

### 1.4 Requerimientos Reemplazados por Datos Semilla (`Seed Data`)
En sustitución de las pantallas CRUD excluidas, la base de datos PostgreSQL se inicializa mediante un **script reproducible de datos semilla** con los siguientes mínimos obligatorios para soportar doble evaluación, postulaciones paralelas, pruebas de concurrencia y la demostración E2E:

| RF Excluido | Entidad / Datos Semilla | Mínimos requeridos para pruebas y demo E2E |
| :--- | :--- | :--- |
| **`RF-13`** | Lista de donantes / patrocinadores | Al menos 3 donantes precargados disponibles para vincular uno o varios a cada programa (`RF-11-HU-1`). |
| **`RF-14`** | Universidades aliadas y carreras elegibles | Al menos 3 universidades aliadas con sus carreras elegibles y **matrícula de referencia por periodo académico completo en USD ($)**, necesaria para calcular costos referenciales en `RF-09-HU-2`, `RF-11-HU-1` y `RF-15-HU-1`. |
| **`RF-37`** | Usuarios internos y externos con rol precargado | **2+ Coordinadores de programa** (soporte a concurrencia en `RF-12-HU-3`); **2+ Administradores financieros** (soporte a concurrencia en `RF-20-HU-2`); **2+ Evaluadores distintos** (soporte a doble evaluación en `RF-06-HU-2`); **1 miembro de Dirección de la Fundación** (`RF-35-HU-2`/`HU-3`); **2+ Postulantes** (soporte a postulaciones paralelas, ranking y aislamiento de confidencialidad). |
| **`RF-38`** | Periodo académico actual | 1 periodo académico vigente activo al cual se asocian programas, ciclos, postulaciones, becas y desembolsos. |

---

## 2. Marco de Trabajo (Cascada Iterativa con Reducción de Riesgos)

### 2.1 Justificación del Enfoque
Dado el horizonte acotado de ejecución posterior a la emisión del Acuerdo de Alcance Mínimo (**1 de diciembre de 2026 → 7 de enero de 2027**, ~5 semanas calendario), un equipo reducido de **2 integrantes** y un conjunto de requerimientos ya cerrado y auditado (**Nivel A — 15 RF / 50 HU sin dependencias circulares**), se descarta un marco de Sprints ceremoniales (Scrum clásico) y se adopta un modelo de **Cascada Iterativa con Reducción de Riesgos**.

Este modelo híbrido concentra la mitigación temprana de riesgos durante **Inicio y Análisis** (validación de alcance, auditoría cruzada de las 50 HU, cierre de contabilidad sin doble descuento y parámetros de dominio) para luego ejecutar **Diseño, Especificación OpenSpec e Implementación** de forma lineal, ordenada y libre de sobrecarga administrativa, preservando **retrocesos controlados** a la fase previa si emerge cualquier inconsistencia de dominio, falla en pruebas de concurrencia o error de integración entre backend C# y frontend Next.js.

En sintonía con el enfoque práctico de la materia, la etapa de implementación se organiza en tres bloques consecutivos (**`4–5A`**, **`4–5B`** y **`4–5C`**) que entregan **incrementos funcionales verificables** —compilando en C#, con sus especificaciones OpenSpec validadas, pruebas unitarias en verde y flujos navegables en Next.js al cierre de cada bloque— evitando dejar la integración para el final.

### 2.2 Esquema del Ciclo de Vida de Desarrollo (CVDS)
```mermaid
flowchart LR
    F1["1. Inicio y Mitigación
de Riesgos
(Alcance Nivel A)"] --> F2["2. Análisis
(50 HU + ERS)"]
    F2 --> F3["3. Diseño
(DDD + DAS + API + BD)"]
    F3 --> F4["4. Especificación IA
(OpenSpec 15 RF)"]
    F4 --> F5["5. Implementación
y Pruebas
(C# + Next.js + TDD)"]
    F5 --> F6["6. Validación y
Demo E2E"]

    F2 -. "Ajuste de alcance/riesgo" .-> F1
    F3 -. "Refinamiento de requisitos" .-> F2
    F5 -. "Corrección técnica/interfaz" .-> F3
    F6 -. "Ajuste de integración" .-> F5
```

### 2.3 Fases, Actividades, Retrocesos y Entregables
| Etapa | Tipo | Actividades principales | Criterio de retroceso (iteración) | Entregable(s) clave |
| :--- | :--- | :--- | :--- | :--- |
| **1. Inicio** | Iterativa (reducción de riesgos) | Confirmar Nivel A y stack (C# + Next.js) ante el profesor; identificar riesgos críticos (concurrencia, doble descuento, plazo). | Riesgo de alcance o restricción técnica no resuelta. | Confirmación Nivel A y Contexto Maestro. |
| **2. Análisis** | Iterativa con retroceso | Redactar, auditar y consolidar las 50 HU en un catálogo único; formalizar el ERS con RNF ISO/IEC 25010 y parámetros cerrados. | Inconsistencia entre HU o hueco frente al Acuerdo Nivel A. | **Catálogo Consolidado (50 HU)** + **ERS v1.0**. |
| **3. Diseño** | Lineal con retroceso controlado | Definir Modelo de Dominio (DDD), DAS (Clean/Hexagonal, Puertos/Adaptadores y concurrencia PostgreSQL), esquema BD + *seeds*, wireframes rápidos y Contrato API. | Ambigüedad funcional descubierta al modelar agregados o endpoints. | **Modelo de Dominio (DDD)** + **DAS** + Contrato API + Esquema BD/Seeds. |
| **4. Especificación IA** | Lineal por RF | Configurar Kit de IA del repositorio (reglas, agentes y skills de ASCENSO) y redactar los 15 cambios OpenSpec (`proposal`, `specs`, `design`, `tasks`). | Desajuste de contrato respecto a DDD/DAS. | **Kit de IA** + **15 cambios OpenSpec**. |
| **5. Implementación y Pruebas** | Lineal con retroceso controlado | Implementar solución C# (.NET Core), adaptadores externos (Firebase, Correo, OTP), capa web React/Next.js, pruebas unitarias con *test doubles* y prueba real de concurrencia. | Fallo en pruebas unitarias, concurrencia o integración API. | Código fuente + **Pruebas Unitarias** + **Prueba de Concurrencia**. |
| **6. Validación y Demo E2E** | Cierre iterativo | Ejecutar el guion completo de punta a punta (convocatoria → desembolso → auditoría), corregir defectos y preparar entrega final. | Error en recorrido E2E o incumplimiento de criterio Gherkin. | Sistema operativo + **Guion de Demostración E2E**. |

### 2.4 Cronograma General (01/12/2026 → 07/01/2027)
| Etapa / Hito | Fecha Inicio | Fecha Fin | Responsables | Entregable verificable |
| :--- | :---: | :---: | :--- | :--- |
| **1–2. Inicio y Análisis (50 HU consolidadas + ERS v1.0)** | 01/12/2026 | 06/12/2026 | Ambos integrantes | Confirmación Nivel A + Catálogo 50 HU + ERS v1.0 cerrados. |
| **3. Diseño (DDD + DAS + BD/Seeds + Contrato API + Wireframes)** | 07/12/2026 | 12/12/2026 | Ambos integrantes | Modelo DDD, DAS, esquema PostgreSQL + *seeds*, Contrato API. |
| **4–5A. Kit IA + OpenSpec + Núcleo y Etapas 1–2** | 13/12/2026 | 19/12/2026 | Ambos (base compartida + módulos) | Solución C#/Next.js base + `RF-11`, `RF-12`, `RF-02`, `RF-01`, `RF-03` (Firebase), `RF-04`. |
| **4–5B. OpenSpec + Implementación Etapas 3–4** | 20/12/2026 | 27/12/2026 | Ambos en paralelo por RF | `RF-06`, `RF-07`, `RF-08`, `RF-09`, `RF-15` (Correo), `RF-16`, `RF-35`. |
| **4–5C. OpenSpec + Implementación Etapa 5 y Concurrencia** | 28/12/2026 | 03/01/2027 | Ambos en paralelo | `RF-19`, `RF-20` (OTP) + pruebas unitarias completas + prueba de concurrencia (`RF-12`/`RF-20`). |
| **6. Integración, Pruebas E2E y Entrega Final** | 04/01/2027 | 07/01/2027 | Ambos integrantes | Ensayo completo del guion E2E, ajustes finales y entrega. |

---

## 3. Actores, Roles Precargados y Lenguaje Ubicuo

### 3.1 Matriz de Actores y Permisos de Alto Nivel
| Actor / Rol | Tipo | Responsabilidades principales (RFs) | Restricciones de acceso clave |
| :--- | :--- | :--- | :--- |
| **Postulante** | Externo (semilla `RF-37`) | Consultar convocatorias (`RF-02`), registrar perfil/postulación (`RF-01`), cargar/reemplazar documentos en `"Recibida"` (`RF-03`), consultar elegibilidad/motivo (`RF-04`), consultar carta (`RF-15`) y aceptar o rechazar oferta (`RF-16`). | Solo accede a sus propios expedientes; prohibido ver presupuestos/cupos internos (`RF-11`/`RF-12`), ranking (`RF-09`), auditoría (`RF-35`) o perfiles de otros postulantes. |
| **Becario/a** | Externo (Postulante con beca `"Activa"`) | Consultar su calendario mensual de desembolsos (`RF-19-HU-2`) y su carta de otorgamiento (`RF-15-HU-2`). | Solo lectura sobre su propia beca; no puede postular a nuevas becas mientras mantenga beca `"Activa"` en el periodo actual (`RF-01-HU-2`); sin acceso a saldos internos ni auditoría. |
| **Coordinador de programa** | Interno (semilla `RF-37`) | Configurar/modificar programas (`RF-11`), consultar/validar presupuesto y cupos (`RF-12`), publicar/modificar convocatorias (`RF-02`), conformar comités y asignar doble evaluación (`RF-06`), gestionar rúbricas (`RF-07`), consultar ranking (`RF-09`), emitir cartas/rechazos y procesar vencimientos (`RF-15`, `RF-16-HU-3`), consultar auditoría (`RF-35`). | No puede calificar expedientes como evaluador (`RF-08`), no registra ni confirma desembolsos (`RF-19`/`RF-20`), ni puede editar o eliminar registros de auditoría (`RF-35-HU-3`). |
| **Miembro del comité evaluador** | Interno / Externo (semilla `RF-37`) | Visualizar expedientes y documentos asignados en Firebase (`RF-08-HU-1`) y registrar puntuaciones y comentarios definitivos (`RF-08-HU-2`/`HU-3`). | Solo accede a postulaciones explícitamente asignadas a él y únicamente mientras el periodo de evaluación esté abierto; sin acceso a programas, ranking, desembolsos ni auditoría. |
| **Administrador financiero** | Interno (semilla `RF-37`) | Consultar programas y saldos (`RF-11-HU-2`, `RF-12-HU-1`), programar/consultar/modificar calendarios mensuales (`RF-19`) y registrar/confirmar desembolsos con OTP o gestionar fallidos/devueltos (`RF-20`). | Prohibido acceder a datos socioeconómicos confidenciales (`RF-01-HU-3`), modificar programas/rúbricas/comités o alterar registros de auditoría (`RF-35-HU-3`). |
| **Dirección de la Fundación** | Interno (semilla `RF-37`) | Supervisar y consultar el historial cronológico inmutable de decisiones (`RF-35-HU-2`, `RF-35-HU-3`). | Consulta de solo lectura sobre auditoría; prohibido editar o borrar registros históricos (`RF-35-HU-3`). |
| **`"Sistema (Vencimiento automático)"`** | Actor de sistema (determinista) | Ejecutar el cierre determinista e idempotente de ofertas vencidas (`RF-15-HU-3`, `RF-16-HU-3`) registrando el evento de auditoría con justificación estándar (`RF-35-HU-1`). | No opera mediante tareas en segundo plano; se dispara de forma determinista contra el reloj oficial al consultar/cerrar vencidas o ante intentos tardíos. |

### 3.2 Glosario de Negocio (Lenguaje Ubicuo para DDD y OpenSpec)
| Término de Dominio | Definición precisa | Concepto DDD sugerido |
| :--- | :--- | :--- |
| **Programa de beca (Fondo)** | Fondo de financiamiento configurado para el periodo actual con presupuesto total, tipo de cobertura (`total`, `parcial`, `monto fijo`), cupo de becarios, universidades/carreras elegibles y duración en meses. | Agregado raíz (`ProgramaDeBeca`) |
| **Presupuesto disponible para otorgar** | Fondos aún no comprometidos disponibles para nuevas ofertas: `PresupuestoTotal - PresupuestoComprometido`. | Propiedad calculada / *Value Object* (`Monto`) |
| **Saldo pendiente por desembolsar** | Fondos del programa aún no pagados efectivamente: `PresupuestoTotal - PresupuestoDesembolsado`. | Propiedad calculada / *Value Object* (`Monto`) |
| **Ciclo de postulación (Convocatoria)** | Ventana única por programa y periodo con 4 marcas temporales estrictas (`apertura < cierre postulación < inicio evaluación < cierre evaluación`), documentos obligatorios, cupo y promedio mínimo (0–20). | Agregado / Entidad (`CicloPostulacion` + VO `VentanaTemporal`) |
| **Postulación** | Solicitud formal de un Postulante a un Ciclo de postulación concreto, junto con sus datos académicos/socioeconómicos, documentos y estado del flujo. | Agregado raíz (`Postulacion`) |
| **Documento de soporte** | Archivo (`PDF`/`JPG`/`PNG`, máx. 5 MB) cargado por el postulante en Firebase Storage y vinculado a un tipo de documento obligatorio del ciclo. | Entidad (`DocumentoSoporte`) |
| **Comité evaluador** | Conjunto oficial de usuarios con rol `Evaluador` vinculados a un Programa de beca para realizar doble evaluación independiente. | Entidad / Agregado (`ComiteEvaluador`) |
| **Rúbrica de evaluación** | Conjunto de criterios ponderados cuya suma de pesos es estrictamente 100 %, inmutable tras el inicio de la evaluación. | Agregado (`RubricaEvaluacion` + `CriterioRubrica`) |
| **Evaluación** | Calificación completa e inmutable (puntaje en rango y comentario por cada criterio) emitida por un evaluador asignado sobre una postulación. | Agregado / Entidad (`Evaluacion`) |
| **Ranking consolidado** | Listado descendente de postulantes elegibles con puntuación consolidada (promedio ponderado), dividido por una línea de corte según cupo disponible y presupuesto disponible para otorgar. | Servicio de Dominio (`RankingService`) |
| **Oferta / Carta de otorgamiento** | Registro estructurado e inmutable emitido para un postulante sobre la línea de corte con monto total aprobado, duración en meses, condiciones de permanencia y fecha límite de aceptación. | Entidad (`OfertaOtorgamiento` / `CartaOtorgamiento`) |
| **Beca** | Beneficio adjudicado a un estudiante tras emitirse su carta (`Otorgada`) y formalizado al aceptarla (`Activa`). | Agregado raíz (`Beca`) |
| **Calendario mensual de desembolsos** | Plan de cuotas mensuales con fecha prevista y monto (`> 0`) sobre una beca `"Activa"`, cuya sumatoria no excede el monto aprobado en la oferta. | Entidad dentro de `Beca` / Agregado (`CalendarioDesembolsos`) |
| **Desembolso** | Registro auditable de un pago externo (a becario o a universidad aliada) confirmado mediante OTP (`Pagado`), o marcado como `Fallido/Devuelto` y posteriormente resuelto a `Pendiente`. | Entidad (`Desembolso`) |
| **Registro de auditoría** | Evento inmutable (*append-only*) que documenta qué transición ocurrió, quién la ejecutó, cuándo (reloj oficial) y por qué (justificación). | Agregado / Entidad (`RegistroAuditoria`) |

---

## 4. Reglas de Negocio Transversales y Máquina de Estados

### 4.1 Reglas de Negocio Transversales (Invariantes)
- **`RNT-01` — Progresión Estricta de Etapas:** Ninguna postulación puede saltarse etapas del flujo oficial (por ejemplo, no puede pasar de `Recibida` a `Otorgada` sin completar documentos, aprobar elegibilidad y pasar por evaluación).
- **`RNT-02` — Modelo Contable de Dos Saldos sin Doble Descuento (`RF-11`, `RF-12`, `RF-09`, `RF-15`, `RF-16`, `RF-20`):**
  - Todo `ProgramaDeBeca` preserva siempre el invariante:
    `PresupuestoDesembolsado <= PresupuestoComprometido <= PresupuestoTotal`
  - **Presupuesto disponible para otorgar** = `PresupuestoTotal - PresupuestoComprometido` (reservado al otorgar en `RF-15`, liberado al rechazar/vencer en `RF-16`, consumido por el ranking en `RF-09-HU-2` y validaciones en `RF-12`).
  - **Saldo pendiente por desembolsar** = `PresupuestoTotal - PresupuestoDesembolsado` (actualizado exclusivamente al confirmar en `RF-20-HU-1`/`HU-2` o al restituir devoluciones en `RF-20-HU-3`, **sin volver a descontar** ni alterar `Presupuesto disponible para otorgar`).
  - **Doble tope simultáneo al confirmar desembolsos (`RF-20-HU-2`):** deben cumplirse simultáneamente el techo global del programa (`PresupuestoDesembolsado + monto <= PresupuestoTotal`) y el techo individual de la beca (`DesembolsadoDelBecario + monto <= MontoOfertaAprobado`).
- **`RNT-03` — Inmutabilidad de Equidad (`RF-11-HU-3`, `RF-02-HU-4`, `RF-07-HU-3`):** Con un ciclo de postulación abierto o con postulaciones registradas, quedan bloqueados `tipo de cobertura` (y su parámetro), `duración` y `universidades/carreras elegibles` del programa; al abrirse la convocatoria no se edita el ciclo; y al iniciarse la evaluación quedan bloqueados comité, asignaciones y rúbrica.
- **`RNT-04` — Postulaciones Paralelas y Prohibición de Doble Beca Activa (`RF-01-HU-1`/`HU-2`, `RF-04-HU-1`, `RF-15-HU-1`, `RF-16-HU-1`):** Un estudiante solo puede postular una vez por ciclo de un mismo programa, pero sí en paralelo a programas distintos. Ningún estudiante puede tener dos becas en estado `"Activa"` en el mismo periodo académico. Al aceptar y activar una beca (`RF-16-HU-1`), **no** se cancelan en cascada ofertas paralelas en otros programas; la segunda oferta queda bloqueada para activación y libera recursos por rechazo manual o vencimiento.
- **`RNT-05` — Consistencia Atómica bajo Concurrencia (`RF-12-HU-3`, `RF-20-HU-2`, `RF-16-HU-1`):** Toda reserva de presupuesto/cupo al otorgar, activación de beca con verificación de no doble beca activa y confirmación de desembolso se ejecuta de forma atómica y serializada bajo contención, impidiendo saldos negativos o excesos de cupo.
- **`RNT-06` — Ejecución Síncrona / Determinista e Idempotencia (`RF-04-HU-1`, `RF-15-HU-3`, `RF-16-HU-3`):** Al no exigirse tareas en segundo plano en Nivel A, la elegibilidad se evalúa de forma síncrona al entrar en `"En verificación"`, el vencimiento de ofertas se evalúa de forma determinista contra el reloj oficial del servidor y la liberación de recursos por vencimiento es estrictamente **idempotente** (se aplica exactamente una vez).
- **`RNT-07` — Auditoría Atómica *Append-Only* y Actores Válidos (`RF-35`):** Todo cambio de estado de otorgamiento, rechazo, aceptación, rechazo de oferta o vencimiento automático persiste su evento de auditoría dentro de la **misma transacción atómica** (si falla la auditoría, se revierte la operación principal). Los registros son inmutables (sin edición ni eliminación por ningún rol) y admiten como actores a `Coordinador de programa`, `Postulante` y `"Sistema (Vencimiento automático)"`.
- **`RNT-08` — Confidencialidad Socioeconómica (`RF-01-HU-3`, `RF-08-HU-1`):** El ingreso familiar declarado y la composición familiar solo son visibles para el Postulante titular, el Coordinador de programa y los Evaluadores explícitamente asignados a esa postulación.

### 4.2 Máquina de Estados Oficial (Nivel A)

#### A. Entidad `Postulación` (transiciones explícitas permitidas)
| Estado Origen | Estado Destino | Disparador (RF / HU) | Condición / Nota |
| :--- | :--- | :--- | :--- |
| *(Creación)* | `Recibida` | `RF-01-HU-1` | Registro válido dentro de ventana abierta del ciclo (`RF-02-HU-3`) y sin beca `"Activa"` (`RF-01-HU-2`). |
| `Recibida` | `En verificación` | `RF-03-HU-2` | Solo al completar el 100 % de los documentos obligatorios en Firebase; dispara automáticamente `RF-04-HU-1`. |
| `En verificación` | `No elegible` | `RF-04-HU-2` | **Terminal.** Al incumplir cualquier criterio básico de elegibilidad (registra motivo visible al postulante). |
| `En verificación` | `En evaluación` | `RF-06-HU-2` | Solo si aprobó `RF-04-HU-1` y fue asignada al menos a 2 evaluadores distintos del comité oficial. |
| `En evaluación` | `Otorgada` | `RF-15-HU-1` | Con puntuación consolidada sobre línea de corte (`RF-09-HU-2`), presupuesto/cupo validados (`RF-12-HU-2`/`HU-3`) y justificación (`RF-35-HU-1`). |
| `En evaluación` | `Rechazada` | `RF-15-HU-4` | **Terminal.** Postulación evaluada no seleccionada (por corte o decisión justificada en `RF-35-HU-1`). |
| `Otorgada` | `Rechazada` | `RF-16-HU-2` / `RF-16-HU-3` | **Terminal.** Por rechazo formal del postulante o vencimiento automático; libera cupo y presupuesto comprometido. |

- *Nota sobre `RF-16-HU-1`:* Al aceptar formalmente la oferta vigente, la `Postulación` permanece en `Otorgada` y la `Beca` transita de `Otorgada → Activa`.
- **Estados PROHIBIDOS en `Postulación` (Nivel A):** `Retirada`, `Renovada`.

#### B. Entidades `Beca` y `OfertaOtorgamiento`
| Entidad | Estados permitidos | Transiciones válidas | Regla de impacto en saldos / cupos |
| :--- | :--- | :--- | :--- |
| **`Beca`** (`EstadoBeca`) | `Otorgada`, `Activa` | `Otorgada → Activa` (`RF-16-HU-1`) | Solo se contabilizan en `PresupuestoComprometido` y `CupoOcupado` las becas en `Activa` y las becas en `Otorgada` cuya oferta asociada esté `Vigente`. |
| **`OfertaOtorgamiento`** (`EstadoOferta`) | `Vigente`, `Aceptada`, `Rechazada`, `Vencida` | `Vigente → Aceptada` (`RF-16-HU-1`); `Vigente → Rechazada` (`RF-16-HU-2`); `Vigente → Vencida` (`RF-15-HU-3`/`RF-16-HU-3`) | Toda beca cuya oferta pase a `Rechazada` o `Vencida` queda cerrada sin activar y **excluida** de `PresupuestoComprometido` y `CupoOcupado` (liberación idempotente). |

- **Estados PROHIBIDOS en `EstadoBeca` (Nivel A):** `Suspendida`, `Revocada`, `Concluida`, `Renovada` *(y no inventar enums `Anulada` o `Cancelada` en `EstadoBeca`)*.

---

## 5. Especificación Funcional por Etapa del Flujo de Negocio (HU)

### 5.1 Matriz Maestra de Trazabilidad (`Etapa ↔ RF ↔ HU ↔ OpenSpec`)
La siguiente matriz consolida las **50 Historias de Usuario** del catálogo unificado (**Anexo A**), verificadas con **0 dependencias circulares**, **0 referencias macro residuales** y **0 referencias rotas** *(nota de implementación: la dependencia `RF-01-HU-2 → RF-16-HU-1` se refiere al contrato del estado `"Activa"` de la entidad `Beca`, modelado desde el núcleo compartido y verificable en el bloque `4–5A` con datos de prueba antes de construir el flujo de aceptación en `4–5B`)*:

| Etapa del Flujo | RF | ID HU | Título de la Historia | MoSCoW | Prio. | Esf. | Dependencias (HU / Seeds) | Cambio OpenSpec |
| :--- | :---: | :---: | :--- | :---: | :---: | :---: | :--- | :--- |
| 1. Programas y Convocatorias | RF-11 | RF-11-HU-1 | Crear y configurar programa de beca | Debe tener | 21 | 5 | RF-13 (seed), RF-14 (seed), RF-37 (seed) y RF-38 (seed) | `rf-11-programas-beca` |
| 1. Programas y Convocatorias | RF-11 | RF-11-HU-2 | Consultar programas de beca configurados | Debe tener | 13 | 3 | RF-11-HU-1, RF-13 (seed), RF-14 (seed), RF-37 (seed) y RF-38 (seed) | `rf-11-programas-beca` |
| 1. Programas y Convocatorias | RF-11 | RF-11-HU-3 | Modificar configuración de programa de beca | Debe tener | 8 | 3 | RF-11-HU-1, RF-12-HU-1, RF-02-HU-1, RF-13 (seed), RF-14 (seed), RF-37 (seed) y RF-38 (seed) | `rf-11-programas-beca` |
| 1. Programas y Convocatorias | RF-12 | RF-12-HU-1 | Consultar presupuesto y cupo disponibles del programa | Debe tener | 13 | 3 | RF-11-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-12-presupuesto-cupos` |
| 1. Programas y Convocatorias | RF-12 | RF-12-HU-2 | Validar presupuesto y cupo antes de otorgar | Debe tener | 21 | 5 | RF-11-HU-1, RF-12-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-12-presupuesto-cupos` |
| 1. Programas y Convocatorias | RF-12 | RF-12-HU-3 | Garantizar consistencia presupuestaria y de cupo concurrente | Debe tener | 13 | 5 | RF-12-HU-2, RF-37 (seed) y RF-38 (seed) | `rf-12-presupuesto-cupos` |
| 1. Programas y Convocatorias | RF-02 | RF-02-HU-1 | Publicar ciclo de postulación de un programa | Debe tener | 21 | 5 | RF-11-HU-1, RF-12-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-02-convocatorias` |
| 1. Programas y Convocatorias | RF-02 | RF-02-HU-2 | Consultar convocatorias del ciclo de postulación vigente | Debe tener | 13 | 3 | RF-02-HU-1, RF-11-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-02-convocatorias` |
| 1. Programas y Convocatorias | RF-02 | RF-02-HU-3 | Bloquear postulaciones fuera de la ventana temporal | Debe tener | 21 | 3 | RF-02-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-02-convocatorias` |
| 1. Programas y Convocatorias | RF-02 | RF-02-HU-4 | Modificar convocatoria antes de su apertura | Debe tener | 8 | 3 | RF-02-HU-1, RF-12-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-02-convocatorias` |
| 2. Postulación y Elegibilidad | RF-01 | RF-01-HU-1 | Registrar perfil y postulación de postulante | Debe tener | 21 | 5 | RF-02-HU-1, RF-02-HU-3, RF-14 (seed), RF-37 (seed) y RF-38 (seed) | `rf-01-registro-postulantes` |
| 2. Postulación y Elegibilidad | RF-01 | RF-01-HU-2 | Validar universidad aliada y beca activa previa | Debe tener | 21 | 3 | RF-01-HU-1, RF-16-HU-1, RF-14 (seed), RF-37 (seed) y RF-38 (seed) | `rf-01-registro-postulantes` |
| 2. Postulación y Elegibilidad | RF-01 | RF-01-HU-3 | Consultar perfil con confidencialidad de datos socioeconómicos | Debe tener | 13 | 3 | RF-01-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-01-registro-postulantes` |
| 2. Postulación y Elegibilidad | RF-03 | RF-03-HU-1 | Cargar documentos de soporte en Firebase | Debe tener | 21 | 5 | RF-01-HU-1, RF-02-HU-1, RF-02-HU-3, RF-37 (seed) y RF-38 (seed) | `rf-03-documentos-firebase` |
| 2. Postulación y Elegibilidad | RF-03 | RF-03-HU-2 | Validar completitud documental para avanzar estado | Debe tener | 21 | 3 | RF-02-HU-1, RF-02-HU-3, RF-03-HU-1 y RF-37 (seed) | `rf-03-documentos-firebase` |
| 2. Postulación y Elegibilidad | RF-03 | RF-03-HU-3 | Consultar documentos de soporte de la postulación | Debe tener | 13 | 3 | RF-03-HU-1, RF-02-HU-1 y RF-37 (seed) | `rf-03-documentos-firebase` |
| 2. Postulación y Elegibilidad | RF-04 | RF-04-HU-1 | Ejecutar verificación automática de elegibilidad básica | Debe tener | 21 | 5 | RF-11-HU-1, RF-02-HU-1, RF-01-HU-1, RF-03-HU-2, RF-14 (seed), RF-37 (seed) y RF-38 (seed) | `rf-04-elegibilidad-automatica` |
| 2. Postulación y Elegibilidad | RF-04 | RF-04-HU-2 | Marcar postulación como No elegible con motivo | Debe tener | 21 | 3 | RF-04-HU-1, RF-11-HU-1, RF-02-HU-1, RF-03-HU-2, RF-37 (seed) y RF-38 (seed) | `rf-04-elegibilidad-automatica` |
| 2. Postulación y Elegibilidad | RF-04 | RF-04-HU-3 | Consultar resultado y motivo de elegibilidad | Debe tener | 13 | 3 | RF-04-HU-1, RF-04-HU-2 y RF-37 (seed) | `rf-04-elegibilidad-automatica` |
| 3. Evaluación y Ranking | RF-06 | RF-06-HU-1 | Crear comité de evaluadores por programa | Debe tener | 21 | 3 | RF-11-HU-1 y RF-37 (seed) | `rf-06-comite-doble-evaluacion` |
| 3. Evaluación y Ranking | RF-06 | RF-06-HU-2 | Asignar doble evaluación | Debe tener | 21 | 5 | RF-02-HU-1, RF-04-HU-1 y RF-06-HU-1 | `rf-06-comite-doble-evaluacion` |
| 3. Evaluación y Ranking | RF-06 | RF-06-HU-3 | Modificar asignación de doble evaluación | Debe tener | 5 | 3 | RF-02-HU-1 y RF-06-HU-2 | `rf-06-comite-doble-evaluacion` |
| 3. Evaluación y Ranking | RF-06 | RF-06-HU-4 | Remover miembro del comité | Debe tener | 8 | 5 | RF-02-HU-1, RF-06-HU-1 y RF-06-HU-2 | `rf-06-comite-doble-evaluacion` |
| 3. Evaluación y Ranking | RF-07 | RF-07-HU-1 | Configurar rúbrica inicial | Debe tener | 13 | 5 | RF-11-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-07-rubrica-evaluacion` |
| 3. Evaluación y Ranking | RF-07 | RF-07-HU-2 | Validar suma estricta del 100% | Debe tener | 8 | 3 | RF-07-HU-1 | `rf-07-rubrica-evaluacion` |
| 3. Evaluación y Ranking | RF-07 | RF-07-HU-3 | Bloquear edición post-inicio | Debe tener | 13 | 3 | RF-02-HU-1, RF-07-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-07-rubrica-evaluacion` |
| 3. Evaluación y Ranking | RF-07 | RF-07-HU-4 | Editar rúbrica en periodo inactivo | Debe tener | 8 | 3 | RF-02-HU-1, RF-07-HU-1, RF-07-HU-2, RF-37 (seed) y RF-38 (seed) | `rf-07-rubrica-evaluacion` |
| 3. Evaluación y Ranking | RF-07 | RF-07-HU-5 | Eliminar criterios de la rúbrica en periodo inactivo | Debe tener | 5 | 3 | RF-02-HU-1, RF-07-HU-1, RF-07-HU-2, RF-37 (seed) y RF-38 (seed) | `rf-07-rubrica-evaluacion` |
| 3. Evaluación y Ranking | RF-08 | RF-08-HU-1 | Visualizar caso asignado | Debe tener | 13 | 5 | RF-01-HU-1, RF-03-HU-3, RF-06-HU-2, RF-07-HU-1 y RF-37 (seed) | `rf-08-puntuaciones-comentarios` |
| 3. Evaluación y Ranking | RF-08 | RF-08-HU-2 | Registrar puntuación y comentarios | Debe tener | 13 | 3 | RF-02-HU-1 y RF-08-HU-1 | `rf-08-puntuaciones-comentarios` |
| 3. Evaluación y Ranking | RF-08 | RF-08-HU-3 | Validar evaluación incompleta | Debe tener | 13 | 3 | RF-08-HU-1 y RF-08-HU-2 | `rf-08-puntuaciones-comentarios` |
| 3. Evaluación y Ranking | RF-09 | RF-09-HU-1 | Calcular automáticamente la puntuación consolidada | Debe tener | 13 | 3 | RF-06-HU-2, RF-07-HU-1, RF-08-HU-2 y RF-37 (seed) | `rf-09-consolidacion-ranking` |
| 3. Evaluación y Ranking | RF-09 | RF-09-HU-2 | Aplicar límite de cupo y presupuesto en el ranking | Debe tener | 13 | 3 | RF-09-HU-1, RF-11-HU-1, RF-12-HU-1, RF-14 (seed), RF-37 (seed) y RF-38 (seed) | `rf-09-consolidacion-ranking` |
| 4. Otorgamiento y Formalización | RF-15 | RF-15-HU-1 | Emitir carta de otorgamiento con oferta formal | Debe tener | 21 | 5 | RF-09-HU-1, RF-09-HU-2, RF-11-HU-1, RF-12-HU-2, RF-12-HU-3, RF-35-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-15-carta-otorgamiento` |
| 4. Otorgamiento y Formalización | RF-15 | RF-15-HU-2 | Consultar carta de otorgamiento formal recibida | Debe tener | 13 | 3 | RF-15-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-15-carta-otorgamiento` |
| 4. Otorgamiento y Formalización | RF-15 | RF-15-HU-3 | Vencer automáticamente oferta fuera de plazo | Debe tener | 13 | 3 | RF-15-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-15-carta-otorgamiento` |
| 4. Otorgamiento y Formalización | RF-15 | RF-15-HU-4 | Rechazar postulaciones evaluadas no seleccionadas | Debe tener | 13 | 3 | RF-09-HU-1, RF-09-HU-2, RF-35-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-15-carta-otorgamiento` |
| 4. Otorgamiento y Formalización | RF-16 | RF-16-HU-1 | Aceptar formalmente oferta de beca vigente | Debe tener | 21 | 5 | RF-15-HU-1, RF-15-HU-2, RF-15-HU-3, RF-35-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-16-aceptacion-rechazo-beca` |
| 4. Otorgamiento y Formalización | RF-16 | RF-16-HU-2 | Rechazar oferta de beca y liberar recursos | Debe tener | 13 | 3 | RF-12-HU-1, RF-15-HU-1, RF-15-HU-2, RF-15-HU-3, RF-35-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-16-aceptacion-rechazo-beca` |
| 4. Otorgamiento y Formalización | RF-16 | RF-16-HU-3 | Liberar recursos automáticamente ante vencimiento de oferta | Debe tener | 13 | 5 | RF-12-HU-1, RF-15-HU-3, RF-35-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-16-aceptacion-rechazo-beca` |
| 5. Desembolsos | RF-19 | RF-19-HU-1 | Programar calendario mensual de desembolsos | Debe tener | 13 | 5 | RF-11-HU-1, RF-15-HU-1, RF-16-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-19-calendario-desembolsos` |
| 5. Desembolsos | RF-19 | RF-19-HU-2 | Consultar calendario mensual de desembolsos | Debe tener | 8 | 3 | RF-19-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-19-calendario-desembolsos` |
| 5. Desembolsos | RF-19 | RF-19-HU-3 | Modificar calendario mensual de desembolsos | Debe tener | 5 | 3 | RF-15-HU-1, RF-19-HU-1, RF-20-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-19-calendario-desembolsos` |
| 5. Desembolsos | RF-20 | RF-20-HU-1 | Registrar y confirmar desembolso realizado | Debe tener | 13 | 5 | RF-11-HU-1, RF-12-HU-1, RF-16-HU-1, RF-19-HU-1, RF-14 (seed), RF-37 (seed) y RF-38 (seed) | `rf-20-confirmacion-desembolsos-otp` |
| 5. Desembolsos | RF-20 | RF-20-HU-2 | Validar límite presupuestario en desembolsos | Debe tener | 13 | 5 | RF-11-HU-1, RF-12-HU-1, RF-15-HU-1, RF-19-HU-1, RF-20-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-20-confirmacion-desembolsos-otp` |
| 5. Desembolsos | RF-20 | RF-20-HU-3 | Marcar desembolso como fallido o devuelto | Debe tener | 8 | 3 | RF-12-HU-1, RF-19-HU-1, RF-20-HU-1, RF-37 (seed) y RF-38 (seed) | `rf-20-confirmacion-desembolsos-otp` |
| 5. Desembolsos | RF-20 | RF-20-HU-4 | Resolver desembolso fallido o devuelto | Debe tener | 8 | 3 | RF-20-HU-3, RF-37 (seed) y RF-38 (seed) | `rf-20-confirmacion-desembolsos-otp` |
| 6. Transversal — Auditoría | RF-35 | RF-35-HU-1 | Registrar automáticamente decisiones de auditoría | Debe tener | 13 | 5 | RF-37 (seed) y RF-38 (seed) | `rf-35-auditoria-decisiones` |
| 6. Transversal — Auditoría | RF-35 | RF-35-HU-2 | Visualizar historial de decisiones del caso | Debe tener | 8 | 3 | RF-35-HU-1 y RF-37 (seed) | `rf-35-auditoria-decisiones` |
| 6. Transversal — Auditoría | RF-35 | RF-35-HU-3 | Bloquear edición y eliminación de registros de auditoría | Debe tener | 13 | 3 | RF-35-HU-2 y RF-37 (seed) | `rf-35-auditoria-decisiones` |
| **TOTAL** | **15 RF** | **50 HU** | **Catálogo Completo Nivel A** | **100 % Debe tener** | — | **186 pts** | **DAG acíclico verificado** | **15 cambios** |

### 5.2 Fichas Funcionales por Etapa (Formato Canvas Ágil)

#### 5.2.1 Etapa 1 — Programas y Convocatorias

##### `RF-11` — Registro y configuración de programas de becas *(HUs: `RF-11-HU-1` a `RF-11-HU-3`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Coordinador de programa (crear/modificar/consultar), Administrador financiero (consultar).<br>**Objetivo:** Registrar, consultar y ajustar programas de beca con presupuesto, cobertura, cupo, universidades/carreras elegibles y duración en meses.<br>**Valor:** Habilitar fondos válidos y trazables como base de convocatorias y otorgamientos. | **Reglas evaluadas:** Nombre único por periodo; donante(s) de `RF-13`; presupuesto `> 0`; cobertura `total`, `parcial` (`0% < p < 100%`) o `monto fijo` mensual (`> 0`); cupo entero `> 0`; duración en meses `> 0`; no reducir presupuesto/cupo bajo lo comprometido/ocupado; bloqueo de cobertura, duración y elegibilidad con convocatoria abierta o postulaciones.<br>**Recortes Nivel A:** Aportes separados por donante; condiciones de renovación.<br>**Dependencias:** `RF-13`, `RF-14`, `RF-37`, `RF-38` (seeds); `RF-12-HU-1`, `RF-02-HU-1` (solo en `HU-3`). | **Escenarios clave:** Creación válida; rechazo por parámetros inválidos o duplicados; consulta solo lectura y estado vacío; bloqueo de sobregiro, exceso de cupo y edición de equidad con convocatoria abierta; control de roles.<br>**Detalle Gherkin:** `Anexo A — RF-11-HU-1..3`<br>**OpenSpec:** `openspec/changes/rf-11-programas-beca/` |

##### `RF-12` — Gestión de presupuesto y disponibilidad de cupos *(HUs: `RF-12-HU-1` a `RF-12-HU-3`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Coordinador de programa, Administrador financiero.<br>**Objetivo:** Consultar saldos y cupos en cualquier momento y validar atómicamente presupuesto y cupo antes de confirmar otorgamientos, incluso bajo concurrencia.<br>**Valor:** Impedir sobregiros presupuestarios y adjudicaciones por encima del cupo autorizado. | **Reglas evaluadas:** Modelo contable de dos saldos (`PresupuestoDisponibleParaOtorgar` vs. `SaldoPendientePorDesembolsar`) sin doble descuento; doble validación obligatoria (`cupo >= 1` y `disponible >= monto`); serialización atómica ante otorgamientos concurrentes; cero valores negativos.<br>**Recortes Nivel A:** Presupuesto comprometido en renovaciones pendientes.<br>**Dependencias:** `RF-11-HU-1`, `RF-37`, `RF-38` (seeds). | **Escenarios clave:** Consulta diferenciada de ambos saldos; ausencia de doble descuento ante desembolsos; rechazo por presupuesto o cupo insuficiente; caso borde exacto a `$0`/`0` cupos; dos coordinadores compitiendo concurrentemente por el último saldo/cupo.<br>**Detalle Gherkin:** `Anexo A — RF-12-HU-1..3`<br>**OpenSpec:** `openspec/changes/rf-12-presupuesto-cupos/` |

##### `RF-02` — Publicación de convocatorias *(HUs: `RF-02-HU-1` a `RF-02-HU-4`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Coordinador de programa (publicar/modificar/consultar), Postulante (consultar).<br>**Objetivo:** Publicar un ciclo de postulación único por programa/periodo con sus 4 fechas, documentos requeridos, cupo y promedio mínimo (0–20), bloqueando postulaciones fuera de ventana.<br>**Valor:** Garantizar convocatorias ordenadas, transparentes y con plazos inmutables tras apertura. | **Reglas evaluadas:** Cronología estricta `apertura < cierre postulación < inicio evaluación < cierre evaluación`; unicidad por programa/periodo; al menos 1 documento obligatorio; cupo `<= cupo disponible`; 1 criterio adicional (promedio mínimo en escala `0–20`, `> 0`); bloqueo estricto antes de apertura y después de cierre; edición permitida solo antes de apertura.<br>**Recortes Nivel A:** Múltiples criterios adicionales simultáneos.<br>**Dependencias:** `RF-11-HU-1`, `RF-12-HU-1`, `RF-37`, `RF-38` (seeds). | **Escenarios clave:** Publicación exitosa; rechazo por fechas incoherentes, duplicidad o promedio fuera de 0–20; consulta diferenciada para postulantes vs. coordinación; bloqueo antes de apertura y tras cierre; bloqueo de edición una vez abierto el ciclo.<br>**Detalle Gherkin:** `Anexo A — RF-02-HU-1..4`<br>**OpenSpec:** `openspec/changes/rf-02-convocatorias/` |

#### 5.2.2 Etapa 2 — Postulación y Elegibilidad

##### `RF-01` — Registro de postulantes *(HUs: `RF-01-HU-1` a `RF-01-HU-3`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Postulante, Coordinador de programa (consulta).<br>**Objetivo:** Registrar el perfil y postulación con los 7 campos mínimos, estatus académico y promedio (0–20), validando universidad aliada y ausencia de beca activa previa, con protección de datos socioeconómicos.<br>**Valor:** Capturar expedientes completos, válidos y confidenciales en estado `"Recibida"`. | **Reglas evaluadas:** 7 campos mínimos obligatorios (`identificación`, `correo + teléfono`, `universidad`, `carrera`, `periodo actual`, `ingreso familiar`, `composición familiar > 0`) + matrícula/admisión + promedio `0–20`; unicidad por ciclo (admite postulaciones paralelas a programas distintos); universidad aliada vigente (`RF-14`); bloqueo si ya tiene beca `"Activa"` en el periodo; confidencialidad socioeconómica.<br>**Recortes Nivel A:** Acumulación de becas; módulo de historial (`RF-18`).<br>**Dependencias:** `RF-02-HU-1`, `RF-02-HU-3`, `RF-16-HU-1`, `RF-14`, `RF-37`, `RF-38`. | **Escenarios clave:** Registro exitoso en `"Recibida"`; postulación paralela a un segundo programa; rechazo por universidad no aliada o beca `"Activa"` previa; aislamiento entre postulantes y bloqueo de datos socioeconómicos para roles financieros o evaluadores no asignados.<br>**Detalle Gherkin:** `Anexo A — RF-01-HU-1..3`<br>**OpenSpec:** `openspec/changes/rf-01-registro-postulantes/` |

##### `RF-03` — Carga de documentos de soporte *(HUs: `RF-03-HU-1` a `RF-03-HU-3`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Postulante (cargar/reemplazar/consultar), Coordinador de programa (consultar).<br>**Objetivo:** Subir documentos (`PDF`/`JPG`/`PNG`, máx. 5 MB) exclusivamente a Firebase Storage y validar 100 % de completitud documental antes de avanzar a `"En verificación"`.<br>**Valor:** Centralizar soportes sin almacenamientos paralelos y evitar expedientes incompletos. | **Reglas evaluadas:** Almacenamiento único en Firebase Storage (emulador aceptado); solo `PDF`/`JPG`/`PNG` y `<= 5 MB`; carga/reemplazo voluntario solo en `"Recibida"` con ciclo abierto; avance a `"En verificación"` bloqueado hasta tener 100 % de obligatorios.<br>**Recortes Nivel A:** Rechazo administrativo individual de documento con recarga posterior.<br>**Dependencias:** `RF-01-HU-1`, `RF-02-HU-1`, `RF-02-HU-3`, `RF-37`, `RF-38`. | **Escenarios clave:** Carga exitosa en Firebase y reemplazo voluntario; rechazo por formato/tamaño inválido o ciclo cerrado; bloqueo de avance con faltantes; avance a `"En verificación"` al 100 %; consulta con aislamiento por titularidad.<br>**Detalle Gherkin:** `Anexo A — RF-03-HU-1..3`<br>**OpenSpec:** `openspec/changes/rf-03-documentos-firebase/` |

##### `RF-04` — Verificación automática de elegibilidad básica *(HUs: `RF-04-HU-1` a `RF-04-HU-3`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Sistema (disparo síncrono), Postulante y Coordinador de programa (consulta).<br>**Objetivo:** Ejecutar automáticamente las comprobaciones de elegibilidad al ingresar en `"En verificación"`, marcando `"No elegible"` con motivo claro ante cualquier incumplimiento.<br>**Valor:** Filtrar objetivamente postulaciones no elegibles antes de consumir tiempo del comité. | **Reglas evaluadas:** Disparo síncrono inmediato; evalúa universidad/carrera elegible del programa, 100 % de documentos, promedio `>= promedio mínimo` del ciclo y ausencia de beca `"Activa"`; si falla, transita a `"No elegible"` (terminal) con motivo visible para el postulante; si aprueba, queda habilitada en `"En verificación"` para `RF-06-HU-2`.<br>**Recortes Nivel A:** Anulación manual del resultado por el coordinador.<br>**Dependencias:** `RF-01-HU-1`, `RF-02-HU-1`, `RF-03-HU-2`, `RF-11-HU-1`, `RF-14`, `RF-37`, `RF-38`. | **Escenarios clave:** Aprobación automática dejando lista para comité; marcado automático `"No elegible"` por promedio, universidad/carrera o beca activa con motivos detallados; consulta transparente del resultado por el postulante; rechazo de anulación manual.<br>**Detalle Gherkin:** `Anexo A — RF-04-HU-1..3`<br>**OpenSpec:** `openspec/changes/rf-04-elegibilidad-automatica/` |

#### 5.2.3 Etapa 3 — Evaluación y Ranking

##### `RF-06` — Conformación de comités evaluadores por programa *(HUs: `RF-06-HU-1` a `RF-06-HU-4`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Coordinador de programa.<br>**Objetivo:** Conformar y mantener el comité de evaluadores de cada programa y asignar cada postulación elegible al menos a dos evaluadores distintos.<br>**Valor:** Garantizar evaluaciones independientes y trazables sobre expedientes elegibles. | **Reglas evaluadas:** Solo usuarios con rol `Evaluador`; prohibido comité vacío; cada postulación elegible recibe mínimo 2 evaluadores distintos del comité (bloqueo si el comité tiene `< 2` miembros) transitando a `"En evaluación"`; prohibido asignar `"No elegible"`; edición/remoción bloqueada al iniciar el periodo de evaluación y preservando mínimo 2 evaluadores por caso.<br>**Recortes Nivel A:** Excepciones autorizadas por coordinador; declaración de conflicto de interés.<br>**Dependencias:** `RF-11-HU-1`, `RF-02-HU-1`, `RF-04-HU-1`, `RF-37`. | **Escenarios clave:** Conformación de comité y estado vacío sin evaluadores; asignación global de doble evaluación; bloqueo por evaluador único o duplicado; bloqueo de modificaciones y remociones una vez iniciado el periodo de evaluación.<br>**Detalle Gherkin:** `Anexo A — RF-06-HU-1..4`<br>**OpenSpec:** `openspec/changes/rf-06-comite-doble-evaluacion/` |

##### `RF-07` — Rúbrica de evaluación configurable por programa *(HUs: `RF-07-HU-1` a `RF-07-HU-5`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Coordinador de programa.<br>**Objetivo:** Configurar, validar, editar y depurar criterios de evaluación con rangos numéricos y pesos que sumen exactamente 100 %, congelando la rúbrica al iniciar la evaluación.<br>**Valor:** Estandarizar la evaluación por mérito con reglas matemáticas inmutables durante el ciclo. | **Reglas evaluadas:** Pesos estrictamente positivos cuya suma total sea exactamente 100 % (validación cliente + backend); rangos mínimo/máximo válidos por criterio; inmutabilidad total (edición y eliminación bloqueadas) una vez alcanzada la fecha de inicio de evaluación (`RF-02-HU-1`); nunca guardar una rúbrica vacía.<br>**Recortes Nivel A:** Ninguno.<br>**Dependencias:** `RF-11-HU-1`, `RF-02-HU-1`, `RF-37`, `RF-38`. | **Escenarios clave:** Creación de rúbrica sumando 100 %; rechazo cuando la suma difiere de 100 % o hay pesos `<= 0`; edición y eliminación válidas antes del inicio; bloqueo absoluto tras iniciar la evaluación.<br>**Detalle Gherkin:** `Anexo A — RF-07-HU-1..5`<br>**OpenSpec:** `openspec/changes/rf-07-rubrica-evaluacion/` |

##### `RF-08` — Registro de puntuaciones y comentarios de evaluadores *(HUs: `RF-08-HU-1` a `RF-08-HU-3`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Miembro del comité evaluador.<br>**Objetivo:** Consultar cada expediente asignado con sus documentos desde Firebase y registrar puntuaciones en rango y comentarios para el 100 % de los criterios de la rúbrica.<br>**Valor:** Documentar el juicio humano del comité con integridad y confidencialidad. | **Reglas evaluadas:** Acceso exclusivo a postulaciones en `"En evaluación"` asignadas al evaluador (con datos socioeconómicos visibles solo a asignados y documentos desde Firebase); puntuación obligatoria en todos los criterios respetando el rango (el `0` es válido si pertenece al rango); solo dentro de la ventana de evaluación; inmutabilidad post-envío.<br>**Recortes Nivel A:** Ocultamiento/visibilidad de puntuaciones entre evaluadores.<br>**Dependencias:** `RF-01-HU-1`, `RF-02-HU-1`, `RF-03-HU-3`, `RF-06-HU-2`, `RF-07-HU-1`, `RF-37`. | **Escenarios clave:** Visualización del expediente y documentos Firebase; registro y envío definitivo válido (incluyendo puntaje `0` en rango); bloqueo por criterios incompletos, fuera de rango, ventana cerrada o acceso a caso no asignado.<br>**Detalle Gherkin:** `Anexo A — RF-08-HU-1..3`<br>**OpenSpec:** `openspec/changes/rf-08-puntuaciones-comentarios/` |

##### `RF-09` — Consolidación y ranking de postulantes *(HUs: `RF-09-HU-1` a `RF-09-HU-2`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Coordinador de programa.<br>**Objetivo:** Consolidar automáticamente la puntuación ponderada al completarse todas las evaluaciones asignadas y presentar el ranking descendente con línea de corte por cupo y presupuesto.<br>**Valor:** Dar soporte objetivo y transparente a la decisión de otorgamiento. | **Reglas evaluadas:** Consolidación automática (promedio ponderado según rúbrica 100 %) únicamente cuando el 100 % de evaluadores asignados completan su calificación; ranking descendente exclusivo de elegibles; línea de corte por la primera restricción alcanzada entre `cupo disponible` y `Presupuesto disponible para otorgar` usando cobertura (`RF-11-HU-1`) y matrícula de referencia (`RF-14`); oculto a postulantes.<br>**Recortes Nivel A:** Marca de diferencias grandes entre evaluadores.<br>**Dependencias:** `RF-06-HU-2`, `RF-07-HU-1`, `RF-08-HU-2`, `RF-11-HU-1`, `RF-12-HU-1`, `RF-14`, `RF-37`, `RF-38`. | **Escenarios clave:** Cálculo automático al cerrar la última evaluación; estado pendiente con evaluaciones parciales; corte por cupo vs. corte anticipado por agotamiento presupuestario vs. disponibilidad cero.<br>**Detalle Gherkin:** `Anexo A — RF-09-HU-1..2`<br>**OpenSpec:** `openspec/changes/rf-09-consolidacion-ranking/` |

#### 5.2.4 Etapa 4 — Otorgamiento y Formalización

##### `RF-15` — Emisión de carta de otorgamiento *(HUs: `RF-15-HU-1` a `RF-15-HU-4`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Coordinador de programa (emitir/rechazar/cerrar vencidas), Postulante/Becario (consultar).<br>**Objetivo:** Emitir ofertas formales estructuradas e inmutables para seleccionados sobre el corte, rechazar evaluados no seleccionados con justificación y vencer deterministamente ofertas fuera de plazo.<br>**Valor:** Formalizar compromisos financieros con trazabilidad atómica y reglas claras de vigencia. | **Reglas evaluadas:** Solo sobre `"En evaluación"` con consolidación y sobre línea de corte; valida atómicamente presupuesto/cupo (`RF-12-HU-2`/`HU-3`) y no beca activa; oferta inmutable sin PDF en Firebase (monto `> 0`, duración en meses, condiciones de permanencia, fecha límite posterior a emisión); auditoría atómica obligatoria (`RF-35-HU-1`); notificación por correo **post-commit / no bloqueante**; vencimiento determinista sin tareas en segundo plano; rechazo justificado de no seleccionados (`En evaluación → Rechazada`).<br>**Recortes Nivel A:** Transferencia automática a lista de espera.<br>**Dependencias:** `RF-09-HU-2`, `RF-11-HU-1`, `RF-12-HU-2`, `RF-12-HU-3`, `RF-35-HU-1`, `RF-37`, `RF-38`. | **Escenarios clave:** Emisión exitosa reservando presupuesto/cupo y registrando auditoría; bloqueo por falta de recursos o bajo corte; consulta de carta inmutable por titular; detección determinista de vencimiento; rechazo justificado de no seleccionados.<br>**Detalle Gherkin:** `Anexo A — RF-15-HU-1..4`<br>**OpenSpec:** `openspec/changes/rf-15-carta-otorgamiento/` |

##### `RF-16` — Aceptación o rechazo formal de la beca *(HUs: `RF-16-HU-1` a `RF-16-HU-3`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Postulante titular (aceptar/rechazar), Coordinador de programa / Sistema (procesar liberación por vencimiento).<br>**Objetivo:** Permitir aceptar ofertas vigentes para activar la beca, o rechazar/vencer ofertas liberando cupo y presupuesto de forma atómica e idempotente.<br>**Valor:** Convertir postulantes en becarios activos y recuperar fondos no aceptados sin inconsistencias. | **Reglas evaluadas:** Aceptar dentro de plazo revalida atómicamente no doble beca activa, convierte en Becario/a, pasa `Beca` de `"Otorgada"` a `"Activa"` y oferta a `"Aceptada"` (sin doble descuento); rechazar o vencer pasa `Postulación` a `"Rechazada"`, oferta a `"Rechazada"`/`"Vencida"` y libera 1 cupo + monto comprometido de forma **idempotente**; registra auditoría atómica bajo actor `Postulante` o `"Sistema (Vencimiento automático)"`.<br>**Recortes Nivel A:** Lista de espera.<br>**Dependencias:** `RF-12-HU-1`, `RF-15-HU-1`, `RF-15-HU-3`, `RF-35-HU-1`, `RF-37`, `RF-38`. | **Escenarios clave:** Aceptación exitosa pasando a `"Activa"`; bloqueo si activó otra beca paralela; rechazo con motivo opcional/estándar liberando recursos; liberación idempotente ante invocaciones repetidas o concurrentes de vencimiento.<br>**Detalle Gherkin:** `Anexo A — RF-16-HU-1..3`<br>**OpenSpec:** `openspec/changes/rf-16-aceptacion-rechazo-beca/` |

#### 5.2.5 Etapa 5 — Desembolsos

##### `RF-19` — Programación de desembolsos por becario *(HUs: `RF-19-HU-1` a `RF-19-HU-3`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Administrador financiero (programar/consultar/modificar), Becario/a (consultar el propio).<br>**Objetivo:** Programar, consultar y ajustar el calendario **mensual** de cuotas de una beca `"Activa"` respetando estrictamente el monto aprobado en la oferta.<br>**Valor:** Ordenar la ejecución financiera mensual con transparencia para finanzas y becarios. | **Reglas evaluadas:** Periodicidad mensual única; solo sobre becas `"Activa"`; cada cuota con fecha dentro del periodo vigente y monto `> 0`; suma total de cuotas `<= monto aprobado en oferta`; en modificaciones (`HU-3`), solo son editables cuotas `"Pendiente"` (bloqueadas `"Pagado"` y `"Fallido/Devuelto"` hasta su resolución por `RF-20-HU-4`).<br>**Recortes Nivel A:** Otros tipos de calendario distintos al mensual.<br>**Dependencias:** `RF-11-HU-1`, `RF-15-HU-1`, `RF-16-HU-1`, `RF-20-HU-1` (en `HU-3`), `RF-37`, `RF-38`. | **Escenarios clave:** Programación mensual válida; rechazo si excede oferta o si la beca aún está `"Otorgada"`; consulta con aislamiento por titularidad para el becario; edición de cuotas pendientes preservando inmutables las pagadas y con incidencia activa.<br>**Detalle Gherkin:** `Anexo A — RF-19-HU-1..3`<br>**OpenSpec:** `openspec/changes/rf-19-calendario-desembolsos/` |

##### `RF-20` — Registro y confirmación de desembolsos realizados *(HUs: `RF-20-HU-1` a `RF-20-HU-4`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Administrador financiero.<br>**Objetivo:** Registrar pagos externos (a becario o universidad aliada), confirmarlos obligatoriamente con OTP respetando topes presupuestarios bajo concurrencia, y gestionar desembolsos fallidos o devueltos.<br>**Valor:** Garantizar control financiero estricto, trazable y sin sobregiros ni doble descuento. | **Reglas evaluadas:** Sin procesamiento bancario en línea; campos obligatorios (`fecha`, `monto > 0`, `método`, `destinatario: Becario o Universidad aliada`); OTP vigente obligatorio antes de pasar a `"Pagado"`; doble tope atómico bajo concurrencia (`PresupuestoDesembolsado + monto <= PresupuestoTotal` y `DesembolsadoDelBecario + monto <= MontoOfertaAprobado`) actualizando solo `Saldo pendiente por desembolsar` (sin alterar `Presupuesto disponible para otorgar`); marcado `"Fallido/Devuelto"` con motivo obligatorio restituyendo el saldo si ya estaba pagado; resolución con nota obligatoria devolviendo a `"Pendiente"` sin contabilizar pago.<br>**Recortes Nivel A:** Ninguno.<br>**Dependencias:** `RF-11-HU-1`, `RF-12-HU-1`, `RF-15-HU-1`, `RF-16-HU-1`, `RF-19-HU-1`, `RF-14`, `RF-37`, `RF-38`. | **Escenarios clave:** Confirmación con OTP a becario y a universidad; bloqueo por OTP inválido/expirado; bloqueo por tope global o individual; dos administradores confirmando concurrentemente sobre el último saldo; devolución bancaria restituyendo saldo sin tocar lo comprometido; resolución devolviendo a `"Pendiente"`.<br>**Detalle Gherkin:** `Anexo A — RF-20-HU-1..4`<br>**OpenSpec:** `openspec/changes/rf-20-confirmacion-desembolsos-otp/` |

#### 5.2.6 Etapa 6 — Transversal / Auditoría

##### `RF-35` — Trazabilidad y auditoría de decisiones *(HUs: `RF-35-HU-1` a `RF-35-HU-3`)*
| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** Coordinador de programa, Dirección de la Fundación (consulta/supervisión); eventos emitidos por `Coordinador`, `Postulante` y `"Sistema (Vencimiento automático)"`.<br>**Objetivo:** Registrar automáticamente de forma atómica e inmutable (*append-only*) cada decisión de estado y permitir su consulta cronológica restringida.<br>**Valor:** Asegurar rendición de cuentas completa y cero decisiones silenciosas. | **Reglas evaluadas:** Servicio transversal independiente; almacena qué transición ocurrió, quién la ejecutó (`Coordinador`, `Postulante` o `"Sistema (Vencimiento automático)"`), cuándo (reloj oficial) y por qué (justificación obligatoria o estándar); atomicidad transaccional (si falla auditoría, revierte la decisión); consulta restringida exclusivamente a Coordinador y Dirección; prohibición absoluta de edición o eliminación en UI y backend para todo rol.<br>**Recortes Nivel A:** Eventos de suspensión y revocación (Nivel B).<br>**Dependencias:** `RF-37`, `RF-38` (seeds). | **Escenarios clave:** Registro automático atómico para decisiones del coordinador, postulante y vencimiento automático; rollback ante fallo técnico de auditoría; rechazo por justificación vacía; consulta cronológica y estado vacío; denegación de consulta a roles no autorizados; bloqueo universal de edición/borrado.<br>**Detalle Gherkin:** `Anexo A — RF-35-HU-1..3`<br>**OpenSpec:** `openspec/changes/rf-35-auditoria-decisiones/` |

---

## 6. Requisitos Suplementarios (ISO/IEC 25010:2023)

> *Alcance del estándar:* Este proyecto adopta el modelo de calidad de producto **ISO/IEC 25010:2023** (9 características en total). La característica **Adecuación Funcional** queda cubierta en la **Sección 5** y en el **Anexo A** (15 RF / 50 HU); a continuación se especifican de forma verificable las **8 características no funcionales restantes** (`RNF-01` a `RNF-20`).

### 6.1 Eficiencia de Desempeño
- **`RNF-01` — Tiempo de respuesta en operaciones interactivas:** Las operaciones estándar de consulta y registro (programas, convocatorias, postulaciones, evaluaciones, ranking y auditoría) deben responder en un promedio menor o igual a **2 segundos** en condiciones normales de operación y demostración.
  - *Verificación:* Pruebas funcionales de extremo a extremo midiendo tiempos de respuesta HTTP en backend `.NET Core` + PostgreSQL.
- **`RNF-02` — Control de carga de documentos (`RF-03`):** El sistema debe rechazar en validación inmediata cualquier archivo superior a **5 MB** o fuera de los formatos `PDF`, `JPG` o `PNG` antes de transferirlo a Firebase Storage, optimizando ancho de banda en periodos pico.
  - *Verificación:* Pruebas unitarias y de integración con archivos válidos, excedidos (> 5 MB) y formatos no permitidos.

### 6.2 Compatibilidad
- **`RNF-03` — Compatibilidad con navegadores web modernos:** La capa web en React + Next.js debe operar de manera consistente en las versiones recientes de **Google Chrome, Mozilla Firefox y Microsoft Edge** en escritorio.
  - *Verificación:* Recorrido del guion E2E en al menos dos navegadores modernos sin errores de consola ni pérdida de funcionalidad.
- **`RNF-04` — Interoperabilidad con servicios externos exigidos:** El sistema debe integrarse de forma desacoplada con **Firebase Storage** (emulador o instancia institucional, sin almacenamientos paralelos), con el **servicio de correo electrónico** y con el **mecanismo de envío de OTP**, conforme a las restricciones de Fundación Ascenso.
  - *Verificación:* Pruebas de integración contra el emulador de Firebase y adaptadores de correo/OTP verificando el flujo completo.

### 6.3 Capacidad de Interacción
- **`RNF-05` — Prevención de errores en la entrada de datos:** Todos los formularios críticos (configuración de programa, convocatoria, postulación, rúbrica 100 %, evaluación, oferta, calendario y desembolso) deben validar campos obligatorios, rangos numéricos (`0–20`, `> 0`, `100 %`), fechas cronológicas y formatos antes de persistir, conservando los datos ingresados ante un rechazo para facilitar su corrección.
  - *Verificación:* Ejecución de los escenarios de error/validación Gherkin de las 50 HU.
- **`RNF-06` — Retroalimentación clara y estados vacíos controlados:** Toda acción exitosa o rechazada debe emitir mensajes claros y específicos (incluyendo el motivo de `"No elegible"` en `RF-04-HU-2`/`HU-3` y la causa de rechazo presupuestario en `RF-12`/`RF-20`), y toda vista de listado sin registros debe mostrar un estado vacío controlado sin errores de carga.
  - *Verificación:* Revisión visual y pruebas funcionales sobre listados vacíos y mensajes de error.
- **`RNF-07` — Accesibilidad operativa y navegación orientada al rol:** La interfaz debe permitir completar una postulación y cargar documentos sin fricción innecesaria (considerando postulantes con conectividad limitada) y mostrar exclusivamente los menús y acciones correspondientes al rol precargado del usuario autenticado.
  - *Verificación:* Validación de flujos por cada rol precargado (`Postulante`, `Becario/a`, `Coordinador`, `Evaluador`, `Finanzas`, `Dirección`).

### 6.4 Fiabilidad
- **`RNF-08` — Integridad transaccional y atomicidad:** Toda operación compuesta que altere estado de postulación/beca, saldos/cupos del programa o registros de auditoría (`RF-12`, `RF-15`, `RF-16`, `RF-20`, `RF-35`) debe ejecutarse dentro de una misma transacción atómica; cualquier fallo interno debe revertir completamente la operación sin dejar estados intermedios inconsistentes.
  - *Verificación:* Pruebas unitarias y de integración simulando fallos en persistencia de auditoría (`RF-35-HU-1` Escenario 2) y validación presupuestaria.
- **`RNF-09` — Consistencia estricta bajo concurrencia:** Ante peticiones simultáneas sobre el mismo `ProgramaDeBeca` (`RF-12-HU-3` al otorgar y/o `RF-20-HU-2` al confirmar desembolsos) o activación paralela (`RF-16-HU-1`), el sistema debe impedir saldos negativos, excesos de cupo y doble beca activa.
  - *Verificación:* Prueba automatizada de concurrencia real contra PostgreSQL lanzando solicitudes paralelas sobre un último cupo/saldo y validando que solo una tiene éxito.
- **`RNF-10` — Idempotencia y estabilidad en ventanas críticas:** La liberación de cupo y presupuesto por vencimiento de oferta (`RF-16-HU-3`) debe ser estrictamente idempotente (nunca devolver dos veces el mismo recurso), y el sistema debe operar de manera estable durante las ventanas cortas de postulación y evaluación.
  - *Verificación:* Pruebas automatizadas ejecutando múltiples invocaciones repetidas y concurrentes sobre la misma oferta vencida.

### 6.5 Seguridad
- **`RNF-11` — Autenticación simple y control de acceso por rol en backend:** Todo acceso al sistema requiere autenticación mediante **login simple (correo + contraseña)** sobre los usuarios precargados de `RF-37` (exento de 2FA en Nivel A), y cada endpoint del backend debe validar estrictamente el rol autorizado y la titularidad del recurso, nunca confiando únicamente en restricciones de la interfaz web.
  - *Verificación:* Pruebas de autorización intentando ejecutar operaciones con roles no permitidos y accediendo a expedientes ajenos.
- **`RNF-12` — Confidencialidad de datos socioeconómicos y protección de datos personales:** El ingreso familiar declarado y la composición familiar (`RF-01-HU-3`, `RF-08-HU-1`) solo pueden ser consultados por el Postulante titular, el Coordinador de programa y los Evaluadores explícitamente asignados al expediente; los datos personales sensibles y contraseñas almacenadas deben protegerse siguiendo buenas prácticas (contraseñas con hash seguro, cero exposición en logs o respuestas no autorizadas).
  - *Verificación:* Pruebas funcionales verificando que perfiles financieros, otros postulantes y evaluadores no asignados reciben denegación o ausencia total de dichos campos.
- **`RNF-13` — Verificación con código de un solo uso (OTP) en desembolsos (`RF-20`):** Ningún desembolso puede transitar a estado `"Pagado"` sin validar previamente un código OTP vigente, de un solo uso y vinculado a la operación en curso.
  - *Verificación:* Pruebas con OTP válido, incorrecto, reutilizado y expirado (`RF-20-HU-1`).
- **`RNF-14` — Pistas de auditoría inmutables (*append-only*):** Los registros generados en `RF-35` son estrictamente acumulativos; tanto la interfaz como la capa de servicios y base de datos deben impedir su edición o eliminación física o lógica por cualquier usuario o rol.
  - *Verificación:* Pruebas directas intentando actualizar o eliminar registros de auditoría desde API/servicio (`RF-35-HU-3`).

### 6.6 Mantenibilidad
- **`RNF-15` — Separación de responsabilidades y pruebas unitarias en C#:** El 100 % de las reglas de negocio, invariantes de dominio, agregados, servicios y pruebas unitarias debe residir en C# (.NET Core), con cobertura de pruebas unitarias sobre las invariantes principales de cada agregado sustituyendo integraciones externas mediante *test doubles*.
  - *Verificación:* Ejecución de la suite de pruebas unitarias (`dotnet test`) sin dependencias de red externas y revisión de arquitectura en el DAS.
- **`RNF-16` — Trazabilidad Spec-Driven (OpenSpec) y estándares de calidad de código:** Todo código de implementación debe derivar de su especificación aprobada en OpenSpec (15 cambios, uno por RF), aplicando principios OO, SOLID, código legible y refactorización continua.
  - *Verificación:* Auditoría del repositorio verificando correspondencia 1:1 entre los 15 RF y `openspec/changes/`, más el Kit de IA configurado.

### 6.7 Flexibilidad
- **`RNF-17` — Desacoplamiento y sustituibilidad de proveedores externos:** Las integraciones externas (almacenamiento de documentos en Firebase, correo electrónico y envío de OTP) deben permanecer desacopladas del núcleo de dominio para permitir intercambiar adaptadores (ej. emulador vs. nube, correo simulado vs. SMTP de prueba) sin modificar las reglas de negocio.
  - *Verificación:* Ejecución de pruebas con *test doubles* y ejecución del sistema con emulador/adaptadores simulados sin cambios en el dominio.
- **`RNF-18` — Configurabilidad operativa y adaptabilidad responsiva:** Los programas, coberturas, documentos obligatorios, promedios mínimos y rúbricas deben ser configurables por el Coordinador sin cambios de código; la interfaz web debe adaptarse correctamente a distintas resoluciones de escritorio y pantallas portátiles.
  - *Verificación:* Configuración de dos programas con distintas coberturas y rúbricas sin recompilar, e inspección visual en distintas resoluciones.

### 6.8 Protección
- **`RNF-19` — Prevención de acciones irreversibles sin confirmación:** Las operaciones con efecto definitivo o impacto financiero (enviar evaluación definitiva en `RF-08`, emitir carta o rechazo en `RF-15`, aceptar o rechazar beca en `RF-16`, confirmar desembolso con OTP en `RF-20`) deben exigir confirmación explícita del usuario y mostrar advertencias claras antes de ejecutarse.
  - *Verificación:* Comprobación en interfaz de los diálogos/pasos de confirmación y cancelación segura sin efectos secundarios.
- **`RNF-20` — Bloqueos temporales y resguardo de equidad:** El sistema debe deshabilitar y rechazar en backend cualquier intento de alterar parámetros de equidad del programa con convocatoria abierta (`RF-11-HU-3`), editar convocatorias ya abiertas (`RF-02-HU-4`), modificar comités o rúbricas tras iniciar evaluación (`RF-06-HU-3`/`HU-4`, `RF-07-HU-3`) o editar cuotas ya pagadas o con incidencia activa (`RF-19-HU-3`), informando el motivo del bloqueo.
  - *Verificación:* Ejecución de los escenarios de restricción temporal y de equidad definidos en las HU correspondientes.

---

## 7. Interfaces Externas, Restricciones del Cliente y Parámetros de Dominio

> *Frontera ERS vs. DAS:* Esta sección establece **qué** integraciones y restricciones exige el cliente y **qué** parámetros funcionales rigen los cálculos del dominio. El diseño arquitectónico interno —capas Clean/Hexagonal, nombres y firmas de los Puertos y Adaptadores en C# (`IDocumentStoragePort`, `IEmailNotificationPort`, `IOtpDeliveryPort`), diagramas C4 y selección técnica del mecanismo de concurrencia en PostgreSQL— se especifica formalmente en el **DAS (Documento de Arquitectura de Software)**.

### 7.1 Restricciones Tecnológicas y de Integración del Cliente
| Integración / Restricción | Requisito exigible (Qué) | Artefacto donde se diseña (Cómo) |
| :--- | :--- | :--- |
| **Almacenamiento de documentos (`RF-03`)** | Todos los documentos de soporte (`PDF`/`JPG`/`PNG`, `<= 5 MB`) se alojan exclusivamente en **Firebase Storage** (se acepta el emulador oficial de Firebase); prohibido crear almacenamientos paralelos. | DAS (Puerto y Adaptador de Almacenamiento) |
| **Servicio de correo electrónico** | Exigido en los entregables mínimos del Nivel A como integración desacoplada (adaptador simulado o SMTP de prueba), utilizable para despachar el código OTP o notificar la emisión de la carta de otorgamiento (`RF-15`) sin reimplementar `RF-29`. **Política transaccional en `RF-15-HU-1`:** el envío de correo es **post-commit / no bloqueante** (un fallo del servicio de correo registra advertencia pero **nunca** revierte el otorgamiento ni su auditoría; a diferencia de `RF-35-HU-1`, cuya falla sí revierte). | DAS (Puerto y Adaptador de Correo) |
| **Código de un solo uso — OTP (`RF-20`)** | Exigido exclusivamente al confirmar desembolsos (`RF-20-HU-1`); el código debe ser de un solo uso y tener vigencia controlada. Su envío puede ser simulado de forma desacoplada (apoyándose o no en el correo). | DAS (Puerto y Adaptador de OTP) |
| **Consistencia bajo concurrencia** | Demostrar al menos un caso real sin sobregiros ni datos contradictorios (`RF-12-HU-3` y/o `RF-20-HU-2`) sobre la base de datos relacional. | DAS + Esquema PostgreSQL |
| **Plataforma acordada del proyecto** | Backend transaccional, dominio, puertos/adaptadores y pruebas unitarias 100 % en **C# (.NET Core)**; capa web desacoplada en **React + Next.js**; base de datos en **PostgreSQL**; desarrollo asistido por IA únicamente mediante **OpenSpec** (confirmar aprobación formal del Nivel A y del frontend desacoplado ante el profesor en Fase 1). | DAS + Contrato API + Kit de IA |

### 7.2 Parámetros Funcionales de Dominio Cerrados
Las siguientes definiciones fueron acordadas por el equipo para eliminar ambigüedades entre `RF-02`, `RF-09`, `RF-11`, `RF-14`, `RF-15`, `RF-16`, `RF-19`, `RF-20` y `RF-37`:

| Parámetro | Definición cerrada y obligatoria | RFs impactados |
| :--- | :--- | :--- |
| **Moneda oficial** | **Dólares estadounidenses — USD (`$`)** con precisión fija a **2 decimales** (`decimal(18,2)` en persistencia). | `RF-11`, `RF-12`, `RF-15`, `RF-19`, `RF-20` |
| **Zona horaria y reloj oficial** | Todas las marcas temporales se persisten en **UTC** en el servidor/BD, y se evalúan y muestran en la **hora local institucional `America/Caracas` (`UTC-4`)** para ventanas de convocatoria y fechas límite de aceptación. | `RF-02-HU-3`, `RF-15-HU-3`, `RF-16-HU-3`, `RF-35-HU-1` |
| **Unidad y fórmula de matrícula (`RF-14`)** | La matrícula de referencia precargada en `RF-14` corresponde al **periodo académico completo** (de duración `D` meses). El costo referencial por becario se calcula de forma única así:<br>• **`total` (regla de precedencia):** si el programa define un monto referencial total configurado, **prevalece ese tope**; en caso contrario, se aplica `100 % × matrícula de referencia` de la universidad y carrera del postulante (`RF-14`).<br>• **`parcial`:** `(porcentaje referencial / 100) × matrícula de referencia` de la universidad y carrera del postulante (`RF-14`).<br>• **`monto fijo`:** `monto mensual referencial × duración en meses (D)`. | `RF-09-HU-2`, `RF-11-HU-1`, `RF-15-HU-1`, `RF-19-HU-1` |
| **Acceso con usuarios precargados (`RF-37` sin 2FA)** | **Login simple (correo + contraseña)** contra las cuentas semilla precargadas con su rol asignado (`RF-37`), sin 2FA y sin pantallas CRUD de creación de usuarios internos. | Todos los RF |

---

## 8. Anexos y Puente hacia Diseño (DDD / DAS) y OpenSpec

### 8.1 Anexo Único Consolidado de Historias de Usuario
- **Anexo A — Catálogo Consolidado de Historias de Usuario (Nivel A):**
  - Versión editable (Markdown): `Historias_usuario/historias_de_usuario_consolidadas_ascenso.md`
  - Versión formal entregable (Word): `Docs_y_pdfs/historias_de_usuario_consolidadas_ascenso.docx`
  - Contiene los **15 RF y 50 HU** (186 puntos Fibonacci) ordenados end-to-end según el flujo de negocio (`RF-11 → RF-12 → RF-02 → RF-01 → RF-03 → RF-04 → RF-06 → RF-07 → RF-08 → RF-09 → RF-15 → RF-16 → RF-19 → RF-20 → RF-35`), con todos los criterios de aceptación Gherkin, listas INVEST (300/300 `☑`) y tarjetas físicas Anverso/Reverso.

### 8.2 Mapa de Trazabilidad `ERS → Artefactos Posteriores`
| Sección del ERS | Alimenta directamente a |
| :--- | :--- |
| **Secciones 1, 2 y 5 (Alcance, Marco de Trabajo, Matriz 50 HU)** | `proposal.md` y `tasks.md` de los 15 cambios OpenSpec y cronograma de entrega (07/01/2027). |
| **Secciones 3 y 4 (Actores, Lenguaje Ubicuo, RNT, Máquina de Estados)** | **Modelo de Dominio (DDD)** (agregados, entidades, *value objects*, servicios, eventos) y archivos `specs/` en OpenSpec. |
| **Secciones 6 y 7 (RNF ISO/IEC 25010, Restricciones, Parámetros)** | **DAS** (Clean/Hexagonal, Puertos/Adaptadores, concurrencia PostgreSQL), Esquema BD + *seeds*, Contrato API y archivos `design.md` en OpenSpec. |
| **Anexo A (Catálogo Consolidado de 50 HU)** | Escenarios Gherkin en `specs/`, casos de **pruebas unitarias** con *test doubles*, prueba real de concurrencia y **guion de demostración E2E**. |
