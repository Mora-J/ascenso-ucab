# Historias de Usuario — Proyecto ASCENSO (Nivel A) — Módulo de Ramsés
**Módulos incluidos:** `RF-06`, `RF-07`, `RF-08`, `RF-09`, `RF-35`, `RF-19`, `RF-20`  
**Alcance:** Nivel A (Equipos de 2 personas — 15 Requerimientos Funcionales)  
**Alineaciones aplicadas:** Dependencias normalizadas a nivel de HU (`RF-XX-HU-Y`), modelo contable de dos saldos sin doble descuento (`RF-09-HU-2`, `RF-20-HU-1` a `HU-4`) y extensión de actores de auditoría (`RF-35-HU-1`, `RF-35-HU-2`).

---

# RF-06 — Conformación de comités evaluadores por programa

## RF-06-HU-1: Crear comité de evaluadores por programa

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-06-HU-1
- **Título:** Crear comité de evaluadores por programa
- **Relacionado con:** RF-06 (Conformación de comités evaluadores por programa)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-11-HU-1 y RF-37 (dato semilla: usuarios con rol precargado)

### Declaración de la Historia
- **COMO** coordinador de programa,
- **QUIERO** agregar evaluadores (internos o externos) al comité de un programa de becas específico,
- **PARA** conformar el equipo base que revisará las postulaciones de ese ciclo.

### Reglas de Negocio y Restricciones Técnicas
- **Coherencia de Roles:** Solo los usuarios precargados que posean el rol de "Evaluador" pueden ser vinculados al comité; personal financiero, coordinadores o postulantes no deben ser elegibles.
- **Composición Mínima del Comité:** Cada programa debe contar con un comité oficial conformado por al menos un evaluador vinculado; no se permite guardar un comité vacío.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Asignación exitosa del comité (Camino Feliz)**
- **Dado que** estoy configurando los parámetros de un programa de becas,
- **Cuando** selecciono uno o varios perfiles con rol de evaluador de la lista disponible y presiono guardar los cambios,
- **Entonces** el sistema los vincula al programa como su comité oficial y confirma el éxito mediante un mensaje en pantalla.

**Escenario 2: Intento de guardar un comité vacío (Escenario de Error)**
- **Dado que** estoy en la vista de conformación del comité de un programa,
- **Cuando** no selecciono a ningún usuario o elimino a todos los seleccionados e intento guardar,
- **Entonces** el sistema bloquea el guardado, mantiene el estado anterior y muestra un mensaje de error indicando: "El programa debe tener al menos un evaluador asignado en su comité".

**Escenario 3: Ausencia de personal elegible en el sistema (Escenario Alternativo / Borde)**
- **Dado que** me dispongo a conformar el comité de un programa nuevo,
- **Cuando** el sistema verifica los usuarios registrados y detecta que actualmente no hay ningún perfil con el rol de "Evaluador",
- **Entonces** el sistema muestra un estado vacío (Empty State) con el mensaje "No hay evaluadores disponibles para asignar" e impide guardar el comité hasta que existan perfiles elegibles en el sistema.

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
| **ID** | RF-06-HU-1 |
| **Título** | Crear comité de evaluadores por programa |
| **Relacionado con** | RF-06 (Conformación de comités evaluadores por programa) |
| **Declaración** | **COMO** coordinador de programa,<br>**QUIERO** agregar evaluadores (internos o externos) al comité de un programa de becas específico,<br>**PARA** conformar el equipo base que revisará las postulaciones de ese ciclo. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-11-HU-1 y RF-37 (dato semilla: usuarios con rol precargado) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Asignación exitosa del comité**<br>• Dado que estoy configurando los parámetros de un programa de becas,<br>• Cuando selecciono uno o varios perfiles con rol de evaluador de la lista disponible y presiono guardar los cambios,<br>• Entonces el sistema los vincula al programa como su comité oficial y confirma el éxito mediante un mensaje en pantalla.<br><br>**Escenario 2: Intento de guardar un comité vacío**<br>• Dado que estoy en la vista de conformación del comité de un programa,<br>• Cuando no selecciono a ningún usuario o elimino a todos los seleccionados e intento guardar,<br>• Entonces el sistema bloquea el guardado, mantiene el estado anterior y muestra un mensaje de error indicando: "El programa debe tener al menos un evaluador asignado en su comité".<br><br>**Escenario 3: Ausencia de personal elegible en el sistema**<br>• Dado que me dispongo a conformar el comité de un programa nuevo,<br>• Cuando el sistema verifica los usuarios registrados y detecta que actualmente no hay ningún perfil con el rol de "Evaluador",<br>• Entonces el sistema muestra un estado vacío (Empty State) con el mensaje "No hay evaluadores disponibles para asignar" e impide guardar el comité hasta que existan perfiles elegibles en el sistema. |

---

## RF-06-HU-2: Asignar doble evaluación

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-06-HU-2
- **Título:** Asignar doble evaluación
- **Relacionado con:** RF-06 (Conformación de comités evaluadores por programa)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 21
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-02-HU-1, RF-04-HU-1 y RF-06-HU-1

### Declaración de la Historia
- **COMO** coordinador de programa,
- **QUIERO** asignar cada postulación a un mínimo de dos evaluadores distintos del comité,
- **PARA** garantizar que la evaluación de los estudiantes sea completamente independiente y objetiva.

### Reglas de Negocio y Restricciones Técnicas
- **Regla de Negocio Transversal:** Una postulación no puede saltarse etapas; debe pasar por evaluación antes de ser otorgada. Solo pueden asignarse al comité postulaciones que hayan superado la verificación automática de elegibilidad básica y no hayan quedado marcadas como "No elegible".
- **Regla de Negocio Específica:** Cada postulación debe recibir al menos dos evaluaciones independientes de miembros distintos pertenecientes al comité oficial del programa; en consecuencia, si el comité oficial del programa cuenta con menos de dos evaluadores vinculados, el sistema bloquea la asignación hasta que se incorpore al menos un segundo evaluador.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Asignación global exitosa (Camino Feliz)**
- **Dado que** tengo postulaciones elegibles listas para revisión en el ciclo actual,
- **Cuando** distribuyo los casos asignando a cada postulante a dos o más evaluadores diferentes del comité y confirmo la operación,
- **Entonces** el sistema registra la asignación global, actualiza las postulaciones a estado "En evaluación" y me confirma el éxito en pantalla.

**Escenario 2: Intento de guardar con un solo evaluador por caso (Escenario de Error)**
- **Dado que** estoy distribuyendo las postulaciones entre el comité,
- **Cuando** asocio a uno o varios postulantes con un solo evaluador e intento guardar la asignación global,
- **Entonces** el sistema bloquea el guardado, resalta los casos incompletos y muestra un mensaje de error indicando que cada postulación requiere un mínimo de dos evaluadores asignados.

**Escenario 3: Intento de asignar al mismo evaluador dos veces al mismo caso (Escenario Alternativo / Validación)**
- **Dado que** estoy configurando la asignación de un postulante específico,
- **Cuando** intento seleccionar al mismo miembro del comité para que ocupe las posiciones de "Evaluador 1" y "Evaluador 2",
- **Entonces** el sistema deshabilita la selección duplicada o muestra un error inmediato indicando que los evaluadores asignados a un mismo caso deben ser personas distintas.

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
| **ID** | RF-06-HU-2 |
| **Título** | Asignar doble evaluación |
| **Relacionado con** | RF-06 (Conformación de comités evaluadores por programa) |
| **Declaración** | **COMO** coordinador de programa,<br>**QUIERO** asignar cada postulación a un mínimo de dos evaluadores distintos del comité,<br>**PARA** garantizar que la evaluación de los estudiantes sea completamente independiente y objetiva. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 21 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-02-HU-1, RF-04-HU-1 y RF-06-HU-1 |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Asignación global exitosa**<br>• Dado que tengo postulaciones elegibles listas para revisión en el ciclo actual,<br>• Cuando distribuyo los casos asignando a cada postulante a dos o más evaluadores diferentes del comité y confirmo la operación,<br>• Entonces el sistema registra la asignación global, actualiza las postulaciones a estado "En evaluación" y me confirma el éxito en pantalla.<br><br>**Escenario 2: Intento de guardar con un solo evaluador por caso**<br>• Dado que estoy distribuyendo las postulaciones entre el comité,<br>• Cuando asocio a uno o varios postulantes con un solo evaluador e intento guardar la asignación global,<br>• Entonces el sistema bloquea el guardado, resalta los casos incompletos y muestra un mensaje de error indicando que cada postulación requiere un mínimo de dos evaluadores asignados.<br><br>**Escenario 3: Intento de asignar al mismo evaluador dos veces al mismo caso**<br>• Dado que estoy configurando la asignación de un postulante específico,<br>• Cuando intento seleccionar al mismo miembro del comité para que ocupe las posiciones de "Evaluador 1" y "Evaluador 2",<br>• Entonces el sistema deshabilita la selección duplicada o muestra un error inmediato indicando que los evaluadores asignados a un mismo caso deben ser personas distintas. |

---

## RF-06-HU-3: Modificar asignación de doble evaluación

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-06-HU-3
- **Título:** Modificar asignación de doble evaluación
- **Relacionado con:** RF-06 (Conformación de comités evaluadores por programa)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 5
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-02-HU-1 y RF-06-HU-2

### Declaración de la Historia
- **COMO** coordinador de programa,
- **QUIERO** poder modificar la asignación de evaluadores de una postulación (añadir o cambiar un evaluador),
- **PARA** corregir errores de asignación antes de que el comité comience a calificar.

### Reglas de Negocio y Restricciones Técnicas
- **Bloqueo Temporal:** No se puede modificar ninguna asignación una vez que el periodo de evaluación ha iniciado oficialmente según las fechas configuradas.
- **Herencia de Validaciones (No Duplicar):** Esta operación de modificación (Update) consume las mismas reglas de validación del momento de creación (Create): debe exigir un mínimo de dos evaluadores distintos pertenecientes al comité oficial del programa.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Modificación exitosa (Camino Feliz)**
- **Dado que** tengo postulaciones asignadas pero el periodo de evaluación aún no inicia,
- **Cuando** modifico la asignación de evaluadores de un caso (añadiendo o intercambiando a un evaluador) y guardo los cambios,
- **Entonces** el sistema actualiza la asignación global y me confirma la acción en pantalla, manteniendo la validación de un mínimo de dos evaluadores distintos.

**Escenario 2: Intento de edición con el ciclo activo (Camino de Restricción)**
- **Dado que** el ciclo de evaluación de un programa ya ha comenzado formalmente y está en curso,
- **Cuando** intento ingresar a la vista de distribución para modificar la asignación de evaluadores de una postulación,
- **Entonces** el sistema bloquea la acción, oculta o deshabilita los controles de edición y muestra un aviso indicando que "Las asignaciones no pueden ser modificadas porque el periodo de evaluación ya ha iniciado".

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
| **ID** | RF-06-HU-3 |
| **Título** | Modificar asignación de doble evaluación |
| **Relacionado con** | RF-06 (Conformación de comités evaluadores por programa) |
| **Declaración** | **COMO** coordinador de programa,<br>**QUIERO** poder modificar la asignación de evaluadores de una postulación (añadir o cambiar un evaluador),<br>**PARA** corregir errores de asignación antes de que el comité comience a calificar. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 5 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-02-HU-1 y RF-06-HU-2 |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Modificación exitosa**<br>• Dado que tengo postulaciones asignadas pero el periodo de evaluación aún no inicia,<br>• Cuando modifico la asignación de evaluadores de un caso (añadiendo o intercambiando a un evaluador) y guardo los cambios,<br>• Entonces el sistema actualiza la asignación global y me confirma la acción en pantalla, manteniendo la validación de un mínimo de dos evaluadores distintos.<br><br>**Escenario 2: Intento de edición con el ciclo activo**<br>• Dado que el ciclo de evaluación de un programa ya ha comenzado formalmente y está en curso,<br>• Cuando intento ingresar a la vista de distribución para modificar la asignación de evaluadores de una postulación,<br>• Entonces el sistema bloquea la acción, oculta o deshabilita los controles de edición y muestra un aviso indicando que "Las asignaciones no pueden ser modificadas porque el periodo de evaluación ya ha iniciado". |

---

## RF-06-HU-4: Remover miembro del comité

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-06-HU-4
- **Título:** Remover miembro del comité
- **Relacionado con:** RF-06 (Conformación de comités evaluadores por programa)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 8
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-02-HU-1, RF-06-HU-1 y RF-06-HU-2

### Declaración de la Historia
- **COMO** coordinador de programa,
- **QUIERO** poder eliminar a un evaluador del comité oficial de un programa,
- **PARA** sacarlo del grupo de revisión en caso de que ya no participe en el ciclo.

### Reglas de Negocio y Restricciones Técnicas
- **Restricción de Tiempo (Herencia):** No se puede alterar el comité oficial una vez que el ciclo de evaluación ha comenzado.
- **Integridad de Asignación (Regla Estricta):** El sistema prohíbe guardar un estado global donde una postulación quede con menos de dos evaluadores distintos. Cualquier remoción que cause esto debe resolverse en la misma acción reasignando otro evaluador distinto del comité.
- **Composición Mínima del Comité (Herencia):** No se puede remover a un evaluador si es el único miembro restante del comité oficial del programa.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Remoción directa de un evaluador sin carga de trabajo (Camino Feliz)**
- **Dado que** estoy gestionando el comité de un programa antes de iniciar el periodo de evaluación y existen otros evaluadores en el comité,
- **Cuando** selecciono la opción de remover a un evaluador que aún no tiene postulaciones asignadas y confirmo la acción,
- **Entonces** el sistema lo desvincula inmediatamente del programa, guarda los cambios y confirma el éxito en pantalla.

**Escenario 2: Intercepción y redirección por casos afectados (Flujo forzado de Integridad / Camino Alternativo)**
- **Dado que** intento remover a un evaluador que ya tiene postulaciones asignadas a su nombre,
- **Cuando** presiono la opción de removerlo,
- **Entonces** el sistema detiene el borrado inmediato, me alerta que existen postulaciones que quedarán incompletas, y me obliga visualmente a reasignar un nuevo evaluador distinto del comité a esos casos antes de permitirme guardar la eliminación definitiva.

**Escenario 3: Bloqueo de remoción por ciclo activo (Camino de Error)**
- **Dado que** el ciclo de evaluación del programa ya se encuentra abierto y en curso,
- **Cuando** intento acceder a las opciones del comité para eliminar a un evaluador,
- **Entonces** el sistema bloquea la acción, oculta o deshabilita la opción de eliminar y muestra una advertencia indicando que "No es posible remover miembros del comité porque la evaluación ya ha comenzado".

**Escenario 4: Bloqueo de remoción del único miembro restante del comité (Escenario Borde / Integridad)**
- **Dado que** el periodo de evaluación del programa aún no ha iniciado y el comité oficial cuenta actualmente con un único evaluador vinculado,
- **Cuando** intento remover a ese último evaluador del comité,
- **Entonces** el sistema impide la eliminación (deshabilitando la acción de borrado o bloqueando el guardado) y muestra un aviso indicando que "El comité oficial del programa debe mantener al menos un evaluador activo".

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
| **ID** | RF-06-HU-4 |
| **Título** | Remover miembro del comité |
| **Relacionado con** | RF-06 (Conformación de comités evaluadores por programa) |
| **Declaración** | **COMO** coordinador de programa,<br>**QUIERO** poder eliminar a un evaluador del comité oficial de un programa,<br>**PARA** sacarlo del grupo de revisión en caso de que ya no participe en el ciclo. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 8 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-02-HU-1, RF-06-HU-1 y RF-06-HU-2 |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Remoción directa de un evaluador sin carga de trabajo**<br>• Dado que estoy gestionando el comité de un programa antes de iniciar el periodo de evaluación y existen otros evaluadores en el comité,<br>• Cuando selecciono la opción de remover a un evaluador que aún no tiene postulaciones asignadas y confirmo la acción,<br>• Entonces el sistema lo desvincula inmediatamente del programa, guarda los cambios y confirma el éxito en pantalla.<br><br>**Escenario 2: Intercepción y redirección por casos afectados**<br>• Dado que intento remover a un evaluador que ya tiene postulaciones asignadas a su nombre,<br>• Cuando presiono la opción de removerlo,<br>• Entonces el sistema detiene el borrado inmediato, me alerta que existen postulaciones que quedarán incompletas, y me obliga visualmente a reasignar un nuevo evaluador distinto del comité a esos casos antes de permitirme guardar la eliminación definitiva.<br><br>**Escenario 3: Bloqueo de remoción por ciclo activo**<br>• Dado que el ciclo de evaluación del programa ya se encuentra abierto y en curso,<br>• Cuando intento acceder a las opciones del comité para eliminar a un evaluador,<br>• Entonces el sistema bloquea la acción, oculta o deshabilita la opción de eliminar y muestra una advertencia indicando que "No es posible remover miembros del comité porque la evaluación ya ha comenzado".<br><br>**Escenario 4: Bloqueo de remoción del único miembro restante del comité**<br>• Dado que el periodo de evaluación del programa aún no ha iniciado y el comité oficial cuenta actualmente con un único evaluador vinculado,<br>• Cuando intento remover a ese último evaluador del comité,<br>• Entonces el sistema impide la eliminación (deshabilitando la acción de borrado o bloqueando el guardado) y muestra un aviso indicando que "El comité oficial del programa debe mantener al menos un evaluador activo". |

