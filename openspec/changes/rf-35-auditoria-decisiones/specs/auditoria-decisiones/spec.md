# Especificación: Trazabilidad y Auditoría de Decisiones (`RF-35`)

## ADDED Requirements

### Requirement: Creación inmutable de registros de auditoría para los tres tipos de actor (`RF-35-HU-1`)

El dominio de ASCENSO SHALL proveer el agregado raíz inmutable `RegistroAuditoria` y el *Value Object* `JustificacionDecision` para registrar toda decisión relevante de cambio de estado sobre una postulación o beca dentro del alcance Nivel A (`Otorgamiento`, `RechazoNoSeleccion`, `AceptacionOferta`, `RechazoOferta`, `VencimientoAutomatico`). Cada registro SHALL capturar `PostulacionId`, `BecaId` opcional, `EstudianteId`, `PeriodoAcademicoId`, `TipoDecision`, `EstadoAnterior`, `EstadoNuevo`, `ActorId` (obligatorio para actores humanos y nulo para el sistema automático), `ActorTipo`, `ActorEtiqueta`, `FechaHoraUtc` (recibida por parámetro desde `IClock`, nunca desde el reloj del sistema en el dominio) y `Justificacion` no vacía.

#### Scenario: Creación válida de auditoría para decisión del Coordinador de programa
- **GIVEN** un `PostulacionId`, `BecaId`, `EstudianteId`, `PeriodoAcademicoId` y `ActorId` válidos no vacíos, `TipoDecision = Otorgamiento`, `EstadoAnterior = "EnEvaluacion"`, `EstadoNuevo = "Otorgada"`, `ActorTipo = CoordinadorDePrograma`, `ActorEtiqueta = "Ana Gómez (Coordinador de Programa)"`, una fecha `fechaHoraUtc` provista por `IClock` y una `JustificacionDecision` no vacía
- **WHEN** se invoca `RegistroAuditoria.Crear(...)`
- **THEN** el dominio crea una instancia inmutable de `RegistroAuditoria` con `Id` único no vacío, `FechaHoraUtc` normalizada a UTC, `Justificacion` recortada (*trimmed*) y todos los atributos preservados intactos

#### Scenario: Creación válida de auditoría para decisión del Postulante con justificación estándar
- **GIVEN** un `PostulacionId`, `BecaId`, `EstudianteId`, `PeriodoAcademicoId` y `ActorId` del postulante válidos no vacíos, `TipoDecision = AceptacionOferta`, `EstadoAnterior = "Otorgada"`, `EstadoNuevo = "Activa"`, `ActorTipo = Postulante`, `ActorEtiqueta = "Carlos Pérez (Postulante)"`, una fecha `fechaHoraUtc` y `JustificacionDecision.AceptacionEstandar`
- **WHEN** se invoca `RegistroAuditoria.Crear(...)`
- **THEN** el dominio crea la instancia inmutable de `RegistroAuditoria` vinculando el `ActorId` del postulante y el texto estándar de aceptación

#### Scenario: Creación válida de auditoría para vencimiento automático del Sistema
- **GIVEN** un `PostulacionId`, `BecaId`, `EstudianteId` y `PeriodoAcademicoId` válidos, `TipoDecision = VencimientoAutomatico`, `EstadoAnterior = "Otorgada"`, `EstadoNuevo = "Rechazada"`, `ActorId = null`, `ActorTipo = SistemaVencimientoAutomatico`, `ActorEtiqueta = "Sistema (Vencimiento automático)"`, una fecha `fechaHoraUtc` y `JustificacionDecision.VencimientoAutomaticoEstandar`
- **WHEN** se invoca `RegistroAuditoria.Crear(...)`
- **THEN** el dominio crea la instancia inmutable de `RegistroAuditoria` con `ActorId` nulo, `ActorTipo = SistemaVencimientoAutomatico` y la justificación estándar de vencimiento

