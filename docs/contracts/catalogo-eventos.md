# Catálogo de Eventos de Dominio (In-Process) — ASCENSO (Nivel A)

En el **Nivel A** (`DAS_ASCENSO_Nivel_A.md` `ADR-05` y `Modelo_Dominio_DDD_ASCENSO_Nivel_A.md` Secc. 7), **no se utiliza RabbitMQ, MassTransit ni tareas masivas en segundo plano**. Todo el sistema opera en un monolito modular `.NET 8` bajo una **regla estricta de dueño único por efecto**.

---

## 1. Regla de Dueño Único por Efecto (Prohibido Duplicar Mutaciones)

- **Mutaciones atómicas directas (sin handlers paralelos):**
  - Toda actualización presupuestaria/cupo sobre `ProgramaDeBeca` (`ComprometerRecursos`, `LiberarRecursosComprometidos`, `RegistrarDesembolsoConfirmado`, `RestituirDesembolsoDevuelto`) la ejecuta directamente el Servicio de Dominio correspondiente dentro de la transacción `IUnitOfWork`.
  - Toda creación de `RegistroAuditoria` (`RF-35-HU-1`) la ejecuta directamente el Servicio de Dominio dentro de la **misma transacción `IUnitOfWork`** que la decisión (si falla la persistencia de auditoría, ocurre rollback atómico completo).
  - El cálculo de `PuntuacionConsolidada` al completarse el 100 % de evaluaciones (`RF-09-HU-1`) ocurre directamente dentro de `Postulacion.RegistrarEvaluacion(...)`.

---

## 2. Los 2 Eventos de Dominio con Manejador Activo

Existen **únicamente dos (2)** eventos de dominio in-process con manejador activo en todo el Nivel A:

### 2.1 `PostulacionEnviadaAVerificacion`
- **Emisor:** Agregado `Postulacion` (al completar el 100 % de documentos obligatorios y transitar `Recibida → EnVerificacion` en `RF-03-HU-2`).
- **Payload mínimo:** `(PostulacionId, CicloPostulacionId, ProgramaId, PeriodoAcademicoId, PostulanteId, OcurridoEnUtc)`.
- **Manejador único activo:** Invoca `ServicioElegibilidadBasica` (`RF-04-HU-1` / `HU-2`) para evaluar universidad/carrera elegible, 100 % de documentos, promedio mínimo del ciclo y ausencia de beca `"Activa"` en el periodo. Marca `NoElegible` (con motivos detallados) o `ElegibilidadAprobada = true`.
- **Política transaccional:** **Síncrono dentro de la misma transacción `IUnitOfWork`** (antes del `CommitAsync()`).

### 2.2 `BecaOtorgada`
- **Emisor:** Agregado `Beca` (al emitirse la carta formal de otorgamiento en `RF-15-HU-1`).
- **Payload mínimo:** `(BecaId, PostulacionId, ProgramaId, CorreoDestinatario, NombreEstudiante, NombrePrograma, MontoTotalAprobadoUsd, FechaLimiteCaracas, OcurridoEnUtc)`.
- **Manejador único activo:** Invoca `IEmailNotificationPort.SendAwardNotificationAsync(...)` (`MailpitEmailAdapter` → SMTP `:1025` / Web UI `:8025`).
- **Restricción crítica:** Este manejador tiene **PROHIBIDO** crear registros en `registros_auditoria` o modificar `ProgramaDeBeca` (ambos ya fueron persistidos atómicamente por `ServicioOtorgamientoBeca`).
- **Política transaccional:** **Post-commit / no bloqueante** (despachado por `TransactionBehavior` *después* de `CommitAsync()`). Si el servidor SMTP falla, registra un `LogWarning` estructurado pero **jamás revierte** el otorgamiento ni su auditoría.

---

## 3. Eventos Meramente Informativos (Sin Manejadores Mutantes)

Los siguientes eventos pueden emitirse únicamente para trazabilidad técnica/logging si el equipo lo requiere, pero **tienen estrictamente prohibido** registrar manejadores que modifiquen presupuesto, cupos, estados o auditoría:
- `EvaluacionEnviada`
- `BecaActivada`
- `OfertaRechazadaYLiberada`
- `OfertaVencidaYLiberada`
- `DesembolsoConfirmado`
- `DesembolsoDevuelto`