---

# RF-07 — Rúbrica de evaluación configurable por programa

## RF-07-HU-1: Configurar rúbrica inicial

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-07-HU-1
- **Título:** Configurar rúbrica inicial
- **Relacionado con:** RF-07 (Rúbrica de evaluación configurable por programa)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-11-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** coordinador de programa,
- **QUIERO** definir los distintos criterios de evaluación (ej. mérito académico, necesidad socioeconómica, ensayo) y asignarles un peso porcentual junto con su rango de puntuación permitido a cada uno,
- **PARA** establecer el estándar exacto con el que el comité evaluará a los postulantes de ese programa.

### Reglas de Negocio y Restricciones Técnicas
- **Distribución Matemática Estricta:** Los pesos de todos los criterios creados para un programa deben sumar exactamente 100%. (Nota arquitectónica: Su comportamiento de rechazo se aislará y probará en la HU 2 para no duplicar flujos).
- **Control de Acceso:** La configuración de la rúbrica corresponde al usuario con rol precargado de Coordinador de Programa.
- **Completitud de Parámetros:** No se puede registrar un criterio de evaluación sin nombre, con un peso igual o inferior a 0%, ni sin un rango de puntuación numérico válido (valor mínimo menor al valor máximo).
- **Inmutabilidad temporal (Herencia):** La rúbrica no puede modificarse una vez que la evaluación de un ciclo ya comenzó.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Configuración exitosa de la rúbrica (Camino Feliz)**
- **Dado que** estoy en el panel de configuración de un programa de becas,
- **Cuando** agrego los criterios, les asigno pesos que sumados dan exactamente 100%, defino un rango de puntuación válido para cada uno y presiono guardar,
- **Entonces** el sistema registra la rúbrica y confirma la acción en pantalla.

**Escenario 2: Intento de guardar con campos obligatorios vacíos (Camino de Error)**
- **Dado que** me encuentro en el formulario dinámico definiendo los criterios de evaluación,
- **Cuando** creo un criterio pero dejo su nombre en blanco o dejo vacío o inválido su rango de puntuación e intento guardar,
- **Entonces** el sistema bloquea la acción, resalta en rojo los campos omitidos o inválidos y despliega una advertencia obligando a rellenar correctamente todos los datos descriptivos de la rúbrica antes de registrarla en la base de datos.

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
| **ID** | RF-07-HU-1 |
| **Título** | Configurar rúbrica inicial |
| **Relacionado con** | RF-07 (Rúbrica de evaluación configurable por programa) |
| **Declaración** | **COMO** coordinador de programa,<br>**QUIERO** definir los distintos criterios de evaluación (ej. mérito académico, necesidad socioeconómica, ensayo) y asignarles un peso porcentual junto con su rango de puntuación permitido a cada uno,<br>**PARA** establecer el estándar exacto con el que el comité evaluará a los postulantes de ese programa. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-11-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Configuración exitosa de la rúbrica**<br>• Dado que estoy en el panel de configuración de un programa de becas,<br>• Cuando agrego los criterios, les asigno pesos que sumados dan exactamente 100%, defino un rango de puntuación válido para cada uno y presiono guardar,<br>• Entonces el sistema registra la rúbrica y confirma la acción en pantalla.<br><br>**Escenario 2: Intento de guardar con campos obligatorios vacíos**<br>• Dado que me encuentro en el formulario dinámico definiendo los criterios de evaluación,<br>• Cuando creo un criterio pero dejo su nombre en blanco o dejo vacío o inválido su rango de puntuación e intento guardar,<br>• Entonces el sistema bloquea la acción, resalta en rojo los campos omitidos o inválidos y despliega una advertencia obligando a rellenar correctamente todos los datos descriptivos de la rúbrica antes de registrarla en la base de datos. |

---

## RF-07-HU-2: Validar suma estricta del 100%

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-07-HU-2
- **Título:** Validar suma estricta del 100%
- **Relacionado con:** RF-07 (Rúbrica de evaluación configurable por programa)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 8
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-07-HU-1

### Declaración de la Historia
- **COMO** coordinador de programa,
- **QUIERO** que el sistema valide en tiempo real la suma matemática de los pesos de la rúbrica,
- **PARA** evitar guardar una configuración inválida que rompa la futura consolidación de puntajes.

### Reglas de Negocio y Restricciones Técnicas
- **Regla Matemática Estricta:** La sumatoria exacta de todos los pesos porcentuales asignados a los criterios de un programa debe ser igual a 100%.
- **Restricción de Valores:** No se permiten valores negativos ni criterios con peso de 0%.
- **Doble Validación (Restricción Técnica):** Para la mejor experiencia de usuario, la validación debe ocurrir en tiempo real en el lado del cliente (frontend) inhabilitando la acción, pero es estrictamente obligatorio que el backend revalide la suma antes de insertar en la base de datos para evitar envíos forzados por API.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Bloqueo por suma distinta al 100% (Camino de Error / Restricción)**
- **Dado que** estoy configurando los criterios de evaluación,
- **Cuando** ingreso pesos porcentuales cuya suma total es inferior o superior al 100% (por ejemplo, 90% o 110%) e intento guardar,
- **Entonces** el sistema debe rechazar la acción, deshabilitar el guardado y mostrar un mensaje de error indicando que los pesos deben sumar exactamente 100%.

**Escenario 2: Bloqueo por criterios con peso igual o inferior a 0% (Escenario de Error / Validación)**
- **Dado que** estoy configurando los criterios de evaluación de la rúbrica de un programa,
- **Cuando** asigno a uno o más criterios un peso porcentual igual a 0% o un valor negativo (incluso si la sumatoria total de los pesos ingresados alcanza el 100%, por ejemplo, 60%, 50% y -10%) e intento guardar,
- **Entonces** el sistema rechaza la operación, mantiene deshabilitado el guardado y muestra un mensaje de error indicando que todos los criterios deben tener un peso porcentual mayor a 0%.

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
| **ID** | RF-07-HU-2 |
| **Título** | Validar suma estricta del 100% |
| **Relacionado con** | RF-07 (Rúbrica de evaluación configurable por programa) |
| **Declaración** | **COMO** coordinador de programa,<br>**QUIERO** que el sistema valide en tiempo real la suma matemática de los pesos de la rúbrica,<br>**PARA** evitar guardar una configuración inválida que rompa la futura consolidación de puntajes. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 8 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-07-HU-1 |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Bloqueo por suma distinta al 100%**<br>• Dado que estoy configurando los criterios de evaluación,<br>• Cuando ingreso pesos porcentuales cuya suma total es inferior o superior al 100% (por ejemplo, 90% o 110%) e intento guardar,<br>• Entonces el sistema debe rechazar la acción, deshabilitar el guardado y mostrar un mensaje de error indicando que los pesos deben sumar exactamente 100%.<br><br>**Escenario 2: Bloqueo por criterios con peso igual o inferior a 0%**<br>• Dado que estoy configurando los criterios de evaluación de la rúbrica de un programa,<br>• Cuando asigno a uno o más criterios un peso porcentual igual a 0% o un valor negativo (incluso si la sumatoria total de los pesos ingresados alcanza el 100%, por ejemplo, 60%, 50% y -10%) e intento guardar,<br>• Entonces el sistema rechaza la operación, mantiene deshabilitado el guardado y muestra un mensaje de error indicando que todos los criterios deben tener un peso porcentual mayor a 0%. |

---

## RF-07-HU-3: Bloquear edición post-inicio

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-07-HU-3
- **Título:** Bloquear edición post-inicio
- **Relacionado con:** RF-07 (Rúbrica de evaluación configurable por programa)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-02-HU-1, RF-07-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** coordinador de programa,
- **QUIERO** que la rúbrica pase a un estado de solo lectura una vez que el periodo de evaluación haya iniciado,
- **PARA** garantizar la transparencia del proceso y cumplir la regla de no alterar los criterios mientras el comité ya está evaluando.

### Reglas de Negocio y Restricciones Técnicas
- **Inmutabilidad Post-Inicio:** La rúbrica de evaluación (criterios, pesos porcentuales y rangos de puntuación) queda bloqueada permanentemente para edición o borrado desde el momento en que inicia la evaluación de un ciclo (aplicando tanto para ciclos en curso como para ciclos ya finalizados).
- **Consistencia bajo Concurrencia (Restricción Técnica):** El servidor debe verificar el estado y la fecha vigente del ciclo en el instante exacto de recibir una petición de actualización o borrado, evitando que un coordinador que abrió el formulario antes de la apertura logre guardar cambios después de iniciada la evaluación.
- **Control de Acceso:** El acceso a la vista de configuración de la rúbrica corresponde al usuario con rol precargado de Coordinador de Programa.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Visualización en modo de solo lectura cuando el ciclo ya inició o finalizó (Camino Principal / Regla de Negocio)**
- **Dado que** el periodo de evaluación de un programa ya comenzó formalmente (se encuentra activo o corresponde a un ciclo ya finalizado),
- **Cuando** ingreso a la vista de la rúbrica como coordinador de programa,
- **Entonces** el sistema debe mostrar los criterios, pesos porcentuales y rangos de puntuación bloqueados en modo de solo lectura y ocultar las opciones de edición, eliminación y guardado.

**Escenario 2: Intento de guardado tardío al momento exacto de apertura del ciclo (Camino de Error / Concurrencia)**
- **Dado que** ingresé a la vista de edición de la rúbrica minutos antes del inicio oficial del ciclo de evaluación y mantuve el formulario abierto en pantalla,
- **Cuando** el reloj del sistema alcanza la hora de inicio del periodo de evaluación y presiono "Guardar cambios" (o se envía una petición directa de modificación al servidor),
- **Entonces** el backend detecta que el ciclo ya inició, rechaza la operación manteniendo intacta la rúbrica original y muestra un mensaje de error informando que el periodo de evaluación ya comenzó y los criterios están bloqueados.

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
| **ID** | RF-07-HU-3 |
| **Título** | Bloquear edición post-inicio |
| **Relacionado con** | RF-07 (Rúbrica de evaluación configurable por programa) |
| **Declaración** | **COMO** coordinador de programa,<br>**QUIERO** que la rúbrica pase a un estado de solo lectura una vez que el periodo de evaluación haya iniciado,<br>**PARA** garantizar la transparencia del proceso y cumplir la regla de no alterar los criterios mientras el comité ya está evaluando. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-02-HU-1, RF-07-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Visualización en modo de solo lectura cuando el ciclo ya inició o finalizó**<br>• Dado que el periodo de evaluación de un programa ya comenzó formalmente (se encuentra activo o corresponde a un ciclo ya finalizado),<br>• Cuando ingreso a la vista de la rúbrica como coordinador de programa,<br>• Entonces el sistema debe mostrar los criterios, pesos porcentuales y rangos de puntuación bloqueados en modo de solo lectura y ocultar las opciones de edición, eliminación y guardado.<br><br>**Escenario 2: Intento de guardado tardío al momento exacto de apertura del ciclo**<br>• Dado que ingresé a la vista de edición de la rúbrica minutos antes del inicio oficial del ciclo de evaluación y mantuve el formulario abierto en pantalla,<br>• Cuando el reloj del sistema alcanza la hora de inicio del periodo de evaluación y presiono "Guardar cambios" (o se envía una petición directa de modificación al servidor),<br>• Entonces el backend detecta que el ciclo ya inició, rechaza la operación manteniendo intacta la rúbrica original y muestra un mensaje de error informando que el periodo de evaluación ya comenzó y los criterios están bloqueados. |

---

## RF-07-HU-4: Editar rúbrica en periodo inactivo

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-07-HU-4
- **Título:** Editar rúbrica en periodo inactivo
- **Relacionado con:** RF-07 (Rúbrica de evaluación configurable por programa)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 8
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-02-HU-1, RF-07-HU-1, RF-07-HU-2, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** coordinador de programa,
- **QUIERO** editar los criterios, los pesos porcentuales y los rangos de puntuación de una rúbrica existente,
- **PARA** corregir errores de configuración antes de que el ciclo de evaluación comience formalmente.

### Reglas de Negocio y Restricciones Técnicas
- **Ventana Temporal Habilitada:** La edición de la rúbrica únicamente está permitida mientras el ciclo de evaluación del programa se encuentre en estado inactivo.
- **Herencia de Validaciones de Integridad:** Toda modificación sobre la rúbrica debe cumplir exactamente las mismas reglas de la creación inicial (RF-07-HU-1 y RF-07-HU-2): la sumatoria de todos los pesos porcentuales debe seguir siendo igual a 100%, no se admiten pesos negativos ni en 0%, ningún criterio puede quedar sin nombre y cada criterio debe mantener un rango de puntuación numérico válido (valor mínimo menor al valor máximo).
- **Control de Acceso:** La edición de la rúbrica corresponde al usuario con rol precargado de Coordinador de Programa.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Edición exitosa de la rúbrica en periodo inactivo (Camino Feliz)**
- **Dado que** el ciclo de evaluación de un programa aún no ha comenzado y existe una rúbrica previamente configurada,
- **Cuando** ingreso a la vista de edición, modifico el nombre, peso o rango de puntuación de los criterios existentes (o agrego un criterio adicional), asegurándome de que los pesos sigan sumando exactamente 100% y presiono "Guardar cambios",
- **Entonces** el sistema actualiza la configuración de la rúbrica en la base de datos y confirma la acción en pantalla.

**Escenario 2: Rechazo de edición por incumplimiento de reglas de integridad (Camino de Error / Validación)**
- **Dado que** estoy editando una rúbrica existente durante un periodo de evaluación aún no iniciado,
- **Cuando** modifico los valores dejando una suma de pesos distinta al 100% (por ejemplo, 95% o 105%), borro el nombre de un criterio o dejo vacío o inválido su rango de puntuación e intento guardar,
- **Entonces** el sistema bloquea el guardado en la base de datos, me mantiene dentro del editor conservando en pantalla los cambios que ingresé para que pueda corregirlos, resalta en rojo los campos con error y muestra la advertencia correspondiente.

**Escenario 3: Descarte de modificaciones sin guardar (Escenario Alternativo / Recuperación)**
- **Dado que** me encuentro en el formulario de edición de una rúbrica y he realizado cambios parciales en los pesos o criterios,
- **Cuando** selecciono la opción "Cancelar" (o salgo de la vista sin guardar y confirmo descartar los cambios),
- **Entonces** el sistema descarta las modificaciones temporales en pantalla, cierra el modo edición y muestra nuevamente la configuración original almacenada en la base de datos.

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
| **ID** | RF-07-HU-4 |
| **Título** | Editar rúbrica en periodo inactivo |
| **Relacionado con** | RF-07 (Rúbrica de evaluación configurable por programa) |
| **Declaración** | **COMO** coordinador de programa,<br>**QUIERO** editar los criterios, los pesos porcentuales y los rangos de puntuación de una rúbrica existente,<br>**PARA** corregir errores de configuración antes de que el ciclo de evaluación comience formalmente. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 8 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-02-HU-1, RF-07-HU-1, RF-07-HU-2, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Edición exitosa de la rúbrica en periodo inactivo**<br>• Dado que el ciclo de evaluación de un programa aún no ha comenzado y existe una rúbrica previamente configurada,<br>• Cuando ingreso a la vista de edición, modifico el nombre, peso o rango de puntuación de los criterios existentes (o agrego un criterio adicional), asegurándome de que los pesos sigan sumando exactamente 100% y presiono "Guardar cambios",<br>• Entonces el sistema actualiza la configuración de la rúbrica en la base de datos y confirma la acción en pantalla.<br><br>**Escenario 2: Rechazo de edición por incumplimiento de reglas de integridad**<br>• Dado que estoy editando una rúbrica existente durante un periodo de evaluación aún no iniciado,<br>• Cuando modifico los valores dejando una suma de pesos distinta al 100% (por ejemplo, 95% o 105%), borro el nombre de un criterio o dejo vacío o inválido su rango de puntuación e intento guardar,<br>• Entonces el sistema bloquea el guardado en la base de datos, me mantiene dentro del editor conservando en pantalla los cambios que ingresé para que pueda corregirlos, resalta en rojo los campos con error y muestra la advertencia correspondiente.<br><br>**Escenario 3: Descarte de modificaciones sin guardar**<br>• Dado que me encuentro en el formulario de edición de una rúbrica y he realizado cambios parciales en los pesos o criterios,<br>• Cuando selecciono la opción "Cancelar" (o salgo de la vista sin guardar y confirmo descartar los cambios),<br>• Entonces el sistema descarta las modificaciones temporales en pantalla, cierra el modo edición y muestra nuevamente la configuración original almacenada en la base de datos. |

