# SDD-Lite Plan: claude-code-data-sources-01

> Branch: `develop` (user chose to stay on base branch; git handled manually)

<!-- AC source: story-file .specs/stories/claude-code-data-sources/claude-code-data-sources-01.md -->

## Goal

Lanzar `PixelOffice.Probe` y ver en consola, en ≤ 2 s, los eventos normalizados de todas las sesiones de Claude Code de hoy (incluidos subagentes), leídos en solo lectura por un adaptador de `PixelOffice.Core`, y dejar documentados el formato JSONL y la estrategia de seguimiento.

## Scope / Non-scope

### In scope

- Modelo de eventos normalizados (`ActivityEvent`) en `PixelOffice.Core`.
- Parser de líneas JSONL de Claude Code → eventos (prompt de usuario, texto del asistente, razonamiento, uso de herramienta, resultado de herramienta), ignorando las líneas internas (`api-request`, `mode`, `attachment`, `file-history-*`, etc.).
- Lectura incremental (tail) con desplazamiento, línea parcial pendiente y apertura compartida sin bloqueo.
- Descubrimiento de las transcripciones de hoy: principales `projects/*/*.jsonl` **y** de subagentes `projects/*/<sesión>/subagents/agent-*.jsonl` (sus eventos se muestran con el id del subagente, sin vincular todavía con el padre).
- Seguimiento en directo: `FileSystemWatcher` + sondeo de respaldo.
- Consola `PixelOffice.Probe`: al arrancar lista las sesiones de hoy con su último evento; después solo eventos nuevos.
- Proyecto de tests `PixelOffice.Core.Tests` (xUnit).
- Apartados "Formato de las transcripciones JSONL" y "Seguimiento en directo en Windows" en `docs/findings/claude-code-data-sources.md`.

### Non-scope

- Vincular subagentes con su agente padre y calcular estados de sesión (historia 02).
- Agregar métricas de tokens, herramientas o modelo (historia 03).
- Sesiones lanzadas desde WSL, que escriben en el `~/.claude` de Linux.
- Cualquier interfaz gráfica; `PixelOffice.Web` no se toca.

### Component focus

- In-scope components: N/A (single-repo)
- Deferred components: N/A

## Architectural Constraints (ADRs)

- ADR-002 Transcripciones locales de Claude Code como fuente de actividad de la v1 — la actividad se obtiene leyendo en modo tail las transcripciones locales; el formato JSONL debe quedar aislado tras un adaptador.
- ADR-003 PixelOffice es un observador de solo lectura — nunca se escribe en `~/.claude/` ni se actúa sobre las sesiones; ficheros abiertos solo en lectura y compartidos.
- ADR-004 Modelo de eventos de actividad normalizado en PixelOffice.Core — el modelo y el adaptador viven en Core; ningún otro componente (Probe incluido) lee el JSONL.

## Acceptance Criteria

