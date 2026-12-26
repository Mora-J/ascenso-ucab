# Historias de Usuario — Proyecto ASCENSO (Nivel A)
**Módulos incluidos:** `RF-11`, `RF-12`, `RF-02`, `RF-01`, `RF-03`, `RF-04`, `RF-15`, `RF-16`  
**Alcance:** Nivel A (Equipos de 2 personas — 15 Requerimientos Funcionales)

---

# RF-11 — Registro y configuración de programas de becas

## RF-11-HU-1: Crear y configurar programa de beca

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-11-HU-1
- **Título:** Crear y configurar programa de beca
- **Relacionado con:** RF-11 (Registro y configuración de programas de becas)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-13 (dato semilla: lista de donantes), RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa,
- **QUIERO** crear y configurar un Programa de beca indicando su nombre, donante(s), presupuesto total, tipo de cobertura, cupo de becarios, universidades y carreras elegibles y duración,
- **PARA** habilitar un fondo de financiamiento válido sobre el cual se puedan publicar convocatorias y otorgar becas en el periodo académico actual.

### Reglas de Negocio y Restricciones Técnicas
- **Datos Obligatorios del Programa de Beca:** Todo Programa de beca registrado debe contar con nombre no vacío, al menos un donante asociado desde RF-13 (dato semilla: lista de donantes), presupuesto total estrictamente mayor a 0, tipo de cobertura válido con su parámetro referencial correspondiente, cupo de becarios entero estrictamente mayor a 0, al menos una Universidad aliada con su(s) carrera(s) elegible(s) desde RF-14 (dato semilla: universidades y carreras elegibles), y duración registrada como un número entero positivo en meses dentro del periodo académico actual (RF-38), alineada con la periodicidad mensual única de desembolsos.
- **Unicidad de Nombre en el Periodo Actual:** El nombre del Programa de beca debe ser único (insensible a mayúsculas y minúsculas) dentro del periodo académico actual (RF-38).
- **Asociación de Donantes sin Desglose de Aportes:** Un Programa de beca puede vincularse a uno o varios donantes del catálogo precargado (RF-13), registrando únicamente su asociación al programa.
- **Tipos de Cobertura y Parámetro Referencial:** El tipo de cobertura solo puede tomar uno de tres valores válidos y debe registrar su parámetro referencial para permitir el cálculo de cortes presupuestarios en el ranking:
  - `total`: cubre el 100% sobre la matrícula de referencia o monto referencial configurado (valor estrictamente mayor a 0).
  - `parcial`: registra un porcentaje referencial estrictamente mayor a 0% y menor a 100%.
  - `monto fijo`: registra un monto mensual referencial estrictamente mayor a 0.
- **Invariante Presupuestaria Inicial:** Al crearse el programa, su presupuesto disponible para otorgar inicia igual al presupuesto total asignado y tanto su presupuesto comprometido como su presupuesto desembolsado inician en 0, fijando el tope estricto que el total otorgado nunca podrá superar.
- **Control de Acceso:** La creación y configuración de programas de beca corresponde exclusivamente al perfil precargado con rol de Coordinador de programa (RF-37).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Creación y configuración exitosa de un programa de beca (Camino Feliz)**
- **Dado que** accedo con mi perfil precargado de Coordinador de programa en el periodo académico actual y existen donantes, universidades aliadas y carreras elegibles precargados,
- **Cuando** registro un nuevo Programa de beca con un nombre único en el periodo actual, selecciono uno o varios donantes precargados, defino un presupuesto total mayor a 0, elijo el tipo de cobertura (`total`, `parcial` o `monto fijo`) junto con su parámetro referencial válido, indico un cupo de becarios entero mayor a 0, selecciono las universidades aliadas y carreras elegibles, establezco la duración como un entero positivo en meses y confirmo el guardado,
- **Entonces** el sistema persiste el Programa de beca con presupuesto disponible para otorgar igual al presupuesto total asignado y cupo disponible igual al cupo configurado, y confirma el registro exitoso.

**Escenario 2: Rechazo por presupuesto, cupo, duración o cobertura inválidos (Escenario de Error / Validación)**
- **Dado que** me encuentro configurando un nuevo Programa de beca como Coordinador de programa,
- **Cuando** ingreso un presupuesto total menor o igual a 0, un cupo de becarios menor o igual a 0 (o no entero), una duración en meses menor o igual a 0 (o no entera), un tipo de cobertura no permitido o un parámetro referencial fuera de rango (por ejemplo, porcentaje de cobertura `parcial` igual a 0% o 100%, o monto mensual de `monto fijo` menor o igual a 0) e intento guardar,
- **Entonces** el sistema rechaza el registro, conserva los datos ingresados para su corrección y muestra un mensaje de error indicando los parámetros inválidos.

**Escenario 3: Rechazo por ausencia de campos obligatorios, donantes o elegibilidad académica (Escenario de Error / Integridad)**
- **Dado que** me encuentro creando un Programa de beca,
- **Cuando** dejo vacío el nombre o la duración, no asocio ningún donante precargado o no selecciono ninguna Universidad aliada con carreras elegibles, e intento guardar,
- **Entonces** el sistema bloquea el guardado sin crear el programa e indica exactamente cuáles datos obligatorios faltan por completar.

**Escenario 4: Rechazo por nombre de programa duplicado en el periodo actual (Escenario de Error / Unicidad)**
- **Dado que** ya existe un Programa de beca registrado en el periodo académico actual con el nombre "Beca Excelencia",
- **Cuando** intento crear un nuevo Programa de beca en el mismo periodo académico con el nombre "beca excelencia" (variando únicamente mayúsculas o minúsculas) y confirmo el guardado,
- **Entonces** el sistema bloquea el registro sin crear duplicados y muestra un mensaje de error indicando que ya existe un programa con ese nombre en el periodo académico actual.

**Escenario 5: Bloqueo de creación para perfiles no autorizados (Escenario Alternativo / Seguridad)**
- **Dado que** accedo a la plataforma con un perfil precargado cuyo rol es distinto de Coordinador de programa (por ejemplo, Administrador financiero o Postulante),
- **Cuando** intento ejecutar la creación de un nuevo Programa de beca,
- **Entonces** el sistema deniega la operación y muestra un mensaje indicando autorización insuficiente para configurar programas de beca.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-11-HU-1 |
| **Título** | Crear y configurar programa de beca |
| **Relacionado con** | RF-11 (Registro y configuración de programas de becas) |
| **Declaración** | **COMO** Coordinador de programa,<br>**QUIERO** crear y configurar un Programa de beca indicando su nombre, donante(s), presupuesto total, tipo de cobertura, cupo de becarios, universidades y carreras elegibles y duración,<br>**PARA** habilitar un fondo de financiamiento válido sobre el cual se puedan publicar convocatorias y otorgar becas en el periodo académico actual. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-13 (dato semilla: lista de donantes), RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Creación y configuración exitosa de un programa de beca**<br>• Dado que accedo con mi perfil precargado de Coordinador de programa en el periodo académico actual y existen donantes, universidades aliadas y carreras elegibles precargados,<br>• Cuando registro un nuevo Programa de beca con un nombre único en el periodo actual, selecciono uno o varios donantes precargados, defino un presupuesto total mayor a 0, elijo el tipo de cobertura (`total`, `parcial` o `monto fijo`) junto con su parámetro referencial válido, indico un cupo de becarios entero mayor a 0, selecciono las universidades aliadas y carreras elegibles, establezco la duración como un entero positivo en meses y confirmo el guardado,<br>• Entonces el sistema persiste el Programa de beca con presupuesto disponible para otorgar igual al presupuesto total asignado y cupo disponible igual al cupo configurado, y confirma el registro exitoso.<br><br>**Escenario 2: Rechazo por presupuesto, cupo, duración o cobertura inválidos**<br>• Dado que me encuentro configurando un nuevo Programa de beca como Coordinador de programa,<br>• Cuando ingreso un presupuesto total menor o igual a 0, un cupo de becarios menor o igual a 0 (o no entero), una duración en meses menor o igual a 0 (o no entera), un tipo de cobertura no permitido o un parámetro referencial fuera de rango (por ejemplo, porcentaje de cobertura `parcial` igual a 0% o 100%, o monto mensual de `monto fijo` menor o igual a 0) e intento guardar,<br>• Entonces el sistema rechaza el registro, conserva los datos ingresados para su corrección y muestra un mensaje de error indicando los parámetros inválidos.<br><br>**Escenario 3: Rechazo por ausencia de campos obligatorios, donantes o elegibilidad académica**<br>• Dado que me encuentro creando un Programa de beca,<br>• Cuando dejo vacío el nombre o la duración, no asocio ningún donante precargado o no selecciono ninguna Universidad aliada con carreras elegibles, e intento guardar,<br>• Entonces el sistema bloquea el guardado sin crear el programa e indica exactamente cuáles datos obligatorios faltan por completar.<br><br>**Escenario 4: Rechazo por nombre de programa duplicado en el periodo actual**<br>• Dado que ya existe un Programa de beca registrado en el periodo académico actual con el nombre "Beca Excelencia",<br>• Cuando intento crear un nuevo Programa de beca en el mismo periodo académico con el nombre "beca excelencia" (variando únicamente mayúsculas o minúsculas) y confirmo el guardado,<br>• Entonces el sistema bloquea el registro sin crear duplicados y muestra un mensaje de error indicando que ya existe un programa con ese nombre en el periodo académico actual.<br><br>**Escenario 5: Bloqueo de creación para perfiles no autorizados**<br>• Dado que accedo a la plataforma con un perfil precargado cuyo rol es distinto de Coordinador de programa (por ejemplo, Administrador financiero o Postulante),<br>• Cuando intento ejecutar la creación de un nuevo Programa de beca,<br>• Entonces el sistema deniega la operación y muestra un mensaje indicando autorización insuficiente para configurar programas de beca. |

---

## RF-11-HU-2: Consultar programas de beca configurados

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-11-HU-2
- **Título:** Consultar programas de beca configurados
- **Relacionado con:** RF-11 (Registro y configuración de programas de becas)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-11-HU-1, RF-13 (dato semilla: lista de donantes), RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa o Administrador financiero,
- **QUIERO** consultar el listado y el detalle de los programas de beca configurados con sus parámetros vigentes,
- **PARA** verificar los alcances, coberturas, cupos y presupuestos asignados antes de operar convocatorias, evaluaciones o desembolsos.

### Reglas de Negocio y Restricciones Técnicas
- **Información Mínima Desplegada:** La consulta debe exponer para cada Programa de beca su nombre, donante(s) asociados, presupuesto total asignado, tipo de cobertura (`total`, `parcial` o `monto fijo`), cupo máximo de becarios, universidades aliadas y carreras elegibles, y duración vigente en el periodo académico actual (RF-38).
- **Vista de Solo Lectura:** Esta operación es estrictamente informativa y no permite alterar ni eliminar los parámetros configurados del programa.
- **Control de Acceso por Rol Precargado:** La consulta de la configuración administrativa de los programas corresponde a los perfiles precargados de Coordinador de programa y Administrador financiero (RF-37); perfiles externos como Postulante o Becario/a no tienen acceso a la configuración presupuestaria interna de los programas.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Consulta exitosa de programas de beca configurados (Camino Feliz)**
- **Dado que** accedo con mi perfil precargado de Coordinador de programa o Administrador financiero y existe al menos un Programa de beca configurado en el periodo académico actual,
- **Cuando** solicito consultar los programas de beca y selecciono el detalle de uno de ellos,
- **Entonces** el sistema muestra en modo de solo lectura su nombre, donante(s) asociados, presupuesto total asignado, tipo de cobertura, cupo máximo de becarios, universidades aliadas y carreras elegibles, y duración configurada.

**Escenario 2: Visualización controlada cuando no existen programas registrados (Escenario Alternativo / Estado Vacío)**
- **Dado que** accedo como Coordinador de programa o Administrador financiero y aún no se ha registrado ningún Programa de beca en el periodo académico actual,
- **Cuando** ingreso a la consulta de programas de beca,
- **Entonces** el sistema presenta un estado vacío sin errores de carga e informa que aún no existen programas de beca configurados.

**Escenario 3: Bloqueo de consulta administrativa para roles no autorizados (Escenario de Error / Seguridad)**
- **Dado que** accedo a la plataforma con un perfil de Postulante o Becario/a sin permisos de gestión administrativa ni financiera,
- **Cuando** intento consultar la vista de configuración administrativa y presupuestos de los programas de beca,
- **Entonces** el sistema deniega el acceso, oculta los datos administrativos de los programas y muestra un mensaje indicando que no poseo permisos para consultar esta información.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-11-HU-2 |
| **Título** | Consultar programas de beca configurados |
| **Relacionado con** | RF-11 (Registro y configuración de programas de becas) |
| **Declaración** | **COMO** Coordinador de programa o Administrador financiero,<br>**QUIERO** consultar el listado y el detalle de los programas de beca configurados con sus parámetros vigentes,<br>**PARA** verificar los alcances, coberturas, cupos y presupuestos asignados antes de operar convocatorias, evaluaciones o desembolsos. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-11-HU-1, RF-13 (dato semilla: lista de donantes), RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Consulta exitosa de programas de beca configurados**<br>• Dado que accedo con mi perfil precargado de Coordinador de programa o Administrador financiero y existe al menos un Programa de beca configurado en el periodo académico actual,<br>• Cuando solicito consultar los programas de beca y selecciono el detalle de uno de ellos,<br>• Entonces el sistema muestra en modo de solo lectura su nombre, donante(s) asociados, presupuesto total asignado, tipo de cobertura, cupo máximo de becarios, universidades aliadas y carreras elegibles, y duración configurada.<br><br>**Escenario 2: Visualización controlada cuando no existen programas registrados**<br>• Dado que accedo como Coordinador de programa o Administrador financiero y aún no se ha registrado ningún Programa de beca en el periodo académico actual,<br>• Cuando ingreso a la consulta de programas de beca,<br>• Entonces el sistema presenta un estado vacío sin errores de carga e informa que aún no existen programas de beca configurados.<br><br>**Escenario 3: Bloqueo de consulta administrativa para roles no autorizados**<br>• Dado que accedo a la plataforma con un perfil de Postulante o Becario/a sin permisos de gestión administrativa ni financiera,<br>• Cuando intento consultar la vista de configuración administrativa y presupuestos de los programas de beca,<br>• Entonces el sistema deniega el acceso, oculta los datos administrativos de los programas y muestra un mensaje indicando que no poseo permisos para consultar esta información. |

---

## RF-11-HU-3: Modificar configuración de programa de beca

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-11-HU-3
- **Título:** Modificar configuración de programa de beca
- **Relacionado con:** RF-11 (Registro y configuración de programas de becas)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 8
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-11-HU-1, RF-12-HU-1, RF-02-HU-1, RF-13 (dato semilla: lista de donantes), RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa,
- **QUIERO** modificar los parámetros configurados de un Programa de beca existente,
- **PARA** corregir errores de configuración o ajustar su presupuesto y cupo sin vulnerar los compromisos ya otorgados.

### Reglas de Negocio y Restricciones Técnicas
- **Invariante de No Sobregiro en Presupuesto:** Al actualizar el presupuesto total asignado de un Programa de beca, el nuevo monto nunca puede ser inferior al presupuesto comprometido en becas en estado "Otorgada" o "Activa" del programa.
- **Invariante de Integridad de Cupo:** Al actualizar el cupo de becarios del programa, el nuevo cupo nunca puede ser inferior a la cantidad de becas en estado "Otorgada" o "Activa" ya registradas en dicho programa.
- **Inmutabilidad de Condiciones de Equidad con Convocatoria Abierta o Postulaciones:** Una vez que el Programa de beca cuente con un Ciclo de postulación (RF-02) abierto o con al menos una postulación registrada, queda estrictamente bloqueada la modificación de tipo de cobertura (y su parámetro referencial), duración en meses y universidades/carreras elegibles. En ese escenario únicamente se permiten ajustes de presupuesto total y cupo (respetando el piso de lo ya comprometido/ocupado) y datos descriptivos (nombre y donantes asociados).
- **Herencia de Validaciones de Creación:** Toda edición debe mantener las reglas de RF-11-HU-1, incluyendo nombre único (insensible a mayúsculas/minúsculas) dentro del periodo académico actual, al menos un donante de RF-13, presupuesto > 0 y cupo entero > 0.
- **Control de Acceso:** La modificación de la configuración de un Programa de beca corresponde exclusivamente al perfil precargado con rol de Coordinador de programa (RF-37).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Modificación exitosa dentro de los límites comprometidos (Camino Feliz)**
- **Dado que** accedo como Coordinador de programa a un Programa de beca existente que tiene un presupuesto asignado de $10,000 (con $4,000 ya comprometidos en becas) y un cupo de 10 becarios (con 4 ocupados),
- **Cuando** actualizo el presupuesto total a $8,000, el cupo a 8 becarios o ajusto su nombre, donantes o duración respetando todos los campos obligatorios y confirmo los cambios,
- **Entonces** el sistema guarda la nueva configuración, recalcula coherentemente la disponibilidad resultante y confirma la actualización exitosa.

**Escenario 2: Bloqueo al reducir el presupuesto por debajo del total otorgado o comprometido (Escenario de Error / Invariante Presupuestaria)**
- **Dado que** un Programa de beca tiene $6,000 ya comprometidos en becas en estado "Otorgada" y "Activa",
- **Cuando** intento modificar el presupuesto total asignado del programa a $5,000 y guardar los cambios,
- **Entonces** el sistema rechaza la actualización, mantiene intacto el presupuesto original y muestra un mensaje de error indicando que el presupuesto asignado no puede ser inferior al total ya otorgado o comprometido en el programa.

**Escenario 3: Bloqueo al reducir el cupo por debajo de las becas ya otorgadas o activas (Escenario de Error / Integridad de Cupo)**
- **Dado que** un Programa de beca cuenta actualmente con 5 becas en estado "Otorgada" o "Activa",
- **Cuando** intento reducir el cupo máximo de becarios del programa a 4 y guardar los cambios,
- **Entonces** el sistema bloquea la operación, conserva el cupo anterior y muestra un mensaje de error indicando que el cupo configurado no puede ser menor al número de becas ya ocupadas.

**Escenario 4: Descarte de modificaciones sin guardar (Escenario Alternativo / Recuperación)**
- **Dado que** me encuentro modificando los parámetros de un Programa de beca y realicé cambios parciales sin confirmar,
- **Cuando** cancelo la edición y decido descartar los cambios,
- **Entonces** el sistema descarta las modificaciones temporales y mantiene inalterada la configuración original almacenada del programa.

**Escenario 5: Bloqueo de edición de cobertura, duración o elegibilidad cuando existe convocatoria abierta o postulaciones (Escenario de Error / Equidad)**
- **Dado que** un Programa de beca ya cuenta con un Ciclo de postulación abierto o con postulaciones registradas,
- **Cuando** accedo como Coordinador de programa e intento modificar su tipo de cobertura, su duración en meses o sus universidades y carreras elegibles,
- **Entonces** el sistema bloquea cualquier alteración sobre esos tres parámetros, conserva sus valores originales y muestra un aviso indicando que no pueden modificarse porque la convocatoria ya está abierta o registra postulaciones, permitiendo únicamente ajustar presupuesto total, cupo y datos descriptivos.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-11-HU-3 |
| **Título** | Modificar configuración de programa de beca |
| **Relacionado con** | RF-11 (Registro y configuración de programas de becas) |
| **Declaración** | **COMO** Coordinador de programa,<br>**QUIERO** modificar los parámetros configurados de un Programa de beca existente,<br>**PARA** corregir errores de configuración o ajustar su presupuesto y cupo sin vulnerar los compromisos ya otorgados. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 8 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-11-HU-1, RF-12-HU-1, RF-02-HU-1, RF-13 (dato semilla: lista de donantes), RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Modificación exitosa dentro de los límites comprometidos**<br>• Dado que accedo como Coordinador de programa a un Programa de beca existente que tiene un presupuesto asignado de $10,000 (con $4,000 ya comprometidos en becas) y un cupo de 10 becarios (con 4 ocupados),<br>• Cuando actualizo el presupuesto total a $8,000, el cupo a 8 becarios o ajusto su nombre, donantes o duración respetando todos los campos obligatorios y confirmo los cambios,<br>• Entonces el sistema guarda la nueva configuración, recalcula coherentemente la disponibilidad resultante y confirma la actualización exitosa.<br><br>**Escenario 2: Bloqueo al reducir el presupuesto por debajo del total otorgado o comprometido**<br>• Dado que un Programa de beca tiene $6,000 ya comprometidos en becas en estado "Otorgada" y "Activa",<br>• Cuando intento modificar el presupuesto total asignado del programa a $5,000 y guardar los cambios,<br>• Entonces el sistema rechaza la actualización, mantiene intacto el presupuesto original y muestra un mensaje de error indicando que el presupuesto asignado no puede ser inferior al total ya otorgado o comprometido en el programa.<br><br>**Escenario 3: Bloqueo al reducir el cupo por debajo de las becas ya otorgadas o activas**<br>• Dado que un Programa de beca cuenta actualmente con 5 becas en estado "Otorgada" o "Activa",<br>• Cuando intento reducir el cupo máximo de becarios del programa a 4 y guardar los cambios,<br>• Entonces el sistema bloquea la operación, conserva el cupo anterior y muestra un mensaje de error indicando que el cupo configurado no puede ser menor al número de becas ya ocupadas.<br><br>**Escenario 4: Descarte de modificaciones sin guardar**<br>• Dado que me encuentro modificando los parámetros de un Programa de beca y realicé cambios parciales sin confirmar,<br>• Cuando cancelo la edición y decido descartar los cambios,<br>• Entonces el sistema descarta las modificaciones temporales y mantiene inalterada la configuración original almacenada del programa.<br><br>**Escenario 5: Bloqueo de edición de cobertura, duración o elegibilidad cuando existe convocatoria abierta o postulaciones**<br>• Dado que un Programa de beca ya cuenta con un Ciclo de postulación abierto o con postulaciones registradas,<br>• Cuando accedo como Coordinador de programa e intento modificar su tipo de cobertura, su duración en meses o sus universidades y carreras elegibles,<br>• Entonces el sistema bloquea cualquier alteración sobre esos tres parámetros, conserva sus valores originales y muestra un aviso indicando que no pueden modificarse porque la convocatoria ya está abierta o registra postulaciones, permitiendo únicamente ajustar presupuesto total, cupo y datos descriptivos. |

---

# RF-12 — Gestión de presupuesto y disponibilidad de cupos

## RF-12-HU-1: Consultar presupuesto y cupo disponibles del programa

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-12-HU-1
- **Título:** Consultar presupuesto y cupo disponibles del programa
- **Relacionado con:** RF-12 (Gestión de presupuesto y disponibilidad de cupos)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-11-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa o Administrador financiero,
- **QUIERO** consultar en cualquier momento el presupuesto y el cupo disponibles de un Programa de beca en el periodo académico actual,
- **PARA** conocer con exactitud los fondos y plazas reales disponibles antes de definir cortes de ranking, otorgar nuevas becas o gestionar desembolsos.

### Reglas de Negocio y Restricciones Técnicas
- **Modelo Contable Separado sin Doble Descuento:** Para cada Programa de beca en el periodo académico actual (RF-38), el sistema debe mantener en todo momento el invariante `PresupuestoDesembolsado <= PresupuestoComprometido <= PresupuestoTotal`, calculando y exponiendo por separado:
  - **Presupuesto total asignado:** monto configurado del programa (RF-11).
  - **Presupuesto comprometido:** suma de los montos totales aprobados de las becas en estado "Otorgada" y "Activa" del periodo actual (se incrementa al otorgar en RF-15 y se reduce al liberar en RF-16).
  - **Presupuesto disponible para otorgar:** `PresupuestoTotal - PresupuestoComprometido`, utilizado por el ranking (RF-09), validaciones de otorgamiento (RF-12) y emisión de ofertas (RF-15).
  - **Presupuesto desembolsado:** suma de los desembolsos confirmados en estado "Pagado" (RF-20).
  - **Saldo pendiente por desembolsar:** `PresupuestoTotal - PresupuestoDesembolsado`, utilizado para el control financiero de pagos (RF-20); confirmar o devolver un desembolso actualiza exclusivamente `PresupuestoDesembolsado` y `Saldo pendiente por desembolsar`, sin volver a descontar ni alterar el `Presupuesto disponible para otorgar`.
  - **Disponibilidad de cupos:** cupo total configurado, cupo ocupado (becas en estado "Otorgada" y "Activa") y cupo disponible (`cupo total - cupo ocupado`).