#### Scenario: Rechazo por justificación vacía o solo espacios en blanco
- **GIVEN** un texto de justificación compuesto únicamente por espacios en blanco `"   "`
- **WHEN** se invoca `JustificacionDecision.Crear("   ")`
- **THEN** el dominio lanza `DomainRuleViolationException` (subclase de `DomainException`) con código `JUSTIFICACION_OBLIGATORIA`

#### Scenario: Rechazo por PostulacionId vacío al crear RegistroAuditoria
- **GIVEN** un `PostulacionId = Guid.Empty` junto con el resto de parámetros válidos
- **WHEN** se invoca `RegistroAuditoria.Crear(...)`
- **THEN** el dominio lanza `DomainRuleViolationException` impidiendo construir un registro huérfano

#### Scenario: Rechazo por ActorEtiqueta compuesta solo por espacios en blanco al crear RegistroAuditoria
- **GIVEN** una `ActorEtiqueta` compuesta únicamente por espacios en blanco `"   "` junto con el resto de parámetros válidos
- **WHEN** se invoca `RegistroAuditoria.Crear(...)`
- **THEN** el dominio lanza `DomainRuleViolationException` impidiendo registrar una decisión sin autoría identificable

#### Scenario: Rechazo por ActorId faltante cuando el actor es humano
- **GIVEN** `ActorTipo = CoordinadorDePrograma` con `ActorId = null` y el resto de parámetros válidos
- **WHEN** se invoca `RegistroAuditoria.Crear(...)`
- **THEN** el dominio lanza `DomainRuleViolationException` exigiendo el identificador único del usuario responsable

#### Scenario: Rechazo por ActorId presente cuando el actor es SistemaVencimientoAutomatico
- **GIVEN** `ActorTipo = SistemaVencimientoAutomatico` con un `ActorId` no nulo y el resto de parámetros válidos
- **WHEN** se invoca `RegistroAuditoria.Crear(...)`
- **THEN** el dominio lanza `DomainRuleViolationException` exigiendo que los eventos automáticos del sistema no se atribuyan a un usuario humano

#### Scenario: Rechazo por fechaHoraUtc no inicializada
- **GIVEN** `fechaHoraUtc = default(DateTimeOffset)` y el resto de parámetros válidos
- **WHEN** se invoca `RegistroAuditoria.Crear(...)`
- **THEN** el dominio lanza `DomainRuleViolationException` exigiendo una marca temporal válida provista por `IClock`

---

### Requirement: Integridad transaccional y persistencia acumulativa (`RF-35-HU-1`)

El almacenamiento de cada `RegistroAuditoria` SHALL ejecutarse de manera acumulativa (sin sobrescribir eventos previos de la misma postulación) y dentro de la misma transacción atómica `IUnitOfWork` que la operación principal que originó la decisión. Si falla la persistencia del registro de auditoría, la transacción completa SHALL revertirse sin dejar cambios parciales en PostgreSQL.

#### Scenario: Creación acumulativa de múltiples decisiones sobre la misma postulación
- **GIVEN** una postulación que ya posee un registro persistido de `Otorgamiento` en `t1`
- **WHEN** se persiste posteriormente un segundo registro `AceptacionOferta` en `t2 > t1` para el mismo `postulacion_id`
- **THEN** ambos registros coexisten en `registros_auditoria` sin sobrescribir ni alterar el evento original

#### Scenario: Reversión atómica cuando falla la persistencia del registro de auditoría
- **GIVEN** una operación transaccional en PostgreSQL ejecutada bajo `IUnitOfWork` / `TransactionBehavior` que realiza un cambio de estado previo y luego intenta persistir un `RegistroAuditoria`
- **WHEN** ocurre un fallo técnico o de persistencia al insertar en `registros_auditoria`
- **THEN** `IUnitOfWork` revierte la transacción completa en PostgreSQL dejando intacto el estado anterior y cero registros parciales persistidos

---

### Requirement: Consulta cronológica restringida del historial de decisiones (`RF-35-HU-2`)