| AC | Source | Criterion | Status |
|----|--------|-----------|--------|
| claude-code-data-sources-01-AC-1 | story Escenario 1 | **Dado** que `PixelOffice.Probe` está en marcha y hay una sesión de Claude Code abierta hoy, **Cuando** Claude Code añade un mensaje, un uso de herramienta o un resultado de herramienta a la transcripción de esa sesión, **Entonces** la consola muestra el evento normalizado (hora, sesión, tipo y resumen) en ≤ 2 segundos desde que se escribió en disco | Planned |
| claude-code-data-sources-01-AC-2 | story Escenario 2 | **Dado** que `~/.claude/projects/` contiene transcripciones de hoy y de días anteriores, **Cuando** se arranca `PixelOffice.Probe`, **Entonces** la consola muestra eventos de todas las sesiones con actividad hoy y de ninguna sesión cuya última actividad sea de un día anterior | Planned |
| claude-code-data-sources-01-AC-3 | story Escenario 3 | **Dado** que `PixelOffice.Probe` está en marcha, **Cuando** una sesión de Claude Code trabaja durante al menos 10 minutos con uso de herramientas, **Entonces** Claude Code no registra ningún error de acceso o bloqueo de fichero (0 errores) y ningún fichero bajo `~/.claude/` cambia de contenido ni de fecha de modificación por culpa de `PixelOffice.Probe` | Planned |
| claude-code-data-sources-01-AC-4 | story Escenario 4 | **Dado** el código de la solución, **Cuando** se revisan los proyectos `PixelOffice.Core` y `PixelOffice.Probe`, **Entonces** el modelo de eventos normalizados y el adaptador del JSONL están en `PixelOffice.Core`, que no referencia a `PixelOffice.Probe`, y `PixelOffice.Probe` no contiene ninguna lógica de lectura ni de interpretación del JSONL | Planned |
| claude-code-data-sources-01-AC-5 | story Escenario 5 | **Dado** que la historia está terminada, **Cuando** se abre `docs/findings/claude-code-data-sources.md`, **Entonces** existen los apartados "Formato de las transcripciones JSONL" (tipos de línea, campos de mensaje, herramientas, resultados, modelo y uso de tokens, con un ejemplo anonimizado de cada tipo) y "Seguimiento en directo en Windows" (estrategia elegida, latencia medida y cómo se evita el bloqueo) | Planned |

## Test Plan

### AC-tagged tests

| AC | Planned test | Tag |
|----|--------------|-----|
| claude-code-data-sources-01-AC-1 | `ClaudeTranscriptMonitorTests`: con un directorio temporal tipo `~/.claude` y una transcripción de hoy, arrancar el monitor, añadir una línea `assistant` con `tool_use` y comprobar que llega el evento normalizado (hora, sesión, tipo, resumen) en ≤ 2 s; lo mismo para un fichero nuevo creado tras el arranque. `TranscriptLineParserTests`: mensaje de usuario, texto, razonamiento, `tool_use` y `tool_result` producen el tipo y el resumen correctos. | `// claude-code-data-sources-01-AC-1` |
| claude-code-data-sources-01-AC-2 | `TranscriptDiscoveryTests`: se incluyen una transcripción principal y una de subagente modificadas hoy, y se excluye una con fecha de modificación de ayer; la instantánea de arranque da una entrada por sesión de hoy con su último evento. | `// claude-code-data-sources-01-AC-2` |
| claude-code-data-sources-01-AC-3 | `TranscriptTailTests`: mientras el lector tiene el fichero abierto, un escritor que lo abre con `FileShare.ReadWrite` puede seguir añadiendo líneas sin excepción; una línea a medio escribir no se emite hasta que se completa. `ReadOnlyGuaranteeTests`: tras un ciclo completo del monitor, el hash SHA-256 y la fecha de modificación de todos los ficheros del directorio temporal no han cambiado. | `// claude-code-data-sources-01-AC-3` |
| claude-code-data-sources-01-AC-4 | `ArchitectureTests`: el ensamblado `PixelOffice.Core` no referencia `PixelOffice.Probe`, y ningún `.cs` de `PixelOffice.Probe` usa `System.Text.Json`, `JsonDocument`, `JsonSerializer`, `StreamReader` ni `FileStream`. | `// claude-code-data-sources-01-AC-4` |
| claude-code-data-sources-01-AC-5 | `FindingsDocumentTests`: `docs/findings/claude-code-data-sources.md` existe y contiene los encabezados "Formato de las transcripciones JSONL" y "Seguimiento en directo en Windows", y en ellos aparecen tipos de línea, `tool_use`, `tool_result`, `model`, `usage` y una latencia medida en ms. | `// claude-code-data-sources-01-AC-5` |

### Additional targeted tests

- El parser ignora sin error las líneas de tipos internos y las líneas JSON malformadas.
- Los resúmenes se recortan a una línea de longitud máxima (sin saltos de línea).
- Una transcripción que se trunca o se sustituye (tamaño menor que el desplazamiento) se vuelve a leer desde el principio.

### Manual checks

