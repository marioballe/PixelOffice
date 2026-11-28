---
type: epic
id: EPIC-claude-code-data-sources
jira_board: null
jira_key: null
github_issue: null
ado_work_item: null
slug: claude-code-data-sources
title: Fuentes de datos de Claude Code para PixelOffice
parent_prd: claude-code-data-sources
status: in_progress
priority: medium
labels: [spike]
components: []
assignee: null
reporter: null
created_at: 2026-11-28
updated_at: 2026-11-28
stories:
  - claude-code-data-sources-01
  - claude-code-data-sources-02
  - claude-code-data-sources-03
  - claude-code-data-sources-04
addenda: []
relationships:
  depends_on: []
  depended_on_by: []
  relates_to: []
---

# Épica: Fuentes de datos de Claude Code para PixelOffice

> **Parent PRD**: [`claude-code-data-sources`](../../prds/claude-code-data-sources/PRD.md)
> **Functional anchor**: [`FUNCTIONAL.md`](../../FUNCTIONAL.md)

## Problema <!-- section: problem -->
Todos los módulos en directo de PixelOffice dependen de datos que hoy no sabemos interpretar con fiabilidad: el formato de las transcripciones locales de Claude Code, cómo aparecen los subagentes, cómo saber si una sesión está activa o esperando atención, y de dónde sacar el % de uso y el plan de la suscripción. Hay que resolverlo antes de construir la oficina para que personajes y estadísticas reflejen la realidad.

## Módulos afectados <!-- section: affected-modules -->
- `Plantilla en directo` (de FUNCTIONAL.md)
- `Bocadillos de actividad` (de FUNCTIONAL.md)
- `Ficha del agente` (de FUNCTIONAL.md)
- `Registro de la jornada` (de FUNCTIONAL.md)
- `Avisos de atención` (de FUNCTIONAL.md)
- `Pizarra de estadísticas` (de FUNCTIONAL.md)

## Plan de cortes verticales <!-- section: vertical-slice-plan -->
| # | Historia | Qué entrega | Depende de |
|---|---|---|---|
| 01 | Eventos en directo de las sesiones del día | Consola `PixelOffice.Probe` con los eventos normalizados de las sesiones de hoy en ≤ 2 s; lector y modelo de eventos en `PixelOffice.Core` | — |
| 02 | Subagentes y estado de las sesiones | Subagentes vinculados a su agente y estado de cada sesión (activa, ociosa, terminada, esperando atención) | claude-code-data-sources-01 |
| 03 | Métricas locales del día | Resumen de tokens, modelo y herramientas más usadas, verificable contra las transcripciones | claude-code-data-sources-01 |
| 04 | Porcentaje de uso, plan y documento de hallazgos | Fuentes de % de uso y plan evaluadas, resultado en el resumen y documento de hallazgos cerrado con recomendaciones | claude-code-data-sources-02, claude-code-data-sources-03 |

## �ndice de historias <!-- section: story-index -->
| ID | Título | Estado | Puntos |
|---|---|---|---|
| [claude-code-data-sources-01](./claude-code-data-sources-01.md) | Eventos en directo de las sesiones del día | pending_merge | — |
| [claude-code-data-sources-02](./claude-code-data-sources-02.md) | Subagentes y estado de las sesiones | draft | — |
| [claude-code-data-sources-03](./claude-code-data-sources-03.md) | Métricas locales del día | draft | — |
| [claude-code-data-sources-04](./claude-code-data-sources-04.md) | Porcentaje de uso, plan y documento de hallazgos | draft | — |

## Aceptación de la épica <!-- section: epic-acceptance -->
La épica está terminada cuando se cumple todo lo siguiente:

| Hecho | ID | Criterio | Cumplido por |
|---|---|---|---|
| [ ] | claude-code-data-sources-EAC-1 | Todas las historias terminadas (verificadas y con commit). | * |
| [x] | claude-code-data-sources-EAC-2 | Cada evento nuevo de una transcripción del día aparece en la consola en ≤ 2 segundos. | claude-code-data-sources-01-AC-1 |
| [x] | claude-code-data-sources-EAC-3 | La consola muestra todas las sesiones de hoy y ninguna de días anteriores. | claude-code-data-sources-01-AC-2 |
| [x] | claude-code-data-sources-EAC-4 | Claude Code no registra errores de bloqueo de fichero con la consola en marcha. | claude-code-data-sources-01-AC-3 |
| [ ] | claude-code-data-sources-EAC-5 | Ningún fichero bajo ~/.claude/ cambia por culpa de la consola ni de la investigación de uso. | claude-code-data-sources-01-AC-3, claude-code-data-sources-04-AC-2 |
| [ ] | claude-code-data-sources-EAC-6 | Cada subagente se muestra vinculado al identificador de su agente padre. | claude-code-data-sources-02-AC-1 |
| [ ] | claude-code-data-sources-EAC-7 | Los estados activa, ociosa, terminada y esperando atención se muestran correctamente o están documentados como no detectables sin hooks. | claude-code-data-sources-02-AC-3, claude-code-data-sources-02-AC-4 |
| [ ] | claude-code-data-sources-EAC-8 | El resumen muestra modelo y tokens por sesión y herramientas más usadas, coherentes con las transcripciones. | claude-code-data-sources-03-AC-1, claude-code-data-sources-03-AC-2, claude-code-data-sources-03-AC-3 |
| [ ] | claude-code-data-sources-EAC-9 | El documento de hallazgos cubre las 6 preguntas con fiabilidad y riesgos de cada fuente. | claude-code-data-sources-01-AC-5, claude-code-data-sources-02-AC-5, claude-code-data-sources-03-AC-4, claude-code-data-sources-04-AC-1, claude-code-data-sources-04-AC-4 |
| [ ] | claude-code-data-sources-EAC-10 | El documento termina con una recomendación explícita para el % de uso y otra para el plan. | claude-code-data-sources-04-AC-4 |
| [x] | claude-code-data-sources-EAC-11 | Los eventos normalizados viven en PixelOffice.Core y la consola no interpreta el JSONL. | claude-code-data-sources-01-AC-4 |

## Preguntas abiertas <!-- section: open-questions -->
- *Heredado de los supuestos del PRD*: Claude Code escribe las transcripciones de forma incremental mientras la sesión está en curso.
- *Heredado de los supuestos del PRD*: los subagentes dejan rastro en disco suficiente para vincularlos con su agente.
- *Heredado de los supuestos del PRD*: "esperando atención" se puede deducir de la transcripción; si no, harán falta hooks.
- *Heredado del PRD*: ¿existe una fuente local o documentada para el % de uso y el plan?
- *Heredado del PRD*: ¿las sesiones lanzadas desde WSL se observan en la v1?
- *Surgido al dividir*: umbral de inactividad entre sesión activa y ociosa (GAP en claude-code-data-sources-02-AC-3).
