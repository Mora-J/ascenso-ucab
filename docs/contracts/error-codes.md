# Estándar de Errores HTTP (`ProblemDetails` RFC 7807) y Códigos de Negocio — ASCENSO (Nivel A)

Todas las respuestas de error (`400`, `401`, `403`, `404`, `409`, `422`, `500`) emitidas por `Ascenso.Api` deben serializarse en formato **RFC 7807 (`application/problem+json`)** mediante el middleware global `ProblemDetailsExceptionMiddleware`.

---

## 1. Contrato de Respuesta Estándar

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.21",
  "title": "Regla de negocio incumplida",
  "status": 422,
  "detail": "El presupuesto disponible para otorgar es insuficiente para cubrir el monto solicitado.",
  "instance": "/api/v1/postulaciones/3fa85f64-5717-452c-b3fc-2c963f66afa6/otorgar",
  "code": "PRESUPUESTO_INSUFICIENTE",
  "traceId": "0HNK2J8A3C1Q2:00000001"
}
```

Para **`400 Bad Request`** por validación de campos (`ValidationProblemDetails`), incluir adicionalmente el objeto `errors`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Error de validación",
  "status": 400,
  "detail": "Los datos enviados contienen errores de validación.",
  "instance": "/api/v1/programas",
  "code": "VALIDACION_ENTRADA",
  "errors": {
    "presupuestoTotal": [
      "El presupuesto total no puede superar $999,999,999,999.99."
    ]
  },
  "traceId": "0HNK2J8A3C1Q2:00000002"
}
```

---

## 2. Separación Estricta de Códigos HTTP y Mapeo de Excepciones

| HTTP | Excepción / Origen en Backend | Uso Estricto en ASCENSO Nivel A | Comportamiento Esperado en UI (`web/`) |
| :---: | :--- | :--- | :--- |
| **`400`** | `ValidationException`, `ArgumentException`, `BadHttpRequestException`, JSON malformado | **Validaciones de entrada y formato:** campos vacíos, formatos inválidos, archivo `> 5 MB` o extensión no permitida, promedios fuera de `0–20`, y **límites superiores compatibles con `numeric(18,2)`** (`<= 999_999_999_999.99m`) para evitar desbordes SQL `22003`. | Mostrar errores por campo en rojo **conservando intactos los valores escritos**. |
| **`401`** | Token JWT ausente, inválido o expirado; credenciales incorrectas en `/api/v1/auth/login` | Fallo de autenticación. | En `/login`, mostrar alerta manteniendo el correo; en rutas protegidas, limpiar sesión y redirigir a `/login`. |
| **`403`** | `ForbiddenException` / `UnauthorizedAccessException` / política RBAC fallida | Rol no autorizado, intento de leer/operar sobre postulación o beca ajena, intento de acceder a datos socioeconómicos sin permiso, o evaluador abriendo caso no asignado. | Mostrar vista/alerta controlada de acceso denegado sin exponer datos confidenciales. |
| **`404`** | `NotFoundException` | Recurso inexistente (`Programa`, `Convocatoria`, `Postulacion`, `Documento`, `Beca`, `Cuota`, etc.). | Mostrar tarjeta de recurso no encontrado con retorno seguro al listado del rol. |
| **`409`** | `ConflictException`, `DbUpdateConcurrencyException`, `DbUpdateException` con `PostgresException.SqlState == "23505"` | **Exclusivamente conflictos de unicidad y concurrencia optimista (`xmin`):** nombre de programa duplicado por periodo, ciclo duplicado en periodo, postulación duplicada en ciclo, doble beca activa en periodo (índice único parcial), mes duplicado en calendario, o colisión `xmin` en `programas_beca`/`becas`/`postulaciones`. | Mostrar `Alert` naranja persistente (`status-conflict`), conservar el formulario y ofrecer botón `"Actualizar datos"` / `"Actualizar saldos"` para recargar desde la API y cerrar/refrescar diálogos limpiamente. |
| **`422`** | `DomainRuleViolationException` | **Exclusivamente violaciones de reglas de negocio e invariantes de dominio:** saldo/cupo insuficiente, inmutabilidad de equidad, fuera de ventana temporal, edición post-apertura o post-inicio de evaluación, suma de rúbrica `!= 100 %`, `< 2` evaluadores distintos, transición de estado inválida, doble liberación, OTP inválido/expirado/reutilizado, tope individual/global excedido. | Mostrar `Alert` rojo *inline* con `detail` **sin borrar los campos del formulario**; en diálogos de acción sobre estado desactualizado, ofrecer recarga limpia desde la API. |
| **`500`** | Cualquier otra excepción no controlada (incluyendo errores inesperados de PostgreSQL) | Error interno inesperado. **PROHIBIDO exponer `PostgresException.Message`, nombres de tablas/columnas o *stack traces* en `detail`.** Registrar la excepción completa solo en logs del servidor y devolver mensaje genérico (`"Ocurrió un error inesperado al procesar la solicitud."`). | Mostrar alerta/toast con opción `"Reintentar"` sin colapsar la pantalla. |