- **Consistencia de Saldos No Negativos:** Ninguno de los saldos ni el cupo disponible puede presentar valores negativos.
- **Control de Acceso y Solo Lectura:** La consulta corresponde exclusivamente a los perfiles precargados de Coordinador de programa y Administrador financiero (RF-37) en modo informativo de solo lectura, denegando el acceso a Postulante y Becario/a.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Consulta exitosa diferenciando presupuesto disponible para otorgar y saldo pendiente por desembolsar (Camino Feliz)**
- **Dado que** accedo como Coordinador de programa o Administrador financiero y un Programa de beca del periodo académico actual tiene un presupuesto total de $10,000, un cupo de 5 becarios, 2 becas en estado "Otorgada" o "Activa" por un total comprometido de $4,000 y $1,500 confirmados en estado "Pagado",
- **Cuando** consulto la disponibilidad presupuestaria y de cupos del programa,
- **Entonces** el sistema muestra presupuesto total $10,000, presupuesto comprometido $4,000, presupuesto disponible para otorgar $6,000, presupuesto desembolsado $1,500, saldo pendiente por desembolsar $8,500, cupo total 5, cupo ocupado 2 y cupo disponible 3.

**Escenario 2: Ausencia de doble descuento al confirmar o devolver un desembolso (Escenario de Integridad Contable)**
- **Dado que** un Programa de beca tiene presupuesto total $10,000, presupuesto comprometido $4,000 (presupuesto disponible para otorgar $6,000) y presupuesto desembolsado $1,000 (saldo pendiente por desembolsar $9,000),
- **Cuando** se confirma un nuevo desembolso de $500 sobre una de las becas activas (o se marca una devolución bancaria que restituye $500),
- **Entonces** el sistema actualiza el presupuesto desembolsado a $1,500 y el saldo pendiente por desembolsar a $8,500 (o lo restituye según corresponda), manteniendo intacto el presupuesto disponible para otorgar en $6,000 sin aplicar un doble descuento.

**Escenario 3: Consulta de programa sin becas otorgadas o con disponibilidad agotada en cero (Escenario Alternativo / Borde)**
- **Dado que** existe un Programa de beca en el periodo académico actual sin becas otorgadas (o, por el contrario, con el 100% de su presupuesto comprometido o su cupo totalmente ocupado),
- **Cuando** consulto la disponibilidad del programa,
- **Entonces** el sistema refleja fielmente el saldo íntegro (comprometido $0, disponible para otorgar igual al presupuesto total, cupo disponible igual al cupo total) o la disponibilidad exactamente en $0 / 0 cupos sin valores negativos, indicando claramente si el recurso para nuevos otorgamientos está agotado.

**Escenario 4: Bloqueo de consulta de saldos para perfiles no autorizados (Escenario de Error / Seguridad)**
- **Dado que** accedo a la plataforma con un rol distinto de Coordinador de programa o Administrador financiero (por ejemplo, Postulante o Becario/a),
- **Cuando** intento consultar la disponibilidad presupuestaria y de cupos de un Programa de beca,
- **Entonces** el sistema deniega el acceso, oculta los montos y cupos internos del programa y muestra un mensaje indicando autorización insuficiente.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-12-HU-1 |
| **Título** | Consultar presupuesto y cupo disponibles del programa |
| **Relacionado con** | RF-12 (Gestión de presupuesto y disponibilidad de cupos) |
| **Declaración** | **COMO** Coordinador de programa o Administrador financiero,<br>**QUIERO** consultar en cualquier momento el presupuesto y el cupo disponibles de un Programa de beca en el periodo académico actual,<br>**PARA** conocer con exactitud los fondos y plazas reales disponibles antes de definir cortes de ranking, otorgar nuevas becas o gestionar desembolsos. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-11-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Consulta exitosa diferenciando presupuesto disponible para otorgar y saldo pendiente por desembolsar**<br>• Dado que accedo como Coordinador de programa o Administrador financiero y un Programa de beca del periodo académico actual tiene un presupuesto total de $10,000, un cupo de 5 becarios, 2 becas en estado "Otorgada" o "Activa" por un total comprometido de $4,000 y $1,500 confirmados en estado "Pagado",<br>• Cuando consulto la disponibilidad presupuestaria y de cupos del programa,<br>• Entonces el sistema muestra presupuesto total $10,000, presupuesto comprometido $4,000, presupuesto disponible para otorgar $6,000, presupuesto desembolsado $1,500, saldo pendiente por desembolsar $8,500, cupo total 5, cupo ocupado 2 y cupo disponible 3.<br><br>**Escenario 2: Ausencia de doble descuento al confirmar o devolver un desembolso**<br>• Dado que un Programa de beca tiene presupuesto total $10,000, presupuesto comprometido $4,000 (presupuesto disponible para otorgar $6,000) y presupuesto desembolsado $1,000 (saldo pendiente por desembolsar $9,000),<br>• Cuando se confirma un nuevo desembolso de $500 sobre una de las becas activas (o se marca una devolución bancaria que restituye $500),<br>• Entonces el sistema actualiza el presupuesto desembolsado a $1,500 y el saldo pendiente por desembolsar a $8,500 (o lo restituye según corresponda), manteniendo intacto el presupuesto disponible para otorgar en $6,000 sin aplicar un doble descuento.<br><br>**Escenario 3: Consulta de programa sin becas otorgadas o con disponibilidad agotada en cero**<br>• Dado que existe un Programa de beca en el periodo académico actual sin becas otorgadas (o, por el contrario, con el 100% de su presupuesto comprometido o su cupo totalmente ocupado),<br>• Cuando consulto la disponibilidad del programa,<br>• Entonces el sistema refleja fielmente el saldo íntegro (comprometido $0, disponible para otorgar igual al presupuesto total, cupo disponible igual al cupo total) o la disponibilidad exactamente en $0 / 0 cupos sin valores negativos, indicando claramente si el recurso para nuevos otorgamientos está agotado.<br><br>**Escenario 4: Bloqueo de consulta de saldos para perfiles no autorizados**<br>• Dado que accedo a la plataforma con un rol distinto de Coordinador de programa o Administrador financiero (por ejemplo, Postulante o Becario/a),<br>• Cuando intento consultar la disponibilidad presupuestaria y de cupos de un Programa de beca,<br>• Entonces el sistema deniega el acceso, oculta los montos y cupos internos del programa y muestra un mensaje indicando autorización insuficiente. |

---

## RF-12-HU-2: Validar presupuesto y cupo antes de otorgar

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-12-HU-2
- **Título:** Validar presupuesto y cupo antes de otorgar
- **Relacionado con:** RF-12 (Gestión de presupuesto y disponibilidad de cupos)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-11-HU-1, RF-12-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa,
- **QUIERO** que el sistema verifique obligatoriamente la existencia de presupuesto y cupo suficientes antes de confirmar el otorgamiento de cualquier beca,
- **PARA** evitar comprometer fondos inexistentes o adjudicar más plazas de las autorizadas para el Programa de beca.

### Reglas de Negocio y Restricciones Técnicas
- **Doble Validación Obligatoria Previa al Otorgamiento:** Ningún otorgamiento de beca en un Programa de beca puede confirmarse si no se cumplen simultáneamente dos condiciones en el periodo académico actual (RF-38): `cupo disponible >= 1` y `presupuesto disponible para otorgar >= monto total de la oferta`.
- **Compromiso Automático de Recursos:** Al superarse ambas validaciones y confirmarse el otorgamiento, el sistema incrementa automáticamente el presupuesto comprometido en el monto aprobado de la oferta (disminuyendo el presupuesto disponible para otorgar) y descuenta 1 unidad del cupo disponible.
- **Prohibición Estricta de Sobregiro y Exceso de Cupo:** Si cualquiera de las dos condiciones falla, la operación debe bloquearse por completo manteniendo intactos el presupuesto disponible, el cupo disponible y el estado previo de la postulación.
- **Control de Acceso:** La ejecución de otorgamientos sujetos a esta validación corresponde exclusivamente al perfil precargado con rol de Coordinador de programa (RF-37).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Validación exitosa y reserva de presupuesto y cupo al confirmar otorgamiento (Camino Feliz)**
- **Dado que** accedo como Coordinador de programa a un Programa de beca que cuenta con $3,000 de presupuesto disponible y 2 cupos disponibles en el periodo académico actual,
- **Cuando** confirmo el otorgamiento de una beca por un monto aprobado de $1,200 para un postulante seleccionado,
- **Entonces** el sistema valida ambos recursos, aprueba el otorgamiento, reduce el presupuesto disponible a $1,800 (sumando $1,200 al presupuesto comprometido) y reduce el cupo disponible a 1.

**Escenario 2: Bloqueo de otorgamiento por presupuesto disponible insuficiente (Escenario de Error / Presupuesto)**
- **Dado que** un Programa de beca cuenta con 2 cupos disponibles pero únicamente con $800 de presupuesto disponible en el periodo académico actual,
- **Cuando** intento confirmar el otorgamiento de una beca por un monto de $1,000,
- **Entonces** el sistema rechaza la confirmación, mantiene el presupuesto disponible en $800 y los 2 cupos intactos, conserva la postulación sin transitar a "Otorgada" y muestra un mensaje de error indicando que el presupuesto disponible del programa es insuficiente.

**Escenario 3: Bloqueo de otorgamiento por cupo disponible agotado (Escenario de Error / Cupo)**
- **Dado que** un Programa de beca cuenta con $2,500 de presupuesto disponible pero tiene 0 cupos disponibles en el periodo académico actual,
- **Cuando** intento confirmar el otorgamiento de una nueva beca por $1,000,
- **Entonces** el sistema bloquea la operación, mantiene intacto el presupuesto disponible en $2,500, no cambia el estado de la postulación y muestra un mensaje de error indicando que no existen cupos disponibles en el programa.

**Escenario 4: Otorgamiento exitoso consumiendo exactamente el último presupuesto y el último cupo (Escenario Alternativo / Borde)**
- **Dado que** un Programa de beca cuenta exactamente con $1,500 de presupuesto disponible y 1 cupo disponible,
- **Cuando** confirmo el otorgamiento de una beca por un monto exacto de $1,500,
- **Entonces** el sistema aprueba la validación, confirma el otorgamiento y actualiza tanto el presupuesto disponible a $0 como el cupo disponible a 0.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-12-HU-2 |
| **Título** | Validar presupuesto y cupo antes de otorgar |
| **Relacionado con** | RF-12 (Gestión de presupuesto y disponibilidad de cupos) |
| **Declaración** | **COMO** Coordinador de programa,<br>**QUIERO** que el sistema verifique obligatoriamente la existencia de presupuesto y cupo suficientes antes de confirmar el otorgamiento de cualquier beca,<br>**PARA** evitar comprometer fondos inexistentes o adjudicar más plazas de las autorizadas para el Programa de beca. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-11-HU-1, RF-12-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Validación exitosa y reserva de presupuesto y cupo al confirmar otorgamiento**<br>• Dado que accedo como Coordinador de programa a un Programa de beca que cuenta con $3,000 de presupuesto disponible y 2 cupos disponibles en el periodo académico actual,<br>• Cuando confirmo el otorgamiento de una beca por un monto aprobado de $1,200 para un postulante seleccionado,<br>• Entonces el sistema valida ambos recursos, aprueba el otorgamiento, reduce el presupuesto disponible a $1,800 (sumando $1,200 al presupuesto comprometido) y reduce el cupo disponible a 1.<br><br>**Escenario 2: Bloqueo de otorgamiento por presupuesto disponible insuficiente**<br>• Dado que un Programa de beca cuenta con 2 cupos disponibles pero únicamente con $800 de presupuesto disponible en el periodo académico actual,<br>• Cuando intento confirmar el otorgamiento de una beca por un monto de $1,000,<br>• Entonces el sistema rechaza la confirmación, mantiene el presupuesto disponible en $800 y los 2 cupos intactos, conserva la postulación sin transitar a "Otorgada" y muestra un mensaje de error indicando que el presupuesto disponible del programa es insuficiente.<br><br>**Escenario 3: Bloqueo de otorgamiento por cupo disponible agotado**<br>• Dado que un Programa de beca cuenta con $2,500 de presupuesto disponible pero tiene 0 cupos disponibles en el periodo académico actual,<br>• Cuando intento confirmar el otorgamiento de una nueva beca por $1,000,<br>• Entonces el sistema bloquea la operación, mantiene intacto el presupuesto disponible en $2,500, no cambia el estado de la postulación y muestra un mensaje de error indicando que no existen cupos disponibles en el programa.<br><br>**Escenario 4: Otorgamiento exitoso consumiendo exactamente el último presupuesto y el último cupo**<br>• Dado que un Programa de beca cuenta exactamente con $1,500 de presupuesto disponible y 1 cupo disponible,<br>• Cuando confirmo el otorgamiento de una beca por un monto exacto de $1,500,<br>• Entonces el sistema aprueba la validación, confirma el otorgamiento y actualiza tanto el presupuesto disponible a $0 como el cupo disponible a 0. |

---

## RF-12-HU-3: Garantizar consistencia presupuestaria y de cupo concurrente

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-12-HU-3
- **Título:** Garantizar consistencia presupuestaria y de cupo concurrente
- **Relacionado con:** RF-12 (Gestión de presupuesto y disponibilidad de cupos)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-12-HU-2, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa,
- **QUIERO** que el sistema valide y reserve de forma atómica el presupuesto y el cupo de un Programa de beca cuando se confirman otorgamientos simultáneos,
- **PARA** impedir que operaciones concurrentes generen sobregiros presupuestarios, excesos de cupo o datos contradictorios.

### Reglas de Negocio y Restricciones Técnicas
- **Consistencia bajo Concurrencia (Restricción Técnica Obligatoria):** La verificación de saldo y cupo disponibles y el compromiso de dichos recursos al confirmar un otorgamiento sobre un mismo Programa de beca deben ejecutarse de manera atómica y serializada ante solicitudes concurrentes.
- **Cero Sobregiros Presupuestarios Concurrentes:** Si dos o más solicitudes simultáneas intentan otorgar becas cuyo monto conjunto excede el presupuesto disponible del programa, el sistema solo puede confirmar aquellas que quepan dentro del saldo real y debe rechazar las restantes sin permitir saldos negativos.
- **Cero Excesos de Cupo Concurrentes:** Si dos o más solicitudes simultáneas compiten por un número de cupos disponibles menor a la cantidad de otorgamientos solicitados, el sistema solo puede confirmar hasta agotar exactamente el cupo configurado y debe rechazar las solicitudes excedentes.
- **Integridad ante Rechazo por Contención:** Toda solicitud rechazada por falta de disponibilidad resultante de una operación concurrente debe revertirse por completo, conservando sin alteración el estado previo de la postulación afectada y notificando la causa real del rechazo.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Protección contra sobregiro ante dos otorgamientos simultáneos con presupuesto limitado (Camino Principal / Concurrencia Presupuestaria)**
- **Dado que** un Programa de beca del periodo académico actual dispone de $1,000 de presupuesto disponible y 3 cupos disponibles, y dos coordinadores intentan confirmar simultáneamente dos otorgamientos válidos de $700 cada uno para distintos postulantes del mismo programa,
- **Cuando** ambas confirmaciones de otorgamiento son procesadas de manera concurrente por el sistema,
- **Entonces** el sistema ejecuta la validación y la reserva de forma atómica confirmando únicamente uno de los otorgamientos (dejando el presupuesto disponible en $300 y 2 cupos disponibles) y rechaza el segundo sin alterar el estado de la segunda postulación, notificando presupuesto disponible insuficiente.

**Escenario 2: Protección contra exceso de cupo ante dos otorgamientos simultáneos por el último cupo (Escenario de Error / Concurrencia de Cupo)**
- **Dado que** un Programa de beca cuenta con $4,000 de presupuesto disponible pero únicamente con 1 cupo disponible, y dos coordinadores confirman al mismo tiempo dos otorgamientos válidos de $1,000 cada uno para distintos postulantes del mismo programa,
- **Cuando** ambas operaciones se ejecutan simultáneamente,
- **Entonces** el sistema confirma de forma atómica únicamente uno de los otorgamientos (dejando el cupo disponible en 0 y el presupuesto disponible en $3,000) y rechaza el segundo conservando intacta la postulación no otorgada y notificando que el cupo del programa se ha agotado.

**Escenario 3: Procesamiento consistente de dos otorgamientos simultáneos con recursos suficientes para ambos (Escenario Alternativo / Concurrencia Sin Contención)**
- **Dado que** un Programa de beca cuenta con $3,000 de presupuesto disponible y 2 cupos disponibles, y dos coordinadores confirman simultáneamente dos otorgamientos válidos de $1,000 cada uno para distintos postulantes,
- **Cuando** ambas confirmaciones se procesan concurrentemente,
- **Entonces** el sistema confirma ambos otorgamientos sin pérdida de actualizaciones, dejando exactamente $1,000 de presupuesto disponible y 0 cupos disponibles.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-12-HU-3 |
| **Título** | Garantizar consistencia presupuestaria y de cupo concurrente |
| **Relacionado con** | RF-12 (Gestión de presupuesto y disponibilidad de cupos) |
| **Declaración** | **COMO** Coordinador de programa,<br>**QUIERO** que el sistema valide y reserve de forma atómica el presupuesto y el cupo de un Programa de beca cuando se confirman otorgamientos simultáneos,<br>**PARA** impedir que operaciones concurrentes generen sobregiros presupuestarios, excesos de cupo o datos contradictorios. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-12-HU-2, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Protección contra sobregiro ante dos otorgamientos simultáneos con presupuesto limitado**<br>• Dado que un Programa de beca del periodo académico actual dispone de $1,000 de presupuesto disponible y 3 cupos disponibles, y dos coordinadores intentan confirmar simultáneamente dos otorgamientos válidos de $700 cada uno para distintos postulantes del mismo programa,<br>• Cuando ambas confirmaciones de otorgamiento son procesadas de manera concurrente por el sistema,<br>• Entonces el sistema ejecuta la validación y la reserva de forma atómica confirmando únicamente uno de los otorgamientos (dejando el presupuesto disponible en $300 y 2 cupos disponibles) y rechaza el segundo sin alterar el estado de la segunda postulación, notificando presupuesto disponible insuficiente.<br><br>**Escenario 2: Protección contra exceso de cupo ante dos otorgamientos simultáneos por el último cupo**<br>• Dado que un Programa de beca cuenta con $4,000 de presupuesto disponible pero únicamente con 1 cupo disponible, y dos coordinadores confirman al mismo tiempo dos otorgamientos válidos de $1,000 cada uno para distintos postulantes del mismo programa,<br>• Cuando ambas operaciones se ejecutan simultáneamente,<br>• Entonces el sistema confirma de forma atómica únicamente uno de los otorgamientos (dejando el cupo disponible en 0 y el presupuesto disponible en $3,000) y rechaza el segundo conservando intacta la postulación no otorgada y notificando que el cupo del programa se ha agotado.<br><br>**Escenario 3: Procesamiento consistente de dos otorgamientos simultáneos con recursos suficientes para ambos**<br>• Dado que un Programa de beca cuenta con $3,000 de presupuesto disponible y 2 cupos disponibles, y dos coordinadores confirman simultáneamente dos otorgamientos válidos de $1,000 cada uno para distintos postulantes,<br>• Cuando ambas confirmaciones se procesan concurrentemente,<br>• Entonces el sistema confirma ambos otorgamientos sin pérdida de actualizaciones, dejando exactamente $1,000 de presupuesto disponible y 0 cupos disponibles. |

---

# RF-02 — Publicación de convocatorias

## RF-02-HU-1: Publicar ciclo de postulación de un programa

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-02-HU-1
- **Título:** Publicar ciclo de postulación de un programa
- **Relacionado con:** RF-02 (Publicación de convocatorias)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-11-HU-1, RF-12-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa,
- **QUIERO** publicar el Ciclo de postulación de un Programa de beca definiendo sus fechas de apertura y cierre de postulación, la ventana del periodo de evaluación, los documentos obligatorios requeridos, el cupo disponible y un criterio adicional configurable,
- **PARA** habilitar formalmente la recepción de postulaciones y establecer el marco temporal que rige la evaluación del programa en el periodo académico actual.

### Reglas de Negocio y Restricciones Técnicas
- **Cronología Estricta de Ventanas Temporales:** Todo Ciclo de postulación debe registrar cuatro marcas temporales obligatorias dentro del periodo académico actual (RF-38) cumpliendo estrictamente el orden: `fecha de apertura de postulaciones < fecha de cierre de postulaciones < fecha de inicio de evaluación < fecha de cierre de evaluación`. Esta ventana de evaluación es la referencia autoritativa para los bloqueos de edición y calificación de comité y rúbrica.
- **Unicidad de Ciclo por Programa y Periodo:** Un mismo Programa de beca puede tener únicamente un Ciclo de postulación publicado o activo dentro del periodo académico actual (RF-38); cualquier intento de crear un segundo ciclo para el mismo programa en ese periodo debe ser rechazado.
- **Documentos Obligatorios Configurables:** Cada convocatoria debe definir al menos un documento de soporte obligatorio requerido para considerar completa la postulación (por ejemplo, notas certificadas, constancia de ingresos, documento de identificación o cartas de recomendación).
- **Cupo Coherente con el Programa:** El cupo disponible publicado en la convocatoria debe ser un entero estrictamente mayor a 0 y no puede superar el cupo disponible vigente del Programa de beca (RF-12).
- **Criterio Adicional Configurable Único en Escala 0 a 20:** Cada convocatoria debe configurar el criterio adicional de promedio académico mínimo bajo la escala numérica oficial de 0 a 20 (admite decimales), exigiendo un umbral estrictamente mayor a 0 y menor o igual a 20.
- **Control de Acceso:** La publicación de convocatorias corresponde exclusivamente al perfil precargado con rol de Coordinador de programa (RF-37).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Publicación exitosa de un ciclo de postulación (Camino Feliz)**
- **Dado que** accedo con mi perfil precargado de Coordinador de programa y existe un Programa de beca configurado en el periodo académico actual con cupo disponible mayor a 0 y sin otro Ciclo de postulación publicado en dicho periodo,
- **Cuando** registro las fechas de apertura y cierre de postulaciones, la fecha de inicio y cierre del periodo de evaluación (posteriores al cierre de postulaciones), defino la lista de documentos obligatorios requeridos, establezco un cupo válido dentro del cupo disponible del programa, configuro el promedio mínimo exigido en la escala de 0 a 20 (mayor a 0 y menor o igual a 20) y confirmo la publicación,
- **Entonces** el sistema publica el Ciclo de postulación asociado al Programa de beca y al periodo académico actual, deja registradas ambas ventanas temporales y confirma la publicación exitosa.

**Escenario 2: Rechazo por inconsistencia cronológica en fechas de postulación o evaluación (Escenario de Error / Validación Temporal)**
- **Dado que** me encuentro configurando la publicación de un Ciclo de postulación para un Programa de beca,
- **Cuando** ingreso una fecha de cierre de postulaciones igual o anterior a la fecha de apertura, una fecha de inicio de evaluación igual o anterior al cierre de postulaciones, o una fecha de cierre de evaluación igual o anterior a su inicio e intento publicar,
- **Entonces** el sistema rechaza la publicación, conserva los datos ingresados para su corrección y muestra un mensaje de error indicando que las fechas deben respetar estrictamente la secuencia apertura de postulación, cierre de postulación, inicio de evaluación y cierre de evaluación.

**Escenario 3: Rechazo por ausencia de documentos requeridos, promedio mínimo fuera de escala o cupo fuera de límite (Escenario de Error / Integridad)**
- **Dado que** me encuentro configurando la convocatoria de un Programa de beca que cuenta con 5 cupos disponibles,
- **Cuando** intento publicar sin especificar al menos un documento obligatorio, ingresando un promedio mínimo menor o igual a 0 o mayor a 20 (o vacío), o indicando un cupo menor o igual a 0 o superior a los 5 cupos disponibles,
- **Entonces** el sistema bloquea la publicación sin registrar el ciclo e indica con claridad los parámetros obligatorios faltantes o fuera de límite.

**Escenario 4: Rechazo al intentar publicar un segundo ciclo de postulación en el mismo periodo académico (Escenario de Error / Unicidad)**
- **Dado que** un Programa de beca ya posee un Ciclo de postulación publicado en el periodo académico actual,
- **Cuando** accedo como Coordinador de programa e intento publicar un segundo Ciclo de postulación para el mismo Programa de beca dentro del mismo periodo académico,
- **Entonces** el sistema rechaza la publicación sin crear un ciclo duplicado y muestra un mensaje de error indicando que el programa ya cuenta con un ciclo de postulación publicado en el periodo actual.

