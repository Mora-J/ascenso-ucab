# ASCENSO — Plataforma de Becas y Ayudas Estudiantiles (Nivel A)

Proyecto semestral de la asignatura **Desarrollo de Software** — Escuela de Ingeniería Informática, **Universidad Católica Andrés Bello (UCAB)** *(Prof. Bismarck Ponce)*.

- **Integrantes:** Jesús Mora y Ramsés González
- **Alcance Oficial:** **Nivel A** (Equipos de 2 personas — **15 Requerimientos Funcionales / 50 Historias de Usuario / 186 pts Fibonacci**)
- **Marco de Trabajo:** Cascada Iterativa con Reducción de Riesgos (`01/12/2026 → 07/01/2027`)
- **Stack Tecnológico:**
  - **Backend / Dominio / Pruebas:** C# / `.NET 8 LTS` (Arquitectura Clean / Hexagonal + DDD + MediatR AOP) + `EF Core 8 (Npgsql)` + `xUnit`
  - **Frontend:** React 18+ / Next.js (App Router + TypeScript)
  - **Base de Datos e Infraestructura Local:** PostgreSQL 16 (`xmin` Optimistic Concurrency), Firebase Storage Emulator, Mailpit (`SMTP :1025` / Web UI `:8025`)
  - **Desarrollo Asistido por IA:** Spec-Driven Development con **OpenSpec** + Kit de IA del repositorio

---

## Estructura del Repositorio

```text
ascenso-ucab/
├── AGENTS.md                                  # Arnés maestro de reglas y flujo OpenSpec para Antigravity
├── MEMORY.md                                  # Estado vivo del proyecto (avance por bloque/RF y siguiente paso)
├── README.md                                  # Este archivo
├── ROADMAP_ASCENSO_Nivel_A.md                 # Tablero maestro de seguimiento (Fases 1–6)
├── openspec/                                  # Configuración OpenSpec (config.yaml, project.md, specs/, changes/)
├── prompts/                                   # Prompts reutilizables (auditar-pr.md para auditoría independiente)
└── docs/
    ├── git-workflow.md                        # Flujo de ramas sobre main, commits y PRs
    ├── architecture/                          # Convenciones Clean/Hexagonal, PostgreSQL xmin, BD *_test y web/
    ├── contracts/                             # Estándar ProblemDetails RFC 7807 y eventos in-process Nivel A
    ├── contexto/                              # PRD, Acuerdo Nivel A y Contexto Maestro histórico
    ├── analisis_y_diseno/                     # Fuentes Markdown oficiales: ERS, DDD, DAS, GUI y Plan de Pruebas (Nivel A)
    ├── historias_usuario/                     # Fuentes Markdown de las 50 HU (consolidadas y por módulo)
    ├── docx/                                  # Carpeta exclusiva con todos los entregables formales .docx
    └── plantillas/                            # Plantillas ERS/DAS y guía interna de HU del equipo
```

*(En la rama siguiente `chore/setup-base` se incorporarán en la raíz `src/`, `tests/`, `web/`, `docker-compose.yml` y `.env.example`.)*

---

## Entregables Documentales Congelados (Fases 1–3) y Arnés de IA

