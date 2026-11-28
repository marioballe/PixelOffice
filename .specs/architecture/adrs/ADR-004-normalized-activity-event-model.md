# ADR-004: Modelo de eventos de actividad normalizado en PixelOffice.Core

**Status**: Accepted
**Date**: 2026-11-28
**Triggered by**: [claude-code-data-sources](../../prds/claude-code-data-sources/PRD.md) — prd
**Supersedes**: —
**Superseded by**: —
**Deciders**: Desarrollador (propietario del proyecto)

## Contexto
La v1 lee la actividad de las transcripciones JSONL de Claude Code (ADR-002), un formato interno que no está documentado como API estable y que puede cambiar entre versiones. Además, versiones futuras incorporarán otros proveedores (GitHub Copilot, modelos open source) con formatos propios. Si los módulos visuales (plantilla, bocadillos, ficha, registro, avisos, pizarra) dependieran del JSONL, cualquier cambio de formato o la llegada de un proveedor nuevo obligaría a tocarlos todos.

## Decisión
PixelOffice define en `PixelOffice.Core` un modelo propio de eventos de actividad normalizados (agente, subagente, tipo de evento, estado, métricas). Cada fuente de datos es un adaptador que traduce su formato a ese modelo, y ningún otro componente lee el formato de origen directamente.

## Alternativas consideradas
- **Consumir el JSONL directamente desde la interfaz** — más rápido al principio; descartada porque acopla toda la aplicación a un formato inestable y de un solo proveedor.
- **Adoptar un estándar externo (p. ej. OpenTelemetry GenAI)** — interoperable; descartada por ahora porque Claude Code no lo emite con el detalle por sesión necesario y añade complejidad. Se podrá revisar más adelante.

## Impacto
- **Módulos afectados**: Plantilla en directo, Bocadillos de actividad, Ficha del agente, Registro de la jornada, Avisos de atención, Pizarra de estadísticas, Despachos de proveedor.
- **Contratos modificados**: nuevo contrato interno de eventos en `PixelOffice.Core`.
- **Qué hay que revisar**: todos los PRD posteriores que consuman actividad, y la futura incorporación de Copilot u Ollama.