**Escenario 5: Bloqueo de publicación para perfiles no autorizados (Escenario Alternativo / Seguridad)**
- **Dado que** accedo a la plataforma con un rol distinto de Coordinador de programa (por ejemplo, Postulante, Miembro del comité evaluador o Administrador financiero),
- **Cuando** intento publicar un Ciclo de postulación para un Programa de beca,
- **Entonces** el sistema deniega la operación y muestra un mensaje indicando que no poseo permisos para publicar convocatorias.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-02-HU-1 |
| **Título** | Publicar ciclo de postulación de un programa |
| **Relacionado con** | RF-02 (Publicación de convocatorias) |
| **Declaración** | **COMO** Coordinador de programa,<br>**QUIERO** publicar el Ciclo de postulación de un Programa de beca definiendo sus fechas de apertura y cierre de postulación, la ventana del periodo de evaluación, los documentos obligatorios requeridos, el cupo disponible y un criterio adicional configurable,<br>**PARA** habilitar formalmente la recepción de postulaciones y establecer el marco temporal que rige la evaluación del programa en el periodo académico actual. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-11-HU-1, RF-12-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Publicación exitosa de un ciclo de postulación**<br>• Dado que accedo con mi perfil precargado de Coordinador de programa y existe un Programa de beca configurado en el periodo académico actual con cupo disponible mayor a 0 y sin otro Ciclo de postulación publicado en dicho periodo,<br>• Cuando registro las fechas de apertura y cierre de postulaciones, la fecha de inicio y cierre del periodo de evaluación (posteriores al cierre de postulaciones), defino la lista de documentos obligatorios requeridos, establezco un cupo válido dentro del cupo disponible del programa, configuro el promedio mínimo exigido en la escala de 0 a 20 (mayor a 0 y menor o igual a 20) y confirmo la publicación,<br>• Entonces el sistema publica el Ciclo de postulación asociado al Programa de beca y al periodo académico actual, deja registradas ambas ventanas temporales y confirma la publicación exitosa.<br><br>**Escenario 2: Rechazo por inconsistencia cronológica en fechas de postulación o evaluación**<br>• Dado que me encuentro configurando la publicación de un Ciclo de postulación para un Programa de beca,<br>• Cuando ingreso una fecha de cierre de postulaciones igual o anterior a la fecha de apertura, una fecha de inicio de evaluación igual o anterior al cierre de postulaciones, o una fecha de cierre de evaluación igual o anterior a su inicio e intento publicar,<br>• Entonces el sistema rechaza la publicación, conserva los datos ingresados para su corrección y muestra un mensaje de error indicando que las fechas deben respetar estrictamente la secuencia apertura de postulación, cierre de postulación, inicio de evaluación y cierre de evaluación.<br><br>**Escenario 3: Rechazo por ausencia de documentos requeridos, promedio mínimo fuera de escala o cupo fuera de límite**<br>• Dado que me encuentro configurando la convocatoria de un Programa de beca que cuenta con 5 cupos disponibles,<br>• Cuando intento publicar sin especificar al menos un documento obligatorio, ingresando un promedio mínimo menor o igual a 0 o mayor a 20 (o vacío), o indicando un cupo menor o igual a 0 o superior a los 5 cupos disponibles,<br>• Entonces el sistema bloquea la publicación sin registrar el ciclo e indica con claridad los parámetros obligatorios faltantes o fuera de límite.<br><br>**Escenario 4: Rechazo al intentar publicar un segundo ciclo de postulación en el mismo periodo académico**<br>• Dado que un Programa de beca ya posee un Ciclo de postulación publicado en el periodo académico actual,<br>• Cuando accedo como Coordinador de programa e intento publicar un segundo Ciclo de postulación para el mismo Programa de beca dentro del mismo periodo académico,<br>• Entonces el sistema rechaza la publicación sin crear un ciclo duplicado y muestra un mensaje de error indicando que el programa ya cuenta con un ciclo de postulación publicado en el periodo actual.<br><br>**Escenario 5: Bloqueo de publicación para perfiles no autorizados**<br>• Dado que accedo a la plataforma con un rol distinto de Coordinador de programa (por ejemplo, Postulante, Miembro del comité evaluador o Administrador financiero),<br>• Cuando intento publicar un Ciclo de postulación para un Programa de beca,<br>• Entonces el sistema deniega la operación y muestra un mensaje indicando que no poseo permisos para publicar convocatorias. |

---

## RF-02-HU-2: Consultar convocatorias del ciclo de postulación vigente

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-02-HU-2
- **Título:** Consultar convocatorias del ciclo de postulación vigente
- **Relacionado con:** RF-02 (Publicación de convocatorias)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-02-HU-1, RF-11-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Postulante o Coordinador de programa,
- **QUIERO** consultar las convocatorias publicadas del Ciclo de postulación vigente con sus fechas, requisitos, documentos obligatorios y cupo disponible,
- **PARA** conocer con claridad las condiciones y plazos de cada Programa de beca antes de postular o supervisar el calendario del ciclo.

### Reglas de Negocio y Restricciones Técnicas
- **Información Pública de la Convocatoria:** Para cada convocatoria publicada del periodo académico actual (RF-38), el sistema debe mostrar el nombre del Programa de beca, tipo de cobertura, universidades aliadas y carreras elegibles, fechas de apertura y cierre de postulación, documentos obligatorios requeridos, cupo disponible, el criterio adicional configurado (ej. promedio mínimo) y el estado temporal del ciclo (próximo a abrir, abierto o cerrado).
- **Visibilidad Diferenciada por Rol:** El Coordinador de programa visualiza además la ventana configurada del periodo de evaluación (fechas de inicio y cierre de evaluación) para gestionar comité y rúbrica; al Postulante se le ocultan datos financieros internos del programa (como el presupuesto total del fondo).
- **Vista de Solo Lectura:** La consulta es estrictamente informativa y no modifica las condiciones de la convocatoria.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Consulta exitosa de convocatorias vigentes por un postulante (Camino Feliz — Postulante)**
- **Dado que** accedo como Postulante y existe al menos un Ciclo de postulación publicado en el periodo académico actual,
- **Cuando** consulto el listado y el detalle de las convocatorias disponibles,
- **Entonces** el sistema muestra en modo de solo lectura el nombre del Programa de beca, tipo de cobertura, universidades aliadas y carreras elegibles, fechas de apertura y cierre de postulaciones, documentos obligatorios, cupo disponible, criterio adicional configurado y el estado temporal del ciclo, sin exponer el presupuesto interno del programa.

**Escenario 2: Consulta exitosa del calendario completo por el coordinador de programa (Camino Feliz — Coordinador)**
- **Dado que** accedo con mi perfil precargado de Coordinador de programa y existen convocatorias publicadas en el periodo académico actual,
- **Cuando** consulto el detalle de una convocatoria,
- **Entonces** el sistema despliega todas las condiciones de la convocatoria junto con la ventana completa de postulación y la ventana del periodo de evaluación (fechas de inicio y cierre de evaluación).

**Escenario 3: Visualización controlada cuando no existen convocatorias publicadas (Escenario Alternativo / Estado Vacío)**
- **Dado que** accedo como Postulante o Coordinador de programa y aún no se ha publicado ningún Ciclo de postulación en el periodo académico actual,
- **Cuando** consulto las convocatorias vigentes,
- **Entonces** el sistema presenta un estado vacío sin errores de carga e informa que actualmente no existen convocatorias publicadas para el periodo vigente.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-02-HU-2 |
| **Título** | Consultar convocatorias del ciclo de postulación vigente |
| **Relacionado con** | RF-02 (Publicación de convocatorias) |
| **Declaración** | **COMO** Postulante o Coordinador de programa,<br>**QUIERO** consultar las convocatorias publicadas del Ciclo de postulación vigente con sus fechas, requisitos, documentos obligatorios y cupo disponible,<br>**PARA** conocer con claridad las condiciones y plazos de cada Programa de beca antes de postular o supervisar el calendario del ciclo. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-02-HU-1, RF-11-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Consulta exitosa de convocatorias vigentes por un postulante**<br>• Dado que accedo como Postulante y existe al menos un Ciclo de postulación publicado en el periodo académico actual,<br>• Cuando consulto el listado y el detalle de las convocatorias disponibles,<br>• Entonces el sistema muestra en modo de solo lectura el nombre del Programa de beca, tipo de cobertura, universidades aliadas y carreras elegibles, fechas de apertura y cierre de postulaciones, documentos obligatorios, cupo disponible, criterio adicional configurado y el estado temporal del ciclo, sin exponer el presupuesto interno del programa.<br><br>**Escenario 2: Consulta exitosa del calendario completo por el coordinador de programa**<br>• Dado que accedo con mi perfil precargado de Coordinador de programa y existen convocatorias publicadas en el periodo académico actual,<br>• Cuando consulto el detalle de una convocatoria,<br>• Entonces el sistema despliega todas las condiciones de la convocatoria junto con la ventana completa de postulación y la ventana del periodo de evaluación (fechas de inicio y cierre de evaluación).<br><br>**Escenario 3: Visualización controlada cuando no existen convocatorias publicadas**<br>• Dado que accedo como Postulante o Coordinador de programa y aún no se ha publicado ningún Ciclo de postulación en el periodo académico actual,<br>• Cuando consulto las convocatorias vigentes,<br>• Entonces el sistema presenta un estado vacío sin errores de carga e informa que actualmente no existen convocatorias publicadas para el periodo vigente. |

---

## RF-02-HU-3: Bloquear postulaciones fuera de la ventana temporal

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-02-HU-3
- **Título:** Bloquear postulaciones fuera de la ventana temporal
- **Relacionado con:** RF-02 (Publicación de convocatorias)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-02-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Postulante,
- **QUIERO** que el sistema solo me permita iniciar y enviar una postulación dentro de las fechas vigentes de apertura y cierre del Ciclo de postulación,
- **PARA** tener certeza sobre cuándo está habilitada la convocatoria y garantizar que no se procesen solicitudes fuera de plazo.

### Reglas de Negocio y Restricciones Técnicas
- **Ventana Estricta de Recepción:** Una postulación únicamente puede iniciarse y confirmarse cuando la fecha y hora oficial del sistema se encuentra comprendida entre la fecha de apertura y la fecha de cierre del Ciclo de postulación (ambos límites inclusivos).
- **Rechazo Automático Fuera de Plazo:** Todo intento de iniciar o registrar una postulación antes de la fecha de apertura o después de la fecha de cierre debe ser rechazado automáticamente sin crear registros de postulación.
- **Validación Autoritativa en el Instante de Envío:** El sistema debe verificar la fecha y hora oficial en el momento exacto en que recibe la solicitud de registro o envío, bloqueando envíos tardíos incluso si el Postulante inició el proceso minutos antes del cierre y mantuvo abierta su sesión al vencer el plazo.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Habilitación de postulación dentro de la ventana temporal vigente (Camino Feliz)**
- **Dado que** accedo como Postulante y la fecha y hora oficial del sistema se encuentra dentro del rango comprendido entre la apertura y el cierre de un Ciclo de postulación publicado,
- **Cuando** solicito iniciar y registrar mi postulación a dicho Programa de beca,
- **Entonces** el sistema valida que el ciclo está abierto y permite continuar con el registro de la postulación.

**Escenario 2: Bloqueo al intentar postular antes de la fecha de apertura (Escenario de Error / Ciclo No Iniciado)**
- **Dado que** existe un Ciclo de postulación publicado cuya fecha de apertura aún no ha sido alcanzada según la hora oficial del sistema,
- **Cuando** intento iniciar o enviar una postulación para ese Programa de beca,
- **Entonces** el sistema bloquea la operación sin crear ninguna postulación y muestra un mensaje informando que la convocatoria aún no ha abierto junto con su fecha oficial de apertura.

**Escenario 3: Bloqueo al intentar postular después de la fecha de cierre (Escenario de Error / Ciclo Cerrado)**
- **Dado que** la fecha y hora de cierre de un Ciclo de postulación ya transcurrió según la hora oficial del sistema,
- **Cuando** intento iniciar o enviar una postulación para ese Programa de beca,
- **Entonces** el sistema rechaza la operación sin registrar la postulación y muestra un mensaje indicando que el periodo de postulación ha cerrado.

**Escenario 4: Rechazo de envío tardío al cruzar la hora exacta de cierre (Escenario Borde / Consistencia Temporal)**
- **Dado que** inicié el diligenciamiento de mi postulación minutos antes de la hora oficial de cierre del Ciclo de postulación y mantuve la sesión abierta,
- **Cuando** el reloj oficial del sistema supera la fecha y hora de cierre e intento confirmar el envío de mi postulación,
- **Entonces** el sistema valida la hora oficial en el instante de recepción, rechaza el registro sin crear la postulación y notifica que el plazo del ciclo de postulación ha vencido.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-02-HU-3 |
| **Título** | Bloquear postulaciones fuera de la ventana temporal |
| **Relacionado con** | RF-02 (Publicación de convocatorias) |
| **Declaración** | **COMO** Postulante,<br>**QUIERO** que el sistema solo me permita iniciar y enviar una postulación dentro de las fechas vigentes de apertura y cierre del Ciclo de postulación,<br>**PARA** tener certeza sobre cuándo está habilitada la convocatoria y garantizar que no se procesen solicitudes fuera de plazo. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-02-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Habilitación de postulación dentro de la ventana temporal vigente**<br>• Dado que accedo como Postulante y la fecha y hora oficial del sistema se encuentra dentro del rango comprendido entre la apertura y el cierre de un Ciclo de postulación publicado,<br>• Cuando solicito iniciar y registrar mi postulación a dicho Programa de beca,<br>• Entonces el sistema valida que el ciclo está abierto y permite continuar con el registro de la postulación.<br><br>**Escenario 2: Bloqueo al intentar postular antes de la fecha de apertura**<br>• Dado que existe un Ciclo de postulación publicado cuya fecha de apertura aún no ha sido alcanzada según la hora oficial del sistema,<br>• Cuando intento iniciar o enviar una postulación para ese Programa de beca,<br>• Entonces el sistema bloquea la operación sin crear ninguna postulación y muestra un mensaje informando que la convocatoria aún no ha abierto junto con su fecha oficial de apertura.<br><br>**Escenario 3: Bloqueo al intentar postular después de la fecha de cierre**<br>• Dado que la fecha y hora de cierre de un Ciclo de postulación ya transcurrió según la hora oficial del sistema,<br>• Cuando intento iniciar o enviar una postulación para ese Programa de beca,<br>• Entonces el sistema rechaza la operación sin registrar la postulación y muestra un mensaje indicando que el periodo de postulación ha cerrado.<br><br>**Escenario 4: Rechazo de envío tardío al cruzar la hora exacta de cierre**<br>• Dado que inicié el diligenciamiento de mi postulación minutos antes de la hora oficial de cierre del Ciclo de postulación y mantuve la sesión abierta,<br>• Cuando el reloj oficial del sistema supera la fecha y hora de cierre e intento confirmar el envío de mi postulación,<br>• Entonces el sistema valida la hora oficial en el instante de recepción, rechaza el registro sin crear la postulación y notifica que el plazo del ciclo de postulación ha vencido. |

---

## RF-02-HU-4: Modificar convocatoria antes de su apertura

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-02-HU-4
- **Título:** Modificar convocatoria antes de su apertura
- **Relacionado con:** RF-02 (Publicación de convocatorias)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 8
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-02-HU-1, RF-12-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa,
- **QUIERO** modificar las fechas de postulación, la ventana del periodo de evaluación, los documentos obligatorios, el cupo o el criterio adicional de un Ciclo de postulación antes de que abra,
- **PARA** corregir errores de configuración sin alterar las reglas ni el calendario de una convocatoria que ya comenzó.

### Reglas de Negocio y Restricciones Técnicas
- **Ventana Habilitada Exclusivamente Pre-Apertura:** La modificación de un Ciclo de postulación únicamente está permitida mientras la fecha y hora oficial del sistema sea estrictamente anterior a la fecha de apertura de postulaciones configurada.
- **Inmutabilidad Post-Apertura y Validación Tardía:** Una vez alcanzada la fecha de apertura de postulaciones, la convocatoria pasa a modo de solo lectura y el sistema debe rechazar cualquier solicitud de modificación (incluso si el coordinador inició la edición antes de la apertura e intenta guardar después de iniciada) para preservar la equidad y la consistencia con las validaciones temporales de comité, rúbrica y evaluaciones.
- **Herencia de Validaciones de Publicación:** Toda modificación debe seguir cumpliendo las reglas de RF-02-HU-1: secuencia cronológica válida (`apertura postulación < cierre postulación < inicio evaluación < cierre evaluación`), al menos un documento obligatorio, criterio adicional válido y cupo mayor a 0 que no supere el cupo disponible del programa.
- **Control de Acceso:** La edición de convocatorias corresponde exclusivamente al perfil precargado con rol de Coordinador de programa (RF-37).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Modificación exitosa de la convocatoria antes de su apertura (Camino Feliz)**
- **Dado que** accedo como Coordinador de programa a un Ciclo de postulación publicado cuya fecha de apertura aún no ha llegado,
- **Cuando** ajusto las fechas de postulación, la ventana del periodo de evaluación, la lista de documentos obligatorios, el cupo o el criterio adicional cumpliendo todas las reglas de cronología e integridad y confirmo los cambios,
- **Entonces** el sistema actualiza la configuración del Ciclo de postulación y confirma el guardado exitoso.

**Escenario 2: Bloqueo de modificación cuando el ciclo ya abrió o al intentar guardado tardío (Escenario de Error / Inmutabilidad Temporal)**
- **Dado que** un Ciclo de postulación ya alcanzó su fecha de apertura de postulaciones (o la alcanza mientras mantengo abierta la vista de edición),
- **Cuando** intento acceder a la edición o confirmar cambios sobre esa convocatoria,
- **Entonces** el sistema rechaza la modificación, conserva intacta la configuración publicada originalmente y muestra un aviso indicando que la convocatoria no puede modificarse porque el ciclo de postulación ya ha iniciado.

**Escenario 3: Rechazo de edición por cronología, documentos o cupo inválidos (Escenario de Error / Validación)**
- **Dado que** estoy editando un Ciclo de postulación antes de su fecha de apertura,
- **Cuando** modifico la fecha de inicio de evaluación para que sea anterior al cierre de postulaciones, elimino todos los documentos obligatorios o configuro un cupo superior al cupo disponible del programa e intento guardar,
- **Entonces** el sistema bloquea el guardado, conserva en pantalla los valores ingresados para su corrección y muestra un mensaje de error detallando la regla incumplida.

**Escenario 4: Descarte de cambios sin guardar (Escenario Alternativo / Recuperación)**
- **Dado que** realicé cambios parciales sobre una convocatoria aún no abierta sin confirmar el guardado,
- **Cuando** decido cancelar la edición y descartar los cambios,
- **Entonces** el sistema descarta las modificaciones temporales y restablece la configuración previamente almacenada del Ciclo de postulación.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-02-HU-4 |
| **Título** | Modificar convocatoria antes de su apertura |
| **Relacionado con** | RF-02 (Publicación de convocatorias) |
| **Declaración** | **COMO** Coordinador de programa,<br>**QUIERO** modificar las fechas de postulación, la ventana del periodo de evaluación, los documentos obligatorios, el cupo o el criterio adicional de un Ciclo de postulación antes de que abra,<br>**PARA** corregir errores de configuración sin alterar las reglas ni el calendario de una convocatoria que ya comenzó. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 8 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-02-HU-1, RF-12-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Modificación exitosa de la convocatoria antes de su apertura**<br>• Dado que accedo como Coordinador de programa a un Ciclo de postulación publicado cuya fecha de apertura aún no ha llegado,<br>• Cuando ajusto las fechas de postulación, la ventana del periodo de evaluación, la lista de documentos obligatorios, el cupo o el criterio adicional cumpliendo todas las reglas de cronología e integridad y confirmo los cambios,<br>• Entonces el sistema actualiza la configuración del Ciclo de postulación y confirma el guardado exitoso.<br><br>**Escenario 2: Bloqueo de modificación cuando el ciclo ya abrió o al intentar guardado tardío**<br>• Dado que un Ciclo de postulación ya alcanzó su fecha de apertura de postulaciones (o la alcanza mientras mantengo abierta la vista de edición),<br>• Cuando intento acceder a la edición o confirmar cambios sobre esa convocatoria,<br>• Entonces el sistema rechaza la modificación, conserva intacta la configuración publicada originalmente y muestra un aviso indicando que la convocatoria no puede modificarse porque el ciclo de postulación ya ha iniciado.<br><br>**Escenario 3: Rechazo de edición por cronología, documentos o cupo inválidos**<br>• Dado que estoy editando un Ciclo de postulación antes de su fecha de apertura,<br>• Cuando modifico la fecha de inicio de evaluación para que sea anterior al cierre de postulaciones, elimino todos los documentos obligatorios o configuro un cupo superior al cupo disponible del programa e intento guardar,<br>• Entonces el sistema bloquea el guardado, conserva en pantalla los valores ingresados para su corrección y muestra un mensaje de error detallando la regla incumplida.<br><br>**Escenario 4: Descarte de cambios sin guardar**<br>• Dado que realicé cambios parciales sobre una convocatoria aún no abierta sin confirmar el guardado,<br>• Cuando decido cancelar la edición y descartar los cambios,<br>• Entonces el sistema descarta las modificaciones temporales y restablece la configuración previamente almacenada del Ciclo de postulación. |

---

# RF-01 — Registro de postulantes

## RF-01-HU-1: Registrar perfil y postulación de postulante

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-01-HU-1
- **Título:** Registrar perfil y postulación de postulante
- **Relacionado con:** RF-01 (Registro de postulantes)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-02-HU-1, RF-02-HU-3, RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Postulante,
- **QUIERO** registrar mi perfil personal, académico y socioeconómico junto con mi estatus de matrícula/admisión y el dato académico exigido por la convocatoria al postularme a un Programa de beca,
- **PARA** formalizar mi postulación inicial en el Ciclo de postulación vigente y habilitar la carga de documentos y la posterior verificación de elegibilidad.

### Reglas de Negocio y Restricciones Técnicas
- **Campos Mínimos Obligatorios del Perfil:** Para registrar una postulación es obligatorio capturar los siete campos mínimos del perfil: identificación (documento de identidad no vacío normalizado), contacto (compuesto obligatoriamente por un correo electrónico con formato válido y un número de teléfono no vacío), universidad, carrera, periodo académico actual (vinculado a RF-38), ingreso familiar declarado y composición familiar, además del estatus de matrícula o admisión (`matriculado` o `admitido`) y el promedio académico requerido por el criterio adicional configurable de la convocatoria (RF-02).
- **Validez de Datos Socioeconómicos y Académicos:** El ingreso familiar declarado debe ser un valor numérico mayor o igual a 0, la composición familiar debe ser un número entero estrictamente mayor a 0 (cantidad de integrantes del núcleo familiar) y el promedio académico debe estar dentro de la escala numérica oficial de 0 a 20 (admite decimales).
- **Unicidad por Ciclo y Postulación Paralela Permitida:** Un mismo Postulante puede registrar únicamente una postulación por Ciclo de postulación de un mismo Programa de beca, bloqueando envíos duplicados para el mismo ciclo. No obstante, un Postulante sí puede registrar postulaciones en paralelo hacia distintos programas de beca dentro del mismo periodo académico mientras no posea una beca en estado `"Activa"`.
- **Estado Inicial Estricto de la Postulación:** Al completarse exitosamente el registro dentro de una convocatoria abierta (RF-02-HU-3), la postulación se crea exclusivamente en estado `"Recibida"`, respetando el orden secuencial de estados del Nivel A sin saltar a `"En verificación"` ni a `"En evaluación"`.
- **Control de Acceso:** El registro de perfil y postulación corresponde exclusivamente al perfil precargado con rol de Postulante (RF-37).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Registro exitoso de perfil y postulación en estado Recibida (Camino Feliz)**
- **Dado que** accedo con mi perfil precargado de Postulante dentro de la ventana vigente de un Ciclo de postulación publicado y aún no tengo una postulación registrada para ese ciclo,
- **Cuando** completo todos los campos mínimos obligatorios (identificación normalizada no vacía, contacto con correo electrónico válido y teléfono, universidad, carrera, periodo académico actual, ingreso familiar declarado mayor o igual a 0 y composición familiar entera mayor a 0), indico mi estatus de matrícula o admisión, registro mi promedio académico dentro de la escala de 0 a 20 y confirmo el envío,
- **Entonces** el sistema guarda mi perfil, registra la postulación asociada al Programa de beca en estado `"Recibida"` y me confirma el registro exitoso habilitando el paso de carga documental.

