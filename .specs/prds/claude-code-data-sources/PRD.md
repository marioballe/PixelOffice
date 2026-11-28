# PRD: Fuentes de datos de Claude Code para PixelOffice

> **Slug**: `claude-code-data-sources`
> **Created**: 2026-11-28

## Planteamiento del problema <!-- section: problem-statement -->
Todos los módulos en directo de PixelOffice dependen de datos que hoy no sabemos interpretar con fiabilidad: el formato de las transcripciones locales de Claude Code, cómo aparecen los subagentes, cómo saber si una sesión está activa o esperando atención, y de dónde sacar el % de uso y el plan de la suscripción. Si se construye la oficina sin resolverlo antes, el desarrollador observador acabaría con personajes y estadísticas que no reflejan la realidad. Por eso es lo primero que hay que hacer.

## Módulos afectados <!-- section: affected-modules -->
- `Plantilla en directo` (de [FUNCTIONAL.md](../../FUNCTIONAL.md))
- `Bocadillos de actividad` (de [FUNCTIONAL.md](../../FUNCTIONAL.md))
- `Ficha del agente` (de [FUNCTIONAL.md](../../FUNCTIONAL.md))
- `Registro de la jornada` (de [FUNCTIONAL.md](../../FUNCTIONAL.md))
- `Avisos de atención` (de [FUNCTIONAL.md](../../FUNCTIONAL.md))
- `Pizarra de estadísticas` (de [FUNCTIONAL.md](../../FUNCTIONAL.md))

## Forma de la solución <!-- section: solution-shape -->
Al terminar, el desarrollador tiene dos cosas. La primera es una consola (`PixelOffice.Probe`) que, al lanzarla mientras trabaja con Claude Code, muestra en directo los eventos normalizados de sus sesiones del día: quién hace qué, qué subagentes hay y de quién dependen, el estado de cada sesión y un resumen de métricas. La segunda es un documento de hallazgos que explica cada fuente de datos: qué contiene, cómo se interpreta, qué fiabilidad tiene y qué riesgos implica, incluida una recomendación sobre cómo obtener el % de uso y el plan. Con eso, los PRD siguientes (esqueleto, plantilla en directo, pizarra) parten de datos verificados.

### Decisiones técnicas de alto nivel
- **Lector en `PixelOffice.Core` y consola fina** — la lectura y normalización de eventos se implementa como adaptador reutilizable en Core; `PixelOffice.Probe` (consola .NET 10) solo lo usa e imprime. Lo construido aquí se reaprovecha en la aplicación.
- **Modelo de eventos propio, aislado del formato JSONL** — Claude Code no garantiza que el formato de sus transcripciones sea estable, así que el resto de PixelOffice solo conoce eventos normalizados (ver ADR-002).
- **Seguimiento con `FileSystemWatcher` más sondeo de respaldo** — lectura incremental desde el último desplazamiento leído, abriendo los ficheros con permisos de compartición para no bloquear a Claude Code.
- **Estrictamente de solo lectura** — no se escribe nada en `~/.claude/` (ver ADR-003).
- **% de uso y plan: investigar sin comprometerse** — se puede probar la consulta a Anthropic con el token local en modo solo lectura (sin refrescar tokens ni escribir credenciales). Usarla en el producto requerirá un ADR posterior.

## Plan de historias verticales <!-- section: vertical-slice-plan -->
La funcionalidad se divide en 4 historias, cada una con valor completo:
1. **Eventos en directo de las sesiones del día** — al lanzar `PixelOffice.Probe`, el desarrollador ve aparecer en consola los eventos normalizados (mensaje, uso de herramienta, resultado) de todas sus sesiones de hoy, a medida que ocurren.
2. **Subagentes y estado de las sesiones** — la consola muestra cada subagente vinculado a su agente padre y el estado de cada sesión (activa, ociosa, terminada, esperando atención), y documenta si hacen falta hooks para detectar "esperando atención".
3. **Métricas locales del día** — la consola ofrece un resumen con los tokens del día, las herramientas más usadas y el modelo en uso por sesión.
4. **% de uso, plan y documento de hallazgos** — se investigan y prueban las fuentes posibles del % de uso y del plan, y se entrega el documento de hallazgos completo con la recomendación final.