El backend SHALL exponer exclusivamente el endpoint `GET /api/v1/postulaciones/{id}/auditoria` protegido con JWT Bearer y control de acceso basado en roles (`CoordinadorDePrograma` y `DireccionFundacion`). El endpoint SHALL retornar los eventos de auditoría de esa postulación ordenados cronológicamente de forma ascendente por `fechaHoraUtc` (y desempate determinista por `id`), devolviendo una lista vacía sin error cuando aún no existan decisiones registradas.

#### Scenario: Consulta cronológica exitosa como Dirección de la Fundación
- **GIVEN** un usuario autenticado con JWT de rol `DireccionFundacion` y una postulación con dos eventos persistidos en `t1` (`Otorgamiento`) y `t2 > t1` (`AceptacionOferta`)
- **WHEN** envía `GET /api/v1/postulaciones/{id}/auditoria`
- **THEN** el API responde `200 OK` con `inmutable = true` y los dos registros ordenados cronológicamente `[t1, t2]`, incluyendo tipo de decisión, transición de estado, actor, `fechaHoraUtc` y justificación completa

#### Scenario: Consulta cronológica exitosa como Coordinador de Programa
- **GIVEN** un usuario autenticado con JWT de rol `CoordinadorDePrograma` y una postulación con al menos un evento persistido
- **WHEN** envía `GET /api/v1/postulaciones/{id}/auditoria`
- **THEN** el API responde `200 OK` con la lista cronológica de registros de auditoría del caso

#### Scenario: Consulta de postulación sin decisiones registradas retorna estado vacío controlado
- **GIVEN** un usuario autenticado con rol `DireccionFundacion` y un `postulacionId` UUID válido que aún no tiene eventos en `registros_auditoria`
- **WHEN** envía `GET /api/v1/postulaciones/{id}/auditoria`
- **THEN** el API responde `200 OK` con `postulacionId`, `inmutable = true` y `registros = []`

#### Scenario: Rechazo con 401 Unauthorized al consultar auditoría sin token JWT
- **GIVEN** una solicitud sin cabecera `Authorization: Bearer`
- **WHEN** envía `GET /api/v1/postulaciones/{id}/auditoria`
- **THEN** el API responde `401 Unauthorized` en formato `application/problem+json` con `code = "CREDENCIALES_INVALIDAS"`

#### Scenario: Rechazo con 403 Forbidden al consultar auditoría como Postulante
- **GIVEN** un usuario autenticado con JWT de rol `Postulante`
- **WHEN** envía `GET /api/v1/postulaciones/{id}/auditoria`
- **THEN** el API responde `403 Forbidden` en formato `application/problem+json` con `code = "ACCESO_DENEGADO"` y no expone ningún registro de auditoría

#### Scenario: Rechazo con 403 Forbidden al consultar auditoría como Evaluador
- **GIVEN** un usuario autenticado con JWT de rol `Evaluador`
- **WHEN** envía `GET /api/v1/postulaciones/{id}/auditoria`
- **THEN** el API responde `403 Forbidden` en formato `application/problem+json` con `code = "ACCESO_DENEGADO"`

#### Scenario: Rechazo con 403 Forbidden al consultar auditoría como Administrador Financiero
- **GIVEN** un usuario autenticado con JWT de rol `AdministradorFinanciero`
- **WHEN** envía `GET /api/v1/postulaciones/{id}/auditoria`
- **THEN** el API responde `403 Forbidden` en formato `application/problem+json` con `code = "ACCESO_DENEGADO"`

#### Scenario: Rechazo con 400 Bad Request al consultar auditoría con UUID malformado
- **GIVEN** un usuario autenticado con rol `DireccionFundacion`
- **WHEN** envía `GET /api/v1/postulaciones/no-es-un-uuid/auditoria`
- **THEN** el API responde `400 Bad Request` en formato `application/problem+json` (`ValidationProblemDetails`) con `code = "VALIDACION_ENTRADA"`

#### Scenario: Rechazo con 400 Bad Request al consultar auditoría con Guid vacío
- **GIVEN** un usuario autenticado con rol `CoordinadorDePrograma`
- **WHEN** envía `GET /api/v1/postulaciones/00000000-0000-0000-0000-000000000000/auditoria`
- **THEN** el API responde `400 Bad Request` en formato `application/problem+json` (`ValidationProblemDetails`) con `code = "VALIDACION_ENTRADA"`

