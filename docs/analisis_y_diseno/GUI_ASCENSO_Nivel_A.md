# Especificación de Interfaz Gráfica de Usuario (GUI)
## ASCENSO — Plataforma de Becas y Ayudas Estudiantiles

| Campo | Valor |
| :--- | :--- |
| **Institución** | Universidad Católica Andrés Bello (UCAB) — Escuela de Ingeniería Informática |
| **Materia / Profesor** | Desarrollo de Software — Prof. Bismarck Ponce |
| **Versión del Documento** | 1.0 |
| **Fecha de Emisión** | 28/12/2026 |
| **Fecha Objetivo de Entrega** | 07/01/2027 |
| **Alcance Oficial** | Nivel A — Equipos de 2 integrantes (15 RF / 50 HU / 14 Pantallas Mínimas) |
| **Autores / Equipo** | González, Ramsés; Mora, Jesús |
| **Documentos Base** | `ERS_ASCENSO_Nivel_A.md` (v1.0), `Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` (v1.0), `DAS_ASCENSO_Nivel_A.md` (v1.0) y Catálogo Consolidado (50 HU) |
| **Estado** | Versión 1.0 — Lista para Kit de IA, OpenSpec e Implementación Next.js |

---

## Histórico de Revisiones

| Fecha | Versión | Descripción | Autor(es) |
| :--- | :---: | :--- | :--- |
| 28/12/2026 | 0.1 | Primer borrador formal de especificación GUI bajo enfoque V4 Híbrida Spec-Driven: selección de stack UI (Tailwind CSS + shadcn/ui), Design Tokens WCAG 2.2 AA, wireflow por roles, catálogo de 10 organismos reutilizables, fichas detalladas de las 14 pantallas mínimas y cobertura de RNF. | González, Ramsés; Mora, Jesús |
| 28/12/2026 | 1.0 | Promoción a versión formal v1.0 aprobada por el equipo y estandarizada en Markdown (`.md`) para integración directa con el Kit de IA, los 15 cambios OpenSpec y el desarrollo paralelo en Next.js (`web/`). | González, Ramsés; Mora, Jesús |

---