---

## RF-07-HU-5: Eliminar criterios de la rúbrica en periodo inactivo

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-07-HU-5
- **Título:** Eliminar criterios de la rúbrica en periodo inactivo
- **Relacionado con:** RF-07 (Rúbrica de evaluación configurable por programa)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 5
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-02-HU-1, RF-07-HU-1, RF-07-HU-2, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** coordinador de programa,
- **QUIERO** eliminar uno o varios criterios de evaluación de una rúbrica,
- **PARA** reestructurar el formato de evaluación antes del inicio del ciclo.

### Reglas de Negocio y Restricciones Técnicas
- **Ventana Temporal Habilitada:** La eliminación de criterios únicamente está permitida mientras el ciclo de evaluación del programa aún no haya comenzado formalmente.
- **Reajuste Obligatorio al 100%:** Al eliminar uno o más criterios de la lista, el sistema debe exigir que los pesos porcentuales de los criterios restantes se reajusten para sumar exactamente 100% antes de permitir guardar los cambios.
- **Mínimo de Criterios Activos:** Una rúbrica existente no puede quedar vacía; debe conservar al menos un criterio de evaluación activo cuyo peso sea igual al 100%.
- **Control de Acceso:** La eliminación de criterios de la rúbrica corresponde al usuario con rol precargado de Coordinador de Programa.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Eliminación exitosa de un criterio y reajuste de pesos al 100% (Camino Feliz)**
- **Dado que** el ciclo de evaluación de un programa aún no ha comenzado y su rúbrica cuenta con dos o más criterios configurados,
- **Cuando** ingreso a la edición de la rúbrica, elimino uno (o varios) criterios de la lista, redistribuyo los pesos porcentuales de los criterios restantes para que sumen exactamente 100% y presiono "Guardar cambios",
- **Entonces** el sistema elimina definitivamente los criterios removidos en la base de datos, actualiza los nuevos pesos y confirma la operación en pantalla.

**Escenario 2: Intento de guardado sin reajustar los pesos restantes al 100% (Camino de Error / Validación)**
- **Dado que** eliminé un criterio que tenía un peso asignado (por ejemplo, 25%) durante un periodo de evaluación inactivo, dejando la suma de los criterios restantes en 75%,
- **Cuando** intento presionar "Guardar cambios" sin haber reajustado los pesos restantes al 100%,
- **Entonces** el sistema bloquea el guardado en la base de datos, me mantiene dentro del editor conservando en pantalla los cambios temporales que ya realicé, resalta el indicador de sumatoria en rojo y muestra un mensaje indicando que los criterios restantes deben sumar exactamente 100% para guardar.

**Escenario 3: Intento de eliminar el último criterio restante de la rúbrica (Escenario Borde / Integridad)**
- **Dado que** la rúbrica en edición cuenta actualmente con un único criterio de evaluación (ya sea de origen o tras haber eliminado los demás en pantalla),
- **Cuando** intento eliminar ese último criterio restante (o guardar una rúbrica sin criterios),
- **Entonces** el sistema impide la eliminación (deshabilitando la acción de borrado sobre el único criterio o bloqueando el guardado) y muestra un aviso indicando que la rúbrica debe mantener al menos un criterio activo.

**Escenario 4: Descarte de eliminación sin guardar (Escenario Alternativo / Recuperación)**
- **Dado que** he eliminado uno o varios criterios en la interfaz de edición durante un periodo inactivo sin haber confirmado el guardado,
- **Cuando** selecciono la opción "Cancelar" (o salgo de la vista confirmando descartar los cambios),
- **Entonces** el sistema descarta las eliminaciones temporales en pantalla, cierra el modo edición y muestra nuevamente la rúbrica original con todos sus criterios y pesos almacenados en la base de datos.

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
| **ID** | RF-07-HU-5 |
| **Título** | Eliminar criterios de la rúbrica en periodo inactivo |
| **Relacionado con** | RF-07 (Rúbrica de evaluación configurable por programa) |
| **Declaración** | **COMO** coordinador de programa,<br>**QUIERO** eliminar uno o varios criterios de evaluación de una rúbrica,<br>**PARA** reestructurar el formato de evaluación antes del inicio del ciclo. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 5 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-02-HU-1, RF-07-HU-1, RF-07-HU-2, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Eliminación exitosa de un criterio y reajuste de pesos al 100%**<br>• Dado que el ciclo de evaluación de un programa aún no ha comenzado y su rúbrica cuenta con dos o más criterios configurados,<br>• Cuando ingreso a la edición de la rúbrica, elimino uno (o varios) criterios de la lista, redistribuyo los pesos porcentuales de los criterios restantes para que sumen exactamente 100% y presiono "Guardar cambios",<br>• Entonces el sistema elimina definitivamente los criterios removidos en la base de datos, actualiza los nuevos pesos y confirma la operación en pantalla.<br><br>**Escenario 2: Intento de guardado sin reajustar los pesos restantes al 100%**<br>• Dado que eliminé un criterio que tenía un peso asignado (por ejemplo, 25%) durante un periodo de evaluación inactivo, dejando la suma de los criterios restantes en 75%,<br>• Cuando intento presionar "Guardar cambios" sin haber reajustado los pesos restantes al 100%,<br>• Entonces el sistema bloquea el guardado en la base de datos, me mantiene dentro del editor conservando en pantalla los cambios temporales que ya realicé, resalta el indicador de sumatoria en rojo y muestra un mensaje indicando que los criterios restantes deben sumar exactamente 100% para guardar.<br><br>**Escenario 3: Intento de eliminar el último criterio restante de la rúbrica**<br>• Dado que la rúbrica en edición cuenta actualmente con un único criterio de evaluación (ya sea de origen o tras haber eliminado los demás en pantalla),<br>• Cuando intento eliminar ese último criterio restante (o guardar una rúbrica sin criterios),<br>• Entonces el sistema impide la eliminación (deshabilitando la acción de borrado sobre el único criterio o bloqueando el guardado) y muestra un aviso indicando que la rúbrica debe mantener al menos un criterio activo.<br><br>**Escenario 4: Descarte de eliminación sin guardar**<br>• Dado que he eliminado uno o varios criterios en la interfaz de edición durante un periodo inactivo sin haber confirmado el guardado,<br>• Cuando selecciono la opción "Cancelar" (o salgo de la vista confirmando descartar los cambios),<br>• Entonces el sistema descarta las eliminaciones temporales en pantalla, cierra el modo edición y muestra nuevamente la rúbrica original con todos sus criterios y pesos almacenados en la base de datos. |

---

# RF-08 — Registro de puntuaciones y comentarios de evaluadores

## RF-08-HU-1: Visualizar caso asignado

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-08-HU-1
- **Título:** Visualizar caso asignado
- **Relacionado con:** RF-08 (Registro de puntuaciones y comentarios de evaluadores)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-01-HU-1, RF-03-HU-3, RF-06-HU-2, RF-07-HU-1 y RF-37 (dato semilla: usuarios con rol precargado)

### Declaración de la Historia
- **COMO** miembro del comité evaluador,
- **QUIERO** ver el perfil y los documentos de soporte de la postulación que me fue asignada,
- **PARA** analizar el caso antes de emitir mi calificación.

### Reglas de Negocio y Restricciones Técnicas
- **Control de Acceso y Confidencialidad:** La información socioeconómica del postulante (ingresos familiares, composición familiar) es confidencial y solo puede ser visualizada por los evaluadores asignados explícitamente a esa postulación.
- **Integridad del Flujo de Estados:** Solo pueden abrirse para calificación postulaciones que hayan superado la verificación de elegibilidad y se encuentren en estado “en evaluación”.
- **Control de Acceso y Almacenamiento (Restricciones Técnicas):** La consulta del expediente corresponde al usuario con rol precargado de Miembro del Comité Evaluador, y los documentos de soporte (notas, constancias de ingresos, identificación, cartas) deben recuperarse desde la cuenta institucional de Firebase de la Fundación mediante un puerto con su adaptador (aceptándose el emulador de Firebase) sin crear almacenamientos paralelos.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Despliegue exitoso del expediente y formulario de rúbrica de un caso asignado (Camino Feliz)**
- **Dado que** inicié sesión como miembro del comité evaluador y tengo una postulación asignada pendiente por revisión en estado “en evaluación”,
- **Cuando** selecciono el caso desde mi bandeja de entrada,
- **Entonces** el sistema despliega el expediente completo del postulante (datos personales, académicos y socioeconómicos), habilita la visualización de sus documentos de soporte desde Firebase y muestra el formulario de la rúbrica del programa con sus criterios, rangos de puntuación y pesos listos para calificar.

**Escenario 2: Bloqueo de acceso a una postulación no asignada al evaluador (Camino de Error / Confidencialidad)**
- **Dado que** soy un miembro del comité evaluador en la plataforma,
- **Cuando** intento acceder (mediante navegación directa o URL) al expediente de un postulante que no me fue asignado,
- **Entonces** el sistema deniega el acceso para resguardar la confidencialidad de los datos socioeconómicos del estudiante y muestra un mensaje indicando que no tiene permisos para revisar dicha postulación.

**Escenario 3: Indisponibilidad temporal de un documento de soporte en Firebase (Camino Alternativo / Resiliencia)**
- **Dado que** ingreso al expediente de una postulación asignada durante la ventana crítica de evaluación,
- **Cuando** el servicio de almacenamiento en Firebase tarda en responder o falla al cargar uno de los archivos adjuntos del postulante,
- **Entonces** el sistema despliega igualmente los datos del perfil del postulante y el formulario de la rúbrica sin bloquear toda la vista, muestra una alerta puntual junto al documento afectado y ofrece una opción para reintentar su carga.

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
| **ID** | RF-08-HU-1 |
| **Título** | Visualizar caso asignado |
| **Relacionado con** | RF-08 (Registro de puntuaciones y comentarios de evaluadores) |
| **Declaración** | **COMO** miembro del comité evaluador,<br>**QUIERO** ver el perfil y los documentos de soporte de la postulación que me fue asignada,<br>**PARA** analizar el caso antes de emitir mi calificación. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-01-HU-1, RF-03-HU-3, RF-06-HU-2, RF-07-HU-1 y RF-37 (dato semilla: usuarios con rol precargado) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Despliegue exitoso del expediente y formulario de rúbrica de un caso asignado**<br>• Dado que inicié sesión como miembro del comité evaluador y tengo una postulación asignada pendiente por revisión en estado “en evaluación”,<br>• Cuando selecciono el caso desde mi bandeja de entrada,<br>• Entonces el sistema despliega el expediente completo del postulante (datos personales, académicos y socioeconómicos), habilita la visualización de sus documentos de soporte desde Firebase y muestra el formulario de la rúbrica del programa con sus criterios, rangos de puntuación y pesos listos para calificar.<br><br>**Escenario 2: Bloqueo de acceso a una postulación no asignada al evaluador**<br>• Dado que soy un miembro del comité evaluador en la plataforma,<br>• Cuando intento acceder (mediante navegación directa o URL) al expediente de un postulante que no me fue asignado,<br>• Entonces el sistema deniega el acceso para resguardar la confidencialidad de los datos socioeconómicos del estudiante y muestra un mensaje indicando que no tiene permisos para revisar dicha postulación.<br><br>**Escenario 3: Indisponibilidad temporal de un documento de soporte en Firebase**<br>• Dado que ingreso al expediente de una postulación asignada durante la ventana crítica de evaluación,<br>• Cuando el servicio de almacenamiento en Firebase tarda en responder o falla al cargar uno de los archivos adjuntos del postulante,<br>• Entonces el sistema despliega igualmente los datos del perfil del postulante y el formulario de la rúbrica sin bloquear toda la vista, muestra una alerta puntual junto al documento afectado y ofrece una opción para reintentar su carga. |

---

## RF-08-HU-2: Registrar puntuación y comentarios

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-08-HU-2
- **Título:** Registrar puntuación y comentarios
- **Relacionado con:** RF-08 (Registro de puntuaciones y comentarios de evaluadores)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-02-HU-1 y RF-08-HU-1

### Declaración de la Historia
- **COMO** miembro del comité evaluador,
- **QUIERO** ingresar una puntuación numérica y un comentario justificativo para cada criterio de la rúbrica,
- **PARA** dejar un registro documentado de mi decisión.

### Reglas de Negocio y Restricciones Técnicas
- **Validación de Rango por Criterio:** Cada puntuación numérica ingresada debe respetar estrictamente el rango mínimo y máximo definido para ese criterio en la rúbrica del programa.
- **Trazabilidad e Inmutabilidad Post-Envío:** Una vez que el evaluador envía definitivamente su calificación, los puntajes y comentarios quedan registrados de forma permanente junto con su identidad y marca temporal, sin posibilidad de edición retroactiva silenciosa.
- **Ventana Temporal de Revisión:** El envío de evaluaciones únicamente está permitido mientras el periodo de evaluación del ciclo se encuentre abierto y el caso esté en estado “en evaluación”.
- **Control de Acceso:** El registro de calificaciones corresponde al usuario con rol precargado de Miembro del Comité Evaluador, quien solo puede registrar calificaciones sobre postulaciones que le hayan sido asignadas explícitamente.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Registro y envío exitoso de puntuaciones y comentarios (Camino Feliz)**
- **Dado que** estoy evaluando una postulación que me fue asignada dentro del periodo de revisión vigente,
- **Cuando** completo todos los criterios de la rúbrica con puntuaciones numéricas dentro del rango permitido, ingreso mis comentarios justificativos por criterio y presiono "Enviar",
- **Entonces** el sistema guarda de forma permanente la evaluación asociada a mi usuario, confirma el registro exitoso en pantalla, cambia el estado del caso a "Revisado" en mi bandeja y bloquea modificaciones posteriores sobre esa calificación.

**Escenario 2: Rechazo por puntuación numérica fuera del rango permitido (Camino de Error / Validación)**
- **Dado que** estoy completando el formulario de evaluación de una postulación asignada,
- **Cuando** ingreso en uno o más criterios un valor numérico inferior al mínimo o superior al máximo permitido por la rúbrica (por ejemplo, un valor negativo o mayor al tope de la escala) y presiono "Enviar",
- **Entonces** el sistema bloquea el envío hacia la base de datos, me mantiene en el formulario conservando las puntuaciones y comentarios que ya ingresé en pantalla, resalta en rojo el criterio con valor inválido y muestra un mensaje indicando el rango numérico permitido.

**Escenario 3: Intento de envío tardío tras el cierre del periodo de evaluación o reenvío duplicado (Escenario Borde / Temporal)**
- **Dado que** mantuve abierto el formulario de evaluación en pantalla minutos antes de vencer el plazo de revisión del ciclo (o ya envié previamente mi calificación definitiva),
- **Cuando** el periodo de evaluación cierra oficialmente y presiono "Enviar" (o intento reenviar una petición de calificación sobre el mismo caso),
- **Entonces** el servidor rechaza la operación, mantiene intactos los registros existentes y muestra un mensaje informando que el periodo de evaluación ya finalizó o que la calificación ya fue registrada.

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
| **ID** | RF-08-HU-2 |
| **Título** | Registrar puntuación y comentarios |
| **Relacionado con** | RF-08 (Registro de puntuaciones y comentarios de evaluadores) |
| **Declaración** | **COMO** miembro del comité evaluador,<br>**QUIERO** ingresar una puntuación numérica y un comentario justificativo para cada criterio de la rúbrica,<br>**PARA** dejar un registro documentado de mi decisión. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-02-HU-1 y RF-08-HU-1 |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Registro y envío exitoso de puntuaciones y comentarios**<br>• Dado que estoy evaluando una postulación que me fue asignada dentro del periodo de revisión vigente,<br>• Cuando completo todos los criterios de la rúbrica con puntuaciones numéricas dentro del rango permitido, ingreso mis comentarios justificativos por criterio y presiono "Enviar",<br>• Entonces el sistema guarda de forma permanente la evaluación asociada a mi usuario, confirma el registro exitoso en pantalla, cambia el estado del caso a "Revisado" en mi bandeja y bloquea modificaciones posteriores sobre esa calificación.<br><br>**Escenario 2: Rechazo por puntuación numérica fuera del rango permitido**<br>• Dado que estoy completando el formulario de evaluación de una postulación asignada,<br>• Cuando ingreso en uno o más criterios un valor numérico inferior al mínimo o superior al máximo permitido por la rúbrica (por ejemplo, un valor negativo o mayor al tope de la escala) y presiono "Enviar",<br>• Entonces el sistema bloquea el envío hacia la base de datos, me mantiene en el formulario conservando las puntuaciones y comentarios que ya ingresé en pantalla, resalta en rojo el criterio con valor inválido y muestra un mensaje indicando el rango numérico permitido.<br><br>**Escenario 3: Intento de envío tardío tras el cierre del periodo de evaluación o reenvío duplicado**<br>• Dado que mantuve abierto el formulario de evaluación en pantalla minutos antes de vencer el plazo de revisión del ciclo (o ya envié previamente mi calificación definitiva),<br>• Cuando el periodo de evaluación cierra oficialmente y presiono "Enviar" (o intento reenviar una petición de calificación sobre el mismo caso),<br>• Entonces el servidor rechaza la operación, mantiene intactos los registros existentes y muestra un mensaje informando que el periodo de evaluación ya finalizó o que la calificación ya fue registrada. |

