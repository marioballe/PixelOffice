---
type: story
id: claude-code-data-sources-01
jira_board: null
jira_key: null
github_issue: null
ado_work_item: null
slug: claude-code-data-sources-01
title: Eventos en directo de las sesiones del día
parent_epic: EPIC-claude-code-data-sources
parent_prd: claude-code-data-sources
status: pending_merge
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
  depends_on: []
  depended_on_by: [claude-code-data-sources-02, claude-code-data-sources-03]
  relates_to: []
  release_order_only: []
adrs: [ADR-002-claude-code-local-transcripts, ADR-003-read-only-observer, ADR-004-normalized-activity-event-model]
supersedes: []
superseded_by: []
override_horizontal_slice: null
---

# Historia: Eventos en directo de las sesiones del día

> **Parent Epic**: [`EPIC-claude-code-data-sources`](./EPIC.md)
> **Parent PRD**: [`claude-code-data-sources`](../../prds/claude-code-data-sources/PRD.md)

## Usuario y JTBD (hipótesis) <!-- section: user-jtbd -->
Como `Desarrollador observador`, quiero lanzar una consola que me muestre en directo los eventos de todas mis sesiones de Claude Code de hoy, para comprobar que PixelOffice puede saber en todo momento qué está haciendo cada agente.

> *Marked as hypothesis: no direct user-evidence captured.*

## Criterios de aceptación <!-- section: acceptance-criteria -->
**Escenario 1: Un evento nuevo aparece en directo**  <!-- id: claude-code-data-sources-01-AC-1 -->
- **Dado** que `PixelOffice.Probe` está en marcha y hay una sesión de Claude Code abierta hoy
- **Cuando** Claude Code añade un mensaje, un uso de herramienta o un resultado de herramienta a la transcripción de esa sesión
- **Entonces** la consola muestra el evento normalizado (hora, sesión, tipo y resumen) en ≤ 2 segundos desde que se escribió en disco

**Escenario 2: Solo se ven las sesiones de hoy**  <!-- id: claude-code-data-sources-01-AC-2 -->
- **Dado** que `~/.claude/projects/` contiene transcripciones de hoy y de días anteriores
- **Cuando** se arranca `PixelOffice.Probe`
- **Entonces** la consola muestra eventos de todas las sesiones con actividad hoy y de ninguna sesión cuya última actividad sea de un día anterior

**Escenario 3: No interfiere con Claude Code**  <!-- id: claude-code-data-sources-01-AC-3 -->
- **Dado** que `PixelOffice.Probe` está en marcha
- **Cuando** una sesión de Claude Code trabaja durante al menos 10 minutos con uso de herramientas
- **Entonces** Claude Code no registra ningún error de acceso o bloqueo de fichero (0 errores) y ningún fichero bajo `~/.claude/` cambia de contenido ni de fecha de modificación por culpa de `PixelOffice.Probe`

**Escenario 4: La interpretación vive en Core**  <!-- id: claude-code-data-sources-01-AC-4 -->
- **Dado** el código de la solución
- **Cuando** se revisan los proyectos `PixelOffice.Core` y `PixelOffice.Probe`
- **Entonces** el modelo de eventos normalizados y el adaptador del JSONL están en `PixelOffice.Core`, que no referencia a `PixelOffice.Probe`, y `PixelOffice.Probe` no contiene ninguna lógica de lectura ni de interpretación del JSONL

**Escenario 5: Hallazgos del formato y del seguimiento**  <!-- id: claude-code-data-sources-01-AC-5 -->
- **Dado** que la historia está terminada
- **Cuando** se abre `docs/findings/claude-code-data-sources.md`
- **Entonces** existen los apartados "Formato de las transcripciones JSONL" (tipos de línea, campos de mensaje, herramientas, resultados, modelo y uso de tokens, con un ejemplo anonimizado de cada tipo) y "Seguimiento en directo en Windows" (estrategia elegida, latencia medida y cómo se evita el bloqueo)

## Descripción del corte vertical <!-- section: vertical-slice-description -->
Entrega de punta a punta el camino mínimo que necesita cualquier módulo en directo: descubrir las sesiones de hoy en disco, seguir sus transcripciones a medida que crecen, traducir cada línea a un evento normalizado del modelo de `PixelOffice.Core` y mostrarlo en la consola `PixelOffice.Probe`. No es un corte horizontal porque el desarrollador puede usarlo y comprobarlo de inmediato con sus sesiones reales, y deja documentado lo aprendido.

## Fuera de alcance (historia) <!-- section: out-of-scope -->
- Vincular subagentes con su agente padre y calcular estados de sesión (historia 02).
- Agregar métricas de tokens, herramientas o modelo (historia 03).
- Sesiones lanzadas desde WSL, que escriben en el `~/.claude` de Linux.

## Notas / referencias <!-- section: notes-references -->
- ADR: [`ADR-002-claude-code-local-transcripts`](../../architecture/adrs/ADR-002-claude-code-local-transcripts.md) — la fuente de datos son las transcripciones locales de Claude Code
- ADR: [`ADR-003-read-only-observer`](../../architecture/adrs/ADR-003-read-only-observer.md) — PixelOffice no puede modificar nada en ~/.claude
- ADR: [`ADR-004-normalized-activity-event-model`](../../architecture/adrs/ADR-004-normalized-activity-event-model.md) — el resto de la app solo consume eventos normalizados de Core
- Caso límite: líneas JSON a medio escribir al final del fichero; se deben reintentar, no descartar.
- Caso límite: transcripciones de varios MB al arrancar; se lee desde el principio solo una vez y después de forma incremental.