## Tabla de Contenido
- **Parte I — Sistema de Diseño, Tokens y Arquitectura Visual**
  1. [Propósito, Metodología V4 y Stack UI Recomendado](#1-propósito-metodología-v4-y-stack-ui-recomendado)
  2. [Identidad Visual, Design Tokens y Convenciones de Formato](#2-identidad-visual-design-tokens-y-convenciones-de-formato)
  3. [Arquitectura de Layouts, Navegación por Rol y Errores HTTP](#3-arquitectura-de-layouts-navegación-por-rol-y-errores-http)
  4. [Catálogo de Componentes Compartidos (Atomic Design)](#4-catálogo-de-componentes-compartidos-atomic-design)
- **Parte II — Especificación de las 14 Pantallas Mínimas (Fichas V4 Spec-Driven)**
  5. [Fichas de Pantalla — Acceso y Workspace Coordinador (P-01 a P-07)](#5-fichas-de-pantalla--acceso-y-workspace-coordinador-p-01-a-p-07)
  6. [Fichas de Pantalla — Postulante, Evaluador, Finanzas y Dirección (P-08 a P-14)](#6-fichas-de-pantalla--postulante-evaluador-finanzas-y-dirección-p-08-a-p-14)
- **Parte III — Cobertura de Calidad (RNF) y Puente hacia OpenSpec**
  7. [Matriz de Cobertura de Requisitos No Funcionales (GUI)](#7-matriz-de-cobertura-de-requisitos-no-funcionales-gui)
  8. [Guía de Arranque UI, Reglas del Kit de IA y Espacio Fase 6](#8-guía-de-arranque-ui-reglas-del-kit-de-ia-y-espacio-fase-6)

---

# Parte I — Sistema de Diseño, Tokens y Arquitectura Visual

## 1. Propósito, Metodología V4 y Stack UI Recomendado

### 1.1 Propósito y Frontera del Cliente Delgado
Este documento formaliza la identidad visual, el sistema de componentes y el diseño funcional de las **14 pantallas mínimas** de la capa web del **Proyecto ASCENSO (Nivel A)**, construida sobre **React 18+ / Next.js (App Router)** y **TypeScript**. Adopta la metodología **V4 Híbrida Spec-Driven / AI-Ready**, integrando *Design Tokens* (W3C DTCG), *Atomic Design*, principios de ergonomía de diálogo (**ISO 9241-110**), accesibilidad web (**WCAG 2.2 Nivel AA**) y contratos estructurados por pantalla orientados a **OpenSpec**.

> **Regla Arquitectónica de Cliente Delgado (`DAS` Sección 9.1):** El 100 % de las invariantes de negocio, control presupuestario, concurrencia (`xmin`), autorización RBAC y auditoría residen en el backend `.NET 8` (`Ascenso.Domain` / `Ascenso.Api`). La capa web Next.js **nunca** reemplaza las validaciones del servidor; únicamente provee validaciones preventivas de UX, manejo claro de respuestas `ProblemDetails` (RFC 7807) y renderizado seguro según el rol del JWT.

### 1.2 Stack UI Recomendado para Next.js (App Router)
Dado que el equipo está compuesto por dos integrantes con plazo de entrega el `07/01/2027` y desarrollo asistido por IA mediante OpenSpec, se selecciona el stack estándar moderno del ecosistema Next.js: **Tailwind CSS + shadcn/ui**. A diferencia de librerías monolíticas con estilos rígidos, `shadcn/ui` instala componentes accesibles (basados en Radix UI) directamente en `web/src/components/ui/` como código TypeScript propio, facilitando una estética institucional limpia, baja curva de aprendizaje y generación de código altamente predecible por agentes de IA.

| Capa UI | Librería Recomendada | Justificación para ASCENSO (Nivel A) |
| :--- | :--- | :--- |
| **Estilos y Tokens** | **Tailwind CSS (v3.4+ o v4)** | Variables CSS semánticas en `globals.css`; diseño responsivo rápido sin escribir hojas CSS extensas. |
| **Componentes UI** | **shadcn/ui (sobre Radix UI)** | Primitivas accesibles WCAG 2.2 AA (`Dialog`, `AlertDialog`, `Table`, `Badge`, `Tabs`, `Select`, `Sheet`, `Toast`) con control total del código. |
| **Iconografía** | **Lucide React** | Set ligero, uniforme y trazable (`1.5px` stroke) para estados, candados de solo lectura, alertas y acciones. |
| **Formularios y UX** | **React Hook Form + Zod** | Validación preventiva en tiempo real (suma 100 % en `RF-07`, 5 MB en `RF-03`, escala 0–20 en `RF-01`/`02`) conservando datos ante errores (`RNF-05`). |
| **Tablas Complejas** | **TanStack Table (o Table shadcn)** | Soporte limpio para ranking con línea de corte (`P-06`), programas (`P-02`/`P-12`) y cuotas mensuales (`P-13`). |
| **Notificaciones** | **Sonner (integrado en shadcn/ui)** | *Toasts* no intrusivos para confirmaciones exitosas y banners persistentes *inline* para errores `409`/`422`. |
| **Fechas y Moneda** | **`Intl.NumberFormat` / `date-fns-tz`** | Formateo determinista a USD (`$`) con 2 decimales y conversión desde UTC a `America/Caracas` (`UTC-4`). |

---

## 2. Identidad Visual, Design Tokens y Convenciones de Formato

La identidad visual de **Fundación Ascenso** proyecta sobriedad institucional, claridad financiera y jerarquía inmediata entre acciones operativas, estados de trámite y alertas de bloqueo. Todos los pares fondo/texto garantizan un contraste mínimo de **4.5:1** conforme a **WCAG 2.2 Nivel AA**.

> **Estados PROHIBIDOS en la UI (Nivel A):** `Retirada`, `Renovada`, `Suspendida`, `Revocada`, `Concluida`, `Anulada`, `Cancelada`, pantallas de `2FA` y flujos de `Lista de espera`.

### 2.1 Tabla de Design Tokens (Tailwind / CSS Variables)
| Token Semántico | Valor Hex (Fondo / Texto) | Uso Obligatorio en la Interfaz |
| :--- | :--- | :--- |
| **`brand-primary`** | `#1C4587` (Azul UCAB/Ascenso) | Header institucional, botones primarios, enlaces activos y foco de teclado. |
| **`brand-hover`** | `#0B5394` (Azul Intermedio) | Estado *hover* de botones primarios y encabezados secundarios (`H2`). |
| **`brand-subtle`** | `#E8F0FE` (Azul Hielo) | Fondo de ítem activo en sidebar, tarjetas informativas y resaltado de selección. |
| **`bg-canvas` / `surface`** | `#F8FAFC` / `#FFFFFF` | Fondo general de la aplicación (`#F8FAFC`) y tarjetas/modales elevados (`#FFFFFF`). |
| **`border-default`** | `#CBD5E1` (Gris Pizarra) | Bordes sutiles de `1px` en tarjetas, tablas e inputs (`radius: 8px` cards, `6px` inputs). |
| **`text-primary` / `muted`** | `#0F172A` / `#475569` | Texto principal de alta legibilidad y etiquetas auxiliares / subtítulos. |
| **`status-info`** | `#E0F2FE` / `#0369A1` | Estados iniciales o en curso neutro: `Recibida`, `Oferta Vigente`, `Cuota Pendiente`. |
| **`status-warning`** | `#FEF3C7` / `#B45309` | Estados en espera o atención: `En verificación`, `Beca Otorgada`, avisos de ventana temporal. |
| **`status-evaluation`** | `#E0E7FF` / `#3730A3` | Estado activo de revisión por comité: `En evaluación` y acento visual del workspace Evaluador. |
| **`status-success`** | `#D1FAE5` / `#047857` | Estados aprobados/concretados: `Postulación Otorgada`, `Beca Activa`, `Oferta Aceptada`, `Cuota Pagado`. |
| **`status-danger`** | `#FEE2E2` / `#B91C1C` | Estados negativos/incidencias: `No elegible`, `Rechazada`, `Fallido/Devuelto`, errores de validación. |
| **`status-conflict`** | `#FFF7ED` / `#C2410C` | Alertas de concurrencia optimista `409 Conflict` (`xmin`) exigiendo refresco de saldos. |
| **`status-readonly`** | `#F1F5F9` / `#334155` | Campos congelados, `Oferta Vencida` y vistas bloqueadas por equidad o reloj oficial. |
| **`status-audit`** | `#F3E8FF` / `#6B21A8` | Etiqueta de registros inmutables `Append-Only` y acento del workspace Dirección. |

### 2.2 Tipografía, Rejilla Responsiva y Formatos Cerrados
- **Tipografía Web:** Fuente sans-serif **`Inter`** (cargada vía `next/font/google`) para interfaz general (`H1 24px SemiBold`, `H2 18px SemiBold`, `Cuerpo 14px Regular`, `Etiquetas/Tablas 13px`) y **`JetBrains Mono`** (o clase Tailwind `tabular-nums`) para montos en USD, porcentajes, promedios y códigos OTP de 6 dígitos.
- **Rejilla y Responsividad (`RNF-03` / `RNF-18`):** Diseño optimizado para escritorio (`1280px–1440px`, sidebar fija de `240px` + contenedor principal máx. `1200px`) con adaptación limpia a pantallas portátiles/tablets (`>= 768px`, colapsando el sidebar a *Drawer* mediante componente `Sheet` de `shadcn/ui`). Probado en Chrome, Firefox y Edge.
- **Formatos Institucionales (`ERS` Sección 7.2):** Todo monto financiero se formatea en dólares estadounidenses con 2 decimales (ej. `$2,400.00`); toda marca temporal recibida en ISO-8601 UTC se presenta en hora local `America/Caracas` (`UTC-4`) con etiqueta explícita (ej. `15/12/2026 11:59 PM VET`); los promedios académicos usan escala `0.00–20.00` y las puntuaciones consolidadas `0.00–100.00`.

---

## 3. Arquitectura de Layouts, Navegación por Rol y Errores HTTP

La capa web implementa segregación estricta de rutas en Next.js App Router conforme al rol contenido en el token JWT retornado por `POST /api/v1/auth/login`. Ningún rol visualiza enlaces de menú ni componentes correspondientes a otro perfil (`RNF-07` / `RNF-11`).

### 3.1 Mapa de Navegación (Wireflow por Rol — 14 Pantallas)
```mermaid
flowchart TB
    LOGIN["P-01 Inicio de Sesión\n/login (JWT RF-37, sin 2FA)"]

    LOGIN --> C["COORDINADOR\n/coordinador/*"]
    LOGIN --> P["POSTULANTE / BECARIO\n/postulante/*"]
    LOGIN --> E["EVALUADOR\n/evaluador/*"]
    LOGIN --> F["ADMIN. FINANCIERO\n/finanzas/*"]
    LOGIN --> D["DIRECCIÓN\n/direccion/*"]

    C --> P02["P-02 Programas y Saldos\n/programas (RF-11, RF-12)"]
    C --> P03["P-03 Convocatoria\n/[id]/convocatoria (RF-02)"]
    C --> P04["P-04 Comité y Doble Eval.\n/[id]/comite (RF-06)"]
    C --> P05["P-05 Editor Rúbrica 100%\n/[id]/rubrica (RF-07)"]
    C --> P06["P-06 Ranking y Otorgamiento\n/[id]/ranking (RF-09, RF-15)"]
    C --> P07["P-07 Expediente y Auditoría\n/postulaciones/[id] (RF-01/03/35)"]

    P --> P08["P-08 Convocatorias y Postular\n/convocatorias (RF-02, RF-01)"]
    P --> P09["P-09 Docs Firebase y Elegib.\n/mis-postulaciones/[id] (RF-03, RF-04)"]
    P --> P10["P-10 Carta, Aceptar y Pagos\n/mi-beca/[becaId] (RF-15, RF-16, RF-19)"]

    E --> P11["P-11 Bandeja y Calificación\n/casos/[postulacionId] (RF-08)"]

    F --> P12["P-12 Saldos de Programas\n/programas (RF-11, RF-12)"]
    F --> P13["P-13 Calendario, OTP y Pagos\n/becas/[becaId]/desembolsos (RF-19, RF-20)"]

    D --> P14["P-14 Auditoría Inmutable\n/auditoria (RF-35 Solo Lectura)"]
```

### 3.2 Configuración del `RoleLayout` por Perfil Precargado (`RF-37`)
| Rol JWT (`RF-37`) | Ruta Inicial | Menú Lateral Visible | Regla de Aislamiento Visual |
| :--- | :--- | :--- | :--- |
| **`CoordinadorDePrograma`** | `/coordinador/programas` | Programas y Saldos (`P-02`), Convocatoria (`P-03`), Comité (`P-04`), Rúbrica (`P-05`), Ranking y Otorgamiento (`P-06`), Expediente/Auditoría (`P-07`). | Acento Azul (`#1C4587`). Sin botones de calificación ni de desembolso. |
| **`Postulante` / `Becario`** | `/postulante/convocatorias` | Convocatorias Vigentes (`P-08`), Mis Postulaciones y Documentos (`P-09`), Mi Beca y Pagos (`P-10`, visible si posee oferta/beca). | Acento Verde (`#047857`). Oculta presupuestos internos, ranking y auditoría. |
| **`Evaluador`** | `/evaluador/casos` | Mis Casos Asignados y Calificación (`P-11`). | Acento Índigo (`#4338CA`). Solo abre expedientes explícitamente asignados. |
| **`AdministradorFinanciero`** | `/finanzas/programas` | Consulta de Programas y Saldos (`P-12`), Desembolsos y OTP por Beca (`P-13`). | Acento Ámbar (`#B45309`). Prohibido acceso a datos socioeconómicos. |
| **`DireccionFundacion`** | `/direccion/auditoria` | Supervisión de Auditoría Inmutable (`P-14`). | Acento Púrpura (`#6B21A8`). 100 % solo lectura (cero controles de edición/borrado). |

### 3.3 Política Global de Manejo de Errores (`ProblemDetails` RFC 7807)
El cliente HTTP tipado (`web/src/lib/apiClient.ts`) intercepta todas las respuestas no-2xx del middleware global del backend (`.NET 8`) y las traduce a retroalimentación uniforme sin borrar nunca los datos ingresados en un formulario (`RNF-05` / `RNF-06`):

| Código HTTP | Origen en Backend (`.NET 8`) | Comportamiento Estándar en GUI Next.js |
| :---: | :--- | :--- |
| **`400 Bad Request`** | Validación de entrada (`FluentValidation`) | Mapea errores por campo debajo de cada input en rojo (`#B91C1C`) conservando intacto el estado del formulario. |
| **`401 Unauthorized`** | Token ausente o JWT expirado | Limpia contexto de sesión, redirige a `/login` y muestra aviso informativo `"Tu sesión ha expirado"`. |
| **`403 Forbidden`** | Rol no autorizado o titularidad ajena | Renderiza vista controlada de *Acceso Denegado* (o bloquea acción) sin exponer campos confidenciales ni datos de terceros. |
| **`404 Not Found`** | Recurso inexistente | Renderiza tarjeta de estado vacío/no encontrado con botón seguro de retorno al listado principal del rol. |
| **`409 Conflict`** | Concurrencia optimista (`xmin`) o unicidad duplicada | Muestra `AlertBanner` naranja persistente (`#FFF7ED`/`#C2410C`) con `detail` del servidor + botón `"Actualizar datos"` para recargar saldos/estado. |
| **`422 Unprocessable`** | Violación de regla de negocio de dominio | Muestra `AlertBanner` rojo *inline* explicando la invariante exacta (ej. suma != 100 %, plazo vencido, tope oferta excedido). |
| **`500` / Error de Red** | Fallo inesperado o indisponibilidad Firebase | *Toast* o alerta puntual con opción `"Reintentar"` sin colapsar la vista completa (especialmente en `RF-03` / `RF-08`). |

---

## 4. Catálogo de Componentes Compartidos (Atomic Design)

Para evitar duplicación visual entre los dos integrantes del equipo y maximizar la velocidad de implementación con OpenSpec, todas las pantallas se ensamblan a partir de estos **10 organismos reutilizables** ubicados en `web/src/components/`:

| Componente | Nivel Atomic | Comportamiento y Reglas UX Clave | Pantallas |
| :--- | :--- | :--- | :---: |
| **`RoleLayout`** | Organismo / Plantilla | Sidebar filtrada por JWT, topbar con usuario, badge de rol, periodo activo `"2026-2"` y botón Salir. | Todas excepto `P-01` |
| **`SaldoCard`** | Molécula financiera | Separa visualmente dos bloques sin mezclarlos: **(A)** `Presupuesto Disponible para Otorgar` + `Cupo Disponible`; **(B)** `Presupuesto Desembolsado` + `Saldo Pendiente por Desembolsar` (`RNT-02`). | `P-02`, `P-06`, `P-12`, `P-13` |
| **`StatusBadge`** | Átomo semántico | Renderiza píldoras tipadas para `EstadoPostulacion` (6), `EstadoBeca` (2), `EstadoOferta` (4) y `EstadoCuota` (3) con colores WCAG AA. | `P-02` a `P-14` |
| **`DocumentUploader`** | Organismo Firebase | Zona drag-and-drop con pre-validación inmediata (`PDF`/`JPG`/`PNG`, `<= 5 MB`), progreso, reemplazo en `Recibida` y descarga mediada autenticada con reintento ante fallo Firebase. | `P-07`, `P-09`, `P-11` |
| **`RubricWeightEditor`** | Organismo interactivo | Editor dinámico de filas (criterio, peso %, mín, máx), barra de suma en tiempo real (verde = 100 %, rojo != 100 %), bloqueo de último criterio y modo `readOnly` post-inicio. | `P-05` |
| **`RankingTable`** | Organismo de tabla | Tabla descendente de elegibles consolidados con costo referencial USD, línea divisoria roja punteada de corte (`cupo`/`presupuesto`/`cero`) y botones contextuales por zona. | `P-06` |
| **`OfferCardView`** | Organismo documental | Tarjeta estructurada e inmutable con los términos de la carta (monto, duración, condiciones de permanencia, fecha límite UTC-4) sin PDF en Firebase. | `P-10` *(preview `P-06`/`P-07`)* |
| **`OtpConfirmModal`** | Organismo modal 2 pasos | Dialog de confirmación de desembolso: Paso 1 (fecha, método, destinatario `Becario`/`Universidad`); Paso 2 (botón `Solicitar OTP` hacia Mailpit + input 6 dígitos + manejo `409`). | `P-13` |
| **`AuditTimeline`** | Organismo cronológico | Línea de tiempo vertical *append-only* mostrando tipo de decisión, estado anterior → nuevo, actor (`Coordinador`/`Postulante`/`Sistema`), fecha UTC-4 y justificación. Cero botones de edición/borrado. | `P-07`, `P-14` |
| **`ConfirmActionDialog`** | Molécula de protección | `AlertDialog` obligatorio (`RNF-19`) para toda acción irreversible (enviar evaluación, otorgar, rechazar, aceptar oferta, remover miembro, marcar devolución). | `P-04`, `P-06`, `P-10`, `P-11`, `P-13` |

---

# Parte II — Especificación de las 14 Pantallas Mínimas (Fichas V4 Spec-Driven)

Cada pantalla del catálogo oficial del DAS (Sección 9.3) se especifica mediante una **Ficha V4** compacta, trazable y directamente consumible por los archivos `design.md` de OpenSpec.

## 5. Fichas de Pantalla — Acceso y Workspace Coordinador (P-01 a P-07)

### `P-01` — Inicio de Sesión (`/login`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/login/page.tsx`<br>**Rol(es):** Público (6 perfiles semilla `RF-37`)<br>**RFs / HUs:** `RF-37` (dato semilla: login simple sin 2FA)<br>**Endpoints API:** `POST /api/v1/auth/login`<br>**Componentes:** `Card`, `Input`, `Button`, `AlertBanner` *(sin `RoleLayout`)* |
| **Esquema de Zonas** | `[Canvas centrado #F8FAFC]` → `[Tarjeta blanca 420px: Logo Fundación Ascenso + Subtítulo "Periodo 2026-2" + Input Correo + Input Contraseña + Botón "Iniciar Sesión" + Pie informativo sobre cuentas precargadas sin 2FA]`. |
| **Elementos y Acciones UX** | 1) Validación UX de formato de correo y contraseña no vacía antes de enviar. 2) Al autenticar, guarda JWT en `AuthContext` y redirige automáticamente a la ruta inicial del rol (Sección 3.2). 3) Botón de visibilidad de contraseña. No existe registro público ni paso de 2FA. |
| **Matriz de Estados Obligatorios** | • **Cargando:** Spinner en botón `"Ingresando..."` e inputs deshabilitados.<br>• **Vacío:** No aplica (formulario inicial limpio).<br>• **Solo Lectura / Bloqueo:** Si ya existe JWT válido en sesión, redirige automáticamente al workspace del rol.<br>• **Confirmación Irreversible:** No requiere.<br>• **Errores HTTP:** `401` → `AlertBanner` rojo inline `"Correo o contraseña incorrectos"` manteniendo el correo ingresado; `400` formato inválido inline. |

### `P-02` — Gestión y Saldos de Programas (`/coordinador/programas`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/coordinador/programas/page.tsx`<br>**Rol(es):** Coordinador de Programa (C/U/R)<br>**RFs / HUs:** `RF-11` (`HU-1`, `HU-2`, `HU-3`), `RF-12` (`HU-1`)<br>**Endpoints API:** `GET/POST /api/v1/programas`, `GET/PUT /api/v1/programas/{id}`, `GET /api/v1/programas/{id}/disponibilidad`, `GET /api/v1/catalogos/semilla`<br>**Componentes:** `RoleLayout`, `SaldoCard`, `StatusBadge`, `Dialog` (Crear/Editar), `Table` |
| **Esquema de Zonas** | `[Header + Botón "+ Nuevo Programa"]` → `[Tarjetas/Tabla de programas del periodo 2026-2 con SaldoCard resumido y accesos directos a Convocatoria (P-03), Comité (P-04), Rúbrica (P-05) y Ranking (P-06)]` → `[Drawer/Modal de Detalle y Edición]`. |
| **Elementos y Acciones UX** | 1) Formulario Crear/Editar: nombre único, multiselect donantes (`RF-13`), presupuesto USD (`> 0`), selector de cobertura (`Total` con tope opcional \| `Parcial` `0<p<100` \| `Monto fijo` mensual `> 0`), cupo entero (`> 0`), multiselect universidades/carreras (`RF-14`) y duración en meses (`> 0`). 2) Vista detalle despliega `SaldoCard` completo con dos saldos separados. 3) `"Cancelar"` descarta ediciones no guardadas (`RF-11-HU-3` Esc. 4). |
| **Matriz de Estados Obligatorios** | • **Cargando:** Skeleton de tarjetas de programas y `SaldoCard`.<br>• **Vacío:** `"Aún no existen programas de beca configurados para el periodo 2026-2"` + CTA `"+ Crear primer programa"` (`RF-11-HU-2`).<br>• **Solo Lectura / Bloqueo:** Si existe convocatoria abierta o postulaciones, `Cobertura`, `Parámetro`, `Duración` y `Universidades/Carreras` se renderizan deshabilitados con candado y tooltip de equidad (`RF-11-HU-3` Esc. 5 / `RNF-20`).<br>• **Confirmación Irreversible:** Confirmar descarte si hay cambios sin guardar.<br>• **Errores HTTP:** `409` nombre duplicado; `422` presupuesto < comprometido o cupo < ocupado (conservando valores); `403` denegado a roles externos. |

### `P-03` — Configuración de Convocatoria (`/coordinador/programas/[id]/convocatoria`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/coordinador/programas/[id]/convocatoria/page.tsx`<br>**Rol(es):** Coordinador de Programa<br>**RFs / HUs:** `RF-02` (`HU-1`, `HU-2`, `HU-4`)<br>**Endpoints API:** `POST /api/v1/programas/{id}/convocatoria`, `GET /api/v1/convocatorias`, `PUT /api/v1/convocatorias/{id}`<br>**Componentes:** `RoleLayout`, `StatusBadge`, `DateTimePicker` (UTC-4), `TagInput` (Documentos Obligatorios), `AlertBanner` |
| **Esquema de Zonas** | `[Breadcrumb Programa > Convocatoria + Badge Estado Temporal (Próxima / Abierta / Cerrada)]` → `[Bloque 1: 4 fechas UTC-4 (Apertura < Cierre Post. < Inicio Eval. < Cierre Eval.)]` → `[Bloque 2: Cupo publicado (<= cupo disp.), Promedio mínimo (0–20) y Documentos Obligatorios]` → `[Barra Cancelar / Publicar o Guardar]`. |
| **Elementos y Acciones UX** | 1) Validación UX inmediata del orden estricto de las 4 fechas dentro del periodo `2026-2` y promedio en `(0, 20]`. 2) Permite agregar/quitar documentos obligatorios exigiendo al menos 1. 3) Muestra la ventana de evaluación (visible solo al Coordinador) diferenciándola de la de postulación. |
| **Matriz de Estados Obligatorios** | • **Cargando:** Skeleton del formulario.<br>• **Vacío:** Si el programa no tiene ciclo publicado, inicia en modo `"Publicar Convocatoria"`.<br>• **Solo Lectura / Bloqueo:** Al alcanzarse la fecha oficial de apertura, todos los inputs pasan a `readOnly` con banner `"Convocatoria en curso o cerrada: edición bloqueada"` ocultando Guardar/Editar (`RF-02-HU-4` / `RNF-20`).<br>• **Confirmación Irreversible:** `ConfirmActionDialog` antes de publicar confirmando las 4 fechas en hora de Caracas.<br>• **Errores HTTP:** `409` ya existe un ciclo en el periodo; `422` fechas incoherentes, cupo > disponible o guardado tardío tras apertura. |