---

## RF-08-HU-3: Validar evaluación incompleta

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-08-HU-3
- **Título:** Validar evaluación incompleta
- **Relacionado con:** RF-08 (Registro de puntuaciones y comentarios de evaluadores)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-08-HU-1 y RF-08-HU-2

### Declaración de la Historia
- **COMO** miembro del comité evaluador,
- **QUIERO** que el sistema me impida enviar mi revisión si olvidé puntuar algún aspecto de la rúbrica,
- **PARA** garantizar que ninguna evaluación llegue incompleta a la fase de consolidación.

### Reglas de Negocio y Restricciones Técnicas
- **Completitud Obligatoria de Criterios:** Un evaluador no puede enviar su evaluación definitiva si ha dejado uno o más criterios de la rúbrica del programa sin puntuación asignada.
- **Retención de Avances en Interfaz:** Cuando el sistema bloquee el envío por detectar criterios sin puntuar, debe conservar intactas en pantalla las puntuaciones y comentarios que el evaluador ya había ingresado para que pueda completar únicamente los campos faltantes sin perder su trabajo.
- **Validez del Valor Cero (0):** Si la escala definida para un criterio admite el valor numérico 0 dentro de su rango permitido, el sistema debe reconocer 0 como una puntuación válida y completa, diferenciándola de un campo vacío o nulo.
- **Doble Capa de Validación (Restricciones Técnicas):** Tanto el frontend como el backend deben validar que el número de criterios calificados coincida exactamente con el total de criterios de la rúbrica antes de persistir la evaluación.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Bloqueo de envío por criterios sin puntuar con retención de avances (Camino Principal / Validación)**
- **Dado que** estoy llenando el formulario de evaluación de un postulante asignado dentro del periodo de revisión,
- **Cuando** dejo uno o más criterios de la rúbrica sin puntuar (vacíos) e intento presionar "Enviar",
- **Entonces** el sistema rechaza el envío hacia la base de datos, mantiene en pantalla las puntuaciones y comentarios que ya ingresé en los demás criterios, resalta en rojo los criterios faltantes y muestra una advertencia indicando que todos los criterios de la rúbrica son obligatorios para poder enviar.

**Escenario 2: Reconocimiento del valor numérico cero (0) como criterio puntuado (Escenario Borde / Cálculo)**
- **Dado que** un criterio de la rúbrica tiene un rango de puntuación permitido que incluye el 0,
- **Cuando** completo todos los criterios del formulario asignando explícitamente el valor 0 en uno de ellos y presiono "Enviar",
- **Entonces** el sistema reconoce el 0 como una calificación válida (no como campo vacío) y no activa el bloqueo ni las alertas de evaluación incompleta.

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
| **ID** | RF-08-HU-3 |
| **Título** | Validar evaluación incompleta |
| **Relacionado con** | RF-08 (Registro de puntuaciones y comentarios de evaluadores) |
| **Declaración** | **COMO** miembro del comité evaluador,<br>**QUIERO** que el sistema me impida enviar mi revisión si olvidé puntuar algún aspecto de la rúbrica,<br>**PARA** garantizar que ninguna evaluación llegue incompleta a la fase de consolidación. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-08-HU-1 y RF-08-HU-2 |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Bloqueo de envío por criterios sin puntuar con retención de avances**<br>• Dado que estoy llenando el formulario de evaluación de un postulante asignado dentro del periodo de revisión,<br>• Cuando dejo uno o más criterios de la rúbrica sin puntuar (vacíos) e intento presionar "Enviar",<br>• Entonces el sistema rechaza el envío hacia la base de datos, mantiene en pantalla las puntuaciones y comentarios que ya ingresé en los demás criterios, resalta en rojo los criterios faltantes y muestra una advertencia indicando que todos los criterios de la rúbrica son obligatorios para poder enviar.<br><br>**Escenario 2: Reconocimiento del valor numérico cero (0) como criterio puntuado**<br>• Dado que un criterio de la rúbrica tiene un rango de puntuación permitido que incluye el 0,<br>• Cuando completo todos los criterios del formulario asignando explícitamente el valor 0 en uno de ellos y presiono "Enviar",<br>• Entonces el sistema reconoce el 0 como una calificación válida (no como campo vacío) y no activa el bloqueo ni las alertas de evaluación incompleta. |

---

# RF-09 — Consolidación y ranking de postulantes

## RF-09-HU-1: Calcular automáticamente la puntuación consolidada

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-09-HU-1
- **Título:** Calcular automáticamente la puntuación consolidada
- **Relacionado con:** RF-09 (Consolidación y ranking de postulantes)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-06-HU-2, RF-07-HU-1, RF-08-HU-2 y RF-37 (dato semilla: usuarios con rol precargado)

### Declaración de la Historia
- **COMO** coordinador de programa,
- **QUIERO** que el sistema calcule automáticamente la puntuación final de cada postulante una vez que todos sus evaluadores terminen de calificar,
- **PARA** tener un puntaje único y definitivo sin necesidad de tabular datos manualmente.

### Reglas de Negocio y Restricciones Técnicas
- **Condición de Disparo por Completitud de Evaluaciones:** El cálculo consolidado de una postulación elegible únicamente debe ejecutarse cuando el 100 % de los miembros del comité evaluador asignados a ese caso hayan enviado definitivamente su calificación (mínimo dos evaluadores independientes).
- **Ponderación por Rúbrica y Método de Consolidación:** Para cada evaluación enviada, el sistema debe calcular el puntaje ponderado multiplicando la nota de cada criterio por su peso porcentual configurado en la rúbrica del programa (cuya suma total es 100 %) y luego aplicar el método de consolidación definido (por ejemplo, el promedio aritmético entre evaluadores) para obtener la puntuación final única.
- **Inmutabilidad y Trazabilidad del Resultado:** La puntuación consolidada calculada y las evaluaciones individuales que la sustentan deben quedar almacenadas de forma permanente y auditable, sin posibilidad de modificación manual silenciosa.
- **Control de Acceso:** La consulta de los resultados consolidados corresponde al usuario con rol precargado de Coordinador de Programa.
- **Regla de Visibilidad Interna:** La puntuación consolidada es de uso exclusivamente interno para la gestión y selección del programa; se muestra únicamente en el expediente administrativo de la postulación (accesible para el coordinador de programa) y permanece oculta para el estudiante postulante.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Cálculo automático de la puntuación consolidada al completarse todas las evaluaciones asignadas (Camino Feliz)**
- **Dado que** una postulación elegible tiene asignados dos o más miembros del comité evaluador y el programa cuenta con una rúbrica configurada cuyos criterios suman 100 %,
- **Cuando** el último evaluador pendiente envía su calificación definitiva completando el 100 % de las revisiones asignadas al caso,
- **Entonces** el sistema calcula automáticamente el puntaje ponderado de cada evaluador, aplica el método de consolidación definido (por ejemplo, el promedio entre evaluadores) y muestra la puntuación total consolidada en el expediente administrativo de la postulación (vista del coordinador).

**Escenario 2: Abstención de cálculo consolidado mientras existan evaluaciones asignadas pendientes (Camino de Validación / Estado Incompleto)**
- **Dado que** una postulación fue asignada a dos evaluadores y únicamente uno de ellos ha enviado su calificación definitiva,
- **Cuando** el coordinador consulta el perfil del candidato o el estado de avance del proceso,
- **Entonces** el sistema no calcula ni muestra una puntuación consolidada parcial, manteniendo el caso pendiente de consolidación hasta que todos los evaluadores asignados completen su revisión.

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
| **ID** | RF-09-HU-1 |
| **Título** | Calcular automáticamente la puntuación consolidada |
| **Relacionado con** | RF-09 (Consolidación y ranking de postulantes) |
| **Declaración** | **COMO** coordinador de programa,<br>**QUIERO** que el sistema calcule automáticamente la puntuación final de cada postulante una vez que todos sus evaluadores terminen de calificar,<br>**PARA** tener un puntaje único y definitivo sin necesidad de tabular datos manualmente. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-06-HU-2, RF-07-HU-1, RF-08-HU-2 y RF-37 (dato semilla: usuarios con rol precargado) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Cálculo automático de la puntuación consolidada al completarse todas las evaluaciones asignadas**<br>• Dado que una postulación elegible tiene asignados dos o más miembros del comité evaluador y el programa cuenta con una rúbrica configurada cuyos criterios suman 100 %,<br>• Cuando el último evaluador pendiente envía su calificación definitiva completando el 100 % de las revisiones asignadas al caso,<br>• Entonces el sistema calcula automáticamente el puntaje ponderado de cada evaluador, aplica el método de consolidación definido (por ejemplo, el promedio entre evaluadores) y muestra la puntuación total consolidada en el expediente administrativo de la postulación (vista del coordinador).<br><br>**Escenario 2: Abstención de cálculo consolidado mientras existan evaluaciones asignadas pendientes**<br>• Dado que una postulación fue asignada a dos evaluadores y únicamente uno de ellos ha enviado su calificación definitiva,<br>• Cuando el coordinador consulta el perfil del candidato o el estado de avance del proceso,<br>• Entonces el sistema no calcula ni muestra una puntuación consolidada parcial, manteniendo el caso pendiente de consolidación hasta que todos los evaluadores asignados completen su revisión. |

---

## RF-09-HU-2: Aplicar límite de cupo y presupuesto en el ranking

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-09-HU-2
- **Título:** Aplicar límite de cupo y presupuesto en el ranking
- **Relacionado con:** RF-09 (Consolidación y ranking de postulantes)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-09-HU-1, RF-11-HU-1, RF-12-HU-1, RF-14 (dato semilla: universidades y carreras elegibles con matrícula de referencia), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** coordinador de programa,
- **QUIERO** visualizar a todos los postulantes elegibles ordenados de mayor a menor puntuación, con un límite de corte claro,
- **PARA** saber exactamente quiénes pueden recibir la beca respetando el cupo y el presupuesto disponible para otorgar del programa.

### Reglas de Negocio y Restricciones Técnicas
- **Ordenación Descendente Exclusiva de Elegibles:** El ranking incluye únicamente a los postulantes elegibles cuya consolidación de calificaciones haya finalizado, ordenados estrictamente de mayor a menor puntuación consolidada (excluyendo postulaciones marcadas como "No elegible").
- **Doble Restricción de Corte por Cupo y Presupuesto Disponible para Otorgar:** La línea de corte del ranking se determina por la restricción que se alcance primero: el cupo disponible de becarios del programa o el `Presupuesto disponible para otorgar` (`PresupuestoTotal - PresupuestoComprometido`, sin volver a descontar los desembolsos ya contenidos en lo comprometido). El costo referencial de cada postulante se calcula a partir del tipo de cobertura y parámetro referencial configurado en `RF-11-HU-1` junto con la matrícula de referencia precargada en `RF-14`.
- **Diferenciación de Estado sobre y bajo la Línea de Corte:** Los postulantes ubicados por encima del límite de corte se identifican dentro de la zona de otorgamiento cubierto por cupo y presupuesto; los postulantes elegibles que quedan por debajo del corte se identifican como elegibles sin cupo o presupuesto asignado.
- **Control de Acceso y Confidencialidad:** La vista de ranking corresponde al usuario con rol precargado de Coordinador de Programa para la gestión administrativa interna y permanece completamente oculta para los postulantes.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Ordenación descendente y establecimiento del corte por límite de cupo con presupuesto suficiente (Camino Feliz)**
- **Dado que** concluyó el proceso de consolidación de puntajes para todos los postulantes elegibles de un programa, el presupuesto disponible para otorgar cubre la totalidad del cupo configurado (por ejemplo, 5 cupos) y existen más de 5 candidatos elegibles,
- **Cuando** el coordinador ingresa a la vista administrativa de resultados (ranking) del programa,
- **Entonces** el sistema ordena a todos los postulantes elegibles de mayor a menor puntuación consolidada, traza visualmente la línea de corte exactamente después del quinto puesto, marca a los 5 primeros dentro del cupo financiable y clasifica a partir del sexto como elegibles sin cupo ni presupuesto asignado.

**Escenario 2: Corte anticipado por agotamiento del presupuesto disponible antes de llenar el cupo nominal (Escenario Alternativo / Restricción Presupuestaria)**
- **Dado que** un programa tiene configurado un cupo nominal de 10 becarios, pero su presupuesto disponible para otorgar (`PresupuestoTotal - PresupuestoComprometido`) solo alcanza para financiar a 6 nuevos becarios,
- **Cuando** el coordinador consulta la vista de ranking del programa tras la consolidación,
- **Entonces** el sistema ordena a los postulantes de forma descendente, ubica la línea de corte anticipadamente después del sexto postulante (donde se agota el presupuesto disponible para otorgar) y marca desde el séptimo en adelante como elegibles sin presupuesto asignado, indicando que el corte responde a disponibilidad presupuestaria.

**Escenario 3: Ranking sin disponibilidad de cupo ni presupuesto para nuevas adjudicaciones (Camino de Validación / Disponibilidad Cero)**
- **Dado que** un programa cuenta con postulantes elegibles consolidados, pero su presupuesto disponible para otorgar (tras compromisos previos) o su cupo disponible es igual a cero,
- **Cuando** el coordinador ingresa a la vista de resultados del programa,
- **Entonces** el sistema muestra la lista completa ordenada de mayor a menor puntuación con la línea de corte posicionada en cero (por encima del primer candidato), clasifica a todos los postulantes como elegibles sin presupuesto disponible y muestra un aviso indicando que no existen fondos o cupos disponibles para otorgar nuevas becas en este ciclo.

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
| **ID** | RF-09-HU-2 |
| **Título** | Aplicar límite de cupo y presupuesto en el ranking |
| **Relacionado con** | RF-09 (Consolidación y ranking de postulantes) |
| **Declaración** | **COMO** coordinador de programa,<br>**QUIERO** visualizar a todos los postulantes elegibles ordenados de mayor a menor puntuación, con un límite de corte claro,<br>**PARA** saber exactamente quiénes pueden recibir la beca respetando el cupo y el presupuesto disponible para otorgar del programa. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-09-HU-1, RF-11-HU-1, RF-12-HU-1, RF-14 (dato semilla: universidades y carreras elegibles con matrícula de referencia), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Ordenación descendente y establecimiento del corte por límite de cupo con presupuesto suficiente**<br>• Dado que concluyó el proceso de consolidación de puntajes para todos los postulantes elegibles de un programa, el presupuesto disponible para otorgar cubre la totalidad del cupo configurado (por ejemplo, 5 cupos) y existen más de 5 candidatos elegibles,<br>• Cuando el coordinador ingresa a la vista administrativa de resultados (ranking) del programa,<br>• Entonces el sistema ordena a todos los postulantes elegibles de mayor a menor puntuación consolidada, traza visualmente la línea de corte exactamente después del quinto puesto, marca a los 5 primeros dentro del cupo financiable y clasifica a partir del sexto como elegibles sin cupo ni presupuesto asignado.<br><br>**Escenario 2: Corte anticipado por agotamiento del presupuesto disponible antes de llenar el cupo nominal**<br>• Dado que un programa tiene configurado un cupo nominal de 10 becarios, pero su presupuesto disponible para otorgar (`PresupuestoTotal - PresupuestoComprometido`) solo alcanza para financiar a 6 nuevos becarios,<br>• Cuando el coordinador consulta la vista de ranking del programa tras la consolidación,<br>• Entonces el sistema ordena a los postulantes de forma descendente, ubica la línea de corte anticipadamente después del sexto postulante (donde se agota el presupuesto disponible para otorgar) y marca desde el séptimo en adelante como elegibles sin presupuesto asignado, indicando que el corte responde a disponibilidad presupuestaria.<br><br>**Escenario 3: Ranking sin disponibilidad de cupo ni presupuesto para nuevas adjudicaciones**<br>• Dado que un programa cuenta con postulantes elegibles consolidados, pero su presupuesto disponible para otorgar (tras compromisos previos) o su cupo disponible es igual a cero,<br>• Cuando el coordinador ingresa a la vista de resultados del programa,<br>• Entonces el sistema muestra la lista completa ordenada de mayor a menor puntuación con la línea de corte posicionada en cero (por encima del primer candidato), clasifica a todos los postulantes como elegibles sin presupuesto disponible y muestra un aviso indicando que no existen fondos o cupos disponibles para otorgar nuevas becas en este ciclo. |

