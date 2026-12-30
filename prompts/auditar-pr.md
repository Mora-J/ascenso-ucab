# Auditoría Independiente de Pull Request — ASCENSO (Nivel A)

> **Modo de uso:** Ejecutar este prompt en una **sesión nueva e independiente de Antigravity** antes de abrir o aprobar cualquier Pull Request hacia `main`.

Inspecciona todos los cambios de la rama actual frente a `main` (`git status`, `git branch --show-current` y `git diff main...HEAD`) y audita punto por punto la siguiente lista. Reporta cada hallazgo con **archivo, línea exacta, severidad (`Crítico` / `Alto` / `Medio`) y corrección concreta** antes de aprobar el merge.

---

## 1. Flujo OpenSpec y Alcance Nivel A
1. ¿Existe un cambio OpenSpec en `openspec/changes/` que cubra el código implementado (`proposal.md`, `specs/`, `design.md`, `tasks.md` referenciando los casos `CP-U-*` y `CP-I-*` de `docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md`) y pasa `openspec validate --all --strict`?
2. ¿Las specs separan claramente `400`, `401`, `403`, `404`, `409` y `422`, tienen **un escenario Gherkin por camino** (sin agrupar con `"o"`) e incluyen sección explícita de `Non-Goals`?
3. ¿Se respetan al 100 % los recortes del Nivel A (sin 2FA, sin SignalR, sin Hangfire/RabbitMQ/MassTransit, sin lista de espera, sin conflicto de interés, sin anulación manual de elegibilidad, sin visibilidad cruzada en `RF-08`, sin marca de discrepancias en `RF-09`, sin rechazo individual de docs en `RF-03`, sin aportes separados ni renovaciones, solo calendario mensual, sin CRUD de `RF-13/14/37/38` y cero estados prohibidos `Retirada`/`Renovada`/`Suspendida`/`Revocada`/`Concluida`/`Anulada`/`Cancelada`)?
4. ¿Permanecen intactos los documentos congelados de Fases 1–3 (`ERS`, `DDD`, `DAS`, `GUI`, `Pruebas_ASCENSO_Nivel_A.md` v1.0, 50 HU y `docs/docx/`)? *(Excepto al promover `Pruebas_ASCENSO_Nivel_A.md` a v2.0 en Fase 6).*

## 2. Clean Architecture, DDD y Pureza de Dominio (`.NET 8`)
5. **Pureza de `Ascenso.Domain`:** ¿Algún archivo en `src/Ascenso.Domain/` importa `Microsoft.EntityFrameworkCore`, `Npgsql`, `Microsoft.AspNetCore.*`, `MediatR`, Firebase, `MailKit` o librerías HTTP?
6. **Reloj determinista:** ¿Algún archivo en `src/Ascenso.Domain/` invoca `DateTime.UtcNow`, `DateTime.Now` o `DateTimeOffset.UtcNow` en lugar de recibir `ahoraUtc` inyectado vía `IClock`?
7. **Modelo rico e invariantes:** ¿Los agregados protegen sus invariantes con `private set` y métodos de dominio (en especial `PresupuestoDesembolsado <= PresupuestoComprometido <= PresupuestoTotal`, sin doble descuento, inmutabilidad de equidad, suma 100 % de rúbrica, `0` válido en rango, vencimiento idempotente y `RegistroAuditoria` *append-only*)?
8. **Dueño único por efecto:** ¿Se mantiene la regla de solo 2 eventos in-process (`PostulacionEnviadaAVerificacion` síncrono y `BecaOtorgada` post-commit no bloqueante) sin handlers que dupliquen auditorías o descuentos presupuestarios?

## 3. Persistencia PostgreSQL 16, Concurrencia `xmin` y Seguridad API
9. **PKs `Guid` generadas en dominio:** ¿Todas las configuraciones EF Core de raíces y entidades hijas configuran `ValueGeneratedNever()` en sus PKs `Guid`?
10. **Índices y restricciones en migraciones:** ¿Los índices funcionales `LOWER(...)`, el índice único parcial `WHERE estado = 'Activa'` y el trigger *append-only* de `registros_auditoria` están declarados mediante SQL explícito en la migración (`Up()` y `Down()`) junto con las restricciones `CHECK` del DAS?
11. **Concurrencia optimista `xmin`:** ¿Está configurado `VersionConcurrencia` con `IsRowVersion()` en `programas_beca`, `becas` y `postulaciones` (sin `SELECT ... FOR UPDATE` ni columnas manuales)?
12. **Límites de entrada y `ProblemDetails` (RFC 7807):**
    - ¿Se validan topes superiores acordes a `numeric(18,2)` (`<= 999_999_999_999.99m`) devolviendo `400` y no `500`?
    - ¿`DbUpdateConcurrencyException` y `DbUpdateException` con `PostgresException` (`SqlState == "23505"`) se mapean a `409 Conflict` (`application/problem+json`)?
    - ¿Las respuestas `500` omiten completamente mensajes crudos de PostgreSQL y *stack traces*?
