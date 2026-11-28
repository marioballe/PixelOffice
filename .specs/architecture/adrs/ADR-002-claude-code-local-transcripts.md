# ADR-002: Transcripciones locales de Claude Code como fuente de actividad de la v1

**Status**: Accepted
**Date**: 2026-11-28
**Triggered by**: [FUNCTIONAL.md](../../FUNCTIONAL.md) — functional
**Supersedes**: —
**Superseded by**: —
**Deciders**: Desarrollador (propietario del proyecto)

## Contexto
PixelOffice tiene que mostrar en directo lo que hace cada sesión y subagente de Claude Code. Claude Code escribe en tiempo real cada sesión como un fichero JSONL en `~/.claude/projects/<proyecto>/<sesión>.jsonl` (mensajes, uso de herramientas y subagentes), sin necesidad de configurar nada. Copilot y los modelos open source quedan fuera de la v1. El % de uso y el plan de suscripción no están en esas transcripciones.

## Decisión
La v1 obtiene la actividad leyendo en modo seguimiento (tail) las transcripciones locales de Claude Code. El % de uso y el plan se obtienen de una fuente que hay que investigar; si no existe una fiable, la pizarra muestra "no disponible".

## Alternativas consideradas
- **Hooks de Claude Code que envíen eventos a PixelOffice** — eventos más estructurados; descartada como fuente principal porque obliga a configurar cada proyecto o la configuración global y no cubre las sesiones ya abiertas. Puede servir como complemento más adelante (p. ej. para detectar "esperando atención").
- **API de Anthropic / telemetría OpenTelemetry** — no ofrece la actividad por sesión con el detalle necesario; descartada para la actividad, aunque podría servir para el consumo.

## Impacto
- **Módulos afectados**: Plantilla en directo, Bocadillos de actividad, Ficha del agente, Registro de la jornada, Avisos de atención, Pizarra de estadísticas.
- **Contratos modificados**: depende del formato JSONL de Claude Code, que no está documentado como API estable; hay que aislarlo tras un adaptador.
- **Qué hay que revisar**: PRD de seguimiento de sesiones y PRD de la pizarra (investigación de la fuente de uso).