---

# RF-35 — Trazabilidad y auditoría de decisiones

## RF-35-HU-1: Registrar automáticamente decisiones de auditoría

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-35-HU-1
- **Título:** Registrar automáticamente decisiones de auditoría
- **Relacionado con:** RF-35 (Trazabilidad y auditoría de decisiones)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** coordinador de programa, postulante o sistema (vencimiento automático),
- **QUIERO** que el sistema registre automáticamente un evento de auditoría cada vez que se ejecuta una decisión o cambio de estado relevante sobre un postulante o becario (aprobación, rechazo, otorgamiento, aceptación, rechazo de oferta o vencimiento automático),
- **PARA** mantener la trazabilidad completa de qué ocurrió, capturando el actor ejecutante (quién), la fecha y hora exacta (cuándo) y el motivo o justificación registrada (por qué).

### Reglas de Negocio y Restricciones Técnicas
- **Cobertura Obligatoria de Decisiones y Formalización:** Toda decisión que modifique el estado de una postulación o beca —aprobación, rechazo (`RF-15-HU-4`), otorgamiento (`RF-15-HU-1`), aceptación o rechazo formal de la oferta (`RF-16-HU-1`, `RF-16-HU-2`) y vencimiento automático de oferta (`RF-15-HU-3`, `RF-16-HU-3`)— debe quedar justificada y registrada automáticamente en el historial de auditoría del estudiante.
- **Atributos Mínimos del Evento de Auditoría:** Cada registro creado debe almacenar de forma vinculada al expediente del postulante o becario: la acción o transición de estado ejecutada (qué), el identificador único y rol o etiqueta del actor ejecutante (quién: `Coordinador de programa`, `Postulante` o `"Sistema (Vencimiento automático)"`), la marca temporal exacta del servidor con fecha y hora (cuándo) y la justificación textual ingresada o estándar del flujo (por qué).
- **Motivo Estándar en Flujos de Postulante y Vencimiento Automático:** Cuando el postulante acepta una oferta (`RF-16-HU-1`), el sistema registra el motivo estándar de aceptación; si rechaza la oferta (`RF-16-HU-2`) sin escribir motivo, se almacena un motivo estándar de rechazo; y ante expiración del plazo (`RF-15-HU-3` / `RF-16-HU-3`), se registra como autor `"Sistema (Vencimiento automático)"` con la justificación estándar de vencimiento.
- **Atomicidad Transaccional y Cero Decisiones Silenciosas:** La actualización del estado del postulante o becario y la creación de su evento de auditoría deben ejecutarse dentro de una misma transacción atómica; si el registro de auditoría falla, la operación principal debe revertirse para impedir cambios de estado sin respaldo.
- **Creación Acumulativa sin Sobrescritura:** Cada nueva decisión sobre un mismo expediente debe generar un registro cronológico independiente sin sobrescribir ni alterar eventos previos.
- **Control de Acceso por Origen de Evento:** El registro manual de decisiones administrativas (otorgamiento y rechazo de evaluados) corresponde al perfil precargado de Coordinador de programa; los eventos de formalización de oferta corresponden al Postulante titular de la oferta (`RF-16-HU-1`, `RF-16-HU-2`) y los cierres por expiración al actor `"Sistema (Vencimiento automático)"` (`RF-15-HU-3`, `RF-16-HU-3`).

### Criterios de Aceptación (Gherkin)
**Escenario 1: Registro automático de auditoría al confirmar una decisión sobre un postulante o becario (Camino Feliz)**
- **Dado que** el coordinador de programa se encuentra procesando un cambio de estado válido sobre un estudiante (por ejemplo, aprobando una postulación, otorgando una beca o rechazando una solicitud) con una justificación escrita,
- **Cuando** confirma la decisión y el sistema persiste el cambio de estado,
- **Entonces** el sistema crea simultáneamente y de forma automática un registro de auditoría vinculado al expediente del estudiante que contiene la acción realizada, el identificador del usuario responsable, la fecha y hora exacta del servidor y la justificación ingresada.

**Escenario 2: Reversión atómica de la decisión si falla la persistencia del evento de auditoría (Flujo de Error / Integridad Transaccional)**
- **Dado que** un coordinador confirma una decisión de cambio de estado sobre una postulación o beca con todos los datos requeridos,
- **Cuando** ocurre un fallo técnico al intentar almacenar el registro correspondiente en el módulo de auditoría,
- **Entonces** el sistema revierte por completo la transacción manteniendo intacto el estado anterior del postulante o becario y notifica un error operativo para evitar cambios de estatus sin trazabilidad.

**Escenario 3: Rechazo de registro de auditoría incompleto desde módulos integrados (Escenario de Validación)**
- **Dado que** se invoca el registro de una decisión proveniente de los flujos conectados,
- **Cuando** la petición carece del identificador del usuario decisor o de una justificación textual válida,
- **Entonces** el sistema rechaza la generación del evento de auditoría, bloquea la confirmación del cambio de estado asociado y retorna un error de validación normativa.

**Escenario 4: Registro automático de auditoría para decisiones del Postulante y vencimiento automático del Sistema (Escenario Alternativo / Integración RF-15 y RF-16)**
- **Dado que** una oferta de beca en estado "Otorgada" es aceptada o rechazada formalmente por el Postulante titular (`RF-16-HU-1`, `RF-16-HU-2`), o vence por superación de la fecha límite (`RF-15-HU-3`, `RF-16-HU-3`),
- **Cuando** el sistema ejecuta de forma atómica el cambio de estado correspondiente de la postulación y la beca,
- **Entonces** se crea simultáneamente el registro inmutable de auditoría identificando como actor al `Postulante` (con su motivo ingresado o motivo estándar) o a `"Sistema (Vencimiento automático)"` (con la justificación estándar de vencimiento), junto con la transición realizada y la fecha y hora oficial del servidor.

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
| **ID** | RF-35-HU-1 |
| **Título** | Registrar automáticamente decisiones de auditoría |
| **Relacionado con** | RF-35 (Trazabilidad y auditoría de decisiones) |
| **Declaración** | **COMO** coordinador de programa, postulante o sistema (vencimiento automático),<br>**QUIERO** que el sistema registre automáticamente un evento de auditoría cada vez que se ejecuta una decisión o cambio de estado relevante sobre un postulante o becario (aprobación, rechazo, otorgamiento, aceptación, rechazo de oferta o vencimiento automático),<br>**PARA** mantener la trazabilidad completa de qué ocurrió, capturando el actor ejecutante (quién), la fecha y hora exacta (cuándo) y el motivo o justificación registrada (por qué). |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Registro automático de auditoría al confirmar una decisión sobre un postulante o becario**<br>• Dado que el coordinador de programa se encuentra procesando un cambio de estado válido sobre un estudiante (por ejemplo, aprobando una postulación, otorgando una beca o rechazando una solicitud) con una justificación escrita,<br>• Cuando confirma la decisión y el sistema persiste el cambio de estado,<br>• Entonces el sistema crea simultáneamente y de forma automática un registro de auditoría vinculado al expediente del estudiante que contiene la acción realizada, el identificador del usuario responsable, la fecha y hora exacta del servidor y la justificación ingresada.<br><br>**Escenario 2: Reversión atómica de la decisión si falla la persistencia del evento de auditoría**<br>• Dado que un coordinador confirma una decisión de cambio de estado sobre una postulación o beca con todos los datos requeridos,<br>• Cuando ocurre un fallo técnico al intentar almacenar el registro correspondiente en el módulo de auditoría,<br>• Entonces el sistema revierte por completo la transacción manteniendo intacto el estado anterior del postulante o becario y notifica un error operativo para evitar cambios de estatus sin trazabilidad.<br><br>**Escenario 3: Rechazo de registro de auditoría incompleto desde módulos integrados**<br>• Dado que se invoca el registro de una decisión proveniente de los flujos conectados,<br>• Cuando la petición carece del identificador del usuario decisor o de una justificación textual válida,<br>• Entonces el sistema rechaza la generación del evento de auditoría, bloquea la confirmación del cambio de estado asociado y retorna un error de validación normativa.<br><br>**Escenario 4: Registro automático de auditoría para decisiones del Postulante y vencimiento automático del Sistema**<br>• Dado que una oferta de beca en estado "Otorgada" es aceptada o rechazada formalmente por el Postulante titular (`RF-16-HU-1`, `RF-16-HU-2`), o vence por superación de la fecha límite (`RF-15-HU-3`, `RF-16-HU-3`),<br>• Cuando el sistema ejecuta de forma atómica el cambio de estado correspondiente de la postulación y la beca,<br>• Entonces se crea simultáneamente el registro inmutable de auditoría identificando como actor al `Postulante` (con su motivo ingresado o motivo estándar) o a `"Sistema (Vencimiento automático)"` (con la justificación estándar de vencimiento), junto con la transición realizada y la fecha y hora oficial del servidor. |

---

## RF-35-HU-2: Visualizar historial de decisiones del caso

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-35-HU-2
- **Título:** Visualizar historial de decisiones del caso
- **Relacionado con:** RF-35 (Trazabilidad y auditoría de decisiones)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 8
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-35-HU-1 y RF-37 (dato semilla: usuarios con rol precargado)

### Declaración de la Historia
- **COMO** coordinador de programa o miembro de la Dirección de la Fundación,
- **QUIERO** visualizar el historial cronológico de decisiones tomadas sobre un postulante o becario específico en una interfaz dedicada dentro de su expediente,
- **PARA** auditar rápidamente el recorrido administrativo del estudiante y conocer con certeza el fundamento de su estado actual.

### Reglas de Negocio y Restricciones Técnicas
- **Atributos Obligatorios en Pantalla:** Cada registro desplegado en el historial debe mostrar de forma clara el tipo de decisión o cambio de estado ejecutado (aprobación, rechazo, otorgamiento, aceptación, rechazo de oferta o vencimiento automático), el actor responsable (`Coordinador de programa`, `Postulante` o `"Sistema (Vencimiento automático)"` con su identificador cuando corresponda), la fecha y hora exacta de ejecución y la justificación completa documentada.
- **Secuencia Cronológica:** Los eventos deben presentarse ordenados cronológicamente para reconstruir la trayectoria completa del caso.
- **Control de Acceso Basado en Roles y Confidencialidad:** La consulta del historial interno de decisiones está restringida exclusivamente a los perfiles precargados autorizados de gestión y supervisión (Coordinador de Programa y Dirección de la Fundación), impidiendo que postulantes, becarios o usuarios sin atribuciones accedan a deliberaciones internas.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Visualización cronológica completa del historial de decisiones de un estudiante (Camino Feliz)**
- **Dado que** un coordinador de programa o miembro de la Dirección de la Fundación consulta el expediente de un postulante o becario con decisiones previas registradas,
- **Cuando** navega a la pestaña o sección "Historial de decisiones" (Auditoría),
- **Entonces** el sistema despliega la lista cronológica de todas las decisiones tomadas sobre esa persona, mostrando claramente para cada registro el tipo de acción ejecutada, el autor responsable, la fecha y hora exacta, y la justificación registrada.

**Escenario 2: Visualización controlada cuando el postulante aún no tiene decisiones registradas (Camino Alternativo - Estado Vacío)**
- **Dado que** un coordinador de programa o miembro de la Dirección consulta el expediente de un postulante recién ingresado cuya solicitud aún no registra decisiones administrativas de cambio de estado,
- **Cuando** ingresa a la sección "Historial de decisiones",
- **Entonces** el sistema muestra la vista vacía sin errores de carga e indica mediante un mensaje informativo claro que aún no existen decisiones registradas para ese estudiante.

**Escenario 3: Bloqueo de consulta para usuarios sin rol autorizado de auditoría (Flujo de Error / Seguridad)**
- **Dado que** un usuario sin permisos de coordinación ni de Dirección (por ejemplo, un postulante o un usuario con otro rol operativo no autorizado) intenta acceder directamente a la vista o ruta del historial interno de decisiones de un caso,
- **Cuando** solicita visualizar la sección "Historial de decisiones",
- **Entonces** el sistema deniega el acceso, oculta los registros internos de auditoría y muestra un mensaje de autorización insuficiente.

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
| **ID** | RF-35-HU-2 |
| **Título** | Visualizar historial de decisiones del caso |
| **Relacionado con** | RF-35 (Trazabilidad y auditoría de decisiones) |
| **Declaración** | **COMO** coordinador de programa o miembro de la Dirección de la Fundación,<br>**QUIERO** visualizar el historial cronológico de decisiones tomadas sobre un postulante o becario específico en una interfaz dedicada dentro de su expediente,<br>**PARA** auditar rápidamente el recorrido administrativo del estudiante y conocer con certeza el fundamento de su estado actual. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 8 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-35-HU-1 y RF-37 (dato semilla: usuarios con rol precargado) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Visualización cronológica completa del historial de decisiones de un estudiante**<br>• Dado que un coordinador de programa o miembro de la Dirección de la Fundación consulta el expediente de un postulante o becario con decisiones previas registradas,<br>• Cuando navega a la pestaña o sección "Historial de decisiones" (Auditoría),<br>• Entonces el sistema despliega la lista cronológica de todas las decisiones tomadas sobre esa persona, mostrando claramente para cada registro el tipo de acción ejecutada, el autor responsable, la fecha y hora exacta, y la justificación registrada.<br><br>**Escenario 2: Visualización controlada cuando el postulante aún no tiene decisiones registradas**<br>• Dado que un coordinador de programa o miembro de la Dirección consulta el expediente de un postulante recién ingresado cuya solicitud aún no registra decisiones administrativas de cambio de estado,<br>• Cuando ingresa a la sección "Historial de decisiones",<br>• Entonces el sistema muestra la vista vacía sin errores de carga e indica mediante un mensaje informativo claro que aún no existen decisiones registradas para ese estudiante.<br><br>**Escenario 3: Bloqueo de consulta para usuarios sin rol autorizado de auditoría**<br>• Dado que un usuario sin permisos de coordinación ni de Dirección (por ejemplo, un postulante o un usuario con otro rol operativo no autorizado) intenta acceder directamente a la vista o ruta del historial interno de decisiones de un caso,<br>• Cuando solicita visualizar la sección "Historial de decisiones",<br>• Entonces el sistema deniega el acceso, oculta los registros internos de auditoría y muestra un mensaje de autorización insuficiente. |

---

## RF-35-HU-3: Bloquear edición y eliminación de registros de auditoría

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-35-HU-3
- **Título:** Bloquear edición y eliminación de registros de auditoría
- **Relacionado con:** RF-35 (Trazabilidad y auditoría de decisiones)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-35-HU-2 y RF-37 (dato semilla: usuarios con rol precargado)

### Declaración de la Historia
- **COMO** miembro de la Dirección de la Fundación,
- **QUIERO** que los registros de trazabilidad queden completamente bloqueados para su modificación o borrado por cualquier usuario del sistema,
- **PARA** garantizar la transparencia e integridad institucional del proceso y evitar que alguien altere o elimine retroactivamente el historial para ocultar una decisión mal tomada.

### Reglas de Negocio y Restricciones Técnicas
- **Prohibición Absoluta de Edición y Eliminación:** Ningún registro de auditoría puede ser editado, alterado retroactivamente ni eliminado (ni física ni lógicamente) una vez persistido, preservando de forma permanente el autor, la marca temporal, la acción y la justificación original.
- **Aplicación Universal sin Excepción de Rol:** La restricción de inmutabilidad aplica a todos los perfiles sin excepción, incluyendo al propio usuario que ejecutó la decisión original, coordinadores de programa, miembros de la Dirección y administradores técnicos del sistema.
- **Modelo de Corrección No Destructiva:** Ante un error humano en una decisión previa (por ejemplo, una rectificación en un cambio de estatus), el sistema nunca modifica el registro erróneo existente, sino que exige registrar un nuevo evento cronológico posterior con su propia justificación.
- **Doble Capa de Protección en Interfaz y Servicios:** La interfaz debe omitir cualquier control visual de edición o borrado, y la capa de servicios/persistencia debe operar bajo esquema de solo inserción (append-only), rechazando cualquier petición directa de actualización o eliminación sobre el repositorio de auditoría.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Bloqueo en los servicios de backend ante intentos de modificación retroactiva (Flujo de Error / Integridad de Datos)**
- **Dado que** existe un registro de auditoría almacenado con su autor, fecha y hora, acción y justificación originales,
- **Cuando** cualquier usuario o proceso (incluyendo al autor de la decisión o un administrador técnico) intenta enviar una petición directa de actualización para modificar alguno de los campos de dicho registro,
- **Entonces** el sistema rechaza la petición con un error de operación prohibida por política de inmutabilidad y conserva el registro original completamente intacto.