- Ejecutar `dotnet run --project PixelOffice.Probe` mientras esta sesión de Claude Code trabaja: verificar la lista de sesiones de hoy con su último evento y medir la latencia de varios eventos (anotada en el documento de hallazgos).
- Dejar Probe en marcha ≥ 10 minutos con una sesión de Claude Code usando herramientas: 0 errores de acceso en Claude Code y ningún cambio provocado en `~/.claude/` (AC-3, evidencia en el documento).

### Deliberately skipped

| Area | Reason |
|------|--------|
| Tests de `PixelOffice.Web` | No se modifica en esta historia. |
| Vincular subagente ↔ padre y estados | Historia 02. |

## Implementation Plan

1. **Andamiaje de la solución**: crear `PixelOffice.Core.Tests` (xUnit, referencia a Core) y `PixelOffice.Probe` (consola .NET 10, referencia a Core); añadir ambos a `PixelOffice.slnx`; eliminar `PixelOffice.Core/Class1.cs`.
2. **Modelo de eventos + parser (TDD)**: `PixelOffice.Core/Activity/ActivityEvent.cs` (record: `Timestamp`, `SessionId`, `AgentId?`, `ProjectKey`, `Kind`, `Summary`, `ToolName?`), `ActivityEventKind.cs`; `PixelOffice.Core/ClaudeCode/TranscriptLineParser.cs` (una línea JSONL → 0..n eventos, ignora tipos internos y líneas malformadas).
3. **Lector incremental (TDD)**: `PixelOffice.Core/ClaudeCode/TranscriptTail.cs` — desplazamiento por fichero, apertura `FileAccess.Read` + `FileShare.ReadWrite | FileShare.Delete`, retiene la línea parcial final y reinicia si el fichero se trunca.
4. **Descubrimiento + monitor en directo (TDD)**: `PixelOffice.Core/ClaudeCode/ClaudeTranscriptMonitor.cs` (+ `ClaudePaths.cs` para resolver `CLAUDE_CONFIG_DIR` / `%USERPROFILE%\.claude`) — descubre las transcripciones principales y de subagentes con fecha de modificación local de hoy, ofrece la instantánea de arranque (último evento por sesión) y emite los eventos nuevos mediante `FileSystemWatcher` (`*.jsonl`, subdirectorios) + sondeo de respaldo cada 500 ms.
5. **Consola Probe + test de arquitectura**: `PixelOffice.Probe/Program.cs` — opción `--claude-dir`, imprime la instantánea y luego los eventos en directo (`HH:mm:ss.fff [sesión/agente] Tipo: resumen`) hasta Ctrl+C, sin lógica JSON ni de ficheros; `ArchitectureTests` (AC-4).
6. **Documento de hallazgos + verificación manual**: escribir `docs/findings/claude-code-data-sources.md` con los dos apartados (ejemplos anonimizados de cada tipo de línea, latencia medida con Probe sobre sesiones reales, estrategia contra bloqueos) y `FindingsDocumentTests` (AC-5).

## Risks / Edge Cases

- El formato JSONL no es un contrato público y puede cambiar entre versiones de Claude Code; el parser debe tolerar campos ausentes y tipos desconocidos (ADR-002/004).
- Las líneas pueden ser enormes (resultados de herramientas de cientos de KB); el resumen se recorta y la lectura es por bloques.
- `FileSystemWatcher` en Windows puede perder o agrupar notificaciones; el sondeo de respaldo cubre ese caso y garantiza ≤ 2 s.
- La fecha de modificación de "hoy" usa la hora local; sesiones que cruzan la medianoche cuentan como de hoy si se modificaron hoy.
- La medición de "0 errores de bloqueo" en Claude Code es manual; el test automatizado solo cubre la compartición del fichero.
- El sondeo cada 500 ms de muchos ficheros podría costar CPU; solo se sondean los ficheros de hoy.

## Assumptions