### `P-04` — Comité y Asignación Doble (`/coordinador/programas/[id]/comite`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/coordinador/programas/[id]/comite/page.tsx`<br>**Rol(es):** Coordinador de Programa<br>**RFs / HUs:** `RF-06` (`HU-1`, `HU-2`, `HU-3`, `HU-4`)<br>**Endpoints API:** `GET/PUT /api/v1/programas/{id}/comite`, `POST/DELETE /api/v1/programas/{id}/comite/miembros`, `POST /api/v1/programas/{id}/asignaciones`, `PUT /api/v1/postulaciones/{id}/asignaciones`<br>**Componentes:** `RoleLayout`, `Tabs`, `Select`, `StatusBadge`, `ConfirmActionDialog`, `Dialog` (Reasignación Atómica) |
| **Esquema de Zonas** | `[Tabs: "1. Comité Oficial" \| "2. Asignación de Doble Evaluación"]` → `[Tab 1: Selector filtrado solo a rol Evaluador (RF-37) + Tabla de miembros con conteo de casos y acción Remover]` → `[Tab 2: Tabla de postulaciones en "En verificación" con elegibilidad aprobada + Selectores Evaluador 1 y Evaluador 2 + Botón "Guardar Asignaciones"]`. |
| **Elementos y Acciones UX** | 1) Al elegir Evaluador 1 en una fila, se deshabilita ese mismo evaluador en Evaluador 2 (`RF-06-HU-2` Esc. 3). 2) Si el comité tiene `< 2` miembros, Tab 2 muestra banner de bloqueo. 3) Al remover un miembro con carga de trabajo (`RF-06-HU-4` Esc. 2), abre modal obligatorio para elegir un reemplazo distinto antes de confirmar atómicamente. |
| **Matriz de Estados Obligatorios** | • **Cargando:** Skeleton de tabla de evaluadores y postulaciones elegibles.<br>• **Vacío:** Tab 1 sin evaluadores: `"No hay evaluadores disponibles para asignar"` bloqueando guardado (`RF-06-HU-1` Esc. 3). Tab 2 sin elegibles: estado vacío informativo.<br>• **Solo Lectura / Bloqueo:** Si fecha >= Inicio de evaluación, ambas pestañas quedan en solo lectura con banner explicativo (`RF-06-HU-3/4`). Botón Remover deshabilitado si solo queda 1 miembro.<br>• **Confirmación Irreversible:** `ConfirmActionDialog` al remover miembro o confirmar reasignación.<br>• **Errores HTTP:** `422` comité vacío, `< 2` evaluadores distintos, postulación `No elegible` o edición post-inicio. |

