# Hallazgos: fuentes de datos de Claude Code

> Investigación del PRD [`claude-code-data-sources`](../../.specs/prds/claude-code-data-sources/PRD.md).
> Cada historia de la épica añade su apartado. Observado con Claude Code en Windows el 2026-11-28.

## Formato de las transcripciones JSONL

### Dónde están

- Una transcripción por sesión: `%USERPROFILE%\.claude\projects\<proyecto>\<sessionId>.jsonl`. Si existe `CLAUDE_CONFIG_DIR`, la carpeta base es esa.
- `<proyecto>` es la ruta del repositorio codificada (`C:\git\PixelOffice` → `C--git-PixelOffice`).
- Junto a la transcripción puede haber una carpeta `<sessionId>\` con:
  - `subagents\agent-<id>.jsonl`: transcripción de cada subagente, con el mismo formato de línea; se detalla en la historia 02.
  - `subagents\agent-<id>.meta.json`: metadatos del subagente (`agentType`, `description`, `toolUseId`, `model`, `finished`…).
  - `tool-results\`: salidas largas de herramientas volcadas a disco.
- Claude Code añade líneas al final del fichero a medida que ocurre la sesión (formato *append-only*). Cada línea es un objeto JSON independiente.

### Tipos de línea

El campo `type` de cada línea indica su naturaleza. En una sesión real de este proyecto (954 líneas) aparecieron:

| `type` | Qué es | ¿Lo usa PixelOffice? |
|---|---|---|
| `user` | Prompt del desarrollador o resultado de herramienta (`tool_result`) | Sí |
| `assistant` | Respuesta del modelo: texto, razonamiento (`thinking`) o uso de herramienta (`tool_use`) | Sí |
| `system` | Eventos del sistema (p. ej. `subtype: turn_duration`, fin de turno) | No (candidato para estados, historia 02) |
| `attachment` | Adjuntos y contexto inyectado | No |
| `mode`, `permission-mode` | Modo de la sesión y de permisos | No (candidato para estados) |
| `ai-title`, `last-prompt` | Título generado y último prompt | No (candidato para la Ficha del agente) |
| `api-request`, `api-request-blob`, `api-request-shape` | Trazas internas de las peticiones a la API | No |
| `file-history-snapshot`, `file-history-delta` | Copias de seguridad de ficheros editados | No |
| `session-owner`, `atis-latch`, `tools-used` | Metadatos internos | No |

Las líneas `user` con `isMeta: true` son contenido inyectado (p. ej. el cuerpo de un skill) y no un prompt real; se ignoran.

### Campos comunes de `user` y `assistant`

`type`, `timestamp` (ISO 8601 en UTC), `sessionId`, `uuid`, `parentUuid`, `isSidechain` (`true` en subagentes), `cwd`, `gitBranch`, `version` (versión de Claude Code) y `message`.

`message.content` es una cadena (prompt simple del usuario) o una lista de bloques con `type`:

| Bloque | Dónde | Campos útiles |
|---|---|---|
| `text` | `assistant` (y `user` con contenido estructurado) | `text` |
| `thinking` | `assistant` | `thinking` |
| `tool_use` | `assistant` | `id`, `name` (herramienta), `input` (argumentos) |
| `tool_result` | `user` | `tool_use_id`, `is_error`, `content` (cadena o lista de bloques `text`) |

En las líneas `assistant`, `message.model` indica el modelo (p. ej. `claude-opus-5-5`) y `message.usage` el consumo de tokens: `input_tokens`, `output_tokens`, `cache_creation_input_tokens`, `cache_read_input_tokens`, `output_tokens_details` y `server_tool_use`. El cálculo de métricas se detalla en la historia 03.

Un mismo mensaje del modelo se reparte en varias líneas `assistant` (una por bloque) que comparten `message.id`. Al sumar tokens hay que contar ese identificador una sola vez (historia 03).

### Ejemplos anonimizados

Prompt del desarrollador:

```json
{"type":"user","timestamp":"2026-11-28T11:55:52.044Z","sessionId":"<session>","isSidechain":false,"message":{"role":"user","content":"<texto del prompt>"}}
```

Razonamiento, texto y uso de herramienta del modelo (una línea por bloque):

```json
{"type":"assistant","timestamp":"2026-11-28T11:55:54.311Z","sessionId":"<session>","message":{"id":"<msg>","role":"assistant","model":"claude-opus-5-5","content":[{"type":"thinking","thinking":"<razonamiento>"}],"usage":{"input_tokens":3,"output_tokens":12,"cache_creation_input_tokens":0,"cache_read_input_tokens":0}}}
{"type":"assistant","timestamp":"2026-11-28T11:55:55.020Z","sessionId":"<session>","message":{"id":"<msg>","model":"claude-opus-5-5","content":[{"type":"text","text":"<texto visible>"}]}}
{"type":"assistant","timestamp":"2026-11-28T11:55:55.400Z","sessionId":"<session>","message":{"id":"<msg>","model":"claude-opus-5-5","content":[{"type":"tool_use","id":"toolu_<id>","name":"Bash","input":{"command":"dotnet build","description":"Build solution"}}]}}
```

Resultado de herramienta:

```json
{"type":"user","timestamp":"2026-11-28T11:55:58.900Z","sessionId":"<session>","sourceToolUseID":"toolu_<id>","message":{"role":"user","content":[{"type":"tool_result","tool_use_id":"toolu_<id>","is_error":false,"content":"<salida>"}]}}
```

Línea de sistema y metadatos (ignoradas por ahora):

```json
{"type":"system","subtype":"turn_duration","durationMs":12345,"timestamp":"2026-11-28T11:56:10.000Z","sessionId":"<session>"}
{"type":"mode","mode":"normal","sessionId":"<session>"}
{"type":"ai-title","aiTitle":"<título>","sessionId":"<session>"}
```

### Herramientas observadas

En la misma sesión: `Bash` (93), `AskUserQuestion` (27), `Write` (23), `Edit` (7), `Skill` (4), `Read`, `Glob`, `PowerShell`. Para el bocadillo se resume cada `tool_use` como `Herramienta: <argumento principal>`, buscando en este orden `command`, `file_path`, `path`, `pattern`, `url`, `query`, `description`, `skill` y `prompt`.

### Riesgos

- **Formato no documentado:** no es un contrato público y cambia entre versiones (este fichero mezcla campos de varias). Mitigación: el parser tolera campos ausentes y tipos desconocidos, y todo queda aislado en `PixelOffice.Core` (ADR-004).
- **Líneas muy grandes:** la mayor observada ocupa unos 160 KB (resultados de herramientas). Los resúmenes se recortan a 160 caracteres.

## Seguimiento en directo en Windows

### Estrategia elegida

Implementada en `PixelOffice.Core/ClaudeCode`:

1. **Descubrimiento** (`ClaudeTranscriptMonitor`): se recorren `projects\*\*.jsonl` y `projects\*\*\subagents\agent-*.jsonl` y se toman los ficheros cuya fecha de última modificación (hora local) es hoy.
2. **Instantánea de arranque:** cada transcripción de hoy se lee entera una vez y se guarda su último evento.
3. **Lectura incremental** (`TranscriptTail`): por cada fichero se recuerda el desplazamiento leído y en cada pasada solo se leen los bytes nuevos. Una línea final sin salto de línea se deja pendiente hasta que se completa. Si el fichero encoge (truncado o sustituido), se vuelve a leer desde el principio.
4. **Aviso de cambios:** un `FileSystemWatcher` sobre `projects\` (con subcarpetas, filtro `*.jsonl`) despierta el bucle en cuanto Windows notifica un cambio.
5. **Sondeo de respaldo cada 500 ms:** `FileSystemWatcher` puede perder o agrupar notificaciones (desbordamiento del búfer o metadatos que se actualizan tarde con el fichero abierto). El sondeo garantiza que una línea nueva aparece como mucho en un intervalo.
6. **Sesiones nuevas o retomadas:** las transcripciones que aparecen después del arranque se siguen desde ese momento y solo emiten eventos con `timestamp` posterior al arranque. Así, una sesión antigua retomada con `--resume` no vuelca su historial.

### Cómo se evita el bloqueo

- Los ficheros solo se abren durante cada lectura, con `FileAccess.Read` y `FileShare.ReadWrite | FileShare.Delete`. Así no se niega ningún acceso a Claude Code: puede seguir escribiendo, renombrar o borrar el fichero mientras se lee.
- PixelOffice nunca abre nada para escritura ni toca fechas (ADR-003). Los tests `SnapshotAndWatch_ShouldNotModifyAnyFileUnderClaudeDirectory` comparan el hash SHA-256 y la fecha de modificación de cada fichero antes y después.
- Si un fichero desaparece entre el descubrimiento y la lectura, se ignora en esa pasada y se reintenta en la siguiente, sin errores. Lo mismo si otro proceso lo bloquea en exclusiva un momento.
- **Prueba real de 11 minutos** (2026-11-28, 15:25–15:36): `PixelOffice.Probe` en marcha mientras esta sesión de Claude Code compilaba, editaba y lanzaba tests (79 eventos mostrados). En las 27 respuestas de herramientas del intervalo, en todas las transcripciones de `~/.claude/projects`, aparecieron **0** errores de acceso o bloqueo (`EBUSY`, `EPERM`, `EACCES`, "being used by another process").

### Latencia medida

**Prueba automatizada (desde la escritura en disco):** `ClaudeTranscriptMonitorTests` añade una línea a una transcripción y mide hasta recibir el evento. Pasa con un límite de 2 s, tanto en sesiones existentes como en sesiones creadas después del arranque.

**Medición real** (2026-11-28, 60 s de `PixelOffice.Probe` sobre esta misma sesión de Claude Code, 34 eventos en directo):

| Medida | Valor |
|---|---|
| Desde el `timestamp` del evento hasta que se imprime: mediana | 445 ms |
| Desde el `timestamp` del evento hasta que se imprime: p95 / máximo | 2007 ms / 2789 ms |
**Medición directa desde el disco** (2026-11-28, 50 s, 68 eventos): un proceso aparte sondea cada 20 ms el tamaño de la transcripción y registra cuándo crece; se compara con el momento en que Probe imprime el evento.

| Medida (escritura en disco → consola) | Valor |
|---|---|
| Mediana | 1040 ms |
| p95 | 1421 ms |
| Máximo | 1715 ms |
| Eventos por encima de 2 s | 0 |

Los casos de más de 2 s frente al `timestamp` **no** son retraso de PixelOffice: medidos desde el disco, ninguno pasa de 1,7 s. Claude Code escribe en disco con retraso respecto al `timestamp` del bloque:

- Un `tool_use` de `Bash` se escribe unos 3,3 s después de su `timestamp`, de forma muy regular (probablemente tras la comprobación de permisos previa a ejecutar).
- El texto y el razonamiento previos, y los `tool_use` de herramientas como `Edit`, llegan agrupados con el `tool_result`, cuando la herramienta termina.
- En una prueba de 11 minutos con herramientas de varios minutos, eso llevó la latencia frente al `timestamp` a una mediana de 3,3 s y un máximo de 23 s, sin que cambiase la latencia desde el disco.

Consecuencias para el producto:

- La oficina verá "Ejecutando `dotnet build`" unos segundos tarde, y en herramientas largas incluso cuando ya ha terminado. Para mostrarlo en vivo haría falta otra señal (p. ej. un hook `PreToolUse`), a valorar en la historia 02.
- La mediana de 1 s desde el disco es mayor que el intervalo de sondeo (500 ms). Probablemente `FileSystemWatcher` no avisa de los añadidos a un fichero que Claude Code mantiene abierto y todo depende del sondeo, más el coste de recorrer todas las carpetas en cada pasada. Cumple el objetivo de 2 s, pero con poco margen; candidato a optimizar (sondear solo los ficheros seguidos y descubrir ficheros nuevos con menos frecuencia).
- Algunos bloques `thinking` llegan vacíos (razonamiento no guardado en la transcripción), así que su resumen está vacío. La interfaz debería mostrar "Pensando…" en su lugar.

### Riesgos

- **Fecha de modificación con el fichero abierto:** NTFS puede actualizar tarde la fecha de modificación de un fichero que otro proceso mantiene abierto. Solo afecta a detectar que una sesión **antigua** se ha retomado hoy; las ya seguidas se leen siempre por su tamaño real.
- **Coste del sondeo:** cada pasada recorre las carpetas de proyectos y abre las transcripciones de hoy. Con decenas de sesiones activas habrá que medirlo; si hace falta, se puede ampliar el intervalo cuando no haya notificaciones.
- **Sesiones de WSL:** escriben en el `~/.claude` de Linux y no se ven desde Windows (fuera del alcance de la v1).
