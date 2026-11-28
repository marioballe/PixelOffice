# ADR-001: Aplicación de escritorio Blazor Hybrid sobre .NET 10, solo Windows

**Status**: Accepted
**Date**: 2026-11-28
**Triggered by**: [FUNCTIONAL.md](../../FUNCTIONAL.md) — functional
**Supersedes**: —
**Superseded by**: —
**Deciders**: Desarrollador (propietario del proyecto)

## Contexto
PixelOffice debe ser una aplicación de escritorio que se abra y muestre la oficina al instante. El repositorio ya contiene una solución .NET 10 (`PixelOffice.Core` + `PixelOffice.Web`, una plantilla Blazor), y el único usuario trabaja en Windows. La interfaz combina una escena en pixel art animada con elementos de texto abundantes (bocadillos, panel lateral, caja de registro y pizarra), y la lectura de datos locales (transcripciones de Claude Code) encaja bien en C#.

## Decisión
La aplicación será un host de escritorio Blazor Hybrid sobre .NET 10 para Windows (WPF + BlazorWebView o Photino), que reaprovecha la solución actual. La escena se dibuja en un canvas HTML con un motor 2D y la lógica de datos vive en C#.

## Alternativas consideradas
- **Tauri / Electron + TypeScript** — mayor ecosistema de juegos 2D; descartada porque obliga a abandonar la solución .NET existente y a llevar la lectura de datos a otro stack.
- **Motor de juego (Godot / MonoGame)** — mejor sensación de juego y rendimiento gráfico; descartada porque los elementos ricos en texto (registro, panel, pizarra) cuestan mucho más y la curva de aprendizaje es mayor.

## Impacto
- **Módulos afectados**: todos (Oficina, Ficha del agente, Registro de la jornada, Pizarra de estadísticas, etc.).
- **Contratos modificados**: ninguno todavía; el proyecto `PixelOffice.Web` (Blazor Server) se adaptará o sustituirá por un host de escritorio.
- **Qué hay que revisar**: todos los PRD que definan renderizado o empaquetado.