---

## 3. Catálogo de Códigos de Negocio (`code`) — Nivel A (15 RF)

### Transversales y Seguridad
- `VALIDACION_ENTRADA` (`400`)
- `CREDENCIALES_INVALIDAS` (`401`)
- `ACCESO_DENEGADO` (`403`)
- `DATOS_SOCIOECONOMICOS_RESTRINGIDOS` (`403`)
- `RECURSO_NO_ENCONTRADO` (`404`)
- `CONCURRENCIA_CONFLICTO` (`409` — colisión `xmin`)
- `REGISTRO_DUPLICADO` (`409` — violación `23505` genérica)
- `ERROR_INTERNO` (`500`)

### Módulo `Programas` (`RF-11`, `RF-12`, `RF-02`)
- `PROGRAMA_NOMBRE_DUPLICADO` (`409`)
- `PRESUPUESTO_MENOR_A_COMPROMETIDO` (`422`)
- `CUPO_MENOR_A_OCUPADO` (`422`)
- `PROGRAMA_INMUTABLE_POR_EQUIDAD` (`422`)
- `CICLO_DUPLICADO_EN_PERIODO` (`409`)
- `VENTANA_CONVOCATORIA_INVALIDA` (`422`)
- `CUPO_PUBLICADO_EXCEDE_DISPONIBLE` (`422`)
- `CONVOCATORIA_NO_EDITABLE` (`422`)
- `CONVOCATORIA_FUERA_DE_VENTANA` (`422`)

### Módulo `Postulaciones` (`RF-01`, `RF-03`, `RF-04`)
- `POSTULACION_DUPLICADA` (`409`)
- `BECA_ACTIVA_EXISTENTE` (`409` si salta índice único parcial / `422` en validación de regla)
- `UNIVERSIDAD_NO_ALIADA` (`422`)
- `DOCUMENTO_FORMATO_O_TAMANO_INVALIDO` (`400`)
- `DOCUMENTOS_INCOMPLETOS` (`422`)
- `POSTULACION_NO_EN_RECIBIDA` (`422`)
- `ALMACENAMIENTO_DOCUMENTOS_NO_DISPONIBLE` (`502`/`503` o `500` controlado con reintento)

### Módulo `Evaluacion` (`RF-06`, `RF-07`, `RF-08`, `RF-09`)
- `ROL_NO_EVALUADOR` (`422`)
- `COMITE_VACIO_O_INSUFICIENTE` (`422`)
- `COMITE_BLOQUEADO_EVALUACION_INICIADA` (`422`)
- `DOBLE_EVALUACION_REQUERIDA` (`422`)
- `REASIGNACION_REQUERIDA_AL_REMOVER` (`422`)
- `POSTULACION_NO_ELEGIBLE` (`422`)
- `RUBRICA_SUMA_DISTINTA_A_100` (`422`)
- `RUBRICA_RANGO_INVALIDO` (`422`)
- `RUBRICA_ULTIMO_CRITERIO` (`422`)
- `RUBRICA_CONGELADA` (`422`)
- `EVALUACION_NO_ASIGNADA` (`403`)
- `EVALUACION_FUERA_DE_VENTANA` (`422`)
- `EVALUACION_INCOMPLETA_O_FUERA_DE_RANGO` (`422`)
- `EVALUACION_YA_ENVIADA` (`422`)

### Módulo `BecasYDesembolsos` (`RF-15`, `RF-16`, `RF-19`, `RF-20`) y `Auditoria` (`RF-35`)
- `PRESUPUESTO_INSUFICIENTE` (`422`)
- `CUPO_AGOTADO` (`422`)
- `JUSTIFICACION_OBLIGATORIA` (`400`/`422`)
- `TRANSICION_ESTADO_INVALIDA` (`422`)
- `OFERTA_NO_VIGENTE` (`422`)
- `OFERTA_VENCIDA` (`422`)
- `BECA_NO_ACTIVA` (`422`)
- `CALENDARIO_MES_DUPLICADO` (`409` / `422`)
- `CALENDARIO_EXCEDE_MONTO_APROBADO` (`422`)
- `CUOTA_NO_EDITABLE` (`422`)
- `OTP_INVALIDO_O_EXPIRADO` (`422`)
- `MONTO_DESEMBOLSO_INVALIDO` (`422`)
- `TOPE_INDIVIDUAL_BECA_EXCEDIDO` (`422`)
- `TOPE_GLOBAL_PROGRAMA_EXCEDIDO` (`422`)
- `AUDITORIA_INMUTABLE` (`403` / `405` — sin endpoints `PUT`/`PATCH`/`DELETE`)