### `P-05` — Editor de Rúbrica (100 %) (`/coordinador/programas/[id]/rubrica`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/coordinador/programas/[id]/rubrica/page.tsx`<br>**Rol(es):** Coordinador de Programa<br>**RFs / HUs:** `RF-07` (`HU-1`, `HU-2`, `HU-3`, `HU-4`, `HU-5`)<br>**Endpoints API:** `GET/PUT /api/v1/programas/{id}/rubrica`, `DELETE /api/v1/programas/{id}/rubrica/criterios/{critId}`<br>**Componentes:** `RoleLayout`, `RubricWeightEditor`, `ProgressBar` (Suma 100 %), `AlertBanner` |
| **Esquema de Zonas** | `[Banner estado temporal del ciclo]` → `[Medidor de Suma en Tiempo Real (0–100 %)]` → `[RubricWeightEditor: filas con Nombre, Descripción, Peso %, Puntaje Mín, Puntaje Máx y Quitar]` → `[Botones "+ Agregar criterio", "Cancelar" y "Guardar Rúbrica"]`. |
| **Elementos y Acciones UX** | 1) Recalcula la suma al instante; deshabilita `"Guardar"` mientras suma != 100 % o exista peso <= 0 o `min >= max` (`RF-07-HU-2`). 2) Deshabilita `"Quitar"` cuando queda 1 solo criterio activo (`RF-07-HU-5` Esc. 3). 3) `"Cancelar"` descarta cambios locales y restaura datos persistidos (`RF-07-HU-4` Esc. 3). |
| **Matriz de Estados Obligatorios** | • **Cargando:** Skeleton de filas de criterios.<br>• **Vacío:** Si no tiene rúbrica, inicia con 1 fila vacía y contador en `0 %`.<br>• **Solo Lectura / Bloqueo:** Si el periodo de evaluación ya inició o finalizó, muestra todo en `readOnly` y oculta `+ Agregar`, `Quitar` y `Guardar` (`RF-07-HU-3`).<br>• **Confirmación Irreversible:** Confirmación al descartar cambios o eliminar criterio.<br>• **Errores HTTP:** `422` suma != 100 %, peso <= 0, rango inválido, rúbrica vacía o guardado tardío al abrir evaluación (conservando datos en pantalla). |