**Escenario 2: Rechazo por omisión de campos mínimos obligatorios o datos de contacto incompletos (Escenario de Error / Validación)**
- **Dado que** me encuentro completando mi registro de postulación para una convocatoria abierta,
- **Cuando** omito la identificación, dejo vacío el correo electrónico o el teléfono dentro del contacto, omito cualquiera de los demás campos mínimos obligatorios, no indico mi estatus de matrícula/admisión o dejo vacío mi promedio académico e intento guardar,
- **Entonces** el sistema bloquea el registro sin crear la postulación, conserva los datos que ya ingresé y muestra un mensaje indicando exactamente qué campos obligatorios faltan por completar.

**Escenario 3: Rechazo por valores de contacto, socioeconómicos o promedio académico inválidos (Escenario de Error / Integridad de Datos)**
- **Dado que** estoy completando mi perfil de Postulante,
- **Cuando** ingreso un correo electrónico con formato inválido, un ingreso familiar declarado negativo, una composición familiar igual o menor a 0 (o no entera), o un promedio académico inferior a 0 o superior a 20 e intento confirmar,
- **Entonces** el sistema rechaza el registro, mantiene los demás valores ingresados para su corrección y muestra un mensaje de error señalando los datos fuera de formato o rango.

**Escenario 4: Bloqueo de postulación duplicada en el mismo ciclo de postulación (Escenario de Error / Unicidad)**
- **Dado que** ya registré previamente una postulación para el Ciclo de postulación vigente de un Programa de beca,
- **Cuando** intento registrar una segunda postulación para el mismo Ciclo de postulación del mismo programa,
- **Entonces** el sistema rechaza el registro sin crear una postulación duplicada y muestra un mensaje indicando que ya existe una postulación registrada a mi nombre en esta convocatoria.

**Escenario 5: Registro permitido en paralelo hacia un programa de beca distinto (Escenario Alternativo / Postulación Paralela)**
- **Dado que** tengo una postulación registrada en el Ciclo de postulación del "Programa A", no poseo ninguna beca en estado `"Activa"` en el periodo académico actual y existe un Ciclo de postulación abierto para el "Programa B",
- **Cuando** registro mi postulación válida para el "Programa B" cumpliendo todos los campos obligatorios,
- **Entonces** el sistema permite la postulación paralela y registra la nueva solicitud para el "Programa B" en estado `"Recibida"`.

**Escenario 6: Bloqueo de registro de postulación para roles no autorizados (Escenario Alternativo / Seguridad)**
- **Dado que** accedo a la plataforma con un rol distinto de Postulante (por ejemplo, Coordinador de programa, Miembro del comité evaluador o Administrador financiero),
- **Cuando** intento registrar una postulación en una convocatoria vigente,
- **Entonces** el sistema deniega la operación y muestra un mensaje indicando que únicamente los usuarios con rol de Postulante pueden registrar postulaciones.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-01-HU-1 |
| **Título** | Registrar perfil y postulación de postulante |
| **Relacionado con** | RF-01 (Registro de postulantes) |
| **Declaración** | **COMO** Postulante,<br>**QUIERO** registrar mi perfil personal, académico y socioeconómico junto con mi estatus de matrícula/admisión y el dato académico exigido por la convocatoria al postularme a un Programa de beca,<br>**PARA** formalizar mi postulación inicial en el Ciclo de postulación vigente y habilitar la carga de documentos y la posterior verificación de elegibilidad. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-02-HU-1, RF-02-HU-3, RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Registro exitoso de perfil y postulación en estado Recibida**<br>• Dado que accedo con mi perfil precargado de Postulante dentro de la ventana vigente de un Ciclo de postulación publicado y aún no tengo una postulación registrada para ese ciclo,<br>• Cuando completo todos los campos mínimos obligatorios (identificación normalizada no vacía, contacto con correo electrónico válido y teléfono, universidad, carrera, periodo académico actual, ingreso familiar declarado mayor o igual a 0 y composición familiar entera mayor a 0), indico mi estatus de matrícula o admisión, registro mi promedio académico dentro de la escala de 0 a 20 y confirmo el envío,<br>• Entonces el sistema guarda mi perfil, registra la postulación asociada al Programa de beca en estado `"Recibida"` y me confirma el registro exitoso habilitando el paso de carga documental.<br><br>**Escenario 2: Rechazo por omisión de campos mínimos obligatorios o datos de contacto incompletos**<br>• Dado que me encuentro completando mi registro de postulación para una convocatoria abierta,<br>• Cuando omito la identificación, dejo vacío el correo electrónico o el teléfono dentro del contacto, omito cualquiera de los demás campos mínimos obligatorios, no indico mi estatus de matrícula/admisión o dejo vacío mi promedio académico e intento guardar,<br>• Entonces el sistema bloquea el registro sin crear la postulación, conserva los datos que ya ingresé y muestra un mensaje indicando exactamente qué campos obligatorios faltan por completar.<br><br>**Escenario 3: Rechazo por valores de contacto, socioeconómicos o promedio académico inválidos**<br>• Dado que estoy completando mi perfil de Postulante,<br>• Cuando ingreso un correo electrónico con formato inválido, un ingreso familiar declarado negativo, una composición familiar igual o menor a 0 (o no entera), o un promedio académico inferior a 0 o superior a 20 e intento confirmar,<br>• Entonces el sistema rechaza el registro, mantiene los demás valores ingresados para su corrección y muestra un mensaje de error señalando los datos fuera de formato o rango.<br><br>**Escenario 4: Bloqueo de postulación duplicada en el mismo ciclo de postulación**<br>• Dado que ya registré previamente una postulación para el Ciclo de postulación vigente de un Programa de beca,<br>• Cuando intento registrar una segunda postulación para el mismo Ciclo de postulación del mismo programa,<br>• Entonces el sistema rechaza el registro sin crear una postulación duplicada y muestra un mensaje indicando que ya existe una postulación registrada a mi nombre en esta convocatoria.<br><br>**Escenario 5: Registro permitido en paralelo hacia un programa de beca distinto**<br>• Dado que tengo una postulación registrada en el Ciclo de postulación del "Programa A", no poseo ninguna beca en estado `"Activa"` en el periodo académico actual y existe un Ciclo de postulación abierto para el "Programa B",<br>• Cuando registro mi postulación válida para el "Programa B" cumpliendo todos los campos obligatorios,<br>• Entonces el sistema permite la postulación paralela y registra la nueva solicitud para el "Programa B" en estado `"Recibida"`.<br><br>**Escenario 6: Bloqueo de registro de postulación para roles no autorizados**<br>• Dado que accedo a la plataforma con un rol distinto de Postulante (por ejemplo, Coordinador de programa, Miembro del comité evaluador o Administrador financiero),<br>• Cuando intento registrar una postulación en una convocatoria vigente,<br>• Entonces el sistema deniega la operación y muestra un mensaje indicando que únicamente los usuarios con rol de Postulante pueden registrar postulaciones. |

---

## RF-01-HU-2: Validar universidad aliada y beca activa previa

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-01-HU-2
- **Título:** Validar universidad aliada y beca activa previa
- **Relacionado con:** RF-01 (Registro de postulantes)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-01-HU-1, RF-16-HU-1, RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Postulante,
- **QUIERO** que el sistema verifique desde el momento del registro que estoy matriculado o admitido en una Universidad aliada y que no poseo una beca en estado `"Activa"` en el periodo académico actual,
- **PARA** conocer de inmediato si incumplo las condiciones básicas de acceso sin avanzar en una postulación que sería rechazada.

### Reglas de Negocio y Restricciones Técnicas
- **Requisito de Universidad Aliada y Matrícula/Admisión:** Todo Postulante debe declarar estar matriculado o admitido en una Universidad aliada válida y en una carrera vinculada a dicha institución dentro del catálogo precargado RF-14 (dato semilla: universidades y carreras elegibles).
- **Bloqueo Estricto por Beca Activa en el Periodo Actual:** Ningún estudiante puede postularse a un Programa de beca si ya posee una beca en estado `"Activa"` en el periodo académico actual (RF-38), verificando esta condición directamente sobre las becas existentes registradas en la plataforma (sin excepciones de acumulación de becas).
- **Rechazo Temprano sin Creación de Postulación:** Si se incumple cualquiera de estas dos condiciones, el sistema impide registrar la postulación en estado `"Recibida"` y comunica de forma clara la causa específica del bloqueo.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Validación exitosa de universidad aliada y ausencia de beca activa (Camino Feliz)**
- **Dado que** accedo como Postulante, declaro estatus de matriculado o admitido en una Universidad aliada y carrera presentes en el catálogo precargado, y no poseo ninguna beca en estado `"Activa"` en el periodo académico actual,
- **Cuando** confirmo el registro de mi perfil y postulación dentro de una convocatoria abierta,
- **Entonces** el sistema supera ambas validaciones y permite registrar la postulación en estado `"Recibida"`.

**Escenario 2: Bloqueo por institución fuera del convenio de universidades aliadas o sin matrícula/admisión (Escenario de Error / Elegibilidad Institucional)**
- **Dado que** estoy intentando registrar mi perfil y postulación en un Ciclo de postulación vigente,
- **Cuando** intento registrar una universidad que no figura como Universidad aliada precargada, una carrera no asociada a esa universidad o un estatus distinto de matriculado o admitido,
- **Entonces** el sistema bloquea el registro sin crear la postulación y muestra un mensaje indicando que el postulante debe estar matriculado o admitido en una Universidad aliada vigente.

**Escenario 3: Bloqueo por poseer una beca en estado Activa en el mismo periodo académico (Escenario de Error / No Doble Beneficio)**
- **Dado que** mi identificación ya figura asociada a una beca en estado `"Activa"` en el periodo académico actual en cualquier Programa de beca de la Fundación,
- **Cuando** intento registrar una nueva postulación a un Programa de beca en el mismo periodo académico,
- **Entonces** el sistema consulta las becas existentes del periodo actual, rechaza la operación sin crear la postulación y muestra un mensaje indicando que no es posible postular mientras se posea una beca activa en el periodo académico vigente.

**Escenario 4: Habilitación cuando existen postulaciones previas no activas en el periodo actual (Escenario Alternativo / Borde)**
- **Dado que** estoy matriculado en una Universidad aliada precargada y tengo una postulación previa en estado `"No elegible"` o `"Rechazada"` en otro programa, pero ninguna beca en estado `"Activa"` en el periodo académico actual,
- **Cuando** registro mi postulación en una convocatoria abierta de un Programa de beca distinto,
- **Entonces** el sistema comprueba que no existe una beca en estado `"Activa"` a mi nombre en el periodo actual y permite registrar la nueva postulación en estado `"Recibida"`.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-01-HU-2 |
| **Título** | Validar universidad aliada y beca activa previa |
| **Relacionado con** | RF-01 (Registro de postulantes) |
| **Declaración** | **COMO** Postulante,<br>**QUIERO** que el sistema verifique desde el momento del registro que estoy matriculado o admitido en una Universidad aliada y que no poseo una beca en estado `"Activa"` en el periodo académico actual,<br>**PARA** conocer de inmediato si incumplo las condiciones básicas de acceso sin avanzar en una postulación que sería rechazada. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-01-HU-1, RF-16-HU-1, RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Validación exitosa de universidad aliada y ausencia de beca activa**<br>• Dado que accedo como Postulante, declaro estatus de matriculado o admitido en una Universidad aliada y carrera presentes en el catálogo precargado, y no poseo ninguna beca en estado `"Activa"` en el periodo académico actual,<br>• Cuando confirmo el registro de mi perfil y postulación dentro de una convocatoria abierta,<br>• Entonces el sistema supera ambas validaciones y permite registrar la postulación en estado `"Recibida"`.<br><br>**Escenario 2: Bloqueo por institución fuera del convenio de universidades aliadas o sin matrícula/admisión**<br>• Dado que estoy intentando registrar mi perfil y postulación en un Ciclo de postulación vigente,<br>• Cuando intento registrar una universidad que no figura como Universidad aliada precargada, una carrera no asociada a esa universidad o un estatus distinto de matriculado o admitido,<br>• Entonces el sistema bloquea el registro sin crear la postulación y muestra un mensaje indicando que el postulante debe estar matriculado o admitido en una Universidad aliada vigente.<br><br>**Escenario 3: Bloqueo por poseer una beca en estado Activa en el mismo periodo académico**<br>• Dado que mi identificación ya figura asociada a una beca en estado `"Activa"` en el periodo académico actual en cualquier Programa de beca de la Fundación,<br>• Cuando intento registrar una nueva postulación a un Programa de beca en el mismo periodo académico,<br>• Entonces el sistema consulta las becas existentes del periodo actual, rechaza la operación sin crear la postulación y muestra un mensaje indicando que no es posible postular mientras se posea una beca activa en el periodo académico vigente.<br><br>**Escenario 4: Habilitación cuando existen postulaciones previas no activas en el periodo actual**<br>• Dado que estoy matriculado en una Universidad aliada precargada y tengo una postulación previa en estado `"No elegible"` o `"Rechazada"` en otro programa, pero ninguna beca en estado `"Activa"` en el periodo académico actual,<br>• Cuando registro mi postulación en una convocatoria abierta de un Programa de beca distinto,<br>• Entonces el sistema comprueba que no existe una beca en estado `"Activa"` a mi nombre en el periodo actual y permite registrar la nueva postulación en estado `"Recibida"`. |

---

## RF-01-HU-3: Consultar perfil con confidencialidad de datos socioeconómicos

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-01-HU-3
- **Título:** Consultar perfil con confidencialidad de datos socioeconómicos
- **Relacionado con:** RF-01 (Registro de postulantes)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-01-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Postulante o Coordinador de programa,
- **QUIERO** consultar el perfil registrado de una postulación con protección estricta de los datos socioeconómicos,
- **PARA** verificar la información declarada y el estado del trámite garantizando que ingresos y composición familiar solo sean visibles para personas autorizadas.

### Reglas de Negocio y Restricciones Técnicas
- **Confidencialidad de Datos Socioeconómicos (RNF):** El ingreso familiar declarado y la composición familiar de un Postulante son datos sensibles que únicamente pueden ser visualizados por el Postulante titular del expediente, el Coordinador de programa y los miembros del comité evaluador asignados explícitamente a esa postulación (en continuidad con el contrato de acceso de RF-08-HU-1).
- **Aislamiento Estricto entre Postulantes:** Un Postulante únicamente puede consultar su propio perfil y el estado de su(s) postulación(es); el sistema debe denegar cualquier intento de acceso directo al perfil de otro estudiante.
- **Restricción a Perfiles Internos sin Necesidad de Evaluación o Decisión:** Usuarios internos cuya función no requiere evaluar ni decidir sobre la situación socioeconómica de un postulante (como Administrador financiero o un evaluador no asignado al caso) tienen prohibido acceder a ingreso familiar declarado y composición familiar.
- **Vista de Solo Lectura:** La consulta despliega los datos personales, académicos, socioeconómicos (según autorización) y el estado actual de la postulación sin permitir ediciones directas desde esta vista.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Consulta exitosa del propio perfil por el postulante titular (Camino Feliz — Postulante)**
- **Dado que** accedo como Postulante y ya registré mi perfil y postulación en un Ciclo de postulación vigente,
- **Cuando** consulto mi propio perfil de postulación,
- **Entonces** el sistema despliega en modo de solo lectura mis datos personales, académicos (incluyendo Universidad aliada, carrera, estatus de matrícula/admisión y dato del criterio adicional), mis datos socioeconómicos (ingreso familiar declarado y composición familiar) y el estado actual de mi postulación.

**Escenario 2: Consulta exitosa del perfil completo por el coordinador de programa (Camino Feliz — Coordinador)**
- **Dado que** accedo con mi perfil precargado de Coordinador de programa en el periodo académico actual,
- **Cuando** solicito consultar el perfil de un Postulante registrado en uno de los programas,
- **Entonces** el sistema muestra la información personal, académica y socioeconómica completa del postulante junto con el estado actual de su postulación.

**Escenario 3: Bloqueo de acceso al perfil de otro postulante (Escenario de Error / Privacidad)**
- **Dado que** accedo a la plataforma con mi perfil de Postulante,
- **Cuando** intento consultar directamente el perfil o expediente perteneciente a otro Postulante,
- **Entonces** el sistema deniega el acceso, oculta toda la información del tercero y muestra un mensaje indicando que no poseo permisos para consultar ese perfil.

**Escenario 4: Protección de datos socioeconómicos frente a roles internos no autorizados (Escenario de Error / Confidencialidad)**
- **Dado que** accedo con un perfil interno que no participa en la evaluación ni decisión de ese caso (por ejemplo, Administrador financiero o un Miembro del comité evaluador no asignado a dicha postulación),
- **Cuando** intento consultar la información socioeconómica (ingreso familiar declarado y composición familiar) del Postulante,
- **Entonces** el sistema bloquea el acceso a esos datos confidenciales, no los expone en la respuesta y notifica autorización insuficiente para visualizar información socioeconómica.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-01-HU-3 |
| **Título** | Consultar perfil con confidencialidad de datos socioeconómicos |
| **Relacionado con** | RF-01 (Registro de postulantes) |
| **Declaración** | **COMO** Postulante o Coordinador de programa,<br>**QUIERO** consultar el perfil registrado de una postulación con protección estricta de los datos socioeconómicos,<br>**PARA** verificar la información declarada y el estado del trámite garantizando que ingresos y composición familiar solo sean visibles para personas autorizadas. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-01-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Consulta exitosa del propio perfil por el postulante titular**<br>• Dado que accedo como Postulante y ya registré mi perfil y postulación en un Ciclo de postulación vigente,<br>• Cuando consulto mi propio perfil de postulación,<br>• Entonces el sistema despliega en modo de solo lectura mis datos personales, académicos (incluyendo Universidad aliada, carrera, estatus de matrícula/admisión y dato del criterio adicional), mis datos socioeconómicos (ingreso familiar declarado y composición familiar) y el estado actual de mi postulación.<br><br>**Escenario 2: Consulta exitosa del perfil completo por el coordinador de programa**<br>• Dado que accedo con mi perfil precargado de Coordinador de programa en el periodo académico actual,<br>• Cuando solicito consultar el perfil de un Postulante registrado en uno de los programas,<br>• Entonces el sistema muestra la información personal, académica y socioeconómica completa del postulante junto con el estado actual de su postulación.<br><br>**Escenario 3: Bloqueo de acceso al perfil de otro postulante**<br>• Dado que accedo a la plataforma con mi perfil de Postulante,<br>• Cuando intento consultar directamente el perfil o expediente perteneciente a otro Postulante,<br>• Entonces el sistema deniega el acceso, oculta toda la información del tercero y muestra un mensaje indicando que no poseo permisos para consultar ese perfil.<br><br>**Escenario 4: Protección de datos socioeconómicos frente a roles internos no autorizados**<br>• Dado que accedo con un perfil interno que no participa en la evaluación ni decisión de ese caso (por ejemplo, Administrador financiero o un Miembro del comité evaluador no asignado a dicha postulación),<br>• Cuando intento consultar la información socioeconómica (ingreso familiar declarado y composición familiar) del Postulante,<br>• Entonces el sistema bloquea el acceso a esos datos confidenciales, no los expone en la respuesta y notifica autorización insuficiente para visualizar información socioeconómica. |

---

# RF-03 — Carga de documentos de soporte

## RF-03-HU-1: Cargar documentos de soporte en Firebase

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-03-HU-1
- **Título:** Cargar documentos de soporte en Firebase
- **Relacionado con:** RF-03 (Carga de documentos de soporte)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-01-HU-1, RF-02-HU-1, RF-02-HU-3, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Postulante,
- **QUIERO** adjuntar los documentos de soporte exigidos por el Programa de beca (notas, constancia de ingresos, identificación, cartas de recomendación, entre otros) a mi postulación,
- **PARA** respaldar los datos de mi solicitud en el almacenamiento institucional y avanzar hacia la completitud de mi expediente.

### Reglas de Negocio y Restricciones Técnicas
- **Documentos Definidos por Programa:** Los tipos de documentos de soporte admitidos para una postulación corresponden estrictamente al conjunto requerido configurado para el Ciclo de postulación de ese Programa de beca (RF-02).
- **Formatos y Tamaño Máximo Permitidos (Accesibilidad):** Cada archivo adjunto debe corresponder exclusivamente a los formatos PDF, JPG o PNG y no debe superar un tamaño máximo de 5 MB por archivo, asegurando una carga ágil y compatible con el RNF de accesibilidad.
- **Reemplazo Voluntario Previo a Completitud:** El Postulante puede reemplazar un archivo ya cargado por una versión corregida únicamente mientras su postulación permanezca en estado `"Recibida"` y el Ciclo de postulación siga abierto; al reemplazarlo, la nueva versión sustituye a la anterior en el expediente sin introducir flujos de rechazo administrativo individual.
- **Almacenamiento Institucional Único en Firebase (Restricción Técnica Obligatoria):** Todos los archivos cargados y sus reemplazos deben almacenarse exclusivamente en la cuenta institucional de Firebase de la Fundación mediante un puerto con su adaptador (aceptándose el emulador de Firebase), sin crear almacenamientos paralelos y garantizando compatibilidad directa de lectura con RF-08-HU-1.
- **Estado y Ventana Temporal Habilitados:** La carga y el reemplazo voluntario de documentos únicamente están permitidos mientras la postulación se encuentre en estado `"Recibida"` y la fecha y hora oficial del sistema esté dentro de la ventana vigente del Ciclo de postulación (RF-02-HU-3).
- **Consistencia ante Fallos de Almacenamiento:** Si ocurre un error o indisponibilidad al transferir el archivo hacia Firebase, el sistema debe abstenerse de marcar ese documento como cargado (o de sobrescribir la versión previa si se trataba de un reemplazo), conservar intacto el estado de la postulación y permitir al Postulante reintentar la carga.
- **Control de Acceso y Titularidad:** Solo el perfil precargado con rol de Postulante (RF-37) titular de la postulación puede adjuntar o reemplazar archivos en su expediente.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Carga exitosa de un documento de soporte requerido en Firebase (Camino Feliz)**
- **Dado que** accedo como Postulante a una postulación propia en estado `"Recibida"` dentro de la ventana temporal vigente del Ciclo de postulación,
- **Cuando** selecciono uno de los documentos requeridos por el Programa de beca, adjunto un archivo en formato PDF, JPG o PNG con un tamaño menor o igual a 5 MB y confirmo la carga,
- **Entonces** el sistema almacena el archivo en la cuenta institucional de Firebase mediante el puerto de almacenamiento, vincula la referencia al documento requerido de mi postulación, lo marca como cargado y confirma la operación exitosamente.

**Escenario 2: Reemplazo voluntario de un archivo ya cargado antes de completar la postulación (Escenario Alternativo / Corrección Voluntaria)**
- **Dado que** mi postulación permanece en estado `"Recibida"` dentro de la ventana abierta del Ciclo de postulación y ya cargué previamente un documento requerido en Firebase,
- **Cuando** adjunto una versión corregida válida (PDF, JPG o PNG de hasta 5 MB) para ese mismo documento requerido y confirmo el reemplazo,
- **Entonces** el sistema almacena la nueva versión en Firebase, actualiza la referencia vigente del documento en mi postulación y confirma el reemplazo exitoso manteniendo la postulación en estado `"Recibida"`.

**Escenario 3: Rechazo por formato no permitido o tamaño superior a 5 MB (Escenario de Error / Validación de Archivo)**
- **Dado que** estoy adjuntando un documento de soporte en mi postulación en estado `"Recibida"` dentro del plazo vigente,
- **Cuando** intento cargar un archivo con un formato distinto de PDF, JPG o PNG, o cuyo tamaño supera los 5 MB,
- **Entonces** el sistema rechaza el archivo sin transferirlo a Firebase, mantiene intactos los documentos previamente cargados y muestra un mensaje de error indicando que solo se admiten archivos PDF, JPG o PNG de hasta 5 MB.

**Escenario 4: Bloqueo de carga o reemplazo por ciclo cerrado o estado posterior a Recibida (Escenario de Error / Ventana y Estado)**
- **Dado que** el Ciclo de postulación de un Programa de beca ya cerró según la hora oficial del sistema (o mi postulación ya transitó a estado `"En verificación"` o posterior),
- **Cuando** intento cargar o reemplazar un documento de soporte en dicha postulación,
- **Entonces** el sistema rechaza la operación sin subir archivos a Firebase, mantiene intactos los documentos previamente asociados y notifica que la carga documental no está habilitada porque el plazo cerró o la postulación ya salió del estado `"Recibida"`.

**Escenario 5: Manejo de fallo temporal del servicio de almacenamiento en Firebase (Escenario Alternativo / Resiliencia)**
- **Dado que** intento cargar o reemplazar un documento de soporte válido para mi postulación en estado `"Recibida"` dentro del plazo vigente,
- **Cuando** el servicio de almacenamiento en Firebase falla o no responde durante la transferencia del archivo,
- **Entonces** el sistema no registra el documento como cargado (ni sobrescribe una versión previa existente), mantiene intactos los demás soportes ya adjuntados, informa el fallo de carga de forma clara y permite reintentar el envío del archivo.