| Fase | Artefacto | Fuente Markdown (Git / OpenSpec) | Entregable Word (`.docx`) |
| :--- | :--- | :--- | :--- |
| **Arnés IA** | Reglas Maestras, Estado Vivo y Auditoría PR | [AGENTS.md](AGENTS.md) • [MEMORY.md](MEMORY.md) • [auditar-pr.md](prompts/auditar-pr.md) | — |
| **Arnés IA** | Guías Técnicas, Git, Contratos y OpenSpec | [git-workflow.md](docs/git-workflow.md) • [hexagonal-conventions.md](docs/architecture/hexagonal-conventions.md) • [error-codes.md](docs/contracts/error-codes.md) • [catalogo-eventos.md](docs/contracts/catalogo-eventos.md) • [openspec/project.md](openspec/project.md) | — |
| **Seguimiento** | Roadmap Maestro (Fases 1–6) | [ROADMAP_ASCENSO_Nivel_A.md](ROADMAP_ASCENSO_Nivel_A.md) | — |
| **Contexto** | Contexto Maestro para Agente IA *(histórico)* | [contexto_del_proyecto_ascenso_para_agente_ia.md](docs/contexto/contexto_del_proyecto_ascenso_para_agente_ia.md) | [PRD](docs/contexto/PRD_ASCENSO_UCAB_DesarrolloSoftware.docx) • [Alcance Nivel A](docs/contexto/ASCENSO_Alcance_Minimo_Equipos_Reducidos_UCAB.docx) |
| **Análisis (HU)** | Catálogo Consolidado — **50 HU (Anexo A)** | [historias_de_usuario_consolidadas_ascenso.md](docs/historias_usuario/historias_de_usuario_consolidadas_ascenso.md) | [historias_de_usuario_consolidadas_ascenso.docx](docs/docx/historias_de_usuario_consolidadas_ascenso.docx) |
| **Análisis (HU)** | Módulo Parte 1 (26 HU — `RF-11/12/02/01/03/04/15/16`) | [historias_de_usuario_ascenso.md](docs/historias_usuario/historias_de_usuario_ascenso.md) | [historias_de_usuario_ascenso.docx](docs/docx/historias_de_usuario_ascenso.docx) |
| **Análisis (HU)** | Módulo Parte 2 (24 HU — `RF-06/07/08/09/19/20/35`) | [historias_de_usuario_ramses.md](docs/historias_usuario/historias_de_usuario_ramses.md) | [historias_de_usuario_ramses.docx](docs/docx/historias_de_usuario_ramses.docx) |
| **Análisis (ERS)** | **ERS v1.0** (ISO/IEC 25010:2023, 20 RNF, 50 HU) | [ERS_ASCENSO_Nivel_A.md](docs/analisis_y_diseno/ERS_ASCENSO_Nivel_A.md) | [ERS_ASCENSO_Nivel_A.docx](docs/docx/ERS_ASCENSO_Nivel_A.docx) |
| **Diseño (DDD)** | **Modelo de Dominio (DDD) v1.0** (8 agregados, 13 VO, 5 servicios) | [Modelo_Dominio_DDD_ASCENSO_Nivel_A.md](docs/analisis_y_diseno/Modelo_Dominio_DDD_ASCENSO_Nivel_A.md) | [Modelo_Dominio_DDD_ASCENSO_Nivel_A.docx](docs/docx/Modelo_Dominio_DDD_ASCENSO_Nivel_A.docx) |
| **Diseño (DAS)** | **DAS v1.0** (C4, Puertos/Adaptadores, DER `xmin`, API REST, Next.js) | [DAS_ASCENSO_Nivel_A.md](docs/analisis_y_diseno/DAS_ASCENSO_Nivel_A.md) | [DAS_ASCENSO_Nivel_A.docx](docs/docx/DAS_ASCENSO_Nivel_A.docx) |
| **Diseño (GUI)** | **GUI v1.0** (Azul `#1C4587`, `RoleLayout`, `shadcn/ui`, 14 pantallas) | [GUI_ASCENSO_Nivel_A.md](docs/analisis_y_diseno/GUI_ASCENSO_Nivel_A.md) | [GUI_ASCENSO_Nivel_A_v1.0.docx](docs/docx/GUI_ASCENSO_Nivel_A_v1.0.docx) |
| **Calidad (Pruebas)** | **Plan y Especificación de Pruebas v1.0** (`PTP-ASCENSO-NA-2026-001`: 53 `CP-U-*`, 12 `CP-I-*`, 1 `CP-E2E-01`) | [Pruebas_ASCENSO_Nivel_A.md](docs/analisis_y_diseno/Pruebas_ASCENSO_Nivel_A.md) | — *(v2.0 con evidencias en Fase 6)* |

---

## Estado Actual y Próximo Paso

- [x] **Fase 1:** Análisis del PRD y Acuerdo Nivel A *(pendiente solo confirmación administrativa formal ante el profesor)*.
- [x] **Fase 2:** 50 Historias de Usuario auditadas (0 ciclos, 0 macros) + **ERS v1.0**.
- [x] **Fase 3:** **Modelo de Dominio (DDD) v1.0** + **DAS v1.0** + **GUI v1.0** + **Plan de Pruebas v1.0 (66 casos)**.
- [x] **Fase 4.0 (`chore/setup-arnes`):** **Arnés de IA** (`AGENTS.md`, `MEMORY.md`, guías, contratos, `openspec/` y `prompts/auditar-pr.md`).
- [ ] **Fase 4.1 (`chore/setup-base` — Siguiente):** Inicialización de solución `.NET 8` (incluyendo `tests/Ascenso.Domain.Tests` con `DomainArchitectureTests`/`CP-U-01` y `tests/Ascenso.Integration.Tests` con `WebApplicationFactory` aislado en `ascenso_test`) + `Next.js` (`web/`) + `docker-compose.yml` + `.env.example` + núcleo compartido y *seeds*.
- [ ] **Fase 5 (Implementación + Pruebas junto a cada RF):** 15 cambios OpenSpec e implementación incremental (`4–5A` → `4–5B` → `4–5C`) con sus casos `CP-U-*` y `CP-I-*` trazados a `Pruebas_ASCENSO_Nivel_A.md` (`dotnet test` 100 % verde contra `ascenso_test`, `npm run lint` y `npm run build` en cada PR).
- [ ] **Fase 6 (Cierre E2E — `test/e2e-flujo-completo` y Demo E2E):** implementación de `CP-E2E-01` (`66/66` casos en verde en `dotnet test`), ensayo manual de Demo E2E en navegador y promoción de `Pruebas_ASCENSO_Nivel_A.md` a v2.0 (`07/01/2027`).