**Escenario 2: Bloqueo en los servicios de backend ante intentos de eliminación de registros (Flujo de Error / Seguridad)**
- **Dado que** existe al menos un registro de auditoría persistido en el expediente de un estudiante,
- **Cuando** un usuario (incluyendo perfiles administrativos o de Dirección) intenta ejecutar una solicitud directa de borrado sobre ese registro,
- **Entonces** el sistema deniega la operación, mantiene el registro visible y persistido en el historial y notifica que los eventos de trazabilidad no pueden ser eliminados.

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
| **ID** | RF-35-HU-3 |
| **Título** | Bloquear edición y eliminación de registros de auditoría |
| **Relacionado con** | RF-35 (Trazabilidad y auditoría de decisiones) |
| **Declaración** | **COMO** miembro de la Dirección de la Fundación,<br>**QUIERO** que los registros de trazabilidad queden completamente bloqueados para su modificación o borrado por cualquier usuario del sistema,<br>**PARA** garantizar la transparencia e integridad institucional del proceso y evitar que alguien altere o elimine retroactivamente el historial para ocultar una decisión mal tomada. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-35-HU-2 y RF-37 (dato semilla: usuarios con rol precargado) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Bloqueo en los servicios de backend ante intentos de modificación retroactiva**<br>• Dado que existe un registro de auditoría almacenado con su autor, fecha y hora, acción y justificación originales,<br>• Cuando cualquier usuario o proceso (incluyendo al autor de la decisión o un administrador técnico) intenta enviar una petición directa de actualización para modificar alguno de los campos de dicho registro,<br>• Entonces el sistema rechaza la petición con un error de operación prohibida por política de inmutabilidad y conserva el registro original completamente intacto.<br><br>**Escenario 2: Bloqueo en los servicios de backend ante intentos de eliminación de registros**<br>• Dado que existe al menos un registro de auditoría persistido en el expediente de un estudiante,<br>• Cuando un usuario (incluyendo perfiles administrativos o de Dirección) intenta ejecutar una solicitud directa de borrado sobre ese registro,<br>• Entonces el sistema deniega la operación, mantiene el registro visible y persistido en el historial y notifica que los eventos de trazabilidad no pueden ser eliminados. |

---

# RF-19 — Programación de desembolsos por becario

## RF-19-HU-1: Programar calendario mensual de desembolsos

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-19-HU-1
- **Título:** Programar calendario mensual de desembolsos
- **Relacionado con:** RF-19 (Programación de desembolsos por becario)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-11-HU-1, RF-15-HU-1, RF-16-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** administrador financiero,
- **QUIERO** programar el calendario mensual de desembolsos de un becario activo según la configuración del programa y su oferta aprobada,
- **PARA** establecer con claridad las fechas previstas y los montos de cada cuota durante el periodo actual sin exceder el beneficio otorgado.

### Reglas de Negocio y Restricciones Técnicas
- **Periodicidad Mensual Única:** El calendario de desembolsos se define exclusivamente bajo frecuencia mensual, ajustando la cantidad de cuotas y los montos según la configuración del programa y la duración establecida en la oferta.
- **Tope Estricto de la Oferta Aprobada:** La sumatoria total de las cuotas mensuales programadas para un becario en el periodo académico actual no puede superar el monto total aprobado en su carta de otorgamiento.
- **Validez de Cuotas Programadas:** Cada cuota mensual registrada debe contar con una fecha prevista válida dentro del periodo académico vigente y un monto estrictamente mayor a 0.
- **Estado Activo Obligatorio:** Únicamente puede programarse un calendario de desembolsos para una beca que se encuentre en estado "Activa"; las becas en estado "Otorgada" aún no son elegibles para programación.
- **Control de Acceso:** La programación del calendario de desembolsos corresponde exclusivamente al perfil precargado con rol de Administrador Financiero.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Programación exitosa del calendario mensual de desembolsos (Camino Feliz)**
- **Dado que** accedo con mi perfil precargado de administrador financiero y selecciono un becario cuya beca se encuentra en estado "Activa" en el periodo académico actual, con una oferta aprobada y un programa configurado (cobertura total, parcial o monto fijo mensual),
- **Cuando** defino las cuotas mensuales con fechas previstas válidas y montos mayores a 0 cuya sumatoria total no supera el monto aprobado en la oferta y presiono guardar,
- **Entonces** el sistema registra el calendario mensual de desembolsos asociado a la beca con sus cuotas en estado "Pendiente" y confirma la operación en pantalla.

**Escenario 2: Bloqueo cuando la suma de cuotas supera el monto aprobado en la oferta (Escenario de Error / Validación)**
- **Dado que** estoy programando el calendario mensual de desembolsos para un becario con beca "Activa" cuya oferta aprobada establece un monto total definido para el periodo actual,
- **Cuando** ingreso cuotas mensuales cuya sumatoria total supera el monto aprobado en dicha oferta e intento guardar el calendario,
- **Entonces** el sistema rechaza el guardado, conserva los valores ingresados en pantalla para su corrección y muestra un mensaje de error indicando que el total programado no puede superar el monto aprobado en la oferta del becario.

**Escenario 3: Bloqueo de programación sobre una beca que no está en estado Activa (Escenario Alternativo / Integridad de Estado)**
- **Dado que** una postulación seleccionada cuenta con una beca en estado "Otorgada" que todavía no ha sido aceptada formalmente por el estudiante,
- **Cuando** intento crear un calendario mensual de desembolsos para esa beca,
- **Entonces** el sistema impide la programación y muestra un aviso indicando que la beca debe encontrarse en estado "Activa" antes de programar sus desembolsos.

**Escenario 4: Rechazo por cuota con monto igual o menor a cero o fecha faltante (Escenario de Error / Integridad de Datos)**
- **Dado que** estoy completando el calendario mensual de desembolsos de un becario con beca "Activa",
- **Cuando** dejo una cuota mensual sin fecha prevista o ingreso un monto igual a 0 o negativo e intento guardar,
- **Entonces** el sistema bloquea el guardado, resalta los campos inválidos y muestra un mensaje de error indicando que todas las cuotas deben tener una fecha válida y un monto mayor a 0.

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
| **ID** | RF-19-HU-1 |
| **Título** | Programar calendario mensual de desembolsos |
| **Relacionado con** | RF-19 (Programación de desembolsos por becario) |
| **Declaración** | **COMO** administrador financiero,<br>**QUIERO** programar el calendario mensual de desembolsos de un becario activo según la configuración del programa y su oferta aprobada,<br>**PARA** establecer con claridad las fechas previstas y los montos de cada cuota durante el periodo actual sin exceder el beneficio otorgado. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-11-HU-1, RF-15-HU-1, RF-16-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Programación exitosa del calendario mensual de desembolsos**<br>• Dado que accedo con mi perfil precargado de administrador financiero y selecciono un becario cuya beca se encuentra en estado "Activa" en el periodo académico actual, con una oferta aprobada y un programa configurado (cobertura total, parcial o monto fijo mensual),<br>• Cuando defino las cuotas mensuales con fechas previstas válidas y montos mayores a 0 cuya sumatoria total no supera el monto aprobado en la oferta y presiono guardar,<br>• Entonces el sistema registra el calendario mensual de desembolsos asociado a la beca con sus cuotas en estado "Pendiente" y confirma la operación en pantalla.<br><br>**Escenario 2: Bloqueo cuando la suma de cuotas supera el monto aprobado en la oferta**<br>• Dado que estoy programando el calendario mensual de desembolsos para un becario con beca "Activa" cuya oferta aprobada establece un monto total definido para el periodo actual,<br>• Cuando ingreso cuotas mensuales cuya sumatoria total supera el monto aprobado en dicha oferta e intento guardar el calendario,<br>• Entonces el sistema rechaza el guardado, conserva los valores ingresados en pantalla para su corrección y muestra un mensaje de error indicando que el total programado no puede superar el monto aprobado en la oferta del becario.<br><br>**Escenario 3: Bloqueo de programación sobre una beca que no está en estado Activa**<br>• Dado que una postulación seleccionada cuenta con una beca en estado "Otorgada" que todavía no ha sido aceptada formalmente por el estudiante,<br>• Cuando intento crear un calendario mensual de desembolsos para esa beca,<br>• Entonces el sistema impide la programación y muestra un aviso indicando que la beca debe encontrarse en estado "Activa" antes de programar sus desembolsos.<br><br>**Escenario 4: Rechazo por cuota con monto igual o menor a cero o fecha faltante**<br>• Dado que estoy completando el calendario mensual de desembolsos de un becario con beca "Activa",<br>• Cuando dejo una cuota mensual sin fecha prevista o ingreso un monto igual a 0 o negativo e intento guardar,<br>• Entonces el sistema bloquea el guardado, resalta los campos inválidos y muestra un mensaje de error indicando que todas las cuotas deben tener una fecha válida y un monto mayor a 0. |

---

## RF-19-HU-2: Consultar calendario mensual de desembolsos

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-19-HU-2
- **Título:** Consultar calendario mensual de desembolsos
- **Relacionado con:** RF-19 (Programación de desembolsos por becario)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 8
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-19-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** becario activo o administrador financiero,
- **QUIERO** consultar el calendario mensual de desembolsos programados de una beca activa con sus fechas previstas, montos y estado actual de cada cuota,
- **PARA** conocer con claridad el cronograma de pagos del periodo actual y hacer seguimiento al cumplimiento de la oferta aprobada.

### Reglas de Negocio y Restricciones Técnicas
- **Información Mínima Desplegada:** El calendario debe mostrar las cuotas mensuales ordenadas cronológicamente para el periodo académico actual, indicando para cada una el mes o número de cuota, la fecha prevista, el monto programado y su estado actual (por ejemplo, "Pendiente", "Pagado" o "Fallido/Devuelto"), además del total programado frente al monto total aprobado en la oferta.
- **Control de Acceso y Privacidad por Rol:** El perfil precargado de Administrador Financiero puede consultar el calendario de cualquier becario con beca en estado "Activa"; el Becario únicamente puede consultar el calendario asociado a su propia beca activa, bloqueando el acceso a información financiera de terceros.
- **Alcance del Periodo Vigente:** La consulta refleja exclusivamente la programación mensual del periodo académico actual cargado como dato semilla, sin vistas de periodos históricos ni periodicidades distintas a la mensual.
- **Vista de Solo Lectura:** La consulta es estrictamente informativa y no permite modificar montos ni confirmar pagos directamente desde esta operación.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Consulta exitosa del calendario mensual de desembolsos (Camino Feliz)**
- **Dado que** accedo como becario con una beca en estado "Activa" (o como administrador financiero consultando a ese becario) y ya existe un calendario mensual programado para el periodo académico actual,
- **Cuando** ingreso a la vista de "Calendario de desembolsos" de dicha beca,
- **Entonces** el sistema despliega en orden cronológico todas las cuotas mensuales programadas con su fecha prevista, monto y estado actual, junto con el resumen del total programado frente al monto aprobado en la oferta.

**Escenario 2: Visualización controlada cuando la beca activa aún no tiene calendario programado (Escenario Alternativo / Estado Vacío)**
- **Dado que** accedo como becario o administrador financiero al expediente de una beca en estado "Activa" para la cual todavía no se ha creado un calendario mensual de desembolsos,
- **Cuando** ingreso a la sección "Calendario de desembolsos",
- **Entonces** el sistema presenta un estado vacío sin errores de carga y muestra un mensaje informativo indicando que aún no existen desembolsos programados para esta beca.

**Escenario 3: Bloqueo de acceso al calendario de otro becario o por rol no autorizado (Escenario de Error / Seguridad y Privacidad)**
- **Dado que** accedo con un perfil de becario (o con otro rol sin permisos financieros) e intento consultar mediante navegación directa el calendario de desembolsos de una beca que no me pertenece,
- **Cuando** solicito visualizar dicha vista,
- **Entonces** el sistema deniega el acceso, oculta los montos y fechas del calendario ajeno y muestra un mensaje indicando que no tengo permisos para consultar esa información.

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
| **ID** | RF-19-HU-2 |
| **Título** | Consultar calendario mensual de desembolsos |
| **Relacionado con** | RF-19 (Programación de desembolsos por becario) |
| **Declaración** | **COMO** becario activo o administrador financiero,<br>**QUIERO** consultar el calendario mensual de desembolsos programados de una beca activa con sus fechas previstas, montos y estado actual de cada cuota,<br>**PARA** conocer con claridad el cronograma de pagos del periodo actual y hacer seguimiento al cumplimiento de la oferta aprobada. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 8 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-19-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Consulta exitosa del calendario mensual de desembolsos**<br>• Dado que accedo como becario con una beca en estado "Activa" (o como administrador financiero consultando a ese becario) y ya existe un calendario mensual programado para el periodo académico actual,<br>• Cuando ingreso a la vista de "Calendario de desembolsos" de dicha beca,<br>• Entonces el sistema despliega en orden cronológico todas las cuotas mensuales programadas con su fecha prevista, monto y estado actual, junto con el resumen del total programado frente al monto aprobado en la oferta.<br><br>**Escenario 2: Visualización controlada cuando la beca activa aún no tiene calendario programado**<br>• Dado que accedo como becario o administrador financiero al expediente de una beca en estado "Activa" para la cual todavía no se ha creado un calendario mensual de desembolsos,<br>• Cuando ingreso a la sección "Calendario de desembolsos",<br>• Entonces el sistema presenta un estado vacío sin errores de carga y muestra un mensaje informativo indicando que aún no existen desembolsos programados para esta beca.<br><br>**Escenario 3: Bloqueo de acceso al calendario de otro becario o por rol no autorizado**<br>• Dado que accedo con un perfil de becario (o con otro rol sin permisos financieros) e intento consultar mediante navegación directa el calendario de desembolsos de una beca que no me pertenece,<br>• Cuando solicito visualizar dicha vista,<br>• Entonces el sistema deniega el acceso, oculta los montos y fechas del calendario ajeno y muestra un mensaje indicando que no tengo permisos para consultar esa información. |

---

## RF-19-HU-3: Modificar calendario mensual de desembolsos

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-19-HU-3
- **Título:** Modificar calendario mensual de desembolsos
- **Relacionado con:** RF-19 (Programación de desembolsos por becario)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 5
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-15-HU-1, RF-19-HU-1, RF-20-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** administrador financiero,
- **QUIERO** modificar las fechas previstas o los montos de las cuotas mensuales pendientes en un calendario de desembolsos ya programado,
- **PARA** corregir errores de planificación o ajustar el cronograma de pagos sin alterar desembolsos ya pagados ni superar el monto aprobado en la oferta.

### Reglas de Negocio y Restricciones Técnicas
- **Inmutabilidad de Cuotas Pagadas o con Incidencia Activa:** Únicamente pueden editarse las cuotas que se encuentren en estado "Pendiente"; las cuotas ya confirmadas como "Pagado" permanecen bloqueadas en modo de solo lectura para preservar la integridad financiera y la trazabilidad, y las cuotas en estado "Fallido/Devuelto" (`RF-20-HU-3`) tampoco pueden editarse directamente desde esta vista hasta ser resueltas mediante `RF-20-HU-4` (lo que las devuelve a estado "Pendiente").
- **Herencia de Validaciones de Integridad:** La sumatoria total del calendario modificado (sumando las cuotas ya pagadas más las cuotas pendientes actualizadas) no puede superar el monto total aprobado en la oferta del becario; además, cada cuota modificada debe mantener una fecha prevista válida dentro del periodo académico actual y un monto estrictamente mayor a 0.
- **Periodicidad Mensual Única:** Toda modificación debe respetar la estructura de desembolsos mensuales sin permitir cambiar a otros tipos de calendario.
- **Control de Acceso:** La modificación del calendario corresponde exclusivamente al perfil precargado con rol de Administrador Financiero.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Modificación exitosa de cuotas mensuales pendientes (Camino Feliz)**
- **Dado que** accedo con mi perfil precargado de administrador financiero al calendario mensual de un becario con beca "Activa" que cuenta con cuotas en estado "Pendiente",
- **Cuando** modifico la fecha prevista o el monto de una o más cuotas pendientes asegurando montos mayores a 0, fechas válidas dentro del periodo actual y que la suma total del calendario (pagadas y pendientes) no supere el monto aprobado en la oferta, y presiono "Guardar cambios",
- **Entonces** el sistema actualiza las cuotas modificadas en la base de datos y confirma la operación en pantalla.