**Escenario 6: Bloqueo de carga sobre una postulación ajena o por rol no autorizado (Escenario de Error / Seguridad)**
- **Dado que** accedo con mi perfil de Postulante e intento cargar o reemplazar un archivo en la postulación de otro estudiante (o accedo con un rol distinto de Postulante, como Coordinador de programa o Administrador financiero),
- **Cuando** envío la solicitud de carga de documento sobre esa postulación,
- **Entonces** el sistema deniega la operación sin almacenar ningún archivo y muestra un mensaje indicando que no poseo permisos para adjuntar documentos en esa postulación.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-03-HU-1 |
| **Título** | Cargar documentos de soporte en Firebase |
| **Relacionado con** | RF-03 (Carga de documentos de soporte) |
| **Declaración** | **COMO** Postulante,<br>**QUIERO** adjuntar los documentos de soporte exigidos por el Programa de beca (notas, constancia de ingresos, identificación, cartas de recomendación, entre otros) a mi postulación,<br>**PARA** respaldar los datos de mi solicitud en el almacenamiento institucional y avanzar hacia la completitud de mi expediente. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-01-HU-1, RF-02-HU-1, RF-02-HU-3, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Carga exitosa de un documento de soporte requerido en Firebase**<br>• Dado que accedo como Postulante a una postulación propia en estado `"Recibida"` dentro de la ventana temporal vigente del Ciclo de postulación,<br>• Cuando selecciono uno de los documentos requeridos por el Programa de beca, adjunto un archivo en formato PDF, JPG o PNG con un tamaño menor o igual a 5 MB y confirmo la carga,<br>• Entonces el sistema almacena el archivo en la cuenta institucional de Firebase mediante el puerto de almacenamiento, vincula la referencia al documento requerido de mi postulación, lo marca como cargado y confirma la operación exitosamente.<br><br>**Escenario 2: Reemplazo voluntario de un archivo ya cargado antes de completar la postulación**<br>• Dado que mi postulación permanece en estado `"Recibida"` dentro de la ventana abierta del Ciclo de postulación y ya cargué previamente un documento requerido en Firebase,<br>• Cuando adjunto una versión corregida válida (PDF, JPG o PNG de hasta 5 MB) para ese mismo documento requerido y confirmo el reemplazo,<br>• Entonces el sistema almacena la nueva versión en Firebase, actualiza la referencia vigente del documento en mi postulación y confirma el reemplazo exitoso manteniendo la postulación en estado `"Recibida"`.<br><br>**Escenario 3: Rechazo por formato no permitido o tamaño superior a 5 MB**<br>• Dado que estoy adjuntando un documento de soporte en mi postulación en estado `"Recibida"` dentro del plazo vigente,<br>• Cuando intento cargar un archivo con un formato distinto de PDF, JPG o PNG, o cuyo tamaño supera los 5 MB,<br>• Entonces el sistema rechaza el archivo sin transferirlo a Firebase, mantiene intactos los documentos previamente cargados y muestra un mensaje de error indicando que solo se admiten archivos PDF, JPG o PNG de hasta 5 MB.<br><br>**Escenario 4: Bloqueo de carga o reemplazo por ciclo cerrado o estado posterior a Recibida**<br>• Dado que el Ciclo de postulación de un Programa de beca ya cerró según la hora oficial del sistema (o mi postulación ya transitó a estado `"En verificación"` o posterior),<br>• Cuando intento cargar o reemplazar un documento de soporte en dicha postulación,<br>• Entonces el sistema rechaza la operación sin subir archivos a Firebase, mantiene intactos los documentos previamente asociados y notifica que la carga documental no está habilitada porque el plazo cerró o la postulación ya salió del estado `"Recibida"`.<br><br>**Escenario 5: Manejo de fallo temporal del servicio de almacenamiento en Firebase**<br>• Dado que intento cargar o reemplazar un documento de soporte válido para mi postulación en estado `"Recibida"` dentro del plazo vigente,<br>• Cuando el servicio de almacenamiento en Firebase falla o no responde durante la transferencia del archivo,<br>• Entonces el sistema no registra el documento como cargado (ni sobrescribe una versión previa existente), mantiene intactos los demás soportes ya adjuntados, informa el fallo de carga de forma clara y permite reintentar el envío del archivo.<br><br>**Escenario 6: Bloqueo de carga sobre una postulación ajena o por rol no autorizado**<br>• Dado que accedo con mi perfil de Postulante e intento cargar o reemplazar un archivo en la postulación de otro estudiante (o accedo con un rol distinto de Postulante, como Coordinador de programa o Administrador financiero),<br>• Cuando envío la solicitud de carga de documento sobre esa postulación,<br>• Entonces el sistema deniega la operación sin almacenar ningún archivo y muestra un mensaje indicando que no poseo permisos para adjuntar documentos en esa postulación. |

---

## RF-03-HU-2: Validar completitud documental para avanzar estado

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-03-HU-2
- **Título:** Validar completitud documental para avanzar estado
- **Relacionado con:** RF-03 (Carga de documentos de soporte)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-02-HU-1, RF-02-HU-3, RF-03-HU-1 y RF-37 (dato semilla: usuarios con rol precargado)

### Declaración de la Historia
- **COMO** Postulante,
- **QUIERO** que el sistema verifique que he adjuntado el 100% de los documentos obligatorios exigidos por el Programa de beca antes de dar por completa mi postulación,
- **PARA** asegurar que mi expediente avance correctamente a verificación solo cuando cuenta con toda la documentación requerida.

### Reglas de Negocio y Restricciones Técnicas
- **Regla Estricta del 100% de Documentos Obligatorios:** Una postulación únicamente se considera completa cuando la totalidad (100%) de los documentos obligatorios definidos por el Ciclo de postulación del Programa de beca (RF-02) cuentan con un archivo efectivamente almacenado en Firebase (RF-03-HU-1).
- **Transición Secuencial Permitida:** Al confirmarse la completitud documental dentro de la ventana vigente de la convocatoria, la postulación transita exclusivamente de `"Recibida"` a `"En verificación"`. Está estrictamente prohibido saltar etapas directamente hacia `"En evaluación"` u `"Otorgada"`.
- **Retención en Estado Recibida si Faltan Soportes:** Mientras falte al menos un documento obligatorio, el sistema debe impedir que la postulación sea marcada como completa o transite a `"En verificación"`, informando con exactitud cuáles documentos obligatorios continúan pendientes.
- **Validación Obligatoria en Servidor:** El servidor debe revalidar la presencia del 100% de los documentos obligatorios y la vigencia del Ciclo de postulación en el instante exacto de confirmar la completitud, evitando cambios de estado inválidos o tardíos.
- **Control de Acceso:** La confirmación de completitud documental corresponde exclusivamente al Postulante titular de la postulación (RF-37).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Confirmación exitosa con el 100% de los documentos obligatorios cargados (Camino Feliz)**
- **Dado que** accedo como Postulante a mi postulación en estado `"Recibida"` dentro del Ciclo de postulación vigente y ya cargué en Firebase todos los documentos obligatorios exigidos por el Programa de beca,
- **Cuando** confirmo la finalización de mi carga documental para marcar la postulación como completa,
- **Entonces** el sistema verifica que el 100% de los documentos obligatorios están presentes, actualiza el estado de la postulación de `"Recibida"` a `"En verificación"` (sin saltar a `"En evaluación"`) y confirma que la postulación quedó completa para verificación.

**Escenario 2: Bloqueo de avance cuando falta al menos un documento obligatorio (Escenario de Error / Documentación Incompleta)**
- **Dado que** mi postulación se encuentra en estado `"Recibida"` dentro de un Ciclo de postulación que exige tres documentos obligatorios y únicamente he cargado dos de ellos,
- **Cuando** intento confirmar la completitud de mi postulación para enviarla a verificación,
- **Entonces** el sistema bloquea la transición, mantiene la postulación en estado `"Recibida"` y muestra un mensaje indicando que la postulación está incompleta junto con el nombre del documento obligatorio faltante.

**Escenario 3: Bloqueo de confirmación tras el cierre del ciclo de postulación (Escenario de Error / Ventana Temporal)**
- **Dado que** cargué todos mis documentos obligatorios antes del cierre del Ciclo de postulación, pero no confirmé la completitud documental antes de vencer el plazo oficial,
- **Cuando** el reloj oficial del sistema supera la fecha de cierre de postulaciones e intento confirmar la completitud,
- **Entonces** el sistema rechaza la transición manteniendo la postulación en estado `"Recibida"` y notifica que el plazo del ciclo de postulación ha finalizado.

**Escenario 4: Rechazo de reconfirmación sobre una postulación ya completada (Escenario Alternativo / Idempotencia de Estado)**
- **Dado que** mi postulación ya transitó previamente a estado `"En verificación"` (o a un estado posterior válido del flujo),
- **Cuando** intento ejecutar nuevamente la confirmación de completitud documental sobre esa misma postulación,
- **Entonces** el sistema rechaza la operación sin alterar el estado vigente e informa que la postulación ya fue completada previamente.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-03-HU-2 |
| **Título** | Validar completitud documental para avanzar estado |
| **Relacionado con** | RF-03 (Carga de documentos de soporte) |
| **Declaración** | **COMO** Postulante,<br>**QUIERO** que el sistema verifique que he adjuntado el 100% de los documentos obligatorios exigidos por el Programa de beca antes de dar por completa mi postulación,<br>**PARA** asegurar que mi expediente avance correctamente a verificación solo cuando cuenta con toda la documentación requerida. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-02-HU-1, RF-02-HU-3, RF-03-HU-1 y RF-37 (dato semilla: usuarios con rol precargado) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Confirmación exitosa con el 100% de los documentos obligatorios cargados**<br>• Dado que accedo como Postulante a mi postulación en estado `"Recibida"` dentro del Ciclo de postulación vigente y ya cargué en Firebase todos los documentos obligatorios exigidos por el Programa de beca,<br>• Cuando confirmo la finalización de mi carga documental para marcar la postulación como completa,<br>• Entonces el sistema verifica que el 100% de los documentos obligatorios están presentes, actualiza el estado de la postulación de `"Recibida"` a `"En verificación"` (sin saltar a `"En evaluación"`) y confirma que la postulación quedó completa para verificación.<br><br>**Escenario 2: Bloqueo de avance cuando falta al menos un documento obligatorio**<br>• Dado que mi postulación se encuentra en estado `"Recibida"` dentro de un Ciclo de postulación que exige tres documentos obligatorios y únicamente he cargado dos de ellos,<br>• Cuando intento confirmar la completitud de mi postulación para enviarla a verificación,<br>• Entonces el sistema bloquea la transición, mantiene la postulación en estado `"Recibida"` y muestra un mensaje indicando que la postulación está incompleta junto con el nombre del documento obligatorio faltante.<br><br>**Escenario 3: Bloqueo de confirmación tras el cierre del ciclo de postulación**<br>• Dado que cargué todos mis documentos obligatorios antes del cierre del Ciclo de postulación, pero no confirmé la completitud documental antes de vencer el plazo oficial,<br>• Cuando el reloj oficial del sistema supera la fecha de cierre de postulaciones e intento confirmar la completitud,<br>• Entonces el sistema rechaza la transición manteniendo la postulación en estado `"Recibida"` y notifica que el plazo del ciclo de postulación ha finalizado.<br><br>**Escenario 4: Rechazo de reconfirmación sobre una postulación ya completada**<br>• Dado que mi postulación ya transitó previamente a estado `"En verificación"` (o a un estado posterior válido del flujo),<br>• Cuando intento ejecutar nuevamente la confirmación de completitud documental sobre esa misma postulación,<br>• Entonces el sistema rechaza la operación sin alterar el estado vigente e informa que la postulación ya fue completada previamente. |

---

## RF-03-HU-3: Consultar documentos de soporte de la postulación

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-03-HU-3
- **Título:** Consultar documentos de soporte de la postulación
- **Relacionado con:** RF-03 (Carga de documentos de soporte)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-03-HU-1, RF-02-HU-1 y RF-37 (dato semilla: usuarios con rol precargado)

### Declaración de la Historia
- **COMO** Postulante o Coordinador de programa,
- **QUIERO** consultar el estado de carga de los documentos obligatorios (cargados frente a faltantes) y visualizar los archivos adjuntos de una postulación desde Firebase,
- **PARA** conocer qué soportes faltan por entregar o revisar la documentación cargada resguardando la confidencialidad del expediente.

### Reglas de Negocio y Restricciones Técnicas
- **Contraste Claro entre Cargados y Faltantes:** La consulta debe listar todos los documentos obligatorios configurados para el Ciclo de postulación (RF-02), señalando de forma inequívoca cuáles ya fueron cargados y cuáles permanecen pendientes.
- **Lectura Exclusiva desde Firebase (Restricción Técnica Obligatoria):** La visualización o descarga de cualquier archivo cargado se efectúa mediante el puerto de almacenamiento conectado a la cuenta institucional de Firebase de la Fundación (aceptándose el emulador de Firebase), sin almacenamientos paralelos.
- **Control de Acceso y Confidencialidad Documental:** Dado que los soportes incluyen información sensible (como constancias de ingresos familiares), un Postulante únicamente puede consultar los documentos de sus propias postulaciones y el Coordinador de programa puede consultar los de las postulaciones registradas en los programas; cualquier otro Postulante, el Administrador financiero o un evaluador no asignado al caso (cuyo acceso asignado corresponde a RF-08-HU-1) tiene denegada esta consulta.
- **Resiliencia ante Indisponibilidad Parcial de Firebase:** Si un archivo específico no puede recuperarse temporalmente desde Firebase, el sistema debe mostrar el listado documental sin bloquear toda la vista, señalar puntualmente el archivo afectado y ofrecer la opción de reintentar su carga.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Consulta exitosa de documentos cargados y faltantes por el postulante titular (Camino Feliz — Postulante)**
- **Dado que** accedo como Postulante a mi propia postulación de un Programa de beca que exige tres documentos obligatorios, habiendo cargado dos de ellos en Firebase,
- **Cuando** consulto la sección de documentos de soporte de mi postulación y solicito visualizar uno de los archivos cargados,
- **Entonces** el sistema muestra los tres documentos requeridos diferenciando claramente los dos cargados del documento faltante, y recupera el archivo solicitado desde Firebase para su visualización.

**Escenario 2: Consulta exitosa del expediente documental por el coordinador de programa (Camino Feliz — Coordinador)**
- **Dado que** accedo con mi perfil precargado de Coordinador de programa al expediente de un Postulante con documentos cargados en Firebase,
- **Cuando** consulto la documentación de soporte de esa postulación y abro un archivo adjunto,
- **Entonces** el sistema despliega el estado de cumplimiento de cada documento obligatorio y permite visualizar el archivo correspondiente recuperado desde Firebase.

**Escenario 3: Bloqueo de consulta documental para terceros y roles no autorizados (Escenario de Error / Seguridad y Confidencialidad)**
- **Dado que** accedo como un Postulante distinto al titular de la postulación (o con un rol interno sin autorización sobre el expediente, como Administrador financiero o un Miembro del comité evaluador no asignado al caso),
- **Cuando** intento consultar la lista de documentos o acceder a un archivo adjunto de esa postulación,
- **Entonces** el sistema deniega el acceso, oculta los soportes confidenciales del expediente y muestra un mensaje indicando que no poseo permisos para consultar dicha documentación.

**Escenario 4: Indisponibilidad temporal de un archivo en Firebase durante la consulta (Escenario Alternativo / Resiliencia)**
- **Dado que** accedo de forma autorizada a la consulta de documentos de una postulación cuyos archivos fueron registrados previamente,
- **Cuando** Firebase tarda en responder o falla al recuperar uno de los archivos adjuntos,
- **Entonces** el sistema despliega igualmente el listado completo de documentos requeridos y su estado de carga sin bloquear la vista, muestra una alerta puntual sobre el archivo afectado y ofrece una opción para reintentar su obtención.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-03-HU-3 |
| **Título** | Consultar documentos de soporte de la postulación |
| **Relacionado con** | RF-03 (Carga de documentos de soporte) |
| **Declaración** | **COMO** Postulante o Coordinador de programa,<br>**QUIERO** consultar el estado de carga de los documentos obligatorios (cargados frente a faltantes) y visualizar los archivos adjuntos de una postulación desde Firebase,<br>**PARA** conocer qué soportes faltan por entregar o revisar la documentación cargada resguardando la confidencialidad del expediente. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-03-HU-1, RF-02-HU-1 y RF-37 (dato semilla: usuarios con rol precargado) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Consulta exitosa de documentos cargados y faltantes por el postulante titular**<br>• Dado que accedo como Postulante a mi propia postulación de un Programa de beca que exige tres documentos obligatorios, habiendo cargado dos de ellos en Firebase,<br>• Cuando consulto la sección de documentos de soporte de mi postulación y solicito visualizar uno de los archivos cargados,<br>• Entonces el sistema muestra los tres documentos requeridos diferenciando claramente los dos cargados del documento faltante, y recupera el archivo solicitado desde Firebase para su visualización.<br><br>**Escenario 2: Consulta exitosa del expediente documental por el coordinador de programa**<br>• Dado que accedo con mi perfil precargado de Coordinador de programa al expediente de un Postulante con documentos cargados en Firebase,<br>• Cuando consulto la documentación de soporte de esa postulación y abro un archivo adjunto,<br>• Entonces el sistema despliega el estado de cumplimiento de cada documento obligatorio y permite visualizar el archivo correspondiente recuperado desde Firebase.<br><br>**Escenario 3: Bloqueo de consulta documental para terceros y roles no autorizados**<br>• Dado que accedo como un Postulante distinto al titular de la postulación (o con un rol interno sin autorización sobre el expediente, como Administrador financiero o un Miembro del comité evaluador no asignado al caso),<br>• Cuando intento consultar la lista de documentos o acceder a un archivo adjunto de esa postulación,<br>• Entonces el sistema deniega el acceso, oculta los soportes confidenciales del expediente y muestra un mensaje indicando que no poseo permisos para consultar dicha documentación.<br><br>**Escenario 4: Indisponibilidad temporal de un archivo en Firebase durante la consulta**<br>• Dado que accedo de forma autorizada a la consulta de documentos de una postulación cuyos archivos fueron registrados previamente,<br>• Cuando Firebase tarda en responder o falla al recuperar uno de los archivos adjuntos,<br>• Entonces el sistema despliega igualmente el listado completo de documentos requeridos y su estado de carga sin bloquear la vista, muestra una alerta puntual sobre el archivo afectado y ofrece una opción para reintentar su obtención. |

---

# RF-04 — Verificación automática de elegibilidad básica

## RF-04-HU-1: Ejecutar verificación automática de elegibilidad básica

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-04-HU-1
- **Título:** Ejecutar verificación automática de elegibilidad básica
- **Relacionado con:** RF-04 (Verificación automática de elegibilidad básica)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-11-HU-1, RF-02-HU-1, RF-01-HU-1, RF-03-HU-2, RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa,
- **QUIERO** que el sistema verifique automáticamente las reglas básicas de elegibilidad específicas del Programa de beca sobre las postulaciones en estado `"En verificación"`,
- **PARA** identificar de forma objetiva qué postulantes cumplen todos los requisitos previos y dejarlos habilitados para ser asignados al comité evaluador.

### Reglas de Negocio y Restricciones Técnicas
- **Disparo Inmediato y Síncrono al Entrar en Verificación:** La verificación automática de elegibilidad básica se dispara de forma inmediata y síncrona en el mismo instante en que la postulación transita de `"Recibida"` a `"En verificación"` al confirmarse la completitud documental (RF-03-HU-2), sin requerir procesamiento masivo en segundo plano. Las postulaciones en estado `"Recibida"` quedan excluidas hasta completar su documentación.
- **Reglas Específicas Evaluadas Automáticamente:** Considerando que RF-01-HU-2 ya filtró la pertenencia al catálogo general de RF-14, la verificación automática comprueba de forma conjunta cuatro condiciones para el Programa de beca y el periodo académico actual (RF-38):
  1. La Universidad aliada y la carrera del postulante (con estatus de `matriculado` o `admitido`) forman parte de las universidades y carreras elegibles configuradas específicamente para ese Programa de beca (RF-11).
  2. El 100% de los documentos obligatorios definidos por el Ciclo de postulación (RF-02) se encuentran cargados y confirmados (RF-03).
  3. El promedio académico registrado del postulante cumple el umbral del criterio adicional configurado en la convocatoria (RF-02, es decir, `promedio académico >= promedio mínimo exigido` en la escala de 0 a 20).
  4. Revalidación de que el postulante continúa sin poseer ninguna beca en estado `"Activa"` en el periodo académico actual (RF-38), comprobada sobre las becas existentes al momento de la verificación.
- **Frontera de Transición de Estado (Contrato con RF-06-HU-2):** Cuando una postulación aprueba las cuatro condiciones anteriores, mantiene su estado formal en `"En verificación"` con resultado de elegibilidad aprobada, quedando inmediatamente habilitada para que RF-06-HU-2 la asigne al comité evaluador y ejecute la transición a `"En evaluación"`.
- **Trazabilidad de Ejecución:** El resultado de la verificación automática y la fecha y hora exacta de su ejecución quedan almacenados de forma permanente en el expediente de la postulación.
- **Control de Acceso:** La supervisión y consulta administrativa de las postulaciones verificadas como elegibles corresponde exclusivamente al perfil precargado con rol de Coordinador de programa (RF-37).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Verificación automática síncrona aprobada y habilitación para asignación al comité (Camino Feliz)**
- **Dado que** una postulación cumple con universidad y carrera elegibles para ese Programa de beca específico (con estatus matriculado o admitido), tiene cargado el 100% de los documentos obligatorios, alcanza el promedio mínimo del Ciclo de postulación y el estudiante no posee ninguna beca en estado `"Activa"` en el periodo académico actual,
- **Cuando** la postulación transita de `"Recibida"` a `"En verificación"` al confirmarse su completitud documental en RF-03-HU-2,
- **Entonces** el sistema ejecuta inmediata y síncronamente la verificación automática de elegibilidad básica, registra el resultado de elegibilidad aprobada con su marca temporal, mantiene su estado formal en `"En verificación"` (sin transitarla todavía a `"En evaluación"`) y la deja habilitada para asignación al comité evaluador.

**Escenario 2: Exclusión de postulaciones incompletas en estado Recibida (Escenario de Error / Precondición de Estado)**
- **Dado que** una postulación permanece en estado `"Recibida"` porque no completó el 100% de sus documentos obligatorios en RF-03-HU-2,
- **Cuando** se consulta el conjunto de postulaciones verificadas y habilitadas para el comité evaluador del Ciclo de postulación,
- **Entonces** el sistema no dispara la verificación automática sobre esa postulación incompleta ni la habilita para asignación al comité evaluador.

**Escenario 3: Aprobación automática síncrona en el valor límite exacto del criterio adicional (Escenario Alternativo / Borde)**
- **Dado que** el Ciclo de postulación de un Programa de beca exige un promedio académico mínimo de `15.00` en la escala de 0 a 20 y una postulación registra un promedio exacto de `15.00` cumpliendo además universidad/carrera elegible para el programa, 100% de documentos obligatorios y ausencia de beca `"Activa"`,
- **Cuando** la postulación ingresa a `"En verificación"` y se dispara síncronamente la verificación automática de elegibilidad básica,
- **Entonces** el sistema considera cumplido el criterio adicional, registra la elegibilidad básica como aprobada manteniendo su estado formal en `"En verificación"` y la deja habilitada para asignación al comité.