### `P-06` — Ranking, Corte y Otorgamiento (`/coordinador/programas/[id]/ranking`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/coordinador/programas/[id]/ranking/page.tsx`<br>**Rol(es):** Coordinador de Programa<br>**RFs / HUs:** `RF-09` (`HU-1`, `HU-2`), `RF-15` (`HU-1`, `HU-3`, `HU-4`), `RF-12` (`HU-2`, `HU-3`), `RF-16` (`HU-3`)<br>**Endpoints API:** `GET /api/v1/programas/{id}/ranking`, `GET /api/v1/programas/{id}/disponibilidad`, `POST /api/v1/postulaciones/{id}/otorgar`, `POST /api/v1/postulaciones/{id}/rechazar`, `POST /api/v1/programas/{id}/ofertas/procesar-vencidas`<br>**Componentes:** `RoleLayout`, `SaldoCard`, `RankingTable`, `StatusBadge`, `Dialog` (Emitir Carta / Rechazar), `ConfirmActionDialog` |
| **Esquema de Zonas** | `[Header + Botón "Procesar ofertas vencidas"]` → `[SaldoCard enfocado en Presupuesto Disponible para Otorgar y Cupo Disponible]` → `[RankingTable descendente con línea divisoria roja punteada indicando motivo del corte]` → `[Modales de Emisión de Carta y Rechazo Justificado]`. |
| **Elementos y Acciones UX** | 1) Candidatos sobre la línea de corte habilitan `"Emitir Carta"` (modal con monto USD, duración, condiciones de permanencia, fecha límite UTC-4 y justificación obligatoria `RF-35`) y enlace a `P-07`. 2) Bajo la línea de corte habilitan `"Rechazar"` (justificación obligatoria `RF-15-HU-4`). 3) `"Procesar ofertas vencidas"` dispara liberación determinista e idempotente y actualiza `SaldoCard`. |
| **Matriz de Estados Obligatorios** | • **Cargando:** Skeleton de `SaldoCard` y filas de `RankingTable`.<br>• **Vacío:** `"Aún no existen postulaciones elegibles con el 100 % de evaluaciones consolidadas"`.<br>• **Solo Lectura / Bloqueo:** Si disponible == `$0` o cupo == `0`, línea de corte arriba del #1 con aviso ámbar y `"Emitir Carta"` deshabilitado (`RF-09-HU-2` Esc. 3). Casos ya `Otorgada`/`Rechazada` solo muestran `StatusBadge`.<br>• **Confirmación Irreversible:** `ConfirmActionDialog` obligatorio (`RNF-19`) en Emitir Carta y Rechazar, bloqueando si la justificación está vacía.<br>• **Errores HTTP:** `409 Conflict` (`xmin` en `RF-12-HU-3`): banner naranja `"Otro coordinador modificó el saldo/cupo del programa"` + recarga automática; `422` beca activa sobrevenida o fecha límite inválida. |

### `P-07` — Expediente y Auditoría del Caso (`/coordinador/postulaciones/[id]`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/coordinador/postulaciones/[id]/page.tsx`<br>**Rol(es):** Coordinador de Programa<br>**RFs / HUs:** `RF-01` (`HU-3`), `RF-03` (`HU-3`), `RF-04` (`HU-2`), `RF-35` (`HU-2`, `HU-3`)<br>**Endpoints API:** `GET /api/v1/postulaciones/{id}`, `GET /api/v1/postulaciones/{id}/documentos`, `GET /api/v1/postulaciones/{id}/documentos/{docId}/descargar`, `GET /api/v1/postulaciones/{id}/elegibilidad`, `GET /api/v1/postulaciones/{id}/auditoria`<br>**Componentes:** `RoleLayout`, `StatusBadge`, `Tabs`, `DocumentUploader` (solo lectura), `AuditTimeline` |
| **Esquema de Zonas** | `[Encabezado del Postulante + StatusBadge + Puntaje Consolidado]` → `[Tabs: "1. Perfil Completo (incluye Socioeconómico Confidencial)" \| "2. Documentos Firebase" \| "3. Elegibilidad y Evaluaciones" \| "4. Historial de Decisiones (AuditTimeline)"]`. |
| **Elementos y Acciones UX** | 1) Vista 100 % de solo lectura para revisión integral. 2) En Tab 2 descarga archivos mediante stream autenticado del backend (jamás URL pública). 3) En Tab 4 renderiza `AuditTimeline` cronológico sin ningún botón de editar ni eliminar (`RF-35-HU-3`). |
| **Matriz de Estados Obligatorios** | • **Cargando:** Skeleton de encabezado y pestaña activa.<br>• **Vacío:** Tab 4 sin decisiones: `"Aún no existen decisiones administrativas registradas para este estudiante"` (`RF-35-HU-2` Esc. 2).<br>• **Solo Lectura / Bloqueo:** Pantalla completamente de solo lectura; bloque de auditoría sellado con badge `"Inmutable (Append-Only)"`.<br>• **Confirmación Irreversible:** No aplica.<br>• **Errores HTTP:** `403` si accede rol sin permiso; fallo puntual de Firebase en Tab 2 muestra botón `"Reintentar"` solo en ese archivo sin bloquear el expediente. |