---

### Requirement: Protección inmutable append-only en dominio, repositorio, API y PostgreSQL (`RF-35-HU-3`)

Los registros de auditoría SHALL ser estrictamente inmutables para todos los roles sin excepción en cuatro capas simultáneas: (1) el agregado `RegistroAuditoria` no expone propiedades con `set` público ni métodos mutadores; (2) `IRegistroAuditoriaRepository` no expone métodos de actualización ni borrado; (3) el API REST no expone rutas `POST`, `PUT`, `PATCH` ni `DELETE` sobre auditoría; y (4) PostgreSQL impone un trigger `BEFORE UPDATE OR DELETE ON registros_auditoria FOR EACH ROW` que aborta cualquier intento de alteración o eliminación lanzando `SQLSTATE P0001`, sin bloquear `TRUNCATE` para preservar el aislamiento de pruebas en `ascenso_test`.

#### Scenario: Garantía estructural de inmutabilidad en dominio y repositorio
- **GIVEN** los tipos compilados `RegistroAuditoria` e `IRegistroAuditoriaRepository` en `Ascenso.Domain`
- **WHEN** se inspeccionan mediante reflexión sus propiedades públicas y firmas de métodos
- **THEN** `RegistroAuditoria` no expone ninguna propiedad con `set` público ni métodos mutadores de estado, e `IRegistroAuditoriaRepository` no declara ningún método `Update`, `Delete` o `Remove`

#### Scenario: Bloqueo en PostgreSQL ante UPDATE directo sobre registros_auditoria
- **GIVEN** un registro persistido en la tabla `registros_auditoria` de PostgreSQL
- **WHEN** se ejecuta una sentencia SQL directa `UPDATE registros_auditoria SET justificacion = 'Alterado' WHERE id = @id`
- **THEN** el trigger *append-only* aborta la operación lanzando `PostgresException` con `SqlState = "P0001"` y la fila original permanece intacta

#### Scenario: Bloqueo en PostgreSQL ante DELETE directo sobre registros_auditoria
- **GIVEN** un registro persistido en la tabla `registros_auditoria` de PostgreSQL
- **WHEN** se ejecuta una sentencia SQL directa `DELETE FROM registros_auditoria WHERE id = @id`
- **THEN** el trigger *append-only* aborta la operación lanzando `PostgresException` con `SqlState = "P0001"` y la fila original continúa persistida

#### Scenario: Compatibilidad del trigger append-only con el reset TRUNCATE en ascenso_test
- **GIVEN** registros existentes en `registros_auditoria` dentro de la base de datos dedicada `ascenso_test`
- **WHEN** `AscensoApiFactory.ResetDatabaseAsync()` ejecuta `TRUNCATE TABLE ... RESTART IDENTITY CASCADE`
- **THEN** la limpieza de pruebas completa sin error y recarga los datos semilla deterministas

#### Scenario: Rechazo HTTP ante intento de modificación PUT sobre auditoría
- **GIVEN** un usuario autenticado con rol `DireccionFundacion`
- **WHEN** envía una petición `PUT /api/v1/postulaciones/{id}/auditoria`
- **THEN** el API rechaza la operación con `405 Method Not Allowed` sin modificar ningún registro

#### Scenario: Rechazo HTTP ante intento de eliminación DELETE sobre auditoría
- **GIVEN** un usuario autenticado con rol `DireccionFundacion`
- **WHEN** envía una petición `DELETE /api/v1/postulaciones/{id}/auditoria`
- **THEN** el API rechaza la operación con `405 Method Not Allowed` manteniendo intactos todos los registros

#### Scenario: Rechazo HTTP ante intento de modificación parcial PATCH sobre auditoría
- **GIVEN** un usuario autenticado con rol `CoordinadorDePrograma`
- **WHEN** envía una petición `PATCH /api/v1/postulaciones/{id}/auditoria`
- **THEN** el API rechaza la operación con `405 Method Not Allowed` manteniendo intactos todos los registros