**Escenario 4: Bloqueo de consulta administrativa para roles no autorizados (Escenario de Error / Seguridad)**
- **Dado que** accedo a la plataforma con un rol distinto de Coordinador de programa (por ejemplo, Postulante, Miembro del comité evaluador o Administrador financiero),
- **Cuando** intento consultar la bandeja administrativa de verificación automática de elegibilidad de un programa,
- **Entonces** el sistema deniega el acceso y muestra un mensaje indicando que esa función corresponde exclusivamente al Coordinador de programa.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-04-HU-1 |
| **Título** | Ejecutar verificación automática de elegibilidad básica |
| **Relacionado con** | RF-04 (Verificación automática de elegibilidad básica) |
| **Declaración** | **COMO** Coordinador de programa,<br>**QUIERO** que el sistema verifique automáticamente las reglas básicas de elegibilidad específicas del Programa de beca sobre las postulaciones en estado `"En verificación"`,<br>**PARA** identificar de forma objetiva qué postulantes cumplen todos los requisitos previos y dejarlos habilitados para ser asignados al comité evaluador. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-11-HU-1, RF-02-HU-1, RF-01-HU-1, RF-03-HU-2, RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Verificación automática síncrona aprobada y habilitación para asignación al comité**<br>• Dado que una postulación cumple con universidad y carrera elegibles para ese Programa de beca específico (con estatus matriculado o admitido), tiene cargado el 100% de los documentos obligatorios, alcanza el promedio mínimo del Ciclo de postulación y el estudiante no posee ninguna beca en estado `"Activa"` en el periodo académico actual,<br>• Cuando la postulación transita de `"Recibida"` a `"En verificación"` al confirmarse su completitud documental en RF-03-HU-2,<br>• Entonces el sistema ejecuta inmediata y síncronamente la verificación automática de elegibilidad básica, registra el resultado de elegibilidad aprobada con su marca temporal, mantiene su estado formal en `"En verificación"` (sin transitarla todavía a `"En evaluación"`) y la deja habilitada para asignación al comité evaluador.<br><br>**Escenario 2: Exclusión de postulaciones incompletas en estado Recibida**<br>• Dado que una postulación permanece en estado `"Recibida"` porque no completó el 100% de sus documentos obligatorios en RF-03-HU-2,<br>• Cuando se consulta el conjunto de postulaciones verificadas y habilitadas para el comité evaluador del Ciclo de postulación,<br>• Entonces el sistema no dispara la verificación automática sobre esa postulación incompleta ni la habilita para asignación al comité evaluador.<br><br>**Escenario 3: Aprobación automática síncrona en el valor límite exacto del criterio adicional**<br>• Dado que el Ciclo de postulación de un Programa de beca exige un promedio académico mínimo de `15.00` en la escala de 0 a 20 y una postulación registra un promedio exacto de `15.00` cumpliendo además universidad/carrera elegible para el programa, 100% de documentos obligatorios y ausencia de beca `"Activa"`,<br>• Cuando la postulación ingresa a `"En verificación"` y se dispara síncronamente la verificación automática de elegibilidad básica,<br>• Entonces el sistema considera cumplido el criterio adicional, registra la elegibilidad básica como aprobada manteniendo su estado formal en `"En verificación"` y la deja habilitada para asignación al comité.<br><br>**Escenario 4: Bloqueo de consulta administrativa para roles no autorizados**<br>• Dado que accedo a la plataforma con un rol distinto de Coordinador de programa (por ejemplo, Postulante, Miembro del comité evaluador o Administrador financiero),<br>• Cuando intento consultar la bandeja administrativa de verificación automática de elegibilidad de un programa,<br>• Entonces el sistema deniega el acceso y muestra un mensaje indicando que esa función corresponde exclusivamente al Coordinador de programa. |

---

## RF-04-HU-2: Marcar postulación como No elegible con motivo

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-04-HU-2
- **Título:** Marcar postulación como No elegible con motivo
- **Relacionado con:** RF-04 (Verificación automática de elegibilidad básica)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-04-HU-1, RF-11-HU-1, RF-02-HU-1, RF-03-HU-2, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa,
- **QUIERO** que el sistema marque automáticamente como `"No elegible"` y registre el motivo exacto de toda postulación que incumpla alguna regla básica de elegibilidad del Programa de beca,
- **PARA** descartar automáticamente los casos no aptos antes de la etapa de evaluación sin ocupar tiempo del comité evaluador.

### Reglas de Negocio y Restricciones Técnicas
- **Transición Automática a No Elegible:** Si durante la verificación automática (RF-04-HU-1) una postulación en estado `"En verificación"` incumple al menos una de las cuatro reglas básicas (universidad o carrera no elegible para ese Programa de beca específico, falta de documentación obligatoria, promedio académico inferior al mínimo configurado en la convocatoria o existencia sobrevenida de una beca `"Activa"` en el periodo académico actual), el sistema debe transitarla automáticamente de `"En verificación"` a `"No elegible"`.
- **Registro Completo y Claro de Motivos:** El sistema debe persistir de manera legible y permanente el motivo específico de cada regla incumplida; si una postulación falla en más de una regla simultáneamente, deben registrarse todos los motivos detectados.
- **Exclusión Definitiva de Evaluación y Ranking:** Toda postulación en estado `"No elegible"` queda bloqueada permanentemente para ser asignada al comité evaluador (RF-06-HU-2) o incorporada al ranking (RF-09-HU-2), sin permitir que pase a `"En evaluación"` ni que el resultado sea modificado o revertido manualmente.
- **Control de Acceso:** La visualización administrativa del listado de postulaciones marcadas como `"No elegible"` y sus motivos corresponde al perfil precargado con rol de Coordinador de programa (RF-37).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Marcado automático como No elegible por universidad/carrera del programa o criterio adicional (Camino Principal / Descarte Automático)**
- **Dado que** una postulación se encuentra en estado `"En verificación"`, pero la universidad o carrera del estudiante no forma parte de las elegibles configuradas para ese Programa de beca específico (o su promedio académico es inferior al promedio mínimo exigido por el Ciclo de postulación),
- **Cuando** se ejecuta la verificación automática de elegibilidad básica,
- **Entonces** el sistema transita automáticamente la postulación de `"En verificación"` a `"No elegible"`, registra de forma permanente el motivo exacto del incumplimiento y la excluye de la lista de casos habilitados para el comité evaluador.

**Escenario 2: Marcado automático como No elegible por beca activa sobrevenida en el periodo actual (Escenario de Validación / Revalidación)**
- **Dado que** un Postulante se registró sin beca activa en RF-01 y su postulación llegó a estado `"En verificación"`, pero antes de ejecutarse la verificación automática aceptó otra oferta pasando a poseer una beca en estado `"Activa"` en el periodo académico actual,
- **Cuando** se ejecuta la verificación automática de elegibilidad básica sobre esa postulación,
- **Entonces** el sistema detecta la beca `"Activa"` existente en el periodo actual, transita la postulación a `"No elegible"` y registra como motivo que el estudiante ya posee una beca activa en el periodo académico vigente.

**Escenario 3: Registro conjunto de múltiples motivos de incumplimiento (Escenario Alternativo / Múltiples Fallos)**
- **Dado que** una postulación en estado `"En verificación"` incumple simultáneamente más de una regla básica (por ejemplo, su carrera no es elegible para ese Programa de beca y además su promedio académico es inferior al mínimo de la convocatoria),
- **Cuando** se ejecuta la verificación automática de elegibilidad básica,
- **Entonces** el sistema transita la postulación a `"No elegible"` y registra conjuntamente todos los motivos de incumplimiento detectados para que queden claros y auditables.

**Escenario 4: Inmutabilidad del estado No elegible y bloqueo de paso a evaluación (Escenario de Error / Integridad del Flujo)**
- **Dado que** una postulación ya fue marcada automáticamente en estado `"No elegible"`,
- **Cuando** se intenta modificar manualmente su resultado de elegibilidad o seleccionarla para pasarla a `"En evaluación"` en el comité evaluador,
- **Entonces** el sistema bloquea la operación, mantiene intactos el estado `"No elegible"` y sus motivos registrados, y notifica que las postulaciones no elegibles no pueden pasar a evaluación.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-04-HU-2 |
| **Título** | Marcar postulación como No elegible con motivo |
| **Relacionado con** | RF-04 (Verificación automática de elegibilidad básica) |
| **Declaración** | **COMO** Coordinador de programa,<br>**QUIERO** que el sistema marque automáticamente como `"No elegible"` y registre el motivo exacto de toda postulación que incumpla alguna regla básica de elegibilidad del Programa de beca,<br>**PARA** descartar automáticamente los casos no aptos antes de la etapa de evaluación sin ocupar tiempo del comité evaluador. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-04-HU-1, RF-11-HU-1, RF-02-HU-1, RF-03-HU-2, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Marcado automático como No elegible por universidad/carrera del programa o criterio adicional**<br>• Dado que una postulación se encuentra en estado `"En verificación"`, pero la universidad o carrera del estudiante no forma parte de las elegibles configuradas para ese Programa de beca específico (o su promedio académico es inferior al promedio mínimo exigido por el Ciclo de postulación),<br>• Cuando se ejecuta la verificación automática de elegibilidad básica,<br>• Entonces el sistema transita automáticamente la postulación de `"En verificación"` a `"No elegible"`, registra de forma permanente el motivo exacto del incumplimiento y la excluye de la lista de casos habilitados para el comité evaluador.<br><br>**Escenario 2: Marcado automático como No elegible por beca activa sobrevenida en el periodo actual**<br>• Dado que un Postulante se registró sin beca activa en RF-01 y su postulación llegó a estado `"En verificación"`, pero antes de ejecutarse la verificación automática aceptó otra oferta pasando a poseer una beca en estado `"Activa"` en el periodo académico actual,<br>• Cuando se ejecuta la verificación automática de elegibilidad básica sobre esa postulación,<br>• Entonces el sistema detecta la beca `"Activa"` existente en el periodo actual, transita la postulación a `"No elegible"` y registra como motivo que el estudiante ya posee una beca activa en el periodo académico vigente.<br><br>**Escenario 3: Registro conjunto de múltiples motivos de incumplimiento**<br>• Dado que una postulación en estado `"En verificación"` incumple simultáneamente más de una regla básica (por ejemplo, su carrera no es elegible para ese Programa de beca y además su promedio académico es inferior al mínimo de la convocatoria),<br>• Cuando se ejecuta la verificación automática de elegibilidad básica,<br>• Entonces el sistema transita la postulación a `"No elegible"` y registra conjuntamente todos los motivos de incumplimiento detectados para que queden claros y auditables.<br><br>**Escenario 4: Inmutabilidad del estado No elegible y bloqueo de paso a evaluación**<br>• Dado que una postulación ya fue marcada automáticamente en estado `"No elegible"`,<br>• Cuando se intenta modificar manualmente su resultado de elegibilidad o seleccionarla para pasarla a `"En evaluación"` en el comité evaluador,<br>• Entonces el sistema bloquea la operación, mantiene intactos el estado `"No elegible"` y sus motivos registrados, y notifica que las postulaciones no elegibles no pueden pasar a evaluación. |

---

## RF-04-HU-3: Consultar resultado y motivo de elegibilidad

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-04-HU-3
- **Título:** Consultar resultado y motivo de elegibilidad
- **Relacionado con:** RF-04 (Verificación automática de elegibilidad básica)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-04-HU-1, RF-04-HU-2 y RF-37 (dato semilla: usuarios con rol precargado)

### Declaración de la Historia
- **COMO** Postulante,
- **QUIERO** consultar el resultado de la verificación automática de elegibilidad de mi postulación y visualizar claramente el motivo cuando resulte `"No elegible"`,
- **PARA** conocer con transparencia si cumplí los requisitos básicos del Programa de beca o la razón exacta por la cual mi solicitud no avanzó a evaluación.

### Reglas de Negocio y Restricciones Técnicas
- **Visibilidad Clara del Motivo de No Elegibilidad:** Si la postulación del estudiante fue marcada como `"No elegible"`, el sistema debe mostrar de manera directa, clara y completa el motivo o lista de motivos exactos registrados por la verificación automática (RF-04-HU-2).
- **Visibilidad de Elegibilidad Aprobada sin Exponer Datos Internos:** Si la postulación superó la verificación automática, el sistema informa al Postulante que cumplió la elegibilidad básica y muestra el estado vigente de su postulación (lista para evaluación o `"En evaluación"` una vez asignada en RF-06-HU-2), manteniendo ocultos los nombres de evaluadores, rúbricas, puntajes y ranking.
- **Indicación de Estado Pendiente:** Dado que la verificación automática se ejecuta de forma inmediata al completarse la carga documental, el resultado pendiente corresponde únicamente a postulaciones que aún permanecen en estado `"Recibida"` con documentación obligatoria sin completar.
- **Control de Acceso y Privacidad:** Un Postulante únicamente puede consultar el resultado y motivo de elegibilidad de sus propias postulaciones (RF-37), bloqueando cualquier acceso a resultados de otros estudiantes.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Visualización del estado No elegible y su motivo exacto por el postulante (Camino Feliz — No Elegible)**
- **Dado que** accedo como Postulante y mi postulación pasó a estado `"No elegible"` tras la verificación automática de elegibilidad básica,
- **Cuando** consulto el estado y resultado de mi postulación,
- **Entonces** el sistema muestra claramente el estado `"No elegible"` acompañado del motivo o motivos específicos que originaron el incumplimiento.

**Escenario 2: Visualización del resultado favorable de elegibilidad por el postulante (Camino Feliz — Elegible)**
- **Dado que** accedo como Postulante y mi postulación superó exitosamente la verificación automática de elegibilidad básica,
- **Cuando** consulto el estado y resultado de mi postulación,
- **Entonces** el sistema confirma que cumplí los requisitos básicos de elegibilidad y muestra el estado actual de mi trámite sin exponer evaluadores, puntajes ni información interna del comité.

**Escenario 3: Visualización controlada cuando la postulación aún permanece en estado Recibida (Escenario Alternativo / Pendiente)**
- **Dado que** accedo como Postulante y mi postulación aún permanece en estado `"Recibida"` porque no he completado ni confirmado el 100% de los documentos obligatorios,
- **Cuando** consulto el resultado de elegibilidad de mi postulación,
- **Entonces** el sistema muestra el estado vigente `"Recibida"` e informa que la verificación automática de elegibilidad se ejecutará una vez completada la carga documental obligatoria.

**Escenario 4: Bloqueo de consulta del resultado de elegibilidad de otro postulante (Escenario de Error / Privacidad)**
- **Dado que** accedo a la plataforma con mi perfil de Postulante,
- **Cuando** intento consultar el resultado o motivo de elegibilidad perteneciente a la postulación de otro Postulante,
- **Entonces** el sistema deniega el acceso, oculta el estado y los motivos del tercero y muestra un mensaje indicando que no poseo permisos para consultar esa postulación.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-04-HU-3 |
| **Título** | Consultar resultado y motivo de elegibilidad |
| **Relacionado con** | RF-04 (Verificación automática de elegibilidad básica) |
| **Declaración** | **COMO** Postulante,<br>**QUIERO** consultar el resultado de la verificación automática de elegibilidad de mi postulación y visualizar claramente el motivo cuando resulte `"No elegible"`,<br>**PARA** conocer con transparencia si cumplí los requisitos básicos del Programa de beca o la razón exacta por la cual mi solicitud no avanzó a evaluación. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-04-HU-1, RF-04-HU-2 y RF-37 (dato semilla: usuarios con rol precargado) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Visualización del estado No elegible y su motivo exacto por el postulante**<br>• Dado que accedo como Postulante y mi postulación pasó a estado `"No elegible"` tras la verificación automática de elegibilidad básica,<br>• Cuando consulto el estado y resultado de mi postulación,<br>• Entonces el sistema muestra claramente el estado `"No elegible"` acompañado del motivo o motivos específicos que originaron el incumplimiento.<br><br>**Escenario 2: Visualización del resultado favorable de elegibilidad por el postulante**<br>• Dado que accedo como Postulante y mi postulación superó exitosamente la verificación automática de elegibilidad básica,<br>• Cuando consulto el estado y resultado de mi postulación,<br>• Entonces el sistema confirma que cumplí los requisitos básicos de elegibilidad y muestra el estado actual de mi trámite sin exponer evaluadores, puntajes ni información interna del comité.<br><br>**Escenario 3: Visualización controlada cuando la postulación aún permanece en estado Recibida**<br>• Dado que accedo como Postulante y mi postulación aún permanece en estado `"Recibida"` porque no he completado ni confirmado el 100% de los documentos obligatorios,<br>• Cuando consulto el resultado de elegibilidad de mi postulación,<br>• Entonces el sistema muestra el estado vigente `"Recibida"` e informa que la verificación automática de elegibilidad se ejecutará una vez completada la carga documental obligatoria.<br><br>**Escenario 4: Bloqueo de consulta del resultado de elegibilidad de otro postulante**<br>• Dado que accedo a la plataforma con mi perfil de Postulante,<br>• Cuando intento consultar el resultado o motivo de elegibilidad perteneciente a la postulación de otro Postulante,<br>• Entonces el sistema deniega el acceso, oculta el estado y los motivos del tercero y muestra un mensaje indicando que no poseo permisos para consultar esa postulación. |

---

# RF-15 — Emisión de carta de otorgamiento

## RF-15-HU-1: Emitir carta de otorgamiento con oferta formal

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-15-HU-1
- **Título:** Emitir carta de otorgamiento con oferta formal
- **Relacionado con:** RF-15 (Emisión de carta de otorgamiento)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-09-HU-1, RF-09-HU-2, RF-11-HU-1, RF-12-HU-2, RF-12-HU-3, RF-35-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa,
- **QUIERO** generar y emitir la carta de otorgamiento con la oferta formal (monto, duración, condiciones de permanencia y fecha límite de aceptación) a un postulante seleccionado del ranking ingresando la justificación obligatoria,
- **PARA** formalizar el otorgamiento de la beca reservando los recursos del programa con trazabilidad auditable para que el estudiante pueda aceptar o rechazar la oferta.

### Reglas de Negocio y Restricciones Técnicas
- **Precondiciones de Estado y Ranking (RF-09):** Solo puede emitirse una carta de otorgamiento para una postulación que se encuentre estrictamente en estado `"En evaluación"`, cuente con puntuación consolidada definitiva (RF-09-HU-1) y esté ubicada sobre la línea de corte del ranking del Programa de beca (RF-09-HU-2). Está prohibido emitir ofertas a postulaciones en otros estados (`"Recibida"`, `"En verificación"`, `"No elegible"`, `"Otorgada"` o `"Rechazada"`) o por debajo de la línea de corte.
- **Validación de Recursos y No Doble Beca Activa:** Antes de confirmar la emisión, el sistema debe validar atómicamente la existencia de presupuesto disponible para otorgar y cupo disponible suficientes (RF-12-HU-2 y RF-12-HU-3), y revalidar que el estudiante no posea ya una beca en estado `"Activa"` en el periodo académico actual (RF-38).
- **Contenido Obligatorio de la Oferta Formal:** Toda carta de otorgamiento debe especificar obligatoriamente: monto total aprobado estrictamente mayor a 0 (que no supere el presupuesto disponible para otorgar), duración en meses (entero positivo coherente con la configuración del Programa de beca), condiciones de permanencia (promedio académico mínimo en escala 0 a 20, horas de servicio si aplica y reportes exigidos) y fecha límite de aceptación estrictamente posterior a la fecha y hora oficial de emisión.
- **Conservación Estructurada e Inmutable (Sin PDF en Firebase):** La carta de otorgamiento se almacena y consulta exclusivamente como un registro estructurado e inmutable dentro de la plataforma; no se genera ni se almacena un archivo PDF en Firebase en el Nivel A.
- **Justificación Obligatoria y Transacción Atómica con Auditoría (RF-35-HU-1):** El Coordinador de programa debe ingresar una justificación textual no vacía del otorgamiento. En una única transacción atómica, el sistema transita la postulación de `"En evaluación"` a `"Otorgada"`, crea la beca asociada en estado `"Otorgada"` (habilitando la fase de aceptación y sirviendo de precondición controlada para RF-19-HU-1), compromete el monto aprobado y descuenta 1 cupo en RF-12, y registra el evento de auditoría en RF-35-HU-1. Si falla cualquiera de estos pasos (incluida la auditoría), toda la operación debe revertirse.
- **Control de Acceso:** La emisión de cartas de otorgamiento corresponde exclusivamente al perfil precargado con rol de Coordinador de programa (RF-37).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Emisión exitosa de carta de otorgamiento y oferta formal (Camino Feliz)**
- **Dado que** accedo como Coordinador de programa y selecciono una postulación en estado `"En evaluación"` con puntuación consolidada ubicada sobre la línea de corte del ranking, cuyo Programa de beca dispone de presupuesto disponible para otorgar y cupo suficientes, y cuyo Postulante no posee ninguna beca en estado `"Activa"` en el periodo académico actual,
- **Cuando** completo el monto total aprobado válido, la duración en meses, las condiciones de permanencia (promedio mínimo en escala 0 a 20, horas de servicio si aplica y reportes exigidos), una fecha límite de aceptación posterior a la hora oficial actual y una justificación textual válida, y confirmo la emisión,
- **Entonces** el sistema ejecuta atómicamente la operación: persiste la carta de otorgamiento como un registro estructurado e inmutable consultable en la plataforma (sin generar ni cargar archivo PDF en Firebase), transita la postulación a `"Otorgada"`, crea la beca en estado `"Otorgada"`, compromete el monto aprobado y descuenta 1 cupo disponible en RF-12, registra el evento de auditoría en RF-35-HU-1 y confirma el otorgamiento exitoso.

**Escenario 2: Bloqueo por postulación fuera de estado válido, bajo línea de corte o con beca activa sobrevenida (Escenario de Error / Precondición)**
- **Dado que** intento emitir una carta de otorgamiento sobre una postulación que no se encuentra en estado `"En evaluación"` (o carece de puntuación consolidada, o quedó por debajo de la línea de corte del ranking, o cuyo estudiante ya activó otra beca en el periodo académico actual),
- **Cuando** solicito confirmar el otorgamiento de esa postulación,
- **Entonces** el sistema bloquea la emisión sin cambiar el estado de la postulación, sin crear la beca y sin comprometer presupuesto ni cupo, mostrando el motivo exacto del bloqueo.

**Escenario 3: Rechazo por datos obligatorios incompletos, fecha límite inválida o ausencia de justificación (Escenario de Error / Validación)**
- **Dado que** estoy emitiendo una carta de otorgamiento para un postulante elegible sobre la línea de corte del ranking,
- **Cuando** ingreso un monto menor o igual a 0, omito la duración o las condiciones de permanencia, configuro una fecha límite igual o anterior a la fecha y hora oficial actual, o dejo vacía la justificación del coordinador e intento confirmar,
- **Entonces** el sistema rechaza la emisión, conserva en pantalla los datos ingresados para su corrección y señala exactamente los campos faltantes o inválidos.

**Escenario 4: Reversión atómica ante fallo de auditoría o denegación por rol no autorizado (Escenario de Error / Integridad y Seguridad)**
- **Dado que** ocurre un fallo técnico al registrar el evento obligatorio de auditoría en RF-35-HU-1 durante la emisión (o intenta emitir una carta un usuario cuyo rol precargado es distinto de Coordinador de programa),
- **Cuando** se procesa la confirmación del otorgamiento,
- **Entonces** el sistema revierte íntegramente la operación (o deniega el acceso si el rol no está autorizado), mantiene la postulación en su estado previo sin crear la beca ni comprometer recursos del programa y muestra el mensaje de error correspondiente.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-15-HU-1 |
| **Título** | Emitir carta de otorgamiento con oferta formal |
| **Relacionado con** | RF-15 (Emisión de carta de otorgamiento) |
| **Declaración** | **COMO** Coordinador de programa,<br>**QUIERO** generar y emitir la carta de otorgamiento con la oferta formal (monto, duración, condiciones de permanencia y fecha límite de aceptación) a un postulante seleccionado del ranking ingresando la justificación obligatoria,<br>**PARA** formalizar el otorgamiento de la beca reservando los recursos del programa con trazabilidad auditable para que el estudiante pueda aceptar o rechazar la oferta. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-09-HU-1, RF-09-HU-2, RF-11-HU-1, RF-12-HU-2, RF-12-HU-3, RF-35-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Emisión exitosa de carta de otorgamiento y oferta formal**<br>• Dado que accedo como Coordinador de programa y selecciono una postulación en estado `"En evaluación"` con puntuación consolidada ubicada sobre la línea de corte del ranking, cuyo Programa de beca dispone de presupuesto disponible para otorgar y cupo suficientes, y cuyo Postulante no posee ninguna beca en estado `"Activa"` en el periodo académico actual,<br>• Cuando completo el monto total aprobado válido, la duración en meses, las condiciones de permanencia (promedio mínimo en escala 0 a 20, horas de servicio si aplica y reportes exigidos), una fecha límite de aceptación posterior a la hora oficial actual y una justificación textual válida, y confirmo la emisión,<br>• Entonces el sistema ejecuta atómicamente la operación: persiste la carta de otorgamiento como un registro estructurado e inmutable consultable en la plataforma (sin generar ni cargar archivo PDF en Firebase), transita la postulación a `"Otorgada"`, crea la beca en estado `"Otorgada"`, compromete el monto aprobado y descuenta 1 cupo disponible en RF-12, registra el evento de auditoría en RF-35-HU-1 y confirma el otorgamiento exitoso.<br><br>**Escenario 2: Bloqueo por postulación fuera de estado válido, bajo línea de corte o con beca activa sobrevenida**<br>• Dado que intento emitir una carta de otorgamiento sobre una postulación que no se encuentra en estado `"En evaluación"` (o carece de puntuación consolidada, o quedó por debajo de la línea de corte del ranking, o cuyo estudiante ya activó otra beca en el periodo académico actual),<br>• Cuando solicito confirmar el otorgamiento de esa postulación,<br>• Entonces el sistema bloquea la emisión sin cambiar el estado de la postulación, sin crear la beca y sin comprometer presupuesto ni cupo, mostrando el motivo exacto del bloqueo.<br><br>**Escenario 3: Rechazo por datos obligatorios incompletos, fecha límite inválida o ausencia de justificación**<br>• Dado que estoy emitiendo una carta de otorgamiento para un postulante elegible sobre la línea de corte del ranking,<br>• Cuando ingreso un monto menor o igual a 0, omito la duración o las condiciones de permanencia, configuro una fecha límite igual o anterior a la fecha y hora oficial actual, o dejo vacía la justificación del coordinador e intento confirmar,<br>• Entonces el sistema rechaza la emisión, conserva en pantalla los datos ingresados para su corrección y señala exactamente los campos faltantes o inválidos.<br><br>**Escenario 4: Reversión atómica ante fallo de auditoría o denegación por rol no autorizado**<br>• Dado que ocurre un fallo técnico al registrar el evento obligatorio de auditoría en RF-35-HU-1 durante la emisión (o intenta emitir una carta un usuario cuyo rol precargado es distinto de Coordinador de programa),<br>• Cuando se procesa la confirmación del otorgamiento,<br>• Entonces el sistema revierte íntegramente la operación (o deniega el acceso si el rol no está autorizado), mantiene la postulación en su estado previo sin crear la beca ni comprometer recursos del programa y muestra el mensaje de error correspondiente. |