**Escenario 2: Bloqueo de edición cuando el total actualizado supera la oferta aprobada (Escenario de Error / Validación)**
- **Dado que** estoy editando las cuotas en estado "Pendiente" de un calendario mensual de desembolsos ya programado,
- **Cuando** modifico el monto de una o varias cuotas haciendo que la sumatoria total del calendario (incluyendo cuotas ya pagadas si existen) supere el monto aprobado en la oferta del becario e intento guardar,
- **Entonces** el sistema rechaza el guardado, conserva en pantalla los valores ingresados para su corrección y muestra un mensaje de error indicando que el total programado no puede superar el monto aprobado en la oferta.

**Escenario 3: Protección de cuotas ya confirmadas como pagadas durante la edición (Escenario Alternativo / Integridad Financiera)**
- **Dado que** un calendario mensual de desembolsos posee al menos una cuota en estado "Pagado" y cuotas restantes en estado "Pendiente",
- **Cuando** ingreso a la vista de edición del calendario (o se intenta enviar una modificación sobre una cuota ya pagada),
- **Entonces** el sistema muestra las cuotas pagadas bloqueadas en modo de solo lectura, rechaza cualquier intento de alterar su fecha o monto y permite editar únicamente las cuotas en estado "Pendiente".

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
| **ID** | RF-19-HU-3 |
| **Título** | Modificar calendario mensual de desembolsos |
| **Relacionado con** | RF-19 (Programación de desembolsos por becario) |
| **Declaración** | **COMO** administrador financiero,<br>**QUIERO** modificar las fechas previstas o los montos de las cuotas mensuales pendientes en un calendario de desembolsos ya programado,<br>**PARA** corregir errores de planificación o ajustar el cronograma de pagos sin alterar desembolsos ya pagados ni superar el monto aprobado en la oferta. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 5 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-15-HU-1, RF-19-HU-1, RF-20-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Modificación exitosa de cuotas mensuales pendientes**<br>• Dado que accedo con mi perfil precargado de administrador financiero al calendario mensual de un becario con beca "Activa" que cuenta con cuotas en estado "Pendiente",<br>• Cuando modifico la fecha prevista o el monto de una o más cuotas pendientes asegurando montos mayores a 0, fechas válidas dentro del periodo actual y que la suma total del calendario (pagadas y pendientes) no supere el monto aprobado en la oferta, y presiono "Guardar cambios",<br>• Entonces el sistema actualiza las cuotas modificadas en la base de datos y confirma la operación en pantalla.<br><br>**Escenario 2: Bloqueo de edición cuando el total actualizado supera la oferta aprobada**<br>• Dado que estoy editando las cuotas en estado "Pendiente" de un calendario mensual de desembolsos ya programado,<br>• Cuando modifico el monto de una o varias cuotas haciendo que la sumatoria total del calendario (incluyendo cuotas ya pagadas si existen) supere el monto aprobado en la oferta del becario e intento guardar,<br>• Entonces el sistema rechaza el guardado, conserva en pantalla los valores ingresados para su corrección y muestra un mensaje de error indicando que el total programado no puede superar el monto aprobado en la oferta.<br><br>**Escenario 3: Protección de cuotas ya confirmadas como pagadas durante la edición**<br>• Dado que un calendario mensual de desembolsos posee al menos una cuota en estado "Pagado" y cuotas restantes en estado "Pendiente",<br>• Cuando ingreso a la vista de edición del calendario (o se intenta enviar una modificación sobre una cuota ya pagada),<br>• Entonces el sistema muestra las cuotas pagadas bloqueadas en modo de solo lectura, rechaza cualquier intento de alterar su fecha o monto y permite editar únicamente las cuotas en estado "Pendiente". |

---

# RF-20 — Registro y confirmación de desembolsos realizados

## RF-20-HU-1: Registrar y confirmar desembolso realizado

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-20-HU-1
- **Título:** Registrar y confirmar desembolso realizado
- **Relacionado con:** RF-20 (Registro y confirmación de desembolsos realizados)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-11-HU-1, RF-12-HU-1, RF-16-HU-1, RF-19-HU-1, RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** administrador financiero,
- **QUIERO** registrar la fecha, el monto, el método y el destinatario (becario o universidad aliada) de un desembolso ejecutado y confirmar su registro de forma segura,
- **PARA** dejar constancia confiable y auditable de cada pago efectivamente realizado sobre una beca activa.

### Reglas de Negocio y Restricciones Técnicas
- **Registro sin Procesamiento Bancario en Línea:** La plataforma registra únicamente los desembolsos ejecutados por los canales financieros externos de la Fundación; no realiza transferencias bancarias directas.
- **Campos Obligatorios y Distinción de Destinatario:** Todo registro de desembolso vinculado a una cuota pendiente de una beca en estado "Activa" debe especificar fecha efectiva de pago, monto estrictamente mayor a 0, método de pago y destinatario, distinguiendo obligatoriamente si el pago fue directo al Becario o a su Universidad aliada.
- **Confirmación Obligatoria con OTP:** Ningún desembolso puede marcarse como "Pagado" sin validar previamente un código de verificación de un solo uso (OTP) vigente emitido para esa operación; el envío del código se gestiona desacoplado mediante un puerto con su adaptador simulado.
- **Modelo Contable sin Doble Descuento al Confirmar:** Al confirmarse un desembolso en estado "Pagado", el sistema incrementa `PresupuestoDesembolsado` y actualiza exclusivamente el `Saldo pendiente por desembolsar` (`PresupuestoTotal - PresupuestoDesembolsado`), manteniendo intacto el `Presupuesto disponible para otorgar` (`PresupuestoTotal - PresupuestoComprometido`), ya que el monto fue previamente reservado al otorgar la beca (`RF-15-HU-1`, `RF-12-HU-2`).
- **Inmutabilidad Post-Confirmación:** Una vez confirmado el pago con OTP, el desembolso pasa a estado "Pagado" y sus datos base no pueden editarse ni eliminarse de forma retroactiva (nota de alcance: las validaciones de límite presupuestario y concurrencia se aíslan en RF-20-HU-2, y el manejo de desembolsos fallidos o devueltos en RF-20-HU-3 y RF-20-HU-4).
- **Control de Acceso:** El registro y confirmación de desembolsos corresponde exclusivamente al perfil precargado con rol de Administrador Financiero.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Registro y confirmación exitosa de desembolso directo al becario con OTP (Camino Feliz)**
- **Dado que** accedo con mi perfil precargado de administrador financiero a una cuota en estado "Pendiente" del calendario de una beca "Activa" en el periodo académico actual,
- **Cuando** registro la fecha efectiva, el monto válido mayor a 0, el método de pago, selecciono como destinatario al "Becario", solicito el código OTP, ingreso el código vigente recibido y confirmo la operación,
- **Entonces** el sistema valida el OTP, registra el desembolso con el destinatario identificado como pago directo al becario, cambia el estado de la cuota a "Pagado", incrementa `PresupuestoDesembolsado` (reduciendo el `Saldo pendiente por desembolsar` sin alterar el `Presupuesto disponible para otorgar`) y confirma el éxito en pantalla.

**Escenario 2: Registro y confirmación exitosa de desembolso directo a universidad aliada con OTP (Escenario Alternativo / Destinatario)**
- **Dado que** accedo como administrador financiero a una cuota en estado "Pendiente" de una beca "Activa" cuyo estudiante pertenece a una universidad aliada precargada,
- **Cuando** registro la fecha efectiva, el monto válido mayor a 0, el método de pago, selecciono como destinatario a la "Universidad aliada" correspondiente e ingreso el código OTP vigente para confirmar,
- **Entonces** el sistema valida el OTP, registra el desembolso distinguiendo explícitamente que el pago fue realizado a la universidad aliada en nombre del becario, actualiza la cuota a estado "Pagado", actualiza el `Saldo pendiente por desembolsar` (sin alterar el `Presupuesto disponible para otorgar`) y muestra la confirmación en pantalla.

**Escenario 3: Bloqueo de confirmación por código OTP inválido o expirado (Escenario de Error / Seguridad)**
- **Dado que** completé los datos válidos de un desembolso (fecha, monto, método y destinatario) y el sistema generó un código OTP para confirmar la operación,
- **Cuando** ingreso un código OTP incorrecto, ya utilizado o cuyo tiempo de vigencia expiró e intento confirmar el desembolso,
- **Entonces** el sistema rechaza la confirmación, mantiene la cuota en estado "Pendiente" sin contabilizar el desembolso como pagado, muestra un mensaje de error indicando que el código OTP es inválido o ha expirado y habilita la opción para solicitar un nuevo código.

**Escenario 4: Rechazo por campos obligatorios incompletos o monto inválido antes de emitir OTP (Escenario de Error / Validación)**
- **Dado que** me encuentro en el formulario de registro de un desembolso para una cuota pendiente,
- **Cuando** omito la fecha efectiva, el método de pago o el tipo de destinatario (becario o universidad), o ingreso un monto igual o menor a 0 e intento avanzar hacia la confirmación,
- **Entonces** el sistema bloquea el avance y el envío del código OTP, conserva los demás datos ingresados en pantalla, resalta los campos omitidos o inválidos y muestra un mensaje indicando los datos obligatorios requeridos.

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
| **ID** | RF-20-HU-1 |
| **Título** | Registrar y confirmar desembolso realizado |
| **Relacionado con** | RF-20 (Registro y confirmación de desembolsos realizados) |
| **Declaración** | **COMO** administrador financiero,<br>**QUIERO** registrar la fecha, el monto, el método y el destinatario (becario o universidad aliada) de un desembolso ejecutado y confirmar su registro de forma segura,<br>**PARA** dejar constancia confiable y auditable de cada pago efectivamente realizado sobre una beca activa. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-11-HU-1, RF-12-HU-1, RF-16-HU-1, RF-19-HU-1, RF-14 (dato semilla: universidades y carreras elegibles), RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Registro y confirmación exitosa de desembolso directo al becario con OTP**<br>• Dado que accedo con mi perfil precargado de administrador financiero a una cuota en estado "Pendiente" del calendario de una beca "Activa" en el periodo académico actual,<br>• Cuando registro la fecha efectiva, el monto válido mayor a 0, el método de pago, selecciono como destinatario al "Becario", solicito el código OTP, ingreso el código vigente recibido y confirmo la operación,<br>• Entonces el sistema valida el OTP, registra el desembolso con el destinatario identificado como pago directo al becario, cambia el estado de la cuota a "Pagado", incrementa `PresupuestoDesembolsado` (reduciendo el `Saldo pendiente por desembolsar` sin alterar el `Presupuesto disponible para otorgar`) y confirma el éxito en pantalla.<br><br>**Escenario 2: Registro y confirmación exitosa de desembolso directo a universidad aliada con OTP**<br>• Dado que accedo como administrador financiero a una cuota en estado "Pendiente" de una beca "Activa" cuyo estudiante pertenece a una universidad aliada precargada,<br>• Cuando registro la fecha efectiva, el monto válido mayor a 0, el método de pago, selecciono como destinatario a la "Universidad aliada" correspondiente e ingreso el código OTP vigente para confirmar,<br>• Entonces el sistema valida el OTP, registra el desembolso distinguiendo explícitamente que el pago fue realizado a la universidad aliada en nombre del becario, actualiza la cuota a estado "Pagado", actualiza el `Saldo pendiente por desembolsar` (sin alterar el `Presupuesto disponible para otorgar`) y muestra la confirmación en pantalla.<br><br>**Escenario 3: Bloqueo de confirmación por código OTP inválido o expirado**<br>• Dado que completé los datos válidos de un desembolso (fecha, monto, método y destinatario) y el sistema generó un código OTP para confirmar la operación,<br>• Cuando ingreso un código OTP incorrecto, ya utilizado o cuyo tiempo de vigencia expiró e intento confirmar el desembolso,<br>• Entonces el sistema rechaza la confirmación, mantiene la cuota en estado "Pendiente" sin contabilizar el desembolso como pagado, muestra un mensaje de error indicando que el código OTP es inválido o ha expirado y habilita la opción para solicitar un nuevo código.<br><br>**Escenario 4: Rechazo por campos obligatorios incompletos o monto inválido antes de emitir OTP**<br>• Dado que me encuentro en el formulario de registro de un desembolso para una cuota pendiente,<br>• Cuando omito la fecha efectiva, el método de pago o el tipo de destinatario (becario o universidad), o ingreso un monto igual o menor a 0 e intento avanzar hacia la confirmación,<br>• Entonces el sistema bloquea el avance y el envío del código OTP, conserva los demás datos ingresados en pantalla, resalta los campos omitidos o inválidos y muestra un mensaje indicando los datos obligatorios requeridos. |

---

## RF-20-HU-2: Validar límite presupuestario en desembolsos

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-20-HU-2
- **Título:** Validar límite presupuestario en desembolsos
- **Relacionado con:** RF-20 (Registro y confirmación de desembolsos realizados)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 13
- **Estimación de Esfuerzo (Fibonacci):** 5
- **Dependencias:** RF-11-HU-1, RF-12-HU-1, RF-15-HU-1, RF-19-HU-1, RF-20-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** administrador financiero,
- **QUIERO** que el sistema impida confirmar cualquier desembolso que supere el saldo pendiente por desembolsar del programa o el monto aprobado en la oferta del becario, incluso ante operaciones simultáneas, sin aplicar un doble descuento sobre el presupuesto disponible para otorgar,
- **PARA** evitar sobregiros financieros y garantizar que los fondos ejecutados respeten siempre los límites aprobados de cada programa y beca.

### Reglas de Negocio y Restricciones Técnicas
- **Modelo Contable Separado y Límite Estricto del Programa (Regla Transversal):** El programa mantiene en todo momento el invariante `PresupuestoDesembolsado <= PresupuestoComprometido <= PresupuestoTotal`. Ningún desembolso confirmado puede provocar que `PresupuestoDesembolsado` supere el `PresupuestoTotal` ni exceda el `Saldo pendiente por desembolsar` (`PresupuestoTotal - PresupuestoDesembolsado`). Confirmar un desembolso actualiza exclusivamente `PresupuestoDesembolsado` y `Saldo pendiente por desembolsar`, **sin volver a descontar** del `Presupuesto disponible para otorgar` (`PresupuestoTotal - PresupuestoComprometido`).
- **Tope Acumulado de la Oferta del Becario:** La suma del desembolso a confirmar más los montos previamente pagados al becario durante el periodo académico actual no puede superar el monto total aprobado en su oferta.
- **Consistencia bajo Concurrencia:** La verificación del `Saldo pendiente por desembolsar` del programa y el incremento de `PresupuestoDesembolsado` al confirmar un desembolso deben ejecutarse de manera atómica y consistente bajo concurrencia, evitando que dos confirmaciones simultáneas sobre el mismo programa generen un saldo negativo o datos contradictorios.
- **Integridad ante Rechazo y Control de Acceso:** Cuando se incumple cualquiera de los topes presupuestarios, el sistema rechaza la confirmación dejando intactos `PresupuestoDesembolsado`, el `Saldo pendiente por desembolsar` y el `Presupuesto disponible para otorgar`, manteniendo la cuota en estado "Pendiente", bajo el perfil precargado de Administrador Financiero.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Bloqueo de desembolso que supera el saldo pendiente por desembolsar del programa (Escenario de Error / Restricción Presupuestaria)**
- **Dado que** un programa de becas cuenta con un `Saldo pendiente por desembolsar` de $500 (`PresupuestoTotal - PresupuestoDesembolsado`) en el periodo académico actual y un becario tiene una cuota pendiente por $800,
- **Cuando** intento registrar y confirmar ese desembolso de $800,
- **Entonces** el sistema rechaza la operación, mantiene intacto el `Saldo pendiente por desembolsar` en $500 (y el `Presupuesto disponible para otorgar` sin cambios), conserva la cuota en estado "Pendiente" y muestra un mensaje de error indicando que el desembolso supera el saldo pendiente por desembolsar del programa.

**Escenario 2: Bloqueo de desembolso que supera el monto aprobado en la oferta del becario (Escenario de Error / Tope Individual)**
- **Dado que** el programa cuenta con `Saldo pendiente por desembolsar` suficiente, pero un becario cuya oferta aprobada es de $1,000 ya registra $800 en desembolsos pagados durante el periodo académico actual,
- **Cuando** intento registrar y confirmar un nuevo desembolso por $300 para ese becario,
- **Entonces** el sistema bloquea la confirmación, no modifica `PresupuestoDesembolsado` ni el `Saldo pendiente por desembolsar` ni el `Presupuesto disponible para otorgar`, mantiene la cuota en estado "Pendiente" y muestra un mensaje de error indicando que el total desembolsado superaría el monto aprobado en la oferta del becario.