---

### Requirement: Interfaz solo lectura `P-14` y componente reutilizable `AuditTimeline` (`RF-35-HU-2`, `RF-35-HU-3`)

La aplicación web `web/` SHALL proveer el componente desacoplado `AuditTimeline` (reutilizable en `P-07` y `P-14`) y la pantalla `P-14` (`/direccion/auditoria`) dentro de `RoleLayout` para el rol `DireccionFundacion`. La vista SHALL permitir consultar por `postulacionId` (UUID), mostrar estado de carga (*skeleton*), estado vacío controlado cuando no existan eventos, alertas legibles ante `400`/`403`/`500` conservando el valor ingresado, marcas temporales convertidas a `America/Caracas (UTC-4)`, el distintivo `"Registro Append-Only — Solo Lectura"` y cero controles visuales de edición, creación o eliminación.

#### Scenario: Renderizado cronológico en P-14 con eventos de auditoría
- **GIVEN** un usuario autenticado con rol `DireccionFundacion` en `/direccion/auditoria`
- **WHEN** ingresa un `postulacionId` UUID válido cuyos eventos son retornados por `GET /api/v1/postulaciones/{id}/auditoria`
- **THEN** `AuditTimeline` despliega cada evento en orden cronológico con tipo de decisión, transición `estadoAnterior -> estadoNuevo`, actor y etiqueta, fecha/hora formateada en `America/Caracas (UTC-4)` y justificación completa, sin ningún botón o menú de edición o borrado

#### Scenario: Estado vacío controlado en P-14 para postulación sin decisiones
- **GIVEN** un usuario autenticado con rol `DireccionFundacion` en `/direccion/auditoria`
- **WHEN** consulta un `postulacionId` UUID válido cuya respuesta contiene `registros = []`
- **THEN** `AuditTimeline` muestra el mensaje informativo `"Aún no existen decisiones registradas para este estudiante."` sin errores de carga

#### Scenario: Retención del campo de búsqueda ante UUID inválido en P-14
- **GIVEN** un usuario autenticado con rol `DireccionFundacion` en `/direccion/auditoria`
- **WHEN** escribe un texto que no corresponde a un UUID válido y presiona buscar
- **THEN** la interfaz muestra una alerta clara de validación de formato UUID y conserva intacto el texto ingresado para su corrección sin realizar llamadas innecesarias al servidor

#### Scenario: Bloqueo de navegación en P-14 para el rol Postulante
- **GIVEN** un usuario autenticado con rol `Postulante`
- **WHEN** intenta abrir directamente la ruta `/direccion/auditoria`
- **THEN** `RoleLayout` bloquea la vista mostrando el estado controlado de `"Acceso denegado"` con retorno seguro a su espacio de rol

#### Scenario: Bloqueo de navegación en P-14 para el rol Evaluador
- **GIVEN** un usuario autenticado con rol `Evaluador`
- **WHEN** intenta abrir directamente la ruta `/direccion/auditoria`
- **THEN** `RoleLayout` bloquea la vista mostrando el estado controlado de `"Acceso denegado"` con retorno seguro a su espacio de rol

#### Scenario: Bloqueo de navegación en P-14 para el rol AdministradorFinanciero
- **GIVEN** un usuario autenticado con rol `AdministradorFinanciero`
- **WHEN** intenta abrir directamente la ruta `/direccion/auditoria`
- **THEN** `RoleLayout` bloquea la vista mostrando el estado controlado de `"Acceso denegado"` con retorno seguro a su espacio de rol

#### Scenario: Bloqueo de navegación en P-14 para el rol CoordinadorDePrograma
- **GIVEN** un usuario autenticado con rol `CoordinadorDePrograma`
- **WHEN** intenta abrir directamente la ruta `/direccion/auditoria`
- **THEN** `RoleLayout` bloquea la vista mostrando el estado controlado de `"Acceso denegado"` con retorno seguro a su espacio de rol
