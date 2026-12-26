# Especificación de Requisitos de Software (ERS / SRS)
## `<Nombre del Sistema — ej. ASCENSO: Plataforma de Becas y Ayudas Estudiantiles>`

| Campo | Valor |
| :--- | :--- |
| **Institución** | Universidad Católica Andrés Bello (UCAB) — Escuela de Ingeniería Informática |
| **Materia / Profesor** | Desarrollo de Software — Prof. `<Nombre del Profesor>` |
| **Versión del Documento** | `<1.0>` |
| **Fecha** | `<DD/MM/AAAA>` |
| **Fecha Objetivo de Entrega** | `<07/01/2027>` |
| **Alcance Oficial** | `<Nivel A — Equipos de 2 integrantes (15 RF / 50 HU)>` |
| **Autores / Equipo** | `<Apellido, Nombre; Apellido, Nombre>` |
| **Estado** | `<Borrador / En revisión / Aprobado>` |

---

## Histórico de Revisiones

| Fecha | Versión | Descripción | Autor(es) |
| :--- | :--- | :--- | :--- |
| `<DD/MM/AAAA>` | `<0.1>` | `<Creación de la estructura base del ERS y consolidación de alcance>` | `<Autor(es)>` |
| `<DD/MM/AAAA>` | `<1.0>` | `<Versión completa alineada a las 50 HU consolidadas, Modelo de Dominio y OpenSpec>` | `<Autor(es)>` |

---