---

## 6. Fichas de Pantalla — Postulante, Evaluador, Finanzas y Dirección (P-08 a P-14)

### `P-08` — Catálogo de Convocatorias y Postulación (`/postulante/convocatorias`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/postulante/convocatorias/page.tsx`<br>**Rol(es):** Postulante<br>**RFs / HUs:** `RF-02` (`HU-2`, `HU-3`), `RF-01` (`HU-1`, `HU-2`)<br>**Endpoints API:** `GET /api/v1/convocatorias`, `GET /api/v1/catalogos/semilla`, `POST /api/v1/convocatorias/{id}/postulaciones`, `GET /api/v1/postulaciones/mias`<br>**Componentes:** `RoleLayout`, `StatusBadge`, `Card Grid`, `Dialog/Drawer` (Postulación), `AlertBanner` |
| **Esquema de Zonas** | `[Sección superior: "Mis Postulaciones Activas" con enlaces a P-09 y P-10]` → `[Grid de Tarjetas de Convocatorias 2026-2: nombre, cobertura, universidades/carreras, apertura/cierre UTC-4, documentos obligatorios, cupo, promedio mínimo y botón "Postularme"]` → `[Modal de Registro de Perfil y Postulación]`. |
| **Elementos y Acciones UX** | 1) Oculta completamente presupuesto interno y fechas de evaluación (`RF-02-HU-2` Esc. 1). 2) Modal captura los 7 campos mínimos (identificación, correo + teléfono, universidad y carrera desde `RF-14`, periodo `2026-2`, ingreso familiar `>= 0`, composición familiar `> 0`), estatus (`Matriculado`/`Admitido`) y promedio (`0–20`). 3) Permite postular en paralelo a distintos programas si no posee beca `Activa`. |
| **Matriz de Estados Obligatorios** | • **Cargando:** Skeleton de grid de convocatorias y lista de postulaciones propias.<br>• **Vacío:** `"Actualmente no existen convocatorias publicadas para el periodo vigente"` (`RF-02-HU-2` Esc. 3).<br>• **Solo Lectura / Bloqueo:** Convocatorias `"Próxima"` o `"Cerrada"` deshabilitan `"Postularme"` con fecha oficial (`RF-02-HU-3`). Si ya postuló a ese ciclo, cambia a `"Ver mi postulación (P-09)"`.<br>• **Confirmación Irreversible:** Resumen breve antes de enviar creando estado inicial `"Recibida"`.<br>• **Errores HTTP:** `409` postulación duplicada en el mismo ciclo; `422` fuera de ventana, universidad no aliada o beca `"Activa"` previa en `2026-2` (conserva datos). |

### `P-09` — Carga Documental Firebase y Elegibilidad (`/postulante/mis-postulaciones/[id]`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/postulante/mis-postulaciones/[id]/page.tsx`<br>**Rol(es):** Postulante (titular)<br>**RFs / HUs:** `RF-01` (`HU-3`), `RF-03` (`HU-1`, `HU-2`, `HU-3`), `RF-04` (`HU-1`, `HU-2`, `HU-3`)<br>**Endpoints API:** `GET /api/v1/postulaciones/{id}`, `GET/POST /api/v1/postulaciones/{id}/documentos`, `GET /api/v1/postulaciones/{id}/documentos/{docId}/descargar`, `POST /api/v1/postulaciones/{id}/enviar-verificacion`, `GET /api/v1/postulaciones/{id}/elegibilidad`<br>**Componentes:** `RoleLayout`, `StatusBadge`, `DocumentUploader`, `ProgressBar`, `AlertBanner`, `ConfirmActionDialog` |
| **Esquema de Zonas** | `[Banner Estado Actual + Stepper (Recibida → En verificación → En evaluación → Otorgada)]` → `[Bloque A: Tarjeta Resultado de Elegibilidad (si No elegible, alerta roja con todos los motivos de RF-04-HU-2)]` → `[Bloque B: Checklist Documental Obligatorio X/N + DocumentUploader + Botón "Enviar a Verificación"]` → `[Bloque C: Resumen solo lectura de mi perfil]`. |
| **Elementos y Acciones UX** | 1) Pre-validación inmediata en navegador de extensión (`PDF`/`JPG`/`PNG`) y tamaño `<= 5 MB` antes de tocar Firebase (`RNF-02`). 2) Reemplazo voluntario solo en `"Recibida"` con ciclo abierto. 3) `"Enviar a Verificación"` se habilita al 100 % y dispara síncronamente `RF-04` mostrando el resultado inmediato. 4) Oculta evaluadores, puntajes y ranking. |
| **Matriz de Estados Obligatorios** | • **Cargando:** Progreso por archivo en Firebase y spinner `"Verificando elegibilidad..."`.<br>• **Vacío:** Lista muestra todos los documentos requeridos con badge `"Faltante"`.<br>• **Solo Lectura / Bloqueo:** Al salir de `"Recibida"` o cerrarse el ciclo, se ocultan controles de subida/reemplazo y el botón `"Enviar a Verificación"`, dejando solo visualización (`RF-03-HU-1` Esc. 4).<br>• **Confirmación Irreversible:** `ConfirmActionDialog` al presionar `"Enviar a Verificación"` avisando que no podrá reemplazar archivos después.<br>• **Errores HTTP:** `400` archivo > 5 MB o formato inválido; `403` postulación ajena; `422` faltantes o ciclo cerrado; fallo Firebase mantiene estado previo y ofrece `"Reintentar"`. |

### `P-10` — Carta de Otorgamiento, Formalización y Pagos (`/postulante/mi-beca/[becaId]`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/postulante/mi-beca/[becaId]/page.tsx`<br>**Rol(es):** Postulante / Becario (titular)<br>**RFs / HUs:** `RF-15` (`HU-2`, `HU-3`), `RF-16` (`HU-1`, `HU-2`), `RF-19` (`HU-2`)<br>**Endpoints API:** `GET /api/v1/becas/{becaId}/carta`, `POST /api/v1/becas/{becaId}/aceptar`, `POST /api/v1/becas/{becaId}/rechazar`, `GET /api/v1/becas/{becaId}/calendario`<br>**Componentes:** `RoleLayout`, `OfferCardView`, `StatusBadge`, `ConfirmActionDialog`, `Dialog` (Rechazo opcional), `Table` (Solo Lectura) |
| **Esquema de Zonas** | `[Bloque 1: OfferCardView con términos completos, fecha límite UTC-4 y StatusBadge de Beca/Oferta]` → `[Barra de Decisión (solo si Oferta == Vigente): Botón verde "Aceptar Formalmente" + Botón rojo "Rechazar Oferta"]` → `[Bloque 2 (visible cuando Beca == Activa): Tabla cronológica de cuotas mensuales + Total Programado vs. Oferta]`. |
| **Elementos y Acciones UX** | 1) Al aceptar, el perfil pasa a Becario/a, la beca cambia a `"Activa"` y se habilita la consulta del calendario mensual (`RF-19-HU-2`). 2) Al rechazar, abre modal con campo de motivo opcional (si se deja vacío, el backend asigna justificación estándar auditable). 3) Nunca muestra puntajes, ranking ni saldos internos del programa. |
| **Matriz de Estados Obligatorios** | • **Cargando:** Skeleton de `OfferCardView` y tabla de cuotas.<br>• **Vacío:** Sin carta: `"No existe una carta de otorgamiento emitida para esta postulación"` (`RF-15-HU-2`). Beca activa sin cuotas: `"Aún no existen desembolsos programados para esta beca"` (`RF-19-HU-2`).<br>• **Solo Lectura / Bloqueo:** Si la oferta está `Aceptada`, `Rechazada` o `Vencida`, los botones de decisión desaparecen; el calendario es siempre 100 % solo lectura.<br>• **Confirmación Irreversible:** `ConfirmActionDialog` explícito (`RNF-19`) para Aceptar (advirtiendo compromiso y no doble beca activa) y Rechazar.<br>• **Errores HTTP:** `403` beca ajena; `409`/`422` intento de activar segunda beca paralela o aceptación tardía tras vencimiento (actualiza oferta a `Vencida`). |