**Escenario 3: Protección contra sobregiro ante confirmaciones simultáneas sobre el mismo programa (Escenario Borde / Consistencia bajo Concurrencia)**
- **Dado que** un programa de becas dispone de un `Saldo pendiente por desembolsar` de $1,000 (con su `Presupuesto disponible para otorgar` ya separado de lo comprometido) y dos administradores financieros intentan confirmar al mismo tiempo dos desembolsos válidos de $700 cada uno para distintos becarios del mismo programa,
- **Cuando** ambas solicitudes de confirmación se procesan de manera concurrente,
- **Entonces** el sistema ejecuta la validación y la actualización de `PresupuestoDesembolsado` de forma atómica permitiendo confirmar únicamente una de las operaciones (dejando el `Saldo pendiente por desembolsar` en $300 y manteniendo intacto el `Presupuesto disponible para otorgar`) y rechaza la segunda notificando saldo pendiente por desembolsar insuficiente, evitando así cualquier sobregiro.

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
| **ID** | RF-20-HU-2 |
| **Título** | Validar límite presupuestario en desembolsos |
| **Relacionado con** | RF-20 (Registro y confirmación de desembolsos realizados) |
| **Declaración** | **COMO** administrador financiero,<br>**QUIERO** que el sistema impida confirmar cualquier desembolso que supere el saldo pendiente por desembolsar del programa o el monto aprobado en la oferta del becario, incluso ante operaciones simultáneas, sin aplicar un doble descuento sobre el presupuesto disponible para otorgar,<br>**PARA** evitar sobregiros financieros y garantizar que los fondos ejecutados respeten siempre los límites aprobados de cada programa y beca. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 13 |
| **Estimación Esfuerzo (Fibonacci)** | 5 |
| **Dependencias** | RF-11-HU-1, RF-12-HU-1, RF-15-HU-1, RF-19-HU-1, RF-20-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Bloqueo de desembolso que supera el saldo pendiente por desembolsar del programa**<br>• Dado que un programa de becas cuenta con un `Saldo pendiente por desembolsar` de $500 (`PresupuestoTotal - PresupuestoDesembolsado`) en el periodo académico actual y un becario tiene una cuota pendiente por $800,<br>• Cuando intento registrar y confirmar ese desembolso de $800,<br>• Entonces el sistema rechaza la operación, mantiene intacto el `Saldo pendiente por desembolsar` en $500 (y el `Presupuesto disponible para otorgar` sin cambios), conserva la cuota en estado "Pendiente" y muestra un mensaje de error indicando que el desembolso supera el saldo pendiente por desembolsar del programa.<br><br>**Escenario 2: Bloqueo de desembolso que supera el monto aprobado en la oferta del becario**<br>• Dado que el programa cuenta con `Saldo pendiente por desembolsar` suficiente, pero un becario cuya oferta aprobada es de $1,000 ya registra $800 en desembolsos pagados durante el periodo académico actual,<br>• Cuando intento registrar y confirmar un nuevo desembolso por $300 para ese becario,<br>• Entonces el sistema bloquea la confirmación, no modifica `PresupuestoDesembolsado` ni el `Saldo pendiente por desembolsar` ni el `Presupuesto disponible para otorgar`, mantiene la cuota en estado "Pendiente" y muestra un mensaje de error indicando que el total desembolsado superaría el monto aprobado en la oferta del becario.<br><br>**Escenario 3: Protección contra sobregiro ante confirmaciones simultáneas sobre el mismo programa**<br>• Dado que un programa de becas dispone de un `Saldo pendiente por desembolsar` de $1,000 (con su `Presupuesto disponible para otorgar` ya separado de lo comprometido) y dos administradores financieros intentan confirmar al mismo tiempo dos desembolsos válidos de $700 cada uno para distintos becarios del mismo programa,<br>• Cuando ambas solicitudes de confirmación se procesan de manera concurrente,<br>• Entonces el sistema ejecuta la validación y la actualización de `PresupuestoDesembolsado` de forma atómica permitiendo confirmar únicamente una de las operaciones (dejando el `Saldo pendiente por desembolsar` en $300 y manteniendo intacto el `Presupuesto disponible para otorgar`) y rechaza la segunda notificando saldo pendiente por desembolsar insuficiente, evitando así cualquier sobregiro. |

---

## RF-20-HU-3: Marcar desembolso como fallido o devuelto

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-20-HU-3
- **Título:** Marcar desembolso como fallido o devuelto
- **Relacionado con:** RF-20 (Registro y confirmación de desembolsos realizados)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 8
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-12-HU-1, RF-19-HU-1, RF-20-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** administrador financiero,
- **QUIERO** marcar un desembolso como fallido o devuelto documentando el motivo de la incidencia,
- **PARA** evitar que transferencias no concretadas se contabilicen como pagadas ni alteren erróneamente el `Presupuesto desembolsado` ni el `Saldo pendiente por desembolsar` del programa (sin afectar el `Presupuesto disponible para otorgar`).

### Reglas de Negocio y Restricciones Técnicas
- **Exclusión del Conteo de Pagados y Restitución sin Doble Descuento:** Ningún desembolso marcado como "Fallido" o "Devuelto" puede contabilizarse en `PresupuestoDesembolsado` ni en el total pagado de la oferta del becario. Si el pago ya había sido confirmado en estado "Pagado" y luego fue devuelto por el canal bancario externo, su monto se resta de `PresupuestoDesembolsado` y se restituye automáticamente al `Saldo pendiente por desembolsar` (`PresupuestoTotal - PresupuestoDesembolsado`) y al saldo pendiente de la oferta del becario, **sin modificar el `Presupuesto disponible para otorgar`** (`PresupuestoTotal - PresupuestoComprometido`), ya que la beca continúa en estado "Activa" con sus fondos comprometidos.
- **Motivo Obligatorio e Inmutabilidad de Evidencia:** Al marcar un desembolso como "Fallido" o "Devuelto" es obligatorio registrar una descripción textual válida del motivo de la incidencia; el registro del fallo se conserva en el historial sin posibilidad de borrado.
- **Control de Acceso:** El registro (o marcado) de desembolsos fallidos o devueltos corresponde exclusivamente al perfil precargado con rol de Administrador Financiero.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Marcado de un desembolso pendiente como fallido con motivo documentado (Camino Feliz)**
- **Dado que** accedo con mi perfil precargado de administrador financiero a una cuota en estado "Pendiente" del periodo académico actual cuya transferencia bancaria externa falló al ejecutarse,
- **Cuando** selecciono marcar el desembolso como "Fallido", ingreso un motivo textual válido (por ejemplo, "Cuenta bancaria destino inactiva") y guardo la actualización,
- **Entonces** el sistema registra el desembolso en estado "Fallido/Devuelto" conservando el motivo ingresado, no lo contabiliza como pagado, mantiene intactos `PresupuestoDesembolsado`, el `Saldo pendiente por desembolsar` y el `Presupuesto disponible para otorgar`, y deja la cuota marcada como pendiente de resolución.

**Escenario 2: Marcado de un desembolso confirmado como devuelto con restitución al saldo pendiente por desembolsar (Escenario Alternativo / Devolución Bancaria)**
- **Dado que** un desembolso del periodo académico actual figuraba en estado "Pagado" contabilizado en `PresupuestoDesembolsado` (descontado del `Saldo pendiente por desembolsar`), y posteriormente la entidad bancaria notifica la devolución de la transferencia,
- **Cuando** selecciono marcar ese desembolso como "Devuelto", documento el motivo textual válido de la devolución y confirmo la actualización,
- **Entonces** el sistema cambia el estado del desembolso a "Fallido/Devuelto" conservando la evidencia del fallo, deja de contabilizarlo como pagado, restituye automáticamente su monto al `Saldo pendiente por desembolsar` del programa y al saldo pendiente de la oferta del becario, y mantiene intacto el `Presupuesto disponible para otorgar` sin alterar lo comprometido.

**Escenario 3: Bloqueo al intentar marcar como fallido o devuelto sin motivo documentado (Escenario de Error / Validación)**
- **Dado que** estoy registrando una incidencia para marcar un desembolso como "Fallido" o "Devuelto",
- **Cuando** dejo el campo de motivo vacío (o compuesto únicamente por espacios en blanco) e intento guardar,
- **Entonces** el sistema rechaza la operación, mantiene sin cambios el estado actual del desembolso, resalta el campo obligatorio y muestra un mensaje de error indicando que debe documentarse el motivo del fallo o devolución.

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
| **ID** | RF-20-HU-3 |
| **Título** | Marcar desembolso como fallido o devuelto |
| **Relacionado con** | RF-20 (Registro y confirmación de desembolsos realizados) |
| **Declaración** | **COMO** administrador financiero,<br>**QUIERO** marcar un desembolso como fallido o devuelto documentando el motivo de la incidencia,<br>**PARA** evitar que transferencias no concretadas se contabilicen como pagadas ni alteren erróneamente el `Presupuesto desembolsado` ni el `Saldo pendiente por desembolsar` del programa (sin afectar el `Presupuesto disponible para otorgar`). |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 8 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-12-HU-1, RF-19-HU-1, RF-20-HU-1, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Marcado de un desembolso pendiente como fallido con motivo documentado**<br>• Dado que accedo con mi perfil precargado de administrador financiero a una cuota en estado "Pendiente" del periodo académico actual cuya transferencia bancaria externa falló al ejecutarse,<br>• Cuando selecciono marcar el desembolso como "Fallido", ingreso un motivo textual válido (por ejemplo, "Cuenta bancaria destino inactiva") y guardo la actualización,<br>• Entonces el sistema registra el desembolso en estado "Fallido/Devuelto" conservando el motivo ingresado, no lo contabiliza como pagado, mantiene intactos `PresupuestoDesembolsado`, el `Saldo pendiente por desembolsar` y el `Presupuesto disponible para otorgar`, y deja la cuota marcada como pendiente de resolución.<br><br>**Escenario 2: Marcado de un desembolso confirmado como devuelto con restitución al saldo pendiente por desembolsar**<br>• Dado que un desembolso del periodo académico actual figuraba en estado "Pagado" contabilizado en `PresupuestoDesembolsado` (descontado del `Saldo pendiente por desembolsar`), y posteriormente la entidad bancaria notifica la devolución de la transferencia,<br>• Cuando selecciono marcar ese desembolso como "Devuelto", documento el motivo textual válido de la devolución y confirmo la actualización,<br>• Entonces el sistema cambia el estado del desembolso a "Fallido/Devuelto" conservando la evidencia del fallo, deja de contabilizarlo como pagado, restituye automáticamente su monto al `Saldo pendiente por desembolsar` del programa y al saldo pendiente de la oferta del becario, y mantiene intacto el `Presupuesto disponible para otorgar` sin alterar lo comprometido.<br><br>**Escenario 3: Bloqueo al intentar marcar como fallido o devuelto sin motivo documentado**<br>• Dado que estoy registrando una incidencia para marcar un desembolso como "Fallido" o "Devuelto",<br>• Cuando dejo el campo de motivo vacío (o compuesto únicamente por espacios en blanco) e intento guardar,<br>• Entonces el sistema rechaza la operación, mantiene sin cambios el estado actual del desembolso, resalta el campo obligatorio y muestra un mensaje de error indicando que debe documentarse el motivo del fallo o devolución. |

---

## RF-20-HU-4: Resolver desembolso fallido o devuelto

### Metadatos y Trazabilidad
- **ID de la Historia:** RF-20-HU-4
- **Título:** Resolver desembolso fallido o devuelto
- **Relacionado con:** RF-20 (Registro y confirmación de desembolsos realizados)
- **Prioridad de Negocio (MoSCoW):** Debe tener
- **Priorización de Backlog (Fibonacci):** 8
- **Estimación de Esfuerzo (Fibonacci):** 3
- **Dependencias:** RF-20-HU-3, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual)

### Declaración de la Historia
- **COMO** administrador financiero,
- **QUIERO** registrar la resolución de un desembolso marcado como fallido o devuelto para devolverlo a estado pendiente,
- **PARA** documentar cómo se subsanó la incidencia bancaria conservando la evidencia del fallo y habilitar nuevamente su confirmación definitiva.

### Reglas de Negocio y Restricciones Técnicas
- **Estado Previo Obligatorio:** Únicamente puede registrarse una resolución sobre un desembolso que se encuentre en estado "Fallido/Devuelto"; las cuotas que ya están en estado "Pagado" o en estado "Pendiente" sin incidencia activa no admiten esta operación.
- **Documentación Obligatoria y Conservación de Evidencia:** Para resolver una incidencia es obligatorio ingresar una nota textual válida que describa cómo se corrigió el problema. La resolución se registra preservando intacto el registro del fallo o devolución original, sin sobrescribirlo ni eliminarlo.
- **Habilitación sin Confirmación Automática (No Duplicar):** Registrar la resolución devuelve el desembolso a estado "Pendiente" sin contabilizarlo aún como pagado ni modificar `PresupuestoDesembolsado`, el `Saldo pendiente por desembolsar` ni el `Presupuesto disponible para otorgar`; para pasar finalmente a estado "Pagado" deberá ejecutarse posteriormente el flujo estándar de confirmación con OTP y validación presupuestaria.
- **Control de Acceso:** La resolución de desembolsos fallidos o devueltos corresponde exclusivamente al perfil precargado con rol de Administrador Financiero.

### Criterios de Aceptación (Gherkin)
**Escenario 1: Registro exitoso de la resolución de un desembolso fallido o devuelto (Camino Feliz)**
- **Dado que** accedo con mi perfil precargado de administrador financiero a un desembolso en estado "Fallido/Devuelto" del periodo académico actual cuya causa bancaria ya fue corregida por los canales externos,
- **Cuando** ingreso una nota de resolución válida detallando cómo se subsanó la incidencia (por ejemplo, "Datos bancarios actualizados y verificados con el becario") y confirmo el registro de la resolución,
- **Entonces** el sistema guarda la resolución conservando intacta la evidencia histórica del fallo previo, cambia el estado del desembolso a "Pendiente" sin contabilizarlo todavía como pagado y confirma la operación en pantalla.

**Escenario 2: Bloqueo al intentar resolver una incidencia sin documentar la resolución (Escenario de Error / Validación)**
- **Dado que** me encuentro en la vista de resolución de un desembolso en estado "Fallido/Devuelto",
- **Cuando** dejo el campo de nota de resolución vacío (o compuesto únicamente por espacios en blanco) e intento guardar,
- **Entonces** el sistema rechaza la operación, mantiene el desembolso en estado "Fallido/Devuelto" sin habilitarlo para pago, resalta el campo obligatorio y muestra un mensaje de error indicando que debe documentarse la resolución de la incidencia.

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
| **ID** | RF-20-HU-4 |
| **Título** | Resolver desembolso fallido o devuelto |
| **Relacionado con** | RF-20 (Registro y confirmación de desembolsos realizados) |
| **Declaración** | **COMO** administrador financiero,<br>**QUIERO** registrar la resolución de un desembolso marcado como fallido o devuelto para devolverlo a estado pendiente,<br>**PARA** documentar cómo se subsanó la incidencia bancaria conservando la evidencia del fallo y habilitar nuevamente su confirmación definitiva. |
| **Prioridad MoSCoW** | Debe tener |
| **Priorización Backlog (Fibonacci)** | 8 |
| **Estimación Esfuerzo (Fibonacci)** | 3 |
| **Dependencias** | RF-20-HU-3, RF-37 (dato semilla: usuarios con rol precargado) y RF-38 (dato semilla: periodo académico actual) |

| TARJETA DE HISTORIA DE USUARIO - REVERSO | |
| :--- | :--- |
| **Criterios de Aceptación (Gherkin)** | **Escenario 1: Registro exitoso de la resolución de un desembolso fallido o devuelto**<br>• Dado que accedo con mi perfil precargado de administrador financiero a un desembolso en estado "Fallido/Devuelto" del periodo académico actual cuya causa bancaria ya fue corregida por los canales externos,<br>• Cuando ingreso una nota de resolución válida detallando cómo se subsanó la incidencia (por ejemplo, "Datos bancarios actualizados y verificados con el becario") y confirmo el registro de la resolución,<br>• Entonces el sistema guarda la resolución conservando intacta la evidencia histórica del fallo previo, cambia el estado del desembolso a "Pendiente" sin contabilizarlo todavía como pagado y confirma la operación en pantalla.<br><br>**Escenario 2: Bloqueo al intentar resolver una incidencia sin documentar la resolución**<br>• Dado que me encuentro en la vista de resolución de un desembolso en estado "Fallido/Devuelto",<br>• Cuando dejo el campo de nota de resolución vacío (o compuesto únicamente por espacios en blanco) e intento guardar,<br>• Entonces el sistema rechaza la operación, mantiene el desembolso en estado "Fallido/Devuelto" sin habilitarlo para pago, resalta el campo obligatorio y muestra un mensaje de error indicando que debe documentarse la resolución de la incidencia. |
