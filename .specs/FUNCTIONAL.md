# Documento funcional

> **Status**: Living document. Last updated: 2026-11-28.

## Propósito <!-- section: purpose -->
Quien trabaja a diario con Claude Code suele tener varias sesiones abiertas a la vez, cada una lanzando subagentes. Saber qué está haciendo cada una, cuál espera una respuesta y cuánto uso de la suscripción se lleva consumido obliga hoy a ir de terminal en terminal y a consultar comandos sueltos. No hay ningún sitio donde verlo todo de un vistazo.

PixelOffice resuelve esa falta de visibilidad para un único desarrollador que usa Claude Code en su propia máquina. Representa su actividad en directo como una oficina en pixel art: cada sesión y cada subagente es un empleado que trabaja en su puesto, cuenta lo que hace y deja constancia de todo en un registro de la jornada. La ambientación es una oficina corporativa con tono de comedia, inspirada en el humor de la serie *The Office*, con personajes, nombres y arte originales.

## Roles de usuario <!-- section: user-roles -->
| Rol | Tareas principales | Frecuencia |
|---|---|---|
| Desarrollador observador | Ver de un vistazo qué sesiones y subagentes de Claude Code están trabajando y en qué; detectar cuándo un agente necesita su atención; seguir en detalle el trabajo de un agente concreto; consultar el consumo de su cuenta | diaria |

## Módulos / áreas funcionales <!-- section: modules-functional-areas -->
- **Oficina** — vista general en pixel art con una sala principal tipo coworking, al menos dos despachos de proveedor, una zona de descanso y la pizarra. Es lo primero que se ve al abrir la aplicación.
- **Plantilla en directo** — detecta las sesiones de Claude Code activas y las recientes del día, junto con sus subagentes, y las convierte en personajes con su estado (trabajando, pensando, esperando atención, ocioso, terminado).
- **Bocadillos de actividad** — frase corta sobre cada personaje que resume su acción actual ("Editando Program.cs", "Ejecutando dotnet build", "Pensando...").
- **Ficha del agente** — panel lateral que se abre al hacer clic en un personaje con su actividad completa en directo: mensajes, herramientas usadas, ficheros tocados, subagentes lanzados y estado.
- **Pizarra de estadísticas** — pantalla de la oficina con las métricas de la cuenta: sesiones y subagentes activos, tokens del día, herramientas más usadas y modelo en uso. Muestra también el % de uso y el plan de suscripción cuando exista una fuente fiable; si no, indica "no disponible".
- **Registro de la jornada** — caja de diálogo inferior, al estilo de un juego clásico, con cada evento de actividad (hora, agente y resumen). Se filtra por el agente seleccionado.
- **Despachos de proveedor** — un despacho por proveedor de modelo (Claude, GitHub Copilot y open source) en el que se sienta su jefe, que refleja el estado del proveedor. En la v1 solo funciona el de Claude; los demás aparecen cerrados.
- **Avisos de atención** — marca visual sobre el personaje (p. ej. "!") cuando su sesión está esperando una respuesta o un permiso del desarrollador.

## Flujos de extremo a extremo <!-- section: end-to-end-flows -->
### Echar un vistazo a la jornada
1. El Desarrollador observador abre la aplicación y aparece la **Oficina**.
2. **Plantilla en directo** coloca en el coworking un personaje por cada sesión activa o reciente del día, con sus subagentes al lado; las sesiones inactivas aparecen en la zona de descanso.
3. **Bocadillos de actividad** muestra sobre cada personaje lo que hace ahora mismo.
4. **Registro de la jornada** va añadiendo cada evento en la caja inferior.
**Resultado**: en unos segundos el desarrollador sabe cuántos agentes trabajan, en qué y cuáles están parados, sin abrir ninguna terminal.

### Seguir a un agente concreto
1. El Desarrollador observador hace clic en un personaje de la **Oficina**.
2. **Ficha del agente** abre el panel lateral con la actividad en directo de esa sesión o subagente.
3. **Registro de la jornada** se filtra para mostrar solo los eventos de ese agente.
4. El desarrollador cierra el panel y la oficina vuelve a la vista general.
**Resultado**: el desarrollador ve el detalle completo de lo que está haciendo un agente sin perder de vista la oficina.

### Un agente reparte trabajo a sus subagentes
1. Una sesión de Claude Code lanza un subagente mientras el Desarrollador observador mira la **Oficina**.
2. **Plantilla en directo** hace aparecer un nuevo personaje junto al de la sesión principal.
3. **Bocadillos de actividad** y **Registro de la jornada** muestran lo que hace el subagente.
4. Cuando el subagente termina, su personaje entrega el resultado y se marcha.
**Resultado**: el reparto de trabajo entre agente y subagentes se ve como movimiento real en la oficina.

### Un agente necesita atención
1. Una sesión se queda esperando una respuesta o un permiso.
2. **Avisos de atención** marca su personaje con "!" y **Registro de la jornada** lo anota.
3. El Desarrollador observador ve el aviso en la **Oficina** y responde en su terminal (PixelOffice no actúa sobre la sesión).
**Resultado**: ninguna sesión se queda bloqueada sin que el desarrollador se entere.

### Consultar el consumo de la cuenta
1. El Desarrollador observador mira la **Pizarra de estadísticas**.
2. La pizarra muestra las métricas del día y, si hay fuente disponible, el % de uso y el plan de suscripción.
**Resultado**: el desarrollador sabe cuánto lleva consumido sin ejecutar ningún comando.

## Glosario <!-- section: glossary -->
- **Agente** — una sesión de Claude Code iniciada por el desarrollador; en la oficina es un personaje.
- **Subagente** — trabajo que un agente delega en otra instancia de IA dentro de su misma sesión; en la oficina es un personaje vinculado a su agente.
- **Sesión activa** — sesión que ha generado actividad en los últimos minutos.
- **Sesión reciente** — sesión del día actual que ya no está activa; se muestra ociosa en la zona de descanso.
- **Evento de actividad** — cada cosa observable que hace un agente: un mensaje, el uso de una herramienta, el lanzamiento o fin de un subagente, una espera de atención.
- **Bocadillo** — resumen de una línea del evento de actividad más reciente de un personaje.
- **Proveedor** — empresa o familia de modelos de IA (Claude, GitHub Copilot, open source); cada uno tiene su despacho.
- **Jefe de despacho** — personaje que representa a un proveedor y refleja su estado.
- **Esperando atención** — estado de un agente que no puede continuar sin una respuesta o un permiso del desarrollador.
- **% de uso** — proporción consumida del límite de la suscripción en la ventana de tiempo vigente.
- **Plan de suscripción** — modalidad contratada de la cuenta de Claude (p. ej. Pro o Max), que determina sus límites de uso.

## Fuera de alcance <!-- section: out-of-scope -->
- Actividad en directo de GitHub Copilot y de modelos open source: sus despachos se ven, pero cerrados, en la v1.
- Actuar sobre los agentes: enviar prompts, aprobar permisos o detener sesiones. PixelOffice solo observa.
- Conversaciones de claude.ai web o de la aplicación de escritorio de Claude; solo se observa Claude Code.
- Varios usuarios, o cuentas de otras máquinas.
- Histórico y analítica más allá del día actual.
- macOS y Linux; la v1 es solo para Windows.

## Índice de PRDs activos <!-- section: active-prds-index -->
- [claude-code-data-sources](./prds/claude-code-data-sources/PRD.md) — Verificar e interpretar las fuentes de datos de Claude Code (transcripciones, subagentes, estados, uso y plan) antes de construir la oficina.
