---
type: story
id: claude-code-data-sources-04
jira_board: null
jira_key: null
github_issue: null
ado_work_item: null
slug: claude-code-data-sources-04
title: Porcentaje de uso, plan y documento de hallazgos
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
  depends_on: [claude-code-data-sources-03, claude-code-data-sources-02]
  depended_on_by: []
  relates_to: []
  release_order_only: []
adrs: [ADR-002-claude-code-local-transcripts, ADR-003-read-only-observer]
supersedes: []
superseded_by: []
override_horizontal_slice: null
---

# Historia: Porcentaje de uso, plan y documento de hallazgos

> **Parent Epic**: [`EPIC-claude-code-data-sources`](./EPIC.md)
> **Parent PRD**: [`claude-code-data-sources`](../../prds/claude-code-data-sources/PRD.md)

## Usuario y JTBD (hipótesis) <!-- section: user-jtbd -->
Como `Desarrollador observador`, quiero saber de dónde se pueden obtener el % de uso y el plan de mi suscripción, y con qué fiabilidad y riesgos, para decidir con datos qué mostrará la pizarra y cerrar la investigación con una recomendación clara.

> *Marked as hypothesis: no direct user-evidence captured.*

## Criterios de aceptación <!-- section: acceptance-criteria -->
**Escenario 1: Fuentes de % de uso y plan evaluadas**  <!-- id: claude-code-data-sources-04-AC-1 -->
- **Dado** que la historia está terminada
- **Cuando** se abre el apartado "% de uso y plan de suscripción" de `docs/findings/claude-code-data-sources.md`
- **Entonces** cada fuente candidata aparece con qué datos ofrece, si está documentada, su fiabilidad, sus riesgos y si se ha probado (sí o no)

**Escenario 2: Prueba sin tocar credenciales**  <!-- id: claude-code-data-sources-04-AC-2 -->
- **Dado** que se ha probado alguna fuente que usa el token local de Claude Code
- **Cuando** se compara `~/.claude/.credentials.json` antes y después de la prueba
- **Entonces** el fichero no ha cambiado de contenido ni de fecha de modificación, y la prueba no refresca tokens

**Escenario 3: Uso y plan en el resumen**  <!-- id: claude-code-data-sources-04-AC-3 -->
- **Dado** que se ha evaluado cada fuente candidata
- **Cuando** se pide el resumen de métricas en `PixelOffice.Probe`
- **Entonces** el resumen muestra el % de uso y el plan obtenidos de una fuente que funciona, o "no disponible" para cada dato sin fuente que funcione

**Escenario 4: Documento de hallazgos cerrado**  <!-- id: claude-code-data-sources-04-AC-4 -->
- **Dado** que las historias 01, 02 y 03 están terminadas
- **Cuando** se abre `docs/findings/claude-code-data-sources.md`
- **Entonces** el documento responde a las 6 preguntas del PRD (formato JSONL, subagentes, estados, % de uso y plan, métricas locales y seguimiento en directo), cada fuente lleva su fiabilidad y sus riesgos, y termina con una recomendación explícita (fuente elegida o "no disponible") para el % de uso y otra para el plan

## Descripción del corte vertical <!-- section: vertical-slice-description -->
Cierra la investigación de punta a punta: evalúa y prueba las fuentes de % de uso y plan, muestra el resultado en el resumen de la consola de la historia 03 y deja el documento de hallazgos completo con las recomendaciones que necesitan los siguientes PRD.

## Fuera de alcance (historia) <!-- section: out-of-scope -->
- Integrar la fuente elegida en la aplicación; requiere un ADR posterior.
- Refrescar tokens o escribir credenciales.

## Notas / referencias <!-- section: notes-references -->
- ADR: [`ADR-002-claude-code-local-transcripts`](../../architecture/adrs/ADR-002-claude-code-local-transcripts.md) — la fuente de datos son las transcripciones locales de Claude Code
- ADR: [`ADR-003-read-only-observer`](../../architecture/adrs/ADR-003-read-only-observer.md) — PixelOffice no puede modificar nada en ~/.claude
- Depends on [`claude-code-data-sources-03`](./claude-code-data-sources-03.md): uses its resumen de métricas en `PixelOffice.Probe`.
- Depends on [`claude-code-data-sources-02`](./claude-code-data-sources-02.md): uses its apartados "Subagentes" y "Estados de sesión" de `docs/findings/claude-code-data-sources.md`.
- Fuentes candidatas a revisar: endpoint de uso que consulta Claude Code con su token OAuth, datos de la statusline, ficheros de estado locales y telemetría OpenTelemetry.
