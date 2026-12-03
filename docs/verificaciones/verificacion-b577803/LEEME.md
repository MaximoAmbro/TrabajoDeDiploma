# Verificación de `muestra-3` (`b577803`), 03/12/2026

Claude Code, en clones limpios: `b577803` (código de Codex `e1bd119`, T-144) y `b9de1b4` (migraciones de T-68, T-69 y T-73).
Base `BddEventAura_T56_Demostracion` en la instancia local. Nunca la de Máximo. Entrada real con la guarda de escritorio
(UI Automation para leer y SendInput para escribir) y consultas SQL antes y después.

| Qué | Resultado | Evidencia |
|---|---|---|
| T-144, acceso | Sin hacer clic, «abc» queda en «Mail» | `V9.ps1`, `t144-acceso.png` |
| T-144, recuperar | Sin hacer clic, «abc» queda en «Mail» | `t144-recuperar.png` |
| T-144, alta | Paso 1: el foco está en la opción de perfil. Paso 2: «Abc» queda en «Nombre» | `V10.ps1`, `t144-alta-datos.png` |
| T-69, Agregar evento (`b9de1b4`) | Evento 0 → 1: Borrador, 20/12/2026 21:00, Concierto | `V12.ps1`, `v12-evento-lleno.png` |
| T-69, Agregar sector | Sector 0 → 1: `Platea verificacion\|120\|15000.00`. Publicar → Publicado | `V14.ps1`, `v14-*.png` |
| T-68, Administrar evento | **T-146 (P2):** «todav?a» y «Agreg?» en un evento sin sectores. T-147 (P3): el aviso tapa «Cambiar portada» | `V13.ps1`, `v13-administrar.png`, `v14-publicado.png` |
| T-73, Solicitar ser Organizador | Foco en «Responsable». CUIT `301`: «El CUIT no es válido…» debajo del campo; solicitudes 4 → 4 | `V15.ps1`, `v15-*.png` |
| Recorrido de la guía sobre `b577803` | Armador, Pago (reserva 1 y, con Esc, 0), Mis entradas, Solicitud, Control de ingreso («El código no existe.») y Reportes (Generar). Sin «error inesperado» | `R1.ps1`, `r-*.png` |

**Batería sobre `b57780327143307edd73c31249f8ef2c03abbad6`:** corrida 1, 462/462. Corrida 2, 461/462: CP-125 «Reserva vencida activa prioridad»
(T-148, una carrera de milisegundos que ya existía; no se tocó la prueba). **Corridas 3 y 4, seguidas: 462/462 y 462/462.**
Los logs y los TRX están anonimizados: `[REPO]`, `[TRABAJO]`, `[PC]`, `[USUARIO]` e `[INSTANCIA]`.

**Por qué el tag no va en `b9de1b4`:** T-146 está en `1928744`, el primero de los cuatro commits de migración. El último
commit bueno anterior es `b577803`, con el código de `e1bd119` y la documentación de la Fase 1.