## Tabla de Contenidos
1. [Introducción, Alcance y Exclusiones](#1-introducción-alcance-y-exclusiones)
2. [Marco de Trabajo (Cascada Iterativa con Reducción de Riesgos)](#2-marco-de-trabajo-cascada-iterativa-con-reducción-de-riesgos)
3. [Actores, Roles Precargados y Lenguaje Ubicuo](#3-actores-roles-precargados-y-lenguaje-ubicuo)
4. [Reglas de Negocio Transversales y Máquina de Estados](#4-reglas-de-negocio-transversales-y-máquina-de-estados)
5. [Especificación Funcional por Etapa del Flujo de Negocio (HU)](#5-especificación-funcional-por-etapa-del-flujo-de-negocio-hu)
6. [Requisitos Suplementarios (ISO/IEC 25010)](#6-requisitos-suplementarios-isoiec-25010)
7. [Interfaces Externas, Restricciones del Cliente y Parámetros de Dominio](#7-interfaces-externas-restricciones-del-cliente-y-parámetros-de-dominio)
8. [Anexos y Puente hacia Diseño (DDD / DAS) y OpenSpec](#8-anexos-y-puente-hacia-diseño-ddd--das-y-openspec)

---

## 1. Introducción, Alcance y Exclusiones

> *Instrucción: Resumir el propósito del ERS como documento formal de requisitos (el **qué**), delimitando claramente su frontera frente al DAS (el **cómo** arquitectónico) y sirviendo de fuente directa para el Modelo de Dominio (DDD) y OpenSpec.*

### 1.1 Propósito del Documento
`<Describir qué especifica este ERS: consolida el alcance oficial Nivel A, el marco de trabajo adoptado, las reglas de negocio transversales, la trazabilidad de las 50 Historias de Usuario consolidadas y los requisitos suplementarios (ISO/IEC 25010) que regirán el Modelo de Dominio, el DAS y las especificaciones OpenSpec.>`

### 1.2 Alcance Oficial Incluido
- **Documento base de negocio:** `<Referencia al PRD>`
- **Acuerdo de alcance vigente:** `<Referencia al documento de Alcance Mínimo y nivel acordado>`
- **Recorrido de punta a punta cubierto:** `<Programas y convocatoria → Postulación y elegibilidad → Evaluación y ranking → Otorgamiento y formalización → Desembolsos → Auditoría>`
- **Resumen cuantitativo:** `<15 Requerimientos Funcionales | 50 Historias de Usuario | 186 puntos Fibonacci>`

### 1.3 Exclusiones Explícitas y Recortes del Alcance
| Categoría | Elementos excluidos / recortados | Motivo / Referencia |
| :--- | :--- | :--- |
| **Fuera de alcance del proyecto completo** | `<Ej. Procesamiento bancario en línea, portal de donantes, integración académica en tiempo real, app nativa>` | `<PRD>` |
| **Recortes de requerimientos en este nivel** | `<Ej. Lista de espera, renovaciones, suspensión/revocación, conflicto de interés, visibilidad entre evaluadores>` | `<Acuerdo Nivel A>` |
| **Exenciones técnicas** | `<Ej. 2FA en login, SignalR en tiempo real, tareas masivas en segundo plano>` | `<Acuerdo Nivel A>` |

### 1.4 Requerimientos Reemplazados por Datos Semilla (`Seed Data`)
| RF Excluido | Entidad / Datos Semilla | Mínimos requeridos para pruebas y demo E2E |
| :--- | :--- | :--- |
| `<RF-13>` | `<Lista de donantes>` | `<Cantidad mínima de donantes precargados>` |
| `<RF-14>` | `<Universidades aliadas y carreras elegibles>` | `<Universidades, carreras y matrícula de referencia (unidad definida en Sección 7.3)>` |
| `<RF-37>` | `<Usuarios con rol precargado>` | `<2+ Coordinadores, 2+ Admin. Financieros, 2+ Evaluadores, 1 Dirección, 2+ Postulantes>` |
| `<RF-38>` | `<Periodo académico actual>` | `<1 periodo académico activo vigente>` |

---

## 2. Marco de Trabajo (Cascada Iterativa con Reducción de Riesgos)

> *Instrucción: Adaptado del enfoque de Cascada con Reducción de Riesgos (modelo híbrido lineal con retrocesos controlados en caso de hallazgos o fallos de integración). Justifica por qué este modelo es el adecuado para un equipo de 2 personas con requerimientos ya validados y un plazo acotado de entrega.*

### 2.1 Justificación del Enfoque
`<Explicar por qué, dado el horizonte acotado de entrega (<fecha inicio> → <fecha entrega>) y un alcance cerrado y auditado (Nivel A — 15 RF / 50 HU), se adopta una Cascada Iterativa con Reducción de Riesgos en lugar de Sprints ceremoniales: se mitigan tempranamente los riesgos críticos de negocio y arquitectura en Inicio/Análisis/Diseño, se ejecuta de forma lineal y estructurada la implementación guiada por OpenSpec, y se admiten retrocesos controlados ante cualquier inconsistencia o error de integración.>`

### 2.2 Esquema del Ciclo de Vida de Desarrollo (CVDS)
```mermaid
flowchart LR
    F1["1. Inicio y Mitigación\nde Riesgos\n(Alcance Nivel A)"] --> F2["2. Análisis\n(50 HU + ERS)"]
    F2 --> F3["3. Diseño\n(DDD + DAS + API + BD)"]
    F3 --> F4["4. Especificación IA\n(OpenSpec 15 RF)"]
    F4 --> F5["5. Implementación\ny Pruebas\n(C# + Next.js + TDD)"]
    F5 --> F6["6. Integración y\nDemo E2E"]

    F2 -. "Ajuste de alcance/riesgo" .-> F1
    F3 -. "Refinamiento de requisitos" .-> F2
    F5 -. "Corrección técnica/interfaz" .-> F3
    F6 -. "Ajuste de integración" .-> F5
```

### 2.3 Fases, Actividades, Retrocesos y Entregables
| Etapa | Tipo | Actividades principales | Criterio de retroceso (iteración) | Entregable(s) clave |
| :--- | :--- | :--- | :--- | :--- |
| **1. Inicio** | Iterativa (reducción de riesgos) | Confirmar Nivel A y stack con el profesor; identificar riesgos (concurrencia, doble descuento, plazo). | Riesgo de alcance o restricción técnica no resuelta. | Confirmación Nivel A y Contexto Maestro. |
| **2. Análisis** | Iterativa con retroceso | Redactar, auditar y consolidar las 50 HU; formalizar el ERS (reglas, estados, RNF). | Inconsistencia entre HU o hueco frente al Nivel A. | Catálogo Consolidado de 50 HU + **ERS**. |
| **3. Diseño** | Lineal con retroceso controlado | Definir Modelo de Dominio (DDD), DAS (Clean/Hexagonal y Puertos/Adaptadores), esquema PostgreSQL + *seeds*, wireframes y Contrato API. | Ambigüedad funcional detectada al modelar agregados o API. | Modelo de Dominio (DDD) + **DAS** + Contrato API + Esquema BD/Seeds. |
| **4. Especificación IA** | Lineal por RF | Configurar Kit de IA del repo y redactar las especificaciones OpenSpec (`proposal`, `specs`, `design`, `tasks`) para los 15 RF. | Desajuste de contrato contra DDD/DAS. | Kit de IA + 15 cambios **OpenSpec**. |
| **5. Implementación y Pruebas** | Lineal con retroceso controlado | Implementar backend C# (.NET Core), adaptadores externos, frontend React/Next.js, pruebas unitarias y prueba de concurrencia. | Fallo en pruebas unitarias, concurrencia o integración API. | Código fuente + Pruebas Unitarias + Prueba de Concurrencia. |
| **6. Validación y Demo E2E** | Cierre iterativo | Ejecutar el guion completo desde convocatoria hasta desembolso y auditoría; corregir defectos finales. | Error en recorrido E2E. | Sistema operativo + Guion de Demostración E2E. |

### 2.4 Cronograma General (Planificación hasta la Entrega)
| Etapa | Fecha Inicio | Fecha Fin | Responsables | Entregable verificable |
| :--- | :--- | :--- | :--- | :--- |
| **Análisis (HU + ERS)** | `<DD/MM>` | `<DD/MM>` | `<Equipo>` | `<Catálogo 50 HU + ERS v1.0>` |
| **Diseño (DDD + DAS + API + BD/Seeds)** | `<DD/MM>` | `<DD/MM>` | `<Equipo>` | `<DDD + DAS + Seeds + Contrato API>` |
| **OpenSpec + Implementación (Etapas 1–3)** | `<DD/MM>` | `<DD/MM>` | `<Reparto>` | `<RF-11,12,02,01,03,04,06,07,08,09>` |
| **OpenSpec + Implementación (Etapas 4–6)** | `<DD/MM>` | `<DD/MM>` | `<Reparto>` | `<RF-15,16,19,20,35 + Concurrencia>` |
| **Integración, Pruebas y Ensayo Demo E2E** | `<DD/MM>` | `<07/01>` | `<Equipo>` | `<Demo E2E lista para evaluación>` |

---

## 3. Actores, Roles Precargados y Lenguaje Ubicuo

### 3.1 Matriz de Actores y Permisos de Alto Nivel
| Actor / Rol | Tipo | Responsabilidades principales | Restricciones de acceso clave |
| :--- | :--- | :--- | :--- |
| `<Nombre del rol>` | `<Interno / Externo / Sistema>` | `<Acciones permitidas y RFs asociados>` | `<Qué NO puede ver ni modificar>` |

### 3.2 Glosario de Negocio (Lenguaje Ubicuo para DDD y OpenSpec)
| Término de Dominio | Definición precisa | Concepto DDD sugerido |
| :--- | :--- | :--- |
| `<Término>` | `<Definición sin ambigüedades>` | `<Agregado / Entidad / Value Object>` |

---

## 4. Reglas de Negocio Transversales y Máquina de Estados

### 4.1 Reglas de Negocio Transversales (Invariantes)
- **`RNT-01` — `<Nombre de la regla>`:** `<Descripción precisa, fórmula o invariante verificable y RFs impactados.>`
- **`RNT-02` — `<Modelo contable de dos saldos sin doble descuento>`:** `<Invariante, fórmulas y doble tope en desembolsos.>`
- **`RNT-03` — `<Inmutabilidad de equidad tras apertura de convocatoria>`:** `<Parámetros bloqueados vs. editables.>`
- **`RNT-04` — `<Postulaciones paralelas y no doble beca activa>`:** `<Regla de independencia entre programas.>`
- **`RNT-05` — `<Ejecución síncrona/determinista e idempotencia>`:** `<Sin tareas en segundo plano; liberación única.>`
- **`RNT-06` — `<Auditoría atómica append-only y actores válidos>`:** `<Rollback si falla auditoría; actores permitidos.>`

### 4.2 Máquina de Estados Oficial (Nivel A)

#### A. Entidad `Postulación`
| Estado Origen | Estado Destino | Disparador (RF / HU) | Condición / Nota |
| :--- | :--- | :--- | :--- |
| `<Estado A>` | `<Estado B>` | `<RF-XX-HU-Y>` | `<Precondición o si es terminal>` |

- **Estados prohibidos en Nivel A:** `<Retirada, Renovada>`

#### B. Entidades `Beca` y `OfertaOtorgamiento`
| Entidad | Estados permitidos | Transiciones válidas | Regla de impacto en saldos / cupos |
| :--- | :--- | :--- | :--- |
| `Beca` | `Otorgada`, `Activa` | `Otorgada → Activa` | `<Solo contabiliza Activa u Otorgada con oferta Vigente>` |
| `OfertaOtorgamiento` | `Vigente`, `Aceptada`, `Rechazada`, `Vencida` | `Vigente → Aceptada / Rechazada / Vencida` | `<Ofertas Rechazada/Vencida excluidas de comprometido y cupo>` |

- **Estados prohibidos en `Beca` (Nivel A):** `<Suspendida, Revocada, Concluida, Renovada (no crear enums Anulada/Cancelada en EstadoBeca)>`

---

## 5. Especificación Funcional por Etapa del Flujo de Negocio (HU)

> *Instrucción: Organiza los 15 RF y 50 HU de forma lineal siguiendo el recorrido de negocio de punta a punta (sin ceremonias de Sprint). Presenta primero la Matriz Maestra de Trazabilidad y luego una ficha Canvas concisa por cada RF, remitiendo al detalle Gherkin completo en el **Anexo A (Catálogo Consolidado de 50 HU)**.*

### 5.1 Matriz Maestra de Trazabilidad (`Etapa ↔ RF ↔ HU ↔ OpenSpec`)

| Etapa del Flujo | RF | ID HU | Título de la Historia | MoSCoW | Prio. (Fib.) | Esf. (Fib.) | Dependencias (HU / Seeds) | Cambio OpenSpec |
| :--- | :--- | :--- | :--- | :--- | :---: | :---: | :--- | :--- |
| `<Etapa 1>` | `<RF-XX>` | `<RF-XX-HU-Y>` | `<Título>` | `<Debe tener>` | `<21>` | `<5>` | `<RF-AA-HU-B, RF-37>` | `<rf-xx-nombre>` |

### 5.2 Fichas Funcionales por Etapa (Formato Canvas Ágil)

> *Instrucción: Agrupar en las 6 etapas del flujo Nivel A: (1) Programas y Convocatorias, (2) Postulación y Elegibilidad, (3) Evaluación y Ranking, (4) Otorgamiento y Formalización, (5) Desembolsos, (6) Transversal / Auditoría.*

#### 5.2.1 `<Etapa N — Nombre de la Etapa>`

##### `<RF-XX — Nombre del Requerimiento>` *(HUs: `<RF-XX-HU-1..K>`)*

| 1. Declaración Funcional (Síntesis HU) | 2. Conversación, Reglas y Dependencias | 3. Criterios de Aceptación Clave y Referencia |
| :--- | :--- | :--- |
| **Actores:** `<Roles>`<br>**Objetivo:** `<Síntesis de lo que permite el RF en Nivel A.>`<br>**Valor:** `<Beneficio de negocio verificable.>` | **Reglas evaluadas:** `<Invariantes obligatorias del RF.>`<br>**Recortes Nivel A:** `<Qué se excluye expresamente.>`<br>**Dependencias:** `<HU previas y datos semilla.>` | **Escenarios clave:** `<Camino feliz + validaciones/errores críticos + concurrencia/seguridad si aplica.>`<br>**Detalle Gherkin completo:** `Anexo A — RF-XX-HU-1..K`<br>**OpenSpec:** `openspec/changes/<rf-xx-...>/` |

---

## 6. Requisitos Suplementarios (ISO/IEC 25010)

> *Instrucción: Completar las **8 categorías oficiales de la cátedra** con IDs trazables (`RNF-01` a `RNF-20`), redacción verificable y criterio de prueba. No dejar ninguna categoría vacía.*

### 6.1 Eficiencia de Desempeño
- **`RNF-01` — `<Nombre>`:** `<Descripción medible y criterio de verificación.>`

### 6.2 Compatibilidad
- **`RNF-02` — `<Compatibilidad con navegadores web>`:** `<Navegadores soportados.>`
- **`RNF-03` — `<Interoperabilidad con servicios externos>`:** `<Compatibilidad con Firebase Storage, servicio de correo y mecanismo de OTP.>`

### 6.3 Capacidad de Interacción
- **`RNF-04` — `<Prevención de errores en entrada de datos>`:** `<Validación de formatos, rangos y campos obligatorios.>`
- **`RNF-05` — `<Retroalimentación clara y estados vacíos>`:** `<Mensajes descriptivos, motivos de no elegibilidad y estados vacíos.>`
- **`RNF-06` — `<Accesibilidad y navegación por rol>`:** `<Usabilidad en conectividad limitada y vistas por rol.>`

### 6.4 Fiabilidad
- **`RNF-07` — `<Integridad transaccional y atomicidad>`:** `<Cambios de estado + presupuesto/cupo + auditoría atómicos.>`
- **`RNF-08` — `<Consistencia bajo concurrencia>`:** `<Cero sobregiros ni saldos negativos bajo peticiones simultáneas.>`
- **`RNF-09` — `<Idempotencia y disponibilidad en ventanas críticas>`:** `<Liberación única y estabilidad en convocatorias/evaluación.>`

### 6.5 Seguridad
- **`RNF-10` — `<Control de acceso por rol precargado>`:** `<Autorización obligatoria en backend para cada operación.>`
- **`RNF-11` — `<Confidencialidad de datos socioeconómicos y protección de datos>`:** `<Aislamiento de ingresos y composición familiar.>`
- **`RNF-12` — `<Confirmación con OTP en operaciones financieras sensibles>`:** `<OTP de un solo uso vigente para confirmar desembolsos.>`
- **`RNF-13` — `<Pistas de auditoría inmutables (append-only)>`:** `<Prohibición absoluta de edición o eliminación de auditoría.>`

### 6.6 Mantenibilidad
- **`RNF-14` — `<Separación de responsabilidades y pruebas automatizadas>`:** `<Reglas de dominio probables de forma aislada y trazabilidad OpenSpec.>`
- **`RNF-15` — `<Estándares de código y documentación técnica>`:** `<Legibilidad, convenciones y trazabilidad hacia OpenSpec.>`

### 6.7 Flexibilidad
- **`RNF-16` — `<Desacoplamiento de integraciones externas>`:** `<Capacidad de sustituir proveedores externos (almacenamiento, correo, OTP) sin impactar el núcleo de negocio.>`
- **`RNF-17` — `<Configurabilidad del negocio y diseño responsivo>`:** `<Programas, rúbricas y convocatorias configurables; interfaz web adaptable.>`

### 6.8 Protección
- **`RNF-18` — `<Prevención de acciones irreversibles sin confirmación>`:** `<Confirmación explícita (y OTP cuando aplica) en acciones críticas.>`
- **`RNF-19` — `<Bloqueos temporales y de integridad de equidad>`:** `<Inmutabilidad de rúbrica y parámetros del programa tras apertura/inicio de evaluación.>`

---

## 7. Interfaces Externas, Restricciones del Cliente y Parámetros de Dominio

> *Instrucción: Esta sección especifica únicamente las **restricciones e interfaces externas exigidas por el cliente** (el **qué**). El diseño arquitectónico detallado —capas Clean/Hexagonal, nombres de interfaces de Puertos y Adaptadores en C# (`IDocumentStoragePort`, `IEmailNotificationPort`, `IOtpDeliveryPort`), diagramas C4 y estrategia de bloqueo en PostgreSQL— pertenece al **DAS (Documento de Arquitectura de Software)**.*

### 7.1 Restricciones Tecnológicas y de Integración del Cliente
| Integración / Restricción | Requisito funcional/técnico exigible (Qué) | Artefacto donde se diseña (Cómo) |
| :--- | :--- | :--- |
| **Almacenamiento de documentos (`RF-03`)** | Alojar documentos exclusivamente en Firebase Storage (se acepta emulador); prohibido almacenamiento paralelo. | DAS (Puerto y Adaptador de Almacenamiento) |
| **Notificación por correo electrónico** | Integración desacoplada para correo (p. ej. envío de OTP o notificación de carta en `RF-15`). En `RF-15-HU-1`, el envío es **no bloqueante / post-commit** (su fallo no revierte el otorgamiento ni la auditoría). | DAS (Puerto y Adaptador de Correo) |
| **Código de un solo uso — OTP (`RF-20`)** | Exigir validación de OTP vigente de un solo uso antes de confirmar un desembolso (envío simulado permitido). | DAS (Puerto y Adaptador de OTP) |
| **Consistencia bajo concurrencia** | Garantizar atomicidad y demostrar al menos un caso real sin sobregiros (`RF-12-HU-3` y/o `RF-20-HU-2`). | DAS + Esquema PostgreSQL |
| **Plataforma acordada** | Backend/Dominio/Pruebas en C# (.NET Core), Frontend en React + Next.js, Base de Datos en PostgreSQL, IA solo vía OpenSpec. | DAS + Contrato API |

### 7.2 Parámetros Funcionales de Dominio Cerrados
> *Instrucción: Cerrar aquí parámetros funcionales que afectan los cálculos y fechas del dominio (sin invadir el diseño interno del DAS).*

| Parámetro | Definición acordada | RFs impactados |
| :--- | :--- | :--- |
| **Moneda oficial** | `<Ej. USD ($), precisión a 2 decimales>` | `RF-11`, `RF-12`, `RF-15`, `RF-19`, `RF-20` |
| **Zona horaria y reloj oficial** | `<Ej. Hora oficial del servidor en UTC; evaluación/visualización en America/Caracas (UTC-4)>` | `RF-02-HU-3`, `RF-15-HU-3`, `RF-16-HU-3` |
| **Unidad y fórmula de matrícula (`RF-14`)** | `<Ej. Matrícula por periodo completo; total=100%, parcial=%×matrícula, monto fijo=mensual×duración>` | `RF-09-HU-2`, `RF-11-HU-1`, `RF-15-HU-1`, `RF-19-HU-1` |
| **Acceso con usuarios precargados (sin `RF-37`/2FA)** | `<Ej. Autenticación/selección simple sobre cuentas semilla precargadas con rol asignado>` | Todos los RF |

---

## 8. Anexos y Puente hacia Diseño (DDD / DAS) y OpenSpec

### 8.1 Anexo Único Consolidado de Historias de Usuario
- **Anexo A — Catálogo Consolidado de Historias de Usuario (Nivel A):** `<historias_de_usuario_consolidadas_ascenso.md / .docx>` — Documento unificado del equipo con los **15 RF y 50 HU** (186 pts Fibonacci) ordenados secuencialmente según el flujo de negocio de punta a punta (`RF-11` → `RF-12` → `RF-02` → `RF-01` → `RF-03` → `RF-04` → `RF-06` → `RF-07` → `RF-08` → `RF-09` → `RF-15` → `RF-16` → `RF-19` → `RF-20` → `RF-35`), incluyendo criterios Gherkin completos, lista INVEST y tarjetas Anverso/Reverso.

### 8.2 Mapa de Trazabilidad `ERS → Artefactos Posteriores`
| Sección del ERS | Alimenta directamente a |
| :--- | :--- |
| **Secciones 1, 2 y 5 (Alcance, Marco de Trabajo, Matriz HU)** | `proposal.md` y `tasks.md` de cada cambio OpenSpec (15 RF) |
| **Secciones 3 y 4 (Lenguaje Ubicuo, RNT, Máquina de Estados)** | **Modelo de Dominio (DDD)** y `specs/` en OpenSpec |
| **Secciones 6 y 7 (RNF ISO 25010, Interfaces Externas, Parámetros)** | **DAS** (Puertos y Adaptadores, C4, Concurrencia PostgreSQL), Contrato API y `design.md` en OpenSpec |
| **Anexo A (Catálogo Consolidado de 50 HU)** | Escenarios de aceptación en `specs/` y casos de pruebas unitarias / concurrencia |