- Al arrancar, Probe muestra las sesiones de hoy con su último evento y después solo eventos nuevos (confirmado por el usuario).
- Los eventos de las transcripciones de subagentes se incluyen ya en esta historia, identificados por su id de subagente, sin vincularlos con su padre (confirmado por el usuario; el vínculo queda para la 02).
- Nuevos proyectos `PixelOffice.Core.Tests` (xUnit) y `PixelOffice.Probe` en `PixelOffice.slnx`; se elimina `Class1.cs` (confirmado por el usuario).
- Carpeta de Claude: `CLAUDE_CONFIG_DIR` si existe, si no `%USERPROFILE%\.claude`, con `--claude-dir`; "hoy" = fecha local de la última modificación del fichero (confirmado por el usuario).
- Se trabaja en `develop` sin rama de historia (elegido por el usuario); el usuario hace los commits a mano.

<!-- Do NOT add a `## Result` heading here. Step 4 appends it. -->

## Result

### AC Verification

| AC | Status | Evidence |
|----|--------|----------|
| claude-code-data-sources-01-AC-1 | PASS | `ClaudeTranscriptMonitorTests` (append ≤ 2 s, new session ≤ 2 s, projects folder created later ≤ 2 s) + `TranscriptLineParserTests`; real measurement disk→console over 68 events: median 1040 ms, p95 1421 ms, max 1715 ms, 0 > 2 s |
| claude-code-data-sources-01-AC-2 | PASS | `TakeSnapshot_ShouldListTodaysMainAndSubagentTranscripts_AndSkipOlderOnes`, `WatchAsync_ShouldNotReplayOldEvents_WhenOldSessionIsResumedToday` |
| claude-code-data-sources-01-AC-3 | PASS | `TranscriptTailTests` (shared open does not block writers/rename/delete; partial lines held back), `SnapshotAndWatch_ShouldNotModifyAnyFileUnderClaudeDirectory` (SHA-256 + mtime unchanged), `WatchAsync_ShouldKeepGoing_WhenTranscriptIsTemporarilyLockedExclusively`; manual 11-min soak 15:25–15:36 with Probe running: 0 lock/access errors in 27 tool results across all transcripts |
| claude-code-data-sources-01-AC-4 | PASS | `ArchitectureTests`: Core does not reference Probe; Probe sources use no JSON/file-reading APIs; Probe references Core |
| claude-code-data-sources-01-AC-5 | PASS | `FindingsDocumentTests` over `docs/findings/claude-code-data-sources.md` (sections "Formato de las transcripciones JSONL" and "Seguimiento en directo en Windows" with examples, lock avoidance and measured latency) |

### Tests

**Ran**
- `dotnet build PixelOffice.slnx` — 0 errors (4 NU1900 warnings: private NuGet feed unreachable, unrelated).
- `dotnet test PixelOffice.Core.Tests` — 51/51 passed; repeated 87 times with no failures (flakiness check for timing tests).
- Coverage (coverlet, touched Core files): lines ≥ 95.7 %, branches ≥ 95.0 % on every file.
- Manual: Probe against real `~/.claude` (snapshot + live), latency measurements (timestamp-based and disk-based), 11-minute soak.

**Not run**
- Tests for `PixelOffice.Web` (untouched).

**Why-not**
- Out of scope for this story.

### Notes

- TDD followed for parser, tail and monitor (RED seen before each implementation). `ArchitectureTests` and `FindingsDocumentTests` are guard/doc checks written after the fact (non-behavioural; TDD exception).
- Self-review fixes during verification (each with a RED test first): `message` that is not an object no longer throws; `text` blocks inside `user` lines are now `UserPrompt`, not `AssistantText`. Also `FileSystemWatcher` now starts when the projects folder appears after launch.
- Probe forces UTF-8 console output (accents/"…" were garbled when redirected).
- Deviation from the default flow: story pickup ran without `--trunk-push` (user commits manually); no branch cut (user chose to stay on `develop`).
- Findings for later stories: Claude Code writes `tool_use` lines seconds after their timestamp (Bash ≈ 3.3 s; others together with their result) — live "now running X" bubbles may need a `PreToolUse` hook (story 02). Disk→console median ≈ 1 s suggests the watcher rarely fires for held-open files; polling cost is a candidate optimisation.
