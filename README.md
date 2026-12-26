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
├── README.md                                  # Este archivo
├── ROADMAP_ASCENSO_Nivel_A.md                 # Tablero maestro de seguimiento (Fases 1–6)
└── docs/
    ├── contexto/                              # PRD, Acuerdo Nivel A y Contexto Maestro para IA
    ├── analisis_y_diseno/                     # Fuentes Markdown del ERS, DDD y DAS (base OpenSpec)
    ├── historias_usuario/                     # Fuentes Markdown de las 50 HU (consolidadas y por módulo)
    ├── docx/                                  # Carpeta exclusiva con todos los entregables formales .docx
    └── plantillas/                            # Plantillas ERS/DAS y guía interna de HU del equipo
```

*(En la Fase 4 se incorporarán en la raíz `src/`, `tests/`, `web/`, `openspec/` y `docker-compose.yml`.)*

---

## Entregables Documentales Congelados (Fases 1–3)

| Fase | Artefacto | Fuente Markdown (Git / OpenSpec) | Entregable Word (`.docx`) |
| :--- | :--- | :--- | :--- |
| **Seguimiento** | Roadmap Maestro (Fases 1–6) | [ROADMAP_ASCENSO_Nivel_A.md](ROADMAP_ASCENSO_Nivel_A.md) | — |
| **Contexto** | Contexto Maestro para Agente IA | [contexto_del_proyecto_ascenso_para_agente_ia.md](docs/contexto/contexto_del_proyecto_ascenso_para_agente_ia.md) | [PRD](docs/contexto/PRD_ASCENSO_UCAB_DesarrolloSoftware.docx) • [Alcance Nivel A](docs/contexto/ASCENSO_Alcance_Minimo_Equipos_Reducidos_UCAB.docx) |
| **Análisis (HU)** | Catálogo Consolidado — **50 HU (Anexo A)** | [historias_de_usuario_consolidadas_ascenso.md](docs/historias_usuario/historias_de_usuario_consolidadas_ascenso.md) | [historias_de_usuario_consolidadas_ascenso.docx](docs/docx/historias_de_usuario_consolidadas_ascenso.docx) |
| **Análisis (HU)** | Módulo Parte 1 (26 HU — `RF-11/12/02/01/03/04/15/16`) | [historias_de_usuario_ascenso.md](docs/historias_usuario/historias_de_usuario_ascenso.md) | [historias_de_usuario_ascenso.docx](docs/docx/historias_de_usuario_ascenso.docx) |
| **Análisis (HU)** | Módulo Parte 2 (24 HU — `RF-06/07/08/09/19/20/35`) | [historias_de_usuario_ramses.md](docs/historias_usuario/historias_de_usuario_ramses.md) | [historias_de_usuario_ramses.docx](docs/docx/historias_de_usuario_ramses.docx) |
| **Análisis (ERS)** | **ERS v1.0** (ISO/IEC 25010:2023, 20 RNF, 50 HU) | [ERS_ASCENSO_Nivel_A.md](docs/analisis_y_diseno/ERS_ASCENSO_Nivel_A.md) | [ERS_ASCENSO_Nivel_A.docx](docs/docx/ERS_ASCENSO_Nivel_A.docx) |
| **Diseño (DDD)** | **Modelo de Dominio (DDD) v1.0** (8 agregados, 13 VO, 5 servicios) | [Modelo_Dominio_DDD_ASCENSO_Nivel_A.md](docs/analisis_y_diseno/Modelo_Dominio_DDD_ASCENSO_Nivel_A.md) | [Modelo_Dominio_DDD_ASCENSO_Nivel_A.docx](docs/docx/Modelo_Dominio_DDD_ASCENSO_Nivel_A.docx) |
| **Diseño (DAS)** | **DAS v1.0** (C4, Puertos/Adaptadores, DER `xmin`, API REST, Next.js) | [DAS_ASCENSO_Nivel_A.md](docs/analisis_y_diseno/DAS_ASCENSO_Nivel_A.md) | [DAS_ASCENSO_Nivel_A.docx](docs/docx/DAS_ASCENSO_Nivel_A.docx) |

---

## Estado Actual y Próximo Paso

- [x] **Fase 1:** Análisis del PRD y Acuerdo Nivel A *(pendiente solo confirmación administrativa formal ante el profesor)*.
- [x] **Fase 2:** 50 Historias de Usuario auditadas (0 ciclos, 0 macros) + **ERS v1.0**.
- [x] **Fase 3:** **Modelo de Dominio (DDD) v1.0** + **DAS v1.0**.
- [ ] **Fase 4 (Siguiente):** Inicialización de solución `.NET 8` + `Next.js` + `docker-compose.yml` + **Kit de IA** + **15 cambios OpenSpec**.
- [ ] **Fase 5–6:** Implementación incremental (`4–5A` → `4–5B` → `4–5C`), pruebas unitarias + concurrencia real en PostgreSQL y Demo E2E (`07/01/2027`).