> *Las historias detalladas se generarán con `/to-story claude-code-data-sources`.*

## Criterios de aceptación <!-- section: acceptance-criteria -->
- [ ] Con `PixelOffice.Probe` en marcha, cada evento nuevo que Claude Code escribe en una transcripción del día aparece en la consola en ≤ 2 segundos.
- [ ] La consola muestra eventos de todas las sesiones de hoy presentes en `~/.claude/projects/` y de ninguna sesión de días anteriores.
- [ ] Mientras `PixelOffice.Probe` está en marcha, Claude Code sigue escribiendo sus transcripciones sin errores de acceso a fichero (0 errores de bloqueo en una sesión de prueba).
- [ ] Ningún fichero bajo `~/.claude/` cambia de contenido ni de fecha de modificación por culpa de `PixelOffice.Probe` (se comprueba comparando con la consola parada y en marcha).
- [ ] Cuando una sesión lanza un subagente, la consola lo muestra vinculado al identificador de su agente padre.
- [ ] Para una sesión de prueba, la consola muestra correctamente cada uno de los estados (activa, ociosa, terminada y esperando atención), o el documento de hallazgos explica qué estado no se puede detectar sin hooks y por qué.
- [ ] El resumen de métricas muestra, por sesión, el modelo en uso y los tokens del día, y la lista de herramientas más usadas; los tokens coinciden con la suma de los campos de uso de la transcripción.
- [ ] El documento de hallazgos existe en el repositorio y cubre las 6 preguntas: formato JSONL, subagentes, estados, % de uso y plan, métricas locales y seguimiento en directo. Cada fuente lleva su nivel de fiabilidad y sus riesgos.
- [ ] El documento de hallazgos termina con una recomendación explícita (fuente elegida o "no disponible") para el % de uso y otra para el plan de suscripción.
- [ ] Los eventos normalizados se definen en `PixelOffice.Core` sin depender de ningún tipo de la consola, y la consola no contiene lógica de interpretación del JSONL.

## Supuestos y preguntas abiertas <!-- section: assumptions-open-questions -->
- **Supuesto**: Claude Code escribe las transcripciones de forma incremental (añadiendo líneas al final) mientras la sesión está en curso. *Status: unvalidated.*
- **Supuesto**: los subagentes dejan rastro en disco (en la transcripción padre o en ficheros propios) suficiente para vincularlos con su agente. *Status: unvalidated.*
- **Supuesto**: el desarrollador observador ejecuta Claude Code y PixelOffice en la misma máquina Windows y con el mismo usuario. *Status: unvalidated.*
- **Supuesto**: "esperando atención" se puede deducir de la transcripción (p. ej. una petición de permiso sin respuesta); si no, harán falta hooks. *Status: unvalidated.*
- **Pregunta abierta**: ¿existe una fuente local o documentada para el % de uso y el plan, o solo el endpoint no documentado que usa Claude Code?
- **Pregunta abierta**: ¿cuántos minutos sin actividad marcan el paso de sesión activa a ociosa? Se propondrá un valor en el documento de hallazgos.
- **Pregunta abierta**: ¿las sesiones lanzadas desde WSL escriben en el `~/.claude` de Linux en lugar del de Windows? En ese caso, ¿se observan en la v1?

## Fuera de alcance <!-- section: out-of-scope -->
- Cualquier interfaz gráfica: oficina, sprites, bocadillos dibujados o panel lateral. Este PRD solo entrega consola y documento.
- Instalar o configurar hooks de Claude Code de forma permanente; si hacen falta, solo se documenta cómo serían.
- Integrar en el producto la consulta del % de uso o del plan; eso requiere un ADR posterior.
- Persistir eventos o métricas en disco o en base de datos.
- *Inherited from FUNCTIONAL.md*: actividad en directo de GitHub Copilot y de modelos open source.
- *Inherited from FUNCTIONAL.md*: actuar sobre los agentes (enviar prompts, aprobar permisos, detener sesiones).
- *Inherited from FUNCTIONAL.md*: histórico y analítica más allá del día actual.
- *Inherited from FUNCTIONAL.md*: macOS y Linux.
