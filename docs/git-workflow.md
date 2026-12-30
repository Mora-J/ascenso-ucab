# Flujo de Trabajo en Git — Proyecto ASCENSO (Nivel A)

## 1. Estrategia de Ramas (Base Única: `main`)

- **`main`:** Rama principal protegida de entregas estables. **PROHIBIDO** desarrollar o hacer commits directos sobre `main`. Todo cambio entra mediante Pull Request revisado y verificado.
- **Ramas de trabajo (cortas, creadas siempre desde `main`):**
  - Infraestructura, arnés y scaffolding: `chore/<descripcion-corta>`
    - Ejemplos: `chore/setup-arnes`, `chore/setup-base`
  - Requerimientos funcionales (1 rama por cambio OpenSpec / RF, implementando código + casos `CP-U-*`/`CP-I-*` de `Pruebas_ASCENSO_Nivel_A.md`): `feat/rf-XX-<descripcion-corta>`
    - Ejemplos: `feat/rf-11-programas`, `feat/rf-12-presupuesto-concurrencia`, `feat/rf-03-documentos-firebase`, `feat/rf-20-desembolsos-otp`
  - Cierre E2E tras completar los 15 RF (`CP-E2E-01` + Demo E2E manual): `test/e2e-flujo-completo`
  - Correcciones puntuales: `fix/<descripcion-corta>`
  - Documentación del arnés: `docs/<descripcion-corta>`

## 2. Convención de Commits (Conventional Commits)

Usar prefijos claros indicando el módulo o RF afectado:
- `chore(arnes): configurar AGENTS.md, OpenSpec y guias base`
- `chore(base): inicializar solucion .NET 8, Next.js y docker-compose`
- `feat(rf-11): implementar agregado ProgramaDeBeca y endpoints de programas`
- `fix(rf-12): mapear colision xmin a 409 ProblemDetails en otorgamiento`
- `test(rf-20): agregar prueba deterministica de concurrencia en desembolso`
- `docs(memory): actualizar MEMORY.md al completar RF-11`

## 3. Ciclo Obligatorio por Cambio (`OpenSpec → Código → Auditoría → PR`)

1. Crear rama corta desde `main` actualizada:
   ```powershell
   git checkout main
   git pull origin main
   git checkout -b feat/rf-XX-nombre
   ```
2. **Fase Spec (sin código de producción):** redactar `openspec/changes/<cambio>/` (`proposal.md`, `specs/`, `design.md`, `tasks.md` incluyendo los casos `CP-U-*` y `CP-I-*` de `docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md`), ejecutar `openspec validate --all --strict` y **detenerse para revisión y aprobación humana**.
3. **Fase Implementación:** implementar código + pruebas `CP-U-*`/`CP-I-*` tarea por tarea marcando `[x]` en `tasks.md`, manteniendo cambios pequeños y verificables.
4. **Verificación local obligatoria previa a todo PR (`feat/rf-XX-* → main` y `chore/setup-base → main`):**
   - `openspec validate --all --strict`
   - `dotnet build`
   - `dotnet test` *(100 % en verde contra la BD dedicada `ascenso_test`, cubriendo `CP-U-*` y `CP-I-*` aplicables al RF)*
   - `cd web && npm run lint`
   - `cd web && npm run build`
   - Verificación manual de endpoints nuevos (Swagger/HTTP) y recorrido funcional en la UI (`web/`)
   - **En la rama de cierre `test/e2e-flujo-completo` (al completar los 15 RF):** todo lo anterior con **66/66 casos** (`CP-U-01..53`, `CP-I-01..12` y `CP-E2E-01`) en verde dentro de `dotnet test` + ensayo manual completo en navegador de la Demo E2E.
5. **Actualizar `MEMORY.md`** con el estado del RF, endpoints, migraciones o cambios archivados.
6. **Auditoría independiente de PR:** abrir una sesión nueva de Antigravity y ejecutar el checklist de `prompts/auditar-pr.md` revisando `git diff main...HEAD`. Corregir todos los hallazgos antes de hacer merge.
7. **Abrir Pull Request hacia `main`** indicando el RF/HUs implementadas, evidencia de verificación y cambio OpenSpec asociado.

## 4. Higiene del Repositorio
- **Prohibido commitear:** `.env`, `.env.local`, `firebase-credentials.json`, llaves `*.pem`/`*.key`, `bin/`, `obj/`, `TestResults/`, `node_modules/`, `.next/` o logs/caché de Firebase Emulator.
- **No modificar archivos congelados de Fases 1–3** (`ERS`, `DDD`, `DAS`, `GUI`, `Pruebas_ASCENSO_Nivel_A.md` v1.0, `historias_de_usuario_consolidadas_ascenso.md`, `docs/docx/`) dentro de ramas de implementación funcional *(la promoción de `Pruebas_ASCENSO_Nivel_A.md` a v2.0 con evidencias ocurre en Fase 6)*.