### `P-11` — Bandeja y Calificación del Evaluador (`/evaluador/casos/[postulacionId]`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/evaluador/casos/[postulacionId]/page.tsx` *(y bandeja en `/evaluador/casos`)*<br>**Rol(es):** Miembro del Comité Evaluador (asignado)<br>**RFs / HUs:** `RF-08` (`HU-1`, `HU-2`, `HU-3`), `RF-09` (`HU-1` disparo)<br>**Endpoints API:** `GET /api/v1/evaluaciones/mis-casos`, `GET /api/v1/evaluaciones/casos/{postulacionId}`, `GET /api/v1/postulaciones/{id}/documentos/{docId}/descargar`, `POST /api/v1/evaluaciones/casos/{postulacionId}`<br>**Componentes:** `RoleLayout`, `StatusBadge`, `DocumentUploader` (solo descarga), `ConfirmActionDialog`, `AlertBanner` |
| **Esquema de Zonas** | `[Vista Bandeja: Lista de casos asignados con badge Pendiente/Revisado]` → `[Split View 2 columnas: Izquierda = Perfil + Bloque Confidencial Socioeconómico + Documentos Firebase; Derecha = Formulario de Rúbrica con puntaje + comentario por criterio + Botón "Enviar Calificación Definitiva"]`. |
| **Elementos y Acciones UX** | 1) Validación UX en tiempo real de rango `[min, max]` aceptando explícitamente `0` cuando `min == 0` (`RF-08-HU-3` Esc. 2). 2) Si faltan criterios o comentarios, resalta en rojo los faltantes conservando todo el trabajo escrito. 3) Descarga de documentos mediada por stream autenticado. |
| **Matriz de Estados Obligatorios** | • **Cargando:** Skeleton del *split view*; spinner individual por documento.<br>• **Vacío:** Bandeja sin asignaciones: `"Actualmente no tienes postulaciones asignadas para evaluación"`.<br>• **Solo Lectura / Bloqueo:** Si ya envió calificación o la ventana cerró, formulario en `readOnly` con etiqueta `"Revisado / Inmutable"` (`RF-08-HU-2`).<br>• **Confirmación Irreversible:** `ConfirmActionDialog` obligatorio (`RNF-19`): `"Una vez enviada, tu evaluación es definitiva e inmutable"`.<br>• **Errores HTTP:** `403` URL de postulación no asignada; `422` fuera de rango, incompleta o ventana cerrada; `409` concurrencia entre evaluadores simultáneos; fallo puntual Firebase ofrece `"Reintentar"` sin bloquear el formulario. |

### `P-12` — Consulta Presupuestaria Financiera (`/finanzas/programas`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/finanzas/programas/page.tsx`<br>**Rol(es):** Administrador Financiero<br>**RFs / HUs:** `RF-11` (`HU-2`), `RF-12` (`HU-1`)<br>**Endpoints API:** `GET /api/v1/programas`, `GET /api/v1/programas/{id}`, `GET /api/v1/programas/{id}/disponibilidad`<br>**Componentes:** `RoleLayout`, `SaldoCard`, `StatusBadge`, `Table` (Programas y Becas Activas) |
| **Esquema de Zonas** | `[Header "Supervisión Presupuestaria — Periodo 2026-2"]` → `[Listado de Programas en solo lectura con SaldoCard destacando los 2 saldos separados]` → `[Panel expandible de becas en estado "Activa" con enlace directo a P-13 ("Gestionar Desembolsos")]`. |
| **Elementos y Acciones UX** | 1) Muestra explícitamente la separación contable de dos saldos (`RNT-02`) para evidenciar ausencia de doble descuento. 2) Cero controles para crear/editar programas, ver expedientes socioeconómicos, rúbricas o auditoría. 3) Acceso directo a cada beca activa hacia `P-13`. |
| **Matriz de Estados Obligatorios** | • **Cargando:** Skeleton de tarjetas de programas y saldos.<br>• **Vacío:** `"No existen programas configurados o becas activas para seguimiento financiero en el periodo actual"`.<br>• **Solo Lectura / Bloqueo:** Vista 100 % informativa en solo lectura; destaca aviso si algún saldo llegó a `$0.00`.<br>• **Confirmación Irreversible:** No aplica.<br>• **Errores HTTP:** `403` si accede Postulante/Evaluador; `500` alerta con `"Reintentar"`. |

### `P-13` — Calendario Mensual, OTP y Desembolsos (`/finanzas/becas/[becaId]/desembolsos`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/finanzas/becas/[becaId]/desembolsos/page.tsx`<br>**Rol(es):** Administrador Financiero<br>**RFs / HUs:** `RF-19` (`HU-1`, `HU-2`, `HU-3`), `RF-20` (`HU-1`, `HU-2`, `HU-3`, `HU-4`)<br>**Endpoints API:** `GET/POST/PUT /api/v1/becas/{becaId}/calendario`, `POST /api/v1/cuotas/{cuotaId}/otp`, `POST /api/v1/cuotas/{cuotaId}/confirmar`, `POST /api/v1/cuotas/{cuotaId}/marcar-incidencia`, `POST /api/v1/cuotas/{cuotaId}/resolver-incidencia`<br>**Componentes:** `RoleLayout`, `SaldoCard`, `StatusBadge`, `Table`, `OtpConfirmModal`, `Dialog` (Programar/Editar, Marcar Incidencia, Resolver Incidencia) |
| **Esquema de Zonas** | `[Resumen Superior: Estado Beca + SaldoCard (Saldo Pendiente por Desembolsar y barra Desembolsado/Oferta) + Botón "Programar / Editar Cuotas Pendientes"]` → `[Tabla Cronológica de Cuotas Mensuales con acciones por estado]` → `[Panel Historial de Incidencias (append-only)]` → `[Modales: OtpConfirmModal, Marcar Fallido/Devuelto y Resolver Incidencia]`. |
| **Elementos y Acciones UX** | 1) Cuota `Pendiente`: habilita `"Confirmar con OTP"` (`OtpConfirmModal` 2 pasos distinguiendo `Becario` vs. `Universidad aliada`) y `"Marcar Fallido"`. 2) Cuota `Pagado`: edición bloqueada; habilita `"Reportar Devolución"` (restituye saldo). 3) Cuota `Fallido/Devuelto`: edición bloqueada; habilita `"Resolver Incidencia"` (nota obligatoria que devuelve a `Pendiente`). 4) En Demo E2E recuerda que el OTP llega a Mailpit (`:8025`). |
| **Matriz de Estados Obligatorios** | • **Cargando:** Skeleton de tabla; spinner en `"Enviando OTP..."` y `"Confirmando pago..."`.<br>• **Vacío:** Beca activa sin calendario: EmptyState + CTA `"+ Programar Calendario Mensual"` (`RF-19-HU-1`).<br>• **Solo Lectura / Bloqueo:** Si la beca está en `Otorgada`, bloquea programación. En edición (`RF-19-HU-3`), filas `Pagado` y `Fallido/Devuelto` aparecen en `readOnly`.<br>• **Confirmación Irreversible:** `OtpConfirmModal` exige código de 6 dígitos (`RNF-19`); `ConfirmActionDialog` para devolución bancaria.<br>• **Errores HTTP:** `409 Conflict` (`xmin` en `RF-20-HU-2`): alerta naranja dentro del modal sin borrar datos + `"Actualizar saldos"`; `422` OTP inválido/expirado (habilita `"Solicitar nuevo OTP"`), suma > oferta, tope global/individual excedido o motivo/nota vacía. |

