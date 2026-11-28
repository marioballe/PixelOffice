---
type: story
id: claude-code-data-sources-03
jira_board: null
jira_key: null
github_issue: null
ado_work_item: null
slug: claude-code-data-sources-03
title: Métricas locales del día
parent_epic: EPIC-claude-code-data-sources
parent_prd: claude-code-data-sources
status: draft
priority: medium
story_points: null
labels: [spike]
components: []
user_role: Desarrollador observador
assignee: null
reporter: null
created_at: 2026-11-28
updated_at: 2026-11-28
relationships:
  depends_on: [claude-code-data-sources-01]
  depended_on_by: [claude-code-data-sources-04]
  relates_to: []
  release_order_only: []
adrs: [ADR-002-claude-code-local-transcripts, ADR-004-normalized-activity-event-model]
supersedes: []
superseded_by: []
override_horizontal_slice: null
---

# Historia: Métricas locales del día

> **Parent Epic**: [`EPIC-claude-code-data-sources`](./EPIC.md)
> **Parent PRD**: [`claude-code-data-sources`](../../prds/claude-code-data-sources/PRD.md)

## Usuario y JTBD (hipótesis) <!-- section: user-jtbd -->
Como `Desarrollador observador`, quiero un resumen de mis métricas de Claude Code del día (tokens, herramientas y modelo), para saber qué podrá enseñar la pizarra de estadísticas sin depender de servicios externos.

> *Marked as hypothesis: no direct user-evidence captured.*

## Criterios de aceptación <!-- section: acceptance-criteria -->
**Escenario 1: Tokens del día por sesión**  <!-- id: claude-code-data-sources-03-AC-1 -->
- **Dado** que hoy hay al menos una sesión con mensajes del modelo
- **Cuando** se pide el resumen de métricas en `PixelOffice.Probe`
- **Entonces** para cada sesión se muestran los tokens de entrada, de salida y de caché del día, y coinciden exactamente con la suma de los campos de uso de su transcripción

**Escenario 2: Modelo en uso**  <!-- id: claude-code-data-sources-03-AC-2 -->
- **Dado** una sesión con mensajes del modelo
- **Cuando** se pide el resumen de métricas
- **Entonces** se muestra el identificador del modelo del último mensaje de esa sesión

**Escenario 3: Herramientas más usadas**  <!-- id: claude-code-data-sources-03-AC-3 -->
- **Dado** sesiones de hoy con usos de herramientas
- **Cuando** se pide el resumen de métricas
- **Entonces** se muestra la lista de herramientas ordenada por número de usos del día, y los recuentos coinciden con los usos de herramienta presentes en las transcripciones

**Escenario 4: Hallazgos de métricas locales**  <!-- id: claude-code-data-sources-03-AC-4 -->
- **Dado** que la historia está terminada
- **Cuando** se abre `docs/findings/claude-code-data-sources.md`
- **Entonces** existe el apartado "Métricas locales", con cada métrica calculable, su campo de origen y sus limitaciones conocidas (p. ej. si los subagentes cuentan aparte)

## Descripción del corte vertical <!-- section: vertical-slice-description -->
Usa el flujo de eventos de la historia 01 para agregar las métricas del día y mostrarlas en la consola, verificables contra las transcripciones. Valida con datos reales qué puede mostrar la Pizarra de estadísticas sin fuentes externas.

## Fuera de alcance (historia) <!-- section: out-of-scope -->
- % de uso de la suscripción y plan (historia 04).
- Convertir tokens a coste en dinero.
- Métricas de días anteriores.

## Notas / referencias <!-- section: notes-references -->
- ADR: [`ADR-002-claude-code-local-transcripts`](../../architecture/adrs/ADR-002-claude-code-local-transcripts.md) — la fuente de datos son las transcripciones locales de Claude Code
- ADR: [`ADR-004-normalized-activity-event-model`](../../architecture/adrs/ADR-004-normalized-activity-event-model.md) — el resto de la app solo consume eventos normalizados de Core
- Depends on [`claude-code-data-sources-01`](./claude-code-data-sources-01.md): uses its flujo de eventos normalizados en `PixelOffice.Core`.
- Caso límite: mensajes repetidos en la transcripción (mismo identificador) que no deben contarse dos veces.