---

## RF-15-HU-2: Consultar carta de otorgamiento formal recibida

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-15-HU-2
- **Título:** Consultar carta de otorgamiento formal recibida
- **Relacionado con:** RF-15 (Emisión de carta de otorgamiento)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-15-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Postulante,
- **QUIERO** consultar los términos completos de la carta de otorgamiento formal emitida a mi favor,
- **PARA** revisar el monto, la duración, las condiciones de permanencia y la fecha límite vigente antes de decidir si acepto o rechazo la beca.

### Reglas de Negocio y Restricciones Técnicas
- **Información Mínima Desplegada:** La consulta de la carta de otorgamiento debe presentar claramente el Programa de beca, el periodo académico actual (RF-38), el monto total aprobado, la duración en meses, el detalle completo de las condiciones de permanencia (promedio mínimo, horas de servicio si aplica y reportes exigidos), la fecha límite de aceptación y el estado de vigencia de la oferta (vigente, aceptada, rechazada o vencida).
- **Vista de Solo Lectura sin Exposición de Deliberaciones Internas:** La consulta es informativa y no ejecuta aceptación ni rechazo por sí misma; además, oculta puntuaciones del comité, posiciones del ranking y deliberaciones administrativas internas.
- **Control de Acceso y Privacidad:** Un Postulante únicamente puede visualizar cartas de otorgamiento emitidas sobre sus propias postulaciones (RF-37); queda bloqueado cualquier intento de consultar ofertas pertenecientes a terceros.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Consulta exitosa de carta de otorgamiento vigente por el postulante titular (Camino Feliz)**
- **Dado que** accedo como Postulante y se emitió una carta de otorgamiento formal a favor de mi postulación en estado `"Otorgada"` dentro del plazo límite vigente,
- **Cuando** consulto mi carta de otorgamiento,
- **Entonces** el sistema despliega en modo de solo lectura el Programa de beca, el periodo académico actual, el monto total aprobado, la duración en meses, las condiciones de permanencia completas, la fecha límite de aceptación y su estado vigente, sin exponer puntajes ni ranking interno.

**Escenario 2: Visualización controlada cuando la postulación no tiene carta emitida (Escenario Alternativo / Estado Vacío)**
- **Dado que** accedo como Postulante y mi postulación aún no cuenta con una carta de otorgamiento emitida (por ejemplo, continúa en `"Recibida"`, `"En verificación"`, `"En evaluación"`, `"No elegible"` o `"Rechazada"`),
- **Cuando** consulto la sección de cartas de otorgamiento de mi postulación,
- **Entonces** el sistema presenta un estado vacío sin errores de carga e informa que no existe una carta de otorgamiento emitida para esa postulación.

**Escenario 3: Bloqueo de consulta de una carta de otorgamiento perteneciente a otro estudiante (Escenario de Error / Privacidad)**
- **Dado que** accedo con mi perfil de Postulante,
- **Cuando** intento consultar directamente la carta de otorgamiento formal emitida a nombre de otro Postulante,
- **Entonces** el sistema deniega el acceso, oculta los términos y montos de la oferta ajena y muestra un mensaje indicando que no poseo permisos para consultar dicha carta.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-15-HU-2 |
| **Título** | Consultar carta de otorgamiento formal recibida |
| **Relacionado con** | RF-15 (Emisión de carta de otorgamiento) |
| **Declaración** | **COMO** Postulante,<br>**QUIERO** consultar los términos completos de la carta de otorgamiento formal emitida a mi favor,<br>**PARA** revisar el monto, la duración, las condiciones de permanencia y la fecha límite vigente antes de decidir si acepto o rechazo la beca. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-15-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Consulta exitosa de carta de otorgamiento vigente por el postulante titular**<br>• Dado que accedo como Postulante y se emitió una carta de otorgamiento formal a favor de mi postulación en estado `"Otorgada"` dentro del plazo límite vigente,<br>• Cuando consulto mi carta de otorgamiento,<br>• Entonces el sistema despliega en modo de solo lectura el Programa de beca, el periodo académico actual, el monto total aprobado, la duración en meses, las condiciones de permanencia completas, la fecha límite de aceptación y su estado vigente, sin exponer puntajes ni ranking interno.<br><br>**Escenario 2: Visualización controlada cuando la postulación no tiene carta emitida**<br>• Dado que accedo como Postulante y mi postulación aún no cuenta con una carta de otorgamiento emitida (por ejemplo, continúa en `"Recibida"`, `"En verificación"`, `"En evaluación"`, `"No elegible"` o `"Rechazada"`),<br>• Cuando consulto la sección de cartas de otorgamiento de mi postulación,<br>• Entonces el sistema presenta un estado vacío sin errores de carga e informa que no existe una carta de otorgamiento emitida para esa postulación.<br><br>**Escenario 3: Bloqueo de consulta de una carta de otorgamiento perteneciente a otro estudiante**<br>• Dado que accedo con mi perfil de Postulante,<br>• Cuando intento consultar directamente la carta de otorgamiento formal emitida a nombre de otro Postulante,<br>• Entonces el sistema deniega el acceso, oculta los términos y montos de la oferta ajena y muestra un mensaje indicando que no poseo permisos para consultar dicha carta. |

---

## RF-15-HU-3: Vencer automáticamente oferta fuera de plazo

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-15-HU-3
- **Título:** Vencer automáticamente oferta fuera de plazo
- **Relacionado con:** RF-15 (Emisión de carta de otorgamiento)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-15-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa,
- **QUIERO** que toda oferta formal no aceptada antes de su fecha límite venza automáticamente al superarse dicho plazo y bloquee cualquier intento de aceptación tardía,
- **PARA** hacer cumplir estrictamente los tiempos de respuesta del ciclo de otorgamiento y habilitar la liberación oportuna de los recursos del Programa de beca.

### Reglas de Negocio y Restricciones Técnicas
- **Evaluación Determinista sin Procesamiento en Segundo Plano:** Dado que el alcance del Nivel A no exige procesamiento en segundo plano, el vencimiento de una oferta formal se evalúa de manera determinista comparando la fecha y hora oficial del sistema contra la fecha límite de aceptación en el instante en que se consulta la oferta, se intenta responderla o se ejecuta el cierre administrativo de ofertas vencidas.
- **Bloqueo Estricto de Aceptaciones Tardías:** Si la fecha y hora oficial del sistema supera la fecha límite configurada en la carta sin que exista una aceptación previa, la oferta pasa automáticamente a condición de vencida y el sistema bloquea cualquier intento de aceptación tardía (incluso si el Postulante mantuvo abierta la carta desde antes del vencimiento).
- **Protección de Ofertas Ya Aceptadas:** Una oferta que fue formalmente aceptada antes o en el límite exacto del plazo vigente nunca puede marcarse como vencida una vez superada esa fecha.
- **Sin Transferencia Automática a Lista de Espera:** Al vencer una oferta, el sistema únicamente invalida la vigencia de esa oferta (dando paso al cierre y liberación de recursos de RF-16-HU-3), sin asignar ni ofrecer automáticamente la beca a otro postulante.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Vencimiento determinista de una oferta al superarse su fecha límite sin aceptación (Camino Principal / Vencimiento)**
- **Dado que** existe una carta de otorgamiento emitida cuya oferta no ha sido aceptada ni rechazada y la fecha y hora oficial del sistema supera la fecha límite de aceptación configurada,
- **Cuando** el Coordinador de programa (o el Postulante titular) consulta el estado de la oferta o se ejecuta la verificación de ofertas vencidas del programa,
- **Entonces** el sistema determina que el plazo venció, marca la oferta como vencida, inhabilita la opción de aceptación y no asigna automáticamente la oferta a ningún otro candidato.

**Escenario 2: Bloqueo de intento de aceptación tardía tras superarse la fecha límite (Escenario de Error / Borde Temporal)**
- **Dado que** un Postulante abrió su carta de otorgamiento minutos antes de cumplirse la fecha límite de aceptación y mantuvo la pantalla abierta sin confirmar,
- **Cuando** el reloj oficial del sistema supera la fecha límite e intenta confirmar la aceptación de la oferta,
- **Entonces** el sistema evalúa la fecha y hora oficial al recibir la solicitud, marca la oferta como vencida, rechaza la aceptación tardía impidiendo activar la beca y notifica que el plazo límite de aceptación ha expirado.

**Escenario 3: Preservación de ofertas ya aceptadas dentro del plazo límite (Escenario Alternativo / Integridad)**
- **Dado que** un Postulante aceptó formalmente su oferta antes de vencer la fecha límite, pasando su beca a estado `"Activa"`,
- **Cuando** el reloj oficial del sistema supera posteriormente la fecha límite original de la carta y se consulta o verifica el estado de las ofertas del programa,
- **Entonces** el sistema reconoce que la oferta fue aceptada en tiempo válido y la mantiene intacta sin marcarla como vencida.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-15-HU-3 |
| **Título** | Vencer automáticamente oferta fuera de plazo |
| **Relacionado con** | RF-15 (Emisión de carta de otorgamiento) |
| **Declaración** | **COMO** Coordinador de programa,<br>**QUIERO** que toda oferta formal no aceptada antes de su fecha límite venza automáticamente al superarse dicho plazo y bloquee cualquier intento de aceptación tardía,<br>**PARA** hacer cumplir estrictamente los tiempos de respuesta del ciclo de otorgamiento y habilitar la liberación oportuna de los recursos del Programa de beca. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-15-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Vencimiento determinista de una oferta al superarse su fecha límite sin aceptación**<br>• Dado que existe una carta de otorgamiento emitida cuya oferta no ha sido aceptada ni rechazada y la fecha y hora oficial del sistema supera la fecha límite de aceptación configurada,<br>• Cuando el Coordinador de programa (o el Postulante titular) consulta el estado de la oferta o se ejecuta la verificación de ofertas vencidas del programa,<br>• Entonces el sistema determina que el plazo venció, marca la oferta como vencida, inhabilita la opción de aceptación y no asigna automáticamente la oferta a ningún otro candidato.<br><br>**Escenario 2: Bloqueo de intento de aceptación tardía tras superarse la fecha límite**<br>• Dado que un Postulante abrió su carta de otorgamiento minutos antes de cumplirse la fecha límite de aceptación y mantuvo la pantalla abierta sin confirmar,<br>• Cuando el reloj oficial del sistema supera la fecha límite e intenta confirmar la aceptación de la oferta,<br>• Entonces el sistema evalúa la fecha y hora oficial al recibir la solicitud, marca la oferta como vencida, rechaza la aceptación tardía impidiendo activar la beca y notifica que el plazo límite de aceptación ha expirado.<br><br>**Escenario 3: Preservación de ofertas ya aceptadas dentro del plazo límite**<br>• Dado que un Postulante aceptó formalmente su oferta antes de vencer la fecha límite, pasando su beca a estado `"Activa"`,<br>• Cuando el reloj oficial del sistema supera posteriormente la fecha límite original de la carta y se consulta o verifica el estado de las ofertas del programa,<br>• Entonces el sistema reconoce que la oferta fue aceptada en tiempo válido y la mantiene intacta sin marcarla como vencida. |

---

## RF-15-HU-4: Rechazar postulaciones evaluadas no seleccionadas

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-15-HU-4
- **Título:** Rechazar postulaciones evaluadas no seleccionadas
- **Relacionado con:** RF-15 (Emisión de carta de otorgamiento)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-09-HU-1, RF-09-HU-2, RF-35-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa,
- **QUIERO** rechazar formalmente con justificación obligatoria las postulaciones evaluadas que no fueron seleccionadas tras el ranking del Programa de beca,
- **PARA** cerrar su trámite transitándolas a estado `"Rechazada"` con trazabilidad auditable sin dejar expedientes evaluados abiertos indefinidamente.

### Reglas de Negocio y Restricciones Técnicas
- **Precondiciones de Estado y Consolidación:** Únicamente pueden rechazarse mediante esta operación postulaciones que se encuentren en estado `"En evaluación"`, cuenten con puntuación consolidada definitiva (RF-09-HU-1) y no hayan sido objeto de una carta de otorgamiento (típicamente las ubicadas bajo la línea de corte del ranking en RF-09-HU-2).
- **Transición Válida sin Impacto Presupuestario:** Al confirmarse el rechazo por no selección, la postulación transita estrictamente de `"En evaluación"` a `"Rechazada"`, sin crear beca, sin descontar presupuesto ni cupo en RF-12 y sin incorporar al estudiante en lista de espera.
- **Justificación Obligatoria y Auditoría Atómica (RF-35-HU-1):** El Coordinador de programa debe ingresar una justificación textual no vacía del rechazo. La transición de estado a `"Rechazada"` y la creación del evento de auditoría en RF-35-HU-1 deben ejecutarse dentro de una misma transacción atómica; ante un fallo de auditoría, la operación se revierte por completo.
- **Control de Acceso:** El rechazo formal de postulaciones evaluadas no seleccionadas corresponde exclusivamente al perfil precargado con rol de Coordinador de programa (RF-37).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Rechazo formal exitoso de una postulación evaluada no seleccionada (Camino Feliz)**
- **Dado que** accedo como Coordinador de programa a los resultados consolidados del ranking de un Programa de beca y selecciono una postulación en estado `"En evaluación"` que no fue seleccionada para otorgamiento,
- **Cuando** ingreso una justificación textual válida (por ejemplo, `"No seleccionada por límite de cupo y presupuesto del ciclo"`) y confirmo el rechazo,
- **Entonces** el sistema transita atómicamente la postulación de `"En evaluación"` a `"Rechazada"`, registra el evento de auditoría en RF-35-HU-1 con mi identidad, fecha/hora exacta y justificación, mantiene intactos el cupo y el presupuesto del programa y confirma el cierre del caso.

**Escenario 2: Bloqueo al intentar rechazar sin ingresar justificación textual válida (Escenario de Error / Validación)**
- **Dado que** estoy procesando el rechazo de una postulación evaluada no seleccionada en estado `"En evaluación"`,
- **Cuando** dejo el campo de justificación vacío (o compuesto únicamente por espacios en blanco) e intento confirmar el rechazo,
- **Entonces** el sistema rechaza la operación, mantiene la postulación en estado `"En evaluación"` y muestra un mensaje indicando que la justificación escrita es obligatoria para registrar la decisión.

**Escenario 3: Bloqueo de rechazo sobre postulaciones en estado inválido o sin evaluación consolidada (Escenario de Error / Integridad de Estado)**
- **Dado que** selecciono una postulación que ya se encuentra en estado `"Otorgada"`, `"No elegible"` o `"Rechazada"`, o una postulación en `"Recibida"`, `"En verificación"` o `"En evaluación"` sin puntuación consolidada completa,
- **Cuando** intento ejecutar el rechazo por no selección sobre ese caso,
- **Entonces** el sistema bloquea la transición manteniendo inalterado el estado actual de la postulación y notifica que solo pueden rechazarse por esta vía postulaciones en estado `"En evaluación"` con evaluación consolidada.

**Escenario 4: Reversión atómica ante fallo de auditoría o acceso denegado por rol no autorizado (Escenario de Error / Integridad y Seguridad)**
- **Dado que** falla técnicamente el registro del evento en RF-35-HU-1 al confirmar el rechazo (o intenta ejecutar la acción un usuario con rol distinto de Coordinador de programa),
- **Cuando** se procesa la solicitud de rechazo,
- **Entonces** el sistema revierte íntegramente la transacción manteniendo la postulación en `"En evaluación"` (o deniega el acceso por rol no autorizado) y notifica el error correspondiente.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-15-HU-4 |
| **Título** | Rechazar postulaciones evaluadas no seleccionadas |
| **Relacionado con** | RF-15 (Emisión de carta de otorgamiento) |
| **Declaración** | **COMO** Coordinador de programa,<br>**QUIERO** rechazar formalmente con justificación obligatoria las postulaciones evaluadas que no fueron seleccionadas tras el ranking del Programa de beca,<br>**PARA** cerrar su trámite transitándolas a estado `"Rechazada"` con trazabilidad auditable sin dejar expedientes evaluados abiertos indefinidamente. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-09-HU-1, RF-09-HU-2, RF-35-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Rechazo formal exitoso de una postulación evaluada no seleccionada**<br>• Dado que accedo como Coordinador de programa a los resultados consolidados del ranking de un Programa de beca y selecciono una postulación en estado `"En evaluación"` que no fue seleccionada para otorgamiento,<br>• Cuando ingreso una justificación textual válida (por ejemplo, `"No seleccionada por límite de cupo y presupuesto del ciclo"`) y confirmo el rechazo,<br>• Entonces el sistema transita atómicamente la postulación de `"En evaluación"` a `"Rechazada"`, registra el evento de auditoría en RF-35-HU-1 con mi identidad, fecha/hora exacta y justificación, mantiene intactos el cupo y el presupuesto del programa y confirma el cierre del caso.<br><br>**Escenario 2: Bloqueo al intentar rechazar sin ingresar justificación textual válida**<br>• Dado que estoy procesando el rechazo de una postulación evaluada no seleccionada en estado `"En evaluación"`,<br>• Cuando dejo el campo de justificación vacío (o compuesto únicamente por espacios en blanco) e intento confirmar el rechazo,<br>• Entonces el sistema rechaza la operación, mantiene la postulación en estado `"En evaluación"` y muestra un mensaje indicando que la justificación escrita es obligatoria para registrar la decisión.<br><br>**Escenario 3: Bloqueo de rechazo sobre postulaciones en estado inválido o sin evaluación consolidada**<br>• Dado que selecciono una postulación que ya se encuentra en estado `"Otorgada"`, `"No elegible"` o `"Rechazada"`, o una postulación en `"Recibida"`, `"En verificación"` o `"En evaluación"` sin puntuación consolidada completa,<br>• Cuando intento ejecutar el rechazo por no selección sobre ese caso,<br>• Entonces el sistema bloquea la transición manteniendo inalterado el estado actual de la postulación y notifica que solo pueden rechazarse por esta vía postulaciones en estado `"En evaluación"` con evaluación consolidada.<br><br>**Escenario 4: Reversión atómica ante fallo de auditoría o acceso denegado por rol no autorizado**<br>• Dado que falla técnicamente el registro del evento en RF-35-HU-1 al confirmar el rechazo (o intenta ejecutar la acción un usuario con rol distinto de Coordinador de programa),<br>• Cuando se procesa la solicitud de rechazo,<br>• Entonces el sistema revierte íntegramente la transacción manteniendo la postulación en `"En evaluación"` (o deniega el acceso por rol no autorizado) y notifica el error correspondiente. |

---

# RF-16 — Aceptación o rechazo formal de la beca

## RF-16-HU-1: Aceptar formalmente oferta de beca vigente

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-16-HU-1
- **Título:** Aceptar formalmente oferta de beca vigente
- **Relacionado con:** RF-16 (Aceptación o rechazo formal de la beca)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-15-HU-1, RF-15-HU-2, RF-15-HU-3, RF-35-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Postulante,
- **QUIERO** aceptar formalmente dentro del plazo vigente la carta de otorgamiento emitida a mi favor,
- **PARA** convertirme en Becario/a del Programa de beca en el periodo académico actual y activar mi beca para habilitar la programación de desembolsos.

### Reglas de Negocio y Restricciones Técnicas
- **Vigencia y Estado Previo Obligatorio:** Únicamente puede aceptarse una oferta cuya fecha y hora oficial de respuesta sea menor o igual a la fecha límite de aceptación (RF-15-HU-3) y cuya postulación y beca se encuentren en estado `"Otorgada"`.
- **Revalidación Atómica de No Doble Beca Activa (Consistencia bajo Concurrencia):** Dado que RF-01-HU-1 permite postular en paralelo a distintos programas de beca, en el instante exacto de confirmar la aceptación el sistema debe verificar de forma atómica que el estudiante no posea ya otra beca en estado `"Activa"` en el periodo académico actual (RF-38). Si ya activó una beca previa (o intenta confirmar simultáneamente la aceptación de dos ofertas distintas), el sistema permite activar únicamente una y bloquea la segunda.
- **Independencia entre Programas sin Cancelación en Cascada:** Al activarse una beca, el sistema no cancela ni rechaza en cascada otras ofertas paralelas pendientes en estado `"Otorgada"` pertenecientes a otros programas de beca (evitando acoplamiento transaccional entre programas). Dichas ofertas paralelas permanecen impedidas de activarse por la regla de no doble beca activa y liberan sus recursos únicamente mediante rechazo formal del estudiante (RF-16-HU-2) o vencimiento de su fecha límite (RF-16-HU-3).
- **Transición de Estado y Conversión a Becario/a:** Al confirmarse la aceptación dentro del plazo, el Postulante pasa a ser Becario/a del Programa de beca y periodo académico actual (RF-38), la beca transita estrictamente de `"Otorgada"` a `"Activa"` (habilitando la programación mensual en RF-19-HU-1), y el presupuesto y cupo previamente comprometidos en RF-12 permanecen reservados sin aplicarse un segundo descuento.
- **Trazabilidad en Auditoría (RF-35):** En la misma transacción atómica de aceptación, el sistema registra el evento de auditoría en RF-35 bajo el actor ejecutante Postulante, con la fecha y hora exacta del servidor y la constancia estándar `"Aceptación formal de la oferta por parte del postulante"`.
- **Control de Acceso y Titularidad:** Solo el Postulante titular de la oferta (RF-37) puede ejecutar su aceptación formal.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Aceptación formal exitosa de una oferta vigente (Camino Feliz)**
- **Dado que** accedo como Postulante titular a una carta de otorgamiento vigente (antes o en la fecha límite) cuya postulación y beca se encuentran en estado `"Otorgada"` y no poseo ninguna otra beca en estado `"Activa"` en el periodo académico actual,
- **Cuando** confirmo formalmente la aceptación de la oferta y sus condiciones de permanencia,
- **Entonces** el sistema valida atómicamente la ausencia de otra beca activa, me convierte en Becario/a del Programa de beca y periodo actual, transita la beca de `"Otorgada"` a `"Activa"`, mantiene reservados sin doble descuento el cupo y presupuesto comprometidos en RF-12, registra el evento de auditoría en RF-35 bajo el actor Postulante con la constancia estándar `"Aceptación formal de la oferta por parte del postulante"` y confirma el éxito de la operación.

**Escenario 2: Bloqueo de activación de una segunda beca simultánea en el mismo periodo (Escenario de Error / Revalidación Atómica)**
- **Dado que** recibí ofertas en estado `"Otorgada"` en dos programas distintos del periodo académico actual (`"Programa A"` y `"Programa B"`) y ya acepté la del `"Programa A"` pasando a poseer una beca en estado `"Activa"` (o envío simultáneamente la aceptación de ambas ofertas),
- **Cuando** intento confirmar la aceptación de la oferta del `"Programa B"` en el mismo periodo académico,
- **Entonces** el sistema ejecuta la revalidación atómica, bloquea la activación de la segunda beca manteniendo inalterado el estado de la oferta del `"Programa B"` y muestra un mensaje indicando que no es posible activar una segunda beca en el mismo periodo académico.

