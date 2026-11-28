---
type: story
id: claude-code-data-sources-02
jira_board: null
jira_key: null
github_issue: null
ado_work_item: null
slug: claude-code-data-sources-02
title: Subagentes y estado de las sesiones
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

# Historia: Subagentes y estado de las sesiones

> **Parent Epic**: [`EPIC-claude-code-data-sources`](./EPIC.md)
> **Parent PRD**: [`claude-code-data-sources`](../../prds/claude-code-data-sources/PRD.md)

## Usuario y JTBD (hipótesis) <!-- section: user-jtbd -->
Como `Desarrollador observador`, quiero ver cada subagente vinculado a su agente y saber si cada sesión está activa, ociosa, terminada o esperando mi atención, para que la oficina pueda colocar a cada personaje en su sitio y avisarme cuando me necesita.

> *Marked as hypothesis: no direct user-evidence captured.*

## Criterios de aceptación <!-- section: acceptance-criteria -->
**Escenario 1: Subagente vinculado a su agente**  <!-- id: claude-code-data-sources-02-AC-1 -->
- **Dado** que `PixelOffice.Probe` está en marcha
- **Cuando** una sesión de Claude Code lanza un subagente
- **Entonces** la consola muestra el subagente con el identificador de su sesión padre, y sus eventos aparecen atribuidos al subagente, no a la sesión padre

**Escenario 2: Fin de un subagente**  <!-- id: claude-code-data-sources-02-AC-2 -->
- **Dado** un subagente en curso visible en la consola
- **Cuando** el subagente termina y devuelve su resultado
- **Entonces** la consola lo muestra como terminado en ≤ 2 segundos

**Escenario 3: Sesión activa, ociosa y terminada**  <!-- id: claude-code-data-sources-02-AC-3 -->
- **Dado** una sesión de prueba seguida por `PixelOffice.Probe`
- **Cuando** la sesión trabaja, después deja de tener actividad durante más tiempo que el umbral de inactividad y finalmente se cierra
- **Entonces** la consola muestra en orden los estados activa, ociosa y terminada para esa sesión
  > 🔢 GAP: umbral de inactividad (minutos sin eventos para pasar de activa a ociosa) baseline/target unknown — needs measurement before sign-off.

**Escenario 4: Esperando atención**  <!-- id: claude-code-data-sources-02-AC-4 -->
- **Dado** una sesión de prueba seguida por `PixelOffice.Probe`
- **Cuando** Claude Code se queda esperando una aprobación de permiso o una respuesta del desarrollador
- **Entonces** la consola muestra la sesión como "esperando atención", o el documento de hallazgos explica por qué no se puede detectar solo con la transcripción y cómo sería el hook necesario

**Escenario 5: Hallazgos de subagentes y estados**  <!-- id: claude-code-data-sources-02-AC-5 -->
- **Dado** que la historia está terminada
- **Cuando** se abre `docs/findings/claude-code-data-sources.md`
- **Entonces** existen los apartados "Subagentes" (dónde se guardan y cómo se vinculan con su padre) y "Estados de sesión" (regla de cada estado, umbral de inactividad propuesto y si hacen falta hooks)

## Descripción del corte vertical <!-- section: vertical-slice-description -->
Sobre el flujo de eventos de la historia 01, añade la estructura del equipo (quién es subagente de quién) y el estado de cada sesión, visibles en la consola y verificables con sesiones reales. Es lo que necesitarán la Plantilla en directo y los Avisos de atención para decidir dónde está cada personaje y cuándo mostrar el "!".

## Fuera de alcance (historia) <!-- section: out-of-scope -->
- Instalar hooks de Claude Code de forma permanente; si hacen falta, solo se documentan.
- Métricas de tokens o herramientas (historia 03).

## Notas / referencias <!-- section: notes-references -->
- ADR: [`ADR-002-claude-code-local-transcripts`](../../architecture/adrs/ADR-002-claude-code-local-transcripts.md) — la fuente de datos son las transcripciones locales de Claude Code
- ADR: [`ADR-004-normalized-activity-event-model`](../../architecture/adrs/ADR-004-normalized-activity-event-model.md) — el resto de la app solo consume eventos normalizados de Core
- Depends on [`claude-code-data-sources-01`](./claude-code-data-sources-01.md): uses its lector de transcripciones y modelo de eventos normalizados en `PixelOffice.Core`.
- Caso límite: una sesión con varios subagentes en paralelo.
- Caso límite: una sesión retomada (`--resume`) que vuelve a escribir en un fichero antiguo.