13. **Confidencialidad y Puertos Externos:** ¿Los datos socioeconómicos (`RF-01`/`RF-08`) se filtran estrictamente por rol/titularidad/asignación? ¿La descarga de Firebase es mediada por backend con limpieza compensatoria ante fallo de commit? ¿El correo `RF-15` corre post-commit sin revertir el otorgamiento si falla SMTP? ¿Se invalida OTP previo al solicitar uno nuevo en `RF-20`?

## 4. Pruebas Unitarias, Integración/Concurrencia y Cierre E2E (`Pruebas_ASCENSO_Nivel_A.md`)

> **Regla unificada:** Todo PR `feat/rf-XX-*` hacia `main` debe incluir y pasar los casos **`CP-U-*`** y **`CP-I-*`** aplicables al RF según `docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md` (`PTP-ASCENSO-NA-2026-001`). Al auditar la rama final **`test/e2e-flujo-completo`**, validar adicionalmente el ítem 19 (`CP-E2E-01` y 66/66 casos en verde).

14. **Cobertura trazable `CP-U-*` y pureza de `Ascenso.Domain.Tests`:** ¿El `.csproj` de `Ascenso.Domain.Tests` referencia **únicamente** `Ascenso.Domain` (sin BD ni infraestructura), mantiene `DomainArchitectureTests` (`CP-U-01`) e implementa con `FakeClock` y *test doubles* todos los casos `CP-U-*` correspondientes a los agregados/VOs/servicios tocados en el PR?
15. **Aislamiento obligatorio en BD `ascenso_test`:** ¿`Ascenso.Integration.Tests` redirige obligatoriamente a `ascenso_test` (sufijo `_test`) y valida el nombre de la BD antes de cualquier `TRUNCATE` para que `dotnet test` jamás borre datos de desarrollo?
16. **Cobertura trazable `CP-I-*`, concurrencia determinística y robustez API:** ¿Están implementados los casos `CP-I-*` aplicables al RF? En particular: concurrencia `xmin` sincronizada con `Barrier` (`CP-I-01`..`CP-I-04`, demostrando `1` éxito + `1` `409 Conflict` sin saldos negativos), unicidad `LOWER(...)` / `23505` → `409` (`CP-I-05`), límites `numeric(18,2)` → `400` (`CP-I-06`), `500` seguro sin texto crudo SQL (`CP-I-07`), JWT/RBAC y confidencialidad (`CP-I-08`/`09`), Firebase Emulator (`CP-I-10`), rollback/trigger *append-only* `RF-35` (`CP-I-11`) y OTP + correo post-commit (`CP-I-12`)?
17. **Compuerta obligatoria del PR:** ¿Pasan al 100 % `openspec validate --all --strict`, `dotnet build`, `dotnet test` (contra `ascenso_test`), `cd web && npm run lint` y `cd web && npm run build`?
18. **Verificación manual de endpoints/UI:** ¿Se verificaron manualmente los endpoints nuevos en Swagger/HTTP (incluyendo `400`/`403`/`404`/`409`/`422`) y las pantallas afectadas en `web/`?
19. **Solo para la rama de cierre `test/e2e-flujo-completo` (`CP-E2E-01`):** ¿Existe `tests/Ascenso.Integration.Tests/E2E/FlujoCompletoNivelAE2ETests.cs` cubriendo las 6 etapas HTTP `/api/v1/*` del Nivel A (programa/saldos/convocatoria → 2 postulantes + Firebase + elegibilidad/`NoElegible` → comité/rúbrica/doble evaluación/ranking → otorgamiento/aceptación → calendario mensual/OTP/desembolso sin doble descuento → auditoría `RF-35` como Dirección) y pasan los **66/66 casos** (`CP-U-01..53`, `CP-I-01..12`, `CP-E2E-01`, densidad de fallas `0.000`) dentro de `dotnet test`?

## 5. Frontend Cliente Delgado (`web/` — Next.js)
20. ¿Se respeta `docs/analisis_y_diseno/GUI_ASCENSO_Nivel_A.md` (Azul `#1C4587`, `RoleLayout` sidebar, Tailwind CSS + `shadcn/ui`, rutas del catálogo de 14 pantallas)?
21. ¿Se evita duplicar cálculos de saldo, cupo, costo referencial, normalización `0–100` o reglas de negocio en React, consumiendo exclusivamente `/api/v1/*`?
22. ¿Los formularios y modales conservan todos los datos escritos ante `400`/`409`/`422`, y los diálogos de confirmación refrescan/cierran limpiamente ante éxito o errores de estado desactualizado (`409`/`422`)?
23. ¿Moneda USD (`$`, 2 decimales, `tabular-nums`) y fechas convertidas a `America/Caracas (UTC-4)`? ¿Pasan `cd web && npm run build` y `cd web && npm run lint` sin errores?

## 6. Git, Higiene y Trazabilidad
24. ¿La rama actual es distinta de `main` y no se incluyeron `.env`, `.env.local`, credenciales Firebase, `bin/`, `obj/`, `TestResults/`, `node_modules/`, `.next/` ni logs/caché del emulador?
25. ¿Se actualizó `MEMORY.md` con los avances del RF, endpoints, migraciones y conteo actualizado de `CP-U-*`/`CP-I-*`/`CP-E2E-01`?
