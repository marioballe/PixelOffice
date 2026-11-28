# ADR-003: PixelOffice es un observador de solo lectura

**Status**: Accepted
**Date**: 2026-11-28
**Triggered by**: [FUNCTIONAL.md](../../FUNCTIONAL.md) — functional
**Supersedes**: —
**Superseded by**: —
**Deciders**: Desarrollador (propietario del proyecto)

## Contexto
PixelOffice existe para dar visibilidad. Permitir que actúe sobre las sesiones (enviar prompts, aprobar permisos, detenerlas) multiplicaría la complejidad y el riesgo: cualquier acción errónea afectaría al trabajo real del desarrollador.

## Decisión
PixelOffice solo lee: nunca escribe en las transcripciones ni en la configuración de Claude Code, y nunca envía órdenes a las sesiones. Como mucho avisa visualmente cuando un agente está esperando atención.

## Alternativas consideradas
- **Observa + atajos (abrir terminal o repo)** — utilidad moderada; se pospone, no se descarta para versiones futuras.
- **Control completo** — descartada por su complejidad y riesgo.

## Impacto
- **Módulos afectados**: Ficha del agente y Avisos de atención (solo informan).
- **Contratos modificados**: acceso de solo lectura a `~/.claude/`.
- **Qué hay que revisar**: cualquier PRD futuro que proponga acciones sobre las sesiones.