### `P-14` — Supervisión de Auditoría Inmutable (`/direccion/auditoria`)
| Dimensión V4 | Especificación Funcional y Visual |
| :--- | :--- |
| **Metadatos y Trazabilidad** | **Archivo Next.js:** `web/src/app/direccion/auditoria/page.tsx`<br>**Rol(es):** Dirección de la Fundación *(y Coordinador vía `P-07`)*<br>**RFs / HUs:** `RF-35` (`HU-2`, `HU-3`)<br>**Endpoints API:** `GET /api/v1/postulaciones/{id}/auditoria` *(apoyado por selector de postulaciones del periodo)*<br>**Componentes:** `RoleLayout`, `AuditTimeline`, `StatusBadge`, `Input` (Buscador), `AlertBanner` |
| **Esquema de Zonas** | `[Header institucional púrpura + Badge "Registro Append-Only — Solo Lectura"]` → `[Barra de selección/búsqueda por estudiante o postulación]` → `[AuditTimeline cronológico: Tipo de Decisión, Estado Anterior → Nuevo, Actor (Coordinador / Postulante / Sistema Vencimiento Automático), Fecha/Hora UTC-4 y Justificación Completa]`. |
| **Elementos y Acciones UX** | 1) Permite filtrar rápidamente por estudiante/postulación para auditar el recorrido del periodo `2026-2`. 2) Omite por completo cualquier botón, menú o enlace de edición o eliminación física/lógica (`RF-35-HU-3`). 3) Nunca expone formularios de mutación. |
| **Matriz de Estados Obligatorios** | • **Cargando:** Skeleton de la línea de tiempo vertical.<br>• **Vacío:** Expediente sin eventos: `"Aún no existen decisiones registradas para este estudiante"` (`RF-35-HU-2` Esc. 2).<br>• **Solo Lectura / Bloqueo:** 100 % solo lectura para todos los roles autorizados, sin excepción (`RNF-14`).<br>• **Confirmación Irreversible:** No aplica.<br>• **Errores HTTP:** `403 Forbidden` si intenta acceder cualquier rol distinto de Dirección o Coordinador (`RF-35-HU-2` Esc. 3). |

---

# Parte III — Cobertura de Calidad (RNF) y Puente hacia OpenSpec

## 7. Matriz de Cobertura de Requisitos No Funcionales (GUI)

| RNF (`ERS`) | Atributo de Calidad | Materialización Verificable en la Capa Web |
| :--- | :--- | :--- |
| **`RNF-01` / `RNF-02`** | Desempeño y control carga `<= 5 MB` | Pre-validación de formato (`PDF`/`JPG`/`PNG`) y `<= 5 MB` en `DocumentUploader` antes de transferir a Firebase (`P-09`); *skeletons* en todas las cargas. |
| **`RNF-03` / `RNF-18`** | Compatibilidad y responsividad | Tailwind CSS + Radix UI (`shadcn/ui`) validados en Chrome, Firefox y Edge; sidebar colapsable a *Drawer* en pantallas portátiles. |
| **`RNF-05`** | Prevención de errores y retención de datos | React Hook Form + Zod en formularios críticos (`P-02`, `P-03`, `P-05`, `P-08`, `P-11`, `P-13`); respuestas `400`/`422` jamás limpian los campos llenados. |
| **`RNF-06`** | Retroalimentación clara y estados vacíos | *Empty States* explícitos en `P-02` a `P-14`; motivos claros de `No elegible` (`P-09`) y rechazos presupuestarios/`409` (`P-06`, `P-13`). |
| **`RNF-07` / `RNF-11`** | Navegación por rol y RBAC | `RoleLayout` filtra menús según rol del JWT; *guard* de rutas por prefijo (`/coordinador`, `/postulante`, `/evaluador`, `/finanzas`, `/direccion`) + manejo `403`. |
| **`RNF-09`** | Consistencia bajo concurrencia (UX) | Manejo visual dedicado de `409 Conflict` (`xmin`) en `P-06` (`RF-12-HU-3`) y `P-13` (`RF-20-HU-2`) con banner naranja y recarga automática de saldos. |
| **`RNF-12`** | Confidencialidad socioeconómica | Datos de ingreso/composición solo se renderizan en `P-07` (Coordinador), `P-09` (Postulante titular) y `P-11` (Evaluador asignado); ausentes en Finanzas/Dirección. |
| **`RNF-13`** | Verificación OTP en desembolsos | `OtpConfirmModal` de 2 pasos en `P-13` con reenvío de código ante OTP inválido/expirado y traza hacia Mailpit (`:8025`). |
| **`RNF-14`** | Auditoría inmutable (*append-only*) | `AuditTimeline` en `P-07` y `P-14` carece por diseño de cualquier botón o ruta de edición/eliminación. |
| **`RNF-19`** | Confirmación de acciones irreversibles | `ConfirmActionDialog` obligatorio antes de enviar evaluación (`P-11`), otorgar/rechazar (`P-06`), aceptar/rechazar beca (`P-10`) o confirmar/devolver pago (`P-13`). |
| **`RNF-20`** | Bloqueos temporales y de equidad | Modo `readOnly` con candado y banner explicativo en `P-02` (equidad), `P-03` (post-apertura), `P-04`/`P-05` (inicio evaluación) y `P-13` (cuotas pagadas/fallidas). |

---

## 8. Guía de Arranque UI, Reglas del Kit de IA y Espacio Fase 6

### 8.1 Convenciones para el Repositorio `web/` y Kit de IA (OpenSpec)
- **Inicialización uniforme:** Crear el proyecto `web/` con Next.js (App Router, TypeScript, Tailwind CSS) e inicializar `shadcn/ui` (`npx shadcn@latest init`) declarando los tokens semánticos de la Sección 2 en `web/src/app/globals.css`.
- **Reglas obligatorias para agentes IA (OpenSpec `design.md`):**
  1. Nunca duplicar fórmulas de negocio (costo referencial, normalización `0–100`, cálculo de saldos) en componentes React: consumir siempre los DTOs del backend.
  2. Prohibido renderizar estados o flujos del Nivel B (`Retirada`, `Renovada`, `Suspendida`, `Revocada`, `Concluida`, `2FA`, lista de espera).
  3. Toda petición mutante debe pasar por `web/src/lib/apiClient.ts` y contemplar estados `loading`, `400`, `403`, `409` y `422`.
- **División paralela entre integrantes:** Al compartir los 10 componentes de `web/src/components/` y los Design Tokens desde el inicio del bloque `4–5A`, un integrante puede construir `P-02`, `P-03`, `P-08`, `P-09` y `P-10` mientras el otro construye `P-04`, `P-05`, `P-06`, `P-07`, `P-11`, `P-12`, `P-13` y `P-14` manteniendo cohesión visual del 100 %.

### 8.2 Espacio Reservado para Evidencia Final (Fase 6 — Demo E2E `07/01/2027`)
> **Anexo B (Post-Implementación):** Una vez completada la implementación en los bloques `4–5A`, `4–5B` y `4–5C` y ensayado el guion E2E (*convocatoria → postulación → Firebase → evaluación → ranking → carta → aceptación → desembolso OTP → auditoría*), se incorporarán las capturas de pantalla reales de las 14 vistas ejecutándose sobre Chrome/Edge contra el entorno local Docker Compose.