**Escenario 3: Rechazo de aceptación sobre una oferta vencida o ya respondida (Escenario de Error / Plazo o Estado)**
- **Dado que** la fecha límite de mi oferta ya venció según la hora oficial del sistema (o la oferta ya fue previamente aceptada o rechazada),
- **Cuando** intento confirmar la aceptación formal de esa oferta,
- **Entonces** el sistema rechaza la operación sin activar la beca y muestra un mensaje indicando que la oferta ha expirado o ya fue respondida previamente.

**Escenario 4: Bloqueo de aceptación por terceros o roles no autorizados (Escenario de Error / Seguridad)**
- **Dado que** accedo como otro Postulante distinto del titular (o con un rol interno como Coordinador de programa o Administrador financiero),
- **Cuando** intento aceptar formalmente una oferta de beca perteneciente a otro estudiante,
- **Entonces** el sistema deniega la operación, mantiene la beca en estado `"Otorgada"` y notifica que solo el Postulante titular puede aceptar su oferta.

**Escenario 5: Conservación sin cancelación en cascada de ofertas paralelas de otros programas (Escenario Alternativo / Independencia entre Programas)**
- **Dado que** poseo dos ofertas vigentes en estado `"Otorgada"` en dos programas distintos del periodo académico actual (`"Programa A"` y `"Programa B"`) y ninguna beca en estado `"Activa"`,
- **Cuando** confirmo formalmente la aceptación de la oferta del `"Programa A"`,
- **Entonces** el sistema activa exclusivamente la beca del `"Programa A"` sin cancelar ni rechazar en cascada la oferta pendiente del `"Programa B"` (manteniendo inalterados el estado `"Otorgada"` y los recursos comprometidos del `"Programa B"`), quedando esta última impedida de activarse hasta ser liberada por rechazo manual o vencimiento de su plazo.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-16-HU-1 |
| **Título** | Aceptar formalmente oferta de beca vigente |
| **Relacionado con** | RF-16 (Aceptación o rechazo formal de la beca) |
| **Declaración** | **COMO** Postulante,<br>**QUIERO** aceptar formalmente dentro del plazo vigente la carta de otorgamiento emitida a mi favor,<br>**PARA** convertirme en Becario/a del Programa de beca en el periodo académico actual y activar mi beca para habilitar la programación de desembolsos. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-15-HU-1, RF-15-HU-2, RF-15-HU-3, RF-35-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Aceptación formal exitosa de una oferta vigente**<br>• Dado que accedo como Postulante titular a una carta de otorgamiento vigente (antes o en la fecha límite) cuya postulación y beca se encuentran en estado `"Otorgada"` y no poseo ninguna otra beca en estado `"Activa"` en el periodo académico actual,<br>• Cuando confirmo formalmente la aceptación de la oferta y sus condiciones de permanencia,<br>• Entonces el sistema valida atómicamente la ausencia de otra beca activa, me convierte en Becario/a del Programa de beca y periodo actual, transita la beca de `"Otorgada"` a `"Activa"`, mantiene reservados sin doble descuento el cupo y presupuesto comprometidos en RF-12, registra el evento de auditoría en RF-35 bajo el actor Postulante con la constancia estándar `"Aceptación formal de la oferta por parte del postulante"` y confirma el éxito de la operación.<br><br>**Escenario 2: Bloqueo de activación de una segunda beca simultánea en el mismo periodo**<br>• Dado que recibí ofertas en estado `"Otorgada"` en dos programas distintos del periodo académico actual (`"Programa A"` y `"Programa B"`) y ya acepté la del `"Programa A"` pasando a poseer una beca en estado `"Activa"` (o envío simultáneamente la aceptación de ambas ofertas),<br>• Cuando intento confirmar la aceptación de la oferta del `"Programa B"` en el mismo periodo académico,<br>• Entonces el sistema ejecuta la revalidación atómica, bloquea la activación de la segunda beca manteniendo inalterado el estado de la oferta del `"Programa B"` y muestra un mensaje indicando que no es posible activar una segunda beca en el mismo periodo académico.<br><br>**Escenario 3: Rechazo de aceptación sobre una oferta vencida o ya respondida**<br>• Dado que la fecha límite de mi oferta ya venció según la hora oficial del sistema (o la oferta ya fue previamente aceptada o rechazada),<br>• Cuando intento confirmar la aceptación formal de esa oferta,<br>• Entonces el sistema rechaza la operación sin activar la beca y muestra un mensaje indicando que la oferta ha expirado o ya fue respondida previamente.<br><br>**Escenario 4: Bloqueo de aceptación por terceros o roles no autorizados**<br>• Dado que accedo como otro Postulante distinto del titular (o con un rol interno como Coordinador de programa o Administrador financiero),<br>• Cuando intento aceptar formalmente una oferta de beca perteneciente a otro estudiante,<br>• Entonces el sistema deniega la operación, mantiene la beca en estado `"Otorgada"` y notifica que solo el Postulante titular puede aceptar su oferta.<br><br>**Escenario 5: Conservación sin cancelación en cascada de ofertas paralelas de otros programas**<br>• Dado que poseo dos ofertas vigentes en estado `"Otorgada"` en dos programas distintos del periodo académico actual (`"Programa A"` y `"Programa B"`) y ninguna beca en estado `"Activa"`,<br>• Cuando confirmo formalmente la aceptación de la oferta del `"Programa A"`,<br>• Entonces el sistema activa exclusivamente la beca del `"Programa A"` sin cancelar ni rechazar en cascada la oferta pendiente del `"Programa B"` (manteniendo inalterados el estado `"Otorgada"` y los recursos comprometidos del `"Programa B"`), quedando esta última impedida de activarse hasta ser liberada por rechazo manual o vencimiento de su plazo. |

---

## RF-16-HU-2: Rechazar oferta de beca y liberar recursos

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-16-HU-2
- **Título:** Rechazar oferta de beca y liberar recursos
- **Relacionado con:** RF-16 (Aceptación o rechazo formal de la beca)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-12-HU-1, RF-15-HU-1, RF-15-HU-2, RF-15-HU-3, RF-35-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Postulante,
- **QUIERO** rechazar formalmente dentro del plazo vigente la carta de otorgamiento emitida a mi favor,
- **PARA** declinar la beca de manera explícita y liberar de inmediato el cupo y el presupuesto comprometido en el Programa de beca.

### Reglas de Negocio y Restricciones Técnicas
- **Vigencia y Estado Previo Obligatorio:** El rechazo formal de la oferta por parte del Postulante únicamente está permitido mientras la fecha y hora oficial sea menor o igual a la fecha límite de aceptación (RF-15-HU-3) y la postulación y su oferta de beca se encuentren en estado `"Otorgada"`. Una beca ya transitada a `"Activa"` no puede rechazarse mediante esta operación.
- **Cierre de Oferta y Liberación Atómica de Recursos:** En una única transacción atómica, la postulación transita a estado `"Rechazada"`, la oferta de beca queda anulada y cerrada sin llegar a activarse (respetando exclusivamente los estados válidos del Nivel A), y el sistema devuelve automáticamente al Programa de beca (RF-12) 1 unidad de cupo disponible y el monto total comprometido de la oferta al Presupuesto disponible para otorgar, sin gestionar ni asignar automáticamente lista de espera.
- **Motivo Opcional y Trazabilidad en Auditoría (RF-35):** El campo de motivo del rechazo ingresado por el Postulante es opcional. Si el estudiante proporciona una justificación textual, esta se registra en el evento de auditoría; si la omite o la deja en blanco, el sistema asigna automáticamente la justificación estándar `"Rechazo formal de la oferta por parte del postulante"`. En ambos casos, el evento se persiste atómicamente en RF-35 bajo el actor ejecutante Postulante y la marca temporal del servidor, satisfaciendo siempre la exigencia de justificación no vacía del módulo de auditoría.
- **Control de Acceso y Titularidad:** Solo el Postulante titular de la oferta (RF-37) puede ejecutar el rechazo formal.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Rechazo formal exitoso sin motivo opcional y liberación inmediata de recursos (Camino Feliz — Justificación Estándar)**
- **Dado que** accedo como Postulante titular a una carta de otorgamiento vigente por un monto aprobado de $1,200 en estado `"Otorgada"`, perteneciente a un Programa de beca que cuenta con $3,000 de presupuesto disponible para otorgar y 1 cupo disponible,
- **Cuando** confirmo formalmente el rechazo de la oferta de beca omitiendo el campo opcional de motivo,
- **Entonces** el sistema ejecuta la operación atómicamente: transita la postulación a `"Rechazada"`, anula y cierra la oferta de beca sin activarla, incrementa el presupuesto disponible para otorgar en RF-12 a $4,200 y el cupo disponible a 2 (sin asignar automáticamente a lista de espera), registra el evento de auditoría en RF-35 bajo el actor Postulante con la justificación estándar `"Rechazo formal de la oferta por parte del postulante"` y confirma la operación.

**Escenario 2: Bloqueo de rechazo sobre una beca ya Activa o una oferta previamente rechazada (Escenario de Error / Estado Irreversible)**
- **Dado que** ya acepté previamente la oferta (por lo que mi beca se encuentra en estado `"Activa"`) o ya rechacé formalmente la oferta anteriormente,
- **Cuando** intento ejecutar nuevamente el rechazo formal sobre esa oferta,
- **Entonces** el sistema bloquea la operación, mantiene intacto el estado vigente sin liberar presupuesto ni cupo y muestra un mensaje informando que la oferta ya no admite rechazo.

**Escenario 3: Manejo de intento de rechazo cuando la oferta ya venció (Escenario Alternativo / Plazo Expirado)**
- **Dado que** la fecha límite de aceptación de mi oferta ya expiró según la hora oficial del sistema sin haber respondido,
- **Cuando** intento ejecutar el rechazo formal manual sobre esa oferta,
- **Entonces** el sistema detecta que la oferta ya se encuentra vencida, impide una doble liberación de recursos y muestra un aviso indicando que la oferta expiró al vencer su fecha límite.

**Escenario 4: Bloqueo de rechazo por terceros o roles no autorizados (Escenario de Error / Seguridad)**
- **Dado que** accedo como otro Postulante distinto del titular (o con un rol interno como Coordinador de programa o Administrador financiero),
- **Cuando** intento rechazar formalmente la oferta de beca de otro estudiante,
- **Entonces** el sistema deniega el acceso, mantiene la oferta en estado `"Otorgada"` sin alterar el cupo ni el presupuesto del programa y notifica autorización insuficiente.

**Escenario 5: Rechazo formal exitoso ingresando un motivo opcional personalizado (Escenario Alternativo / Motivo Explícito)**
- **Dado que** accedo como Postulante titular a una carta de otorgamiento vigente en estado `"Otorgada"`,
- **Cuando** ingreso un motivo textual personalizado (por ejemplo, `"Acepté otra beca de mayor cobertura"`) y confirmo formalmente el rechazo de la oferta,
- **Entonces** el sistema transita la postulación a `"Rechazada"`, libera el cupo y el presupuesto comprometido en RF-12 y registra el evento de auditoría en RF-35 bajo el actor Postulante conservando exactamente el motivo ingresado por el estudiante.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-16-HU-2 |
| **Título** | Rechazar oferta de beca y liberar recursos |
| **Relacionado con** | RF-16 (Aceptación o rechazo formal de la beca) |
| **Declaración** | **COMO** Postulante,<br>**QUIERO** rechazar formalmente dentro del plazo vigente la carta de otorgamiento emitida a mi favor,<br>**PARA** declinar la beca de manera explícita y liberar de inmediato el cupo y el presupuesto comprometido en el Programa de beca. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-12-HU-1, RF-15-HU-1, RF-15-HU-2, RF-15-HU-3, RF-35-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Rechazo formal exitoso sin motivo opcional y liberación inmediata de recursos**<br>• Dado que accedo como Postulante titular a una carta de otorgamiento vigente por un monto aprobado de $1,200 en estado `"Otorgada"`, perteneciente a un Programa de beca que cuenta con $3,000 de presupuesto disponible para otorgar y 1 cupo disponible,<br>• Cuando confirmo formalmente el rechazo de la oferta de beca omitiendo el campo opcional de motivo,<br>• Entonces el sistema ejecuta la operación atómicamente: transita la postulación a `"Rechazada"`, anula y cierra la oferta de beca sin activarla, incrementa el presupuesto disponible para otorgar en RF-12 a $4,200 y el cupo disponible a 2 (sin asignar automáticamente a lista de espera), registra el evento de auditoría en RF-35 bajo el actor Postulante con la justificación estándar `"Rechazo formal de la oferta por parte del postulante"` y confirma la operación.<br><br>**Escenario 2: Bloqueo de rechazo sobre una beca ya Activa o una oferta previamente rechazada**<br>• Dado que ya acepté previamente la oferta (por lo que mi beca se encuentra en estado `"Activa"`) o ya rechacé formalmente la oferta anteriormente,<br>• Cuando intento ejecutar nuevamente el rechazo formal sobre esa oferta,<br>• Entonces el sistema bloquea la operación, mantiene intacto el estado vigente sin liberar presupuesto ni cupo y muestra un mensaje informando que la oferta ya no admite rechazo.<br><br>**Escenario 3: Manejo de intento de rechazo cuando la oferta ya venció**<br>• Dado que la fecha límite de aceptación de mi oferta ya expiró según la hora oficial del sistema sin haber respondido,<br>• Cuando intento ejecutar el rechazo formal manual sobre esa oferta,<br>• Entonces el sistema detecta que la oferta ya se encuentra vencida, impide una doble liberación de recursos y muestra un aviso indicando que la oferta expiró al vencer su fecha límite.<br><br>**Escenario 4: Bloqueo de rechazo por terceros o roles no autorizados**<br>• Dado que accedo como otro Postulante distinto del titular (o con un rol interno como Coordinador de programa o Administrador financiero),<br>• Cuando intento rechazar formalmente la oferta de beca de otro estudiante,<br>• Entonces el sistema deniega el acceso, mantiene la oferta en estado `"Otorgada"` sin alterar el cupo ni el presupuesto del programa y notifica autorización insuficiente.<br><br>**Escenario 5: Rechazo formal exitoso ingresando un motivo opcional personalizado**<br>• Dado que accedo como Postulante titular a una carta de otorgamiento vigente en estado `"Otorgada"`,<br>• Cuando ingreso un motivo textual personalizado (por ejemplo, `"Acepté otra beca de mayor cobertura"`) y confirmo formalmente el rechazo de la oferta,<br>• Entonces el sistema transita la postulación a `"Rechazada"`, libera el cupo y el presupuesto comprometido en RF-12 y registra el evento de auditoría en RF-35 bajo el actor Postulante conservando exactamente el motivo ingresado por el estudiante. |

---

## RF-16-HU-3: Liberar recursos automáticamente ante vencimiento de oferta

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-16-HU-3
- **Título:** Liberar recursos automáticamente ante vencimiento de oferta
- **Relacionado con:** RF-16 (Aceptación o rechazo formal de la beca)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-12-HU-1, RF-15-HU-3, RF-35-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** Coordinador de programa,
- **QUIERO** que, ante el vencimiento de una oferta formal no aceptada a tiempo, el sistema cierre la postulación en estado `"Rechazada"` y libere de forma automática e idempotente el cupo y el presupuesto comprometido en el Programa de beca,
- **PARA** recuperar con exactitud los fondos y plazas no utilizados del ciclo sin riesgo de liberaciones duplicadas ni inconsistencias presupuestarias.

### Reglas de Negocio y Restricciones Técnicas
- **Procesamiento Determinista sin Tareas en Segundo Plano:** Dado que el Nivel A no exige procesamiento en segundo plano, el cierre de postulaciones vencidas y la liberación de sus recursos se ejecuta de forma determinista contra la fecha y hora oficial del sistema cuando se procesa el cierre de ofertas vencidas del Programa de beca o al detectarse el vencimiento ante un intento tardío de respuesta (RF-15-HU-3).
- **Cierre y Liberación Atómica sin Lista de Espera:** Para cada oferta vencida en estado `"Otorgada"`, en una misma transacción atómica el sistema transita la postulación de `"Otorgada"` a `"Rechazada"`, anula y cierra la oferta de beca sin llegar a activarse (empleando únicamente los estados válidos del Nivel A), y restituye en RF-12 1 cupo disponible y el monto comprometido al Presupuesto disponible para otorgar, sin asignar automáticamente a lista de espera.
- **Idempotencia Estricta en la Liberación de Recursos:** La liberación del cupo y del presupuesto comprometido de una oferta vencida debe ejecutarse exactamente una sola vez. Invocaciones repetidas o concurrentes sobre la misma oferta vencida nunca pueden devolver nuevamente los mismos recursos ni provocar que el presupuesto disponible supere el presupuesto total o que el cupo disponible exceda el cupo máximo del programa.
- **Trazabilidad Uniforme en Auditoría (RF-35):** El cierre y liberación por vencimiento registra atómicamente el evento en el módulo de auditoría (RF-35) siempre bajo el actor uniforme `"Sistema (Vencimiento automático)"`, con la fecha y hora exacta del servidor y la justificación estándar `"Vencimiento automático por superación de la fecha límite de aceptación"`, sin importar si fue detonado por el cierre administrativo del Coordinador de programa o por un intento tardío de respuesta del Postulante.
- **Control de Acceso:** La ejecución administrativa del cierre y verificación de ofertas vencidas del programa corresponde exclusivamente al perfil precargado con rol de Coordinador de programa (RF-37).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Cierre, liberación automática y auditoría uniforme al vencer una oferta (Camino Feliz)**
- **Dado que** un Programa de beca cuenta con $2,000 de presupuesto disponible para otorgar y 1 cupo disponible, y posee una oferta en estado `"Otorgada"` por $1,500 cuya fecha límite de aceptación ya venció sin respuesta del Postulante,
- **Cuando** se ejecuta el procesamiento determinista de cierre de ofertas vencidas por parte del Coordinador de programa (o se detecta el vencimiento ante un intento tardío de respuesta del Postulante),
- **Entonces** el sistema transita atómicamente la postulación a `"Rechazada"`, anula y cierra la oferta de beca sin activarla, libera los recursos en RF-12 dejando el presupuesto disponible para otorgar en $3,500 y el cupo disponible en 2 (sin asignar a lista de espera), y registra el evento de auditoría en RF-35 bajo el actor uniforme `"Sistema (Vencimiento automático)"` con la justificación estándar `"Vencimiento automático por superación de la fecha límite de aceptación"`.

**Escenario 2: Garantía de idempotencia ante invocaciones repetidas o concurrentes sobre la misma oferta vencida (Escenario Borde / Idempotencia y Concurrencia)**
- **Dado que** una oferta vencida por $1,500 ya fue cerrada en `"Rechazada"` y sus recursos ya fueron liberados en RF-12 (o dos solicitudes procesan simultáneamente el vencimiento de la misma oferta),
- **Cuando** se ejecuta nuevamente (o de forma concurrente) el procesamiento de ofertas vencidas sobre ese mismo Programa de beca,
- **Entonces** el sistema detecta atómicamente que la liberación ya fue aplicada, no realiza ninguna devolución adicional de presupuesto ni de cupo y conserva exactos los saldos del programa sin exceder su presupuesto total ni su cupo máximo.

**Escenario 3: Preservación de ofertas vigentes dentro de plazo y becas ya Activas (Escenario Alternativo / Integridad)**
- **Dado que** un Programa de beca posee simultáneamente una oferta vencida en `"Otorgada"`, una oferta en `"Otorgada"` aún dentro de su plazo vigente y una beca ya en estado `"Activa"`,
- **Cuando** el Coordinador de programa ejecuta el procesamiento de cierre de ofertas vencidas del programa,
- **Entonces** el sistema cierra y libera únicamente los recursos de la oferta vencida, manteniendo completamente intactas la oferta aún vigente y la beca en estado `"Activa"`.

**Escenario 4: Bloqueo de ejecución administrativa del cierre de vencidas para roles no autorizados (Escenario de Error / Seguridad)**
- **Dado que** accedo a la plataforma con un rol distinto de Coordinador de programa (por ejemplo, Postulante, Miembro del comité evaluador o Administrador financiero),
- **Cuando** intento invocar la operación administrativa de cierre y liberación de ofertas vencidas de un Programa de beca,
- **Entonces** el sistema deniega la operación sin modificar postulaciones ni saldos presupuestarios y muestra un mensaje indicando autorización insuficiente.

### Lista de Verificación de Calidad (INVEST)
- ☑ **Independiente:** No tiene dependencias bloqueantes dentro del mismo sprint.
- ☑ **Negociable:** El alcance fue dialogado y refinado con el equipo.
- ☑ **Valiosa:** Aporta valor tangible comprobable al usuario o negocio.
- ☑ **Estimable:** El equipo la comprende y pudo asignarle puntos.
- ☑ **Small (Pequeña):** Cabe holgadamente en el sprint de trabajo.
- ☑ **Testeable:** Posee criterios objetivos que QA puede verificar.

### Tarjeta de Historia de Usuario (Anverso y Reverso)

| TARJETA DE HISTORIA DE USUARIO - ANVERSO | |
| :--- | :--- |
| **ID** | RF-16-HU-3 |
| **Título** | Liberar recursos automáticamente ante vencimiento de oferta |
| **Relacionado con** | RF-16 (Aceptación o rechazo formal de la beca) |
| **Declaración** | **COMO** Coordinador de programa,<br>**QUIERO** que, ante el vencimiento de una oferta formal no aceptada a tiempo, el sistema cierre la postulación en estado `"Rechazada"` y libere de forma automática e idempotente el cupo y el presupuesto comprometido en el Programa de beca,<br>**PARA** recuperar con exactitud los fondos y plazas no utilizados del ciclo sin riesgo de liberaciones duplicadas ni inconsistencias presupuestarias. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-12-HU-1, RF-15-HU-3, RF-35-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Cierre, liberación automática y auditoría uniforme al vencer una oferta**<br>• Dado que un Programa de beca cuenta con $2,000 de presupuesto disponible para otorgar y 1 cupo disponible, y posee una oferta en estado `"Otorgada"` por $1,500 cuya fecha límite de aceptación ya venció sin respuesta del Postulante,<br>• Cuando se ejecuta el procesamiento determinista de cierre de ofertas vencidas por parte del Coordinador de programa (o se detecta el vencimiento ante un intento tardío de respuesta del Postulante),<br>• Entonces el sistema transita atómicamente la postulación a `"Rechazada"`, anula y cierra la oferta de beca sin activarla, libera los recursos en RF-12 dejando el presupuesto disponible para otorgar en $3,500 y el cupo disponible en 2 (sin asignar a lista de espera), y registra el evento de auditoría en RF-35 bajo el actor uniforme `"Sistema (Vencimiento automático)"` con la justificación estándar `"Vencimiento automático por superación de la fecha límite de aceptación"`.<br><br>**Escenario 2: Garantía de idempotencia ante invocaciones repetidas o concurrentes sobre la misma oferta vencida**<br>• Dado que una oferta vencida por $1,500 ya fue cerrada en `"Rechazada"` y sus recursos ya fueron liberados en RF-12 (o dos solicitudes procesan simultáneamente el vencimiento de la misma oferta),<br>• Cuando se ejecuta nuevamente (o de forma concurrente) el procesamiento de ofertas vencidas sobre ese mismo Programa de beca,<br>• Entonces el sistema detecta atómicamente que la liberación ya fue aplicada, no realiza ninguna devolución adicional de presupuesto ni de cupo y conserva exactos los saldos del programa sin exceder su presupuesto total ni su cupo máximo.<br><br>**Escenario 3: Preservación de ofertas vigentes dentro de plazo y becas ya Activas**<br>• Dado que un Programa de beca posee simultáneamente una oferta vencida en `"Otorgada"`, una oferta en `"Otorgada"` aún dentro de su plazo vigente y una beca ya en estado `"Activa"`,<br>• Cuando el Coordinador de programa ejecuta el procesamiento de cierre de ofertas vencidas del programa,<br>• Entonces el sistema cierra y libera únicamente los recursos de la oferta vencida, manteniendo completamente intactas la oferta aún vigente y la beca en estado `"Activa"`.<br><br>**Escenario 4: Bloqueo de ejecución administrativa del cierre de vencidas para roles no autorizados**<br>• Dado que accedo a la plataforma con un rol distinto de Coordinador de programa (por ejemplo, Postulante, Miembro del comité evaluador o Administrador financiero),<br>• Cuando intento invocar la operación administrativa de cierre y liberación de ofertas vencidas de un Programa de beca,<br>• Entonces el sistema deniega la operación sin modificar postulaciones ni saldos presupuestarios y muestra un mensaje indicando autorización insuficiente. |

