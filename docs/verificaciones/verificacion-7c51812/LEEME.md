# Verificación de `muestra-4` sobre `7c51812`, 04/12/2026 (Fase 2, segunda vuelta)

Claude Code trabajó sobre un clon limpio del HEAD final de Codex, `7c51812`. La aplicación se compiló y se abrió
con `tools/IniciarDemostracion.ps1`, contra `BddEventAura_Demostracion` en `.\SQLEXPRESS`; no se usó la instancia de
Máximo. Clics y teclas reales por UI Automation, con el guardián del escritorio. Lo que se vio en pantalla se comparó
con SQL.

## Resultado: **sin tag `muestra-4`**

Las dos baterías pasaron al 100 %. JC dejó en P2 el único hallazgo de esta vuelta, **T-162**, y por eso no se
etiqueta.

| Commit | Corrida | Total | Correctas | Duración |
|---|---|---|---|---|
| `7c51812` | 1 | 500 | **500** | 12:17 a 12:24 |
| `7c51812` | 2 | 500 | **500** | 12:24 a 12:31 |

Las dos corridas fueron seguidas, con la PC libre. Logs: `C:\EA\m5\bat-7c51812-1.log` y `-2.log`, fuera del
repositorio.

## Qué se verificó ejecutando

| Tema | Resultado |
|---|---|
| Lanzador | Compiló el clon desde cero y rearmó la base: 34 eventos en el catálogo, «Problemas: ninguno». Abrió la copia en `%LOCALAPPDATA%\EventAura\Demostracion` en 7 s |
| T-161, barra de título | «Bienvenida · Demostración», «Mi cuenta · Demostración», «Eventos disponibles · Demostración», «Ficha del evento · Demostración», «Organizador · Demostración», etc. |
| T-153, catálogo | Un solo juego de filtros: buscador, «Buscar», chips y «Más filtros y orden». No asoma nada de la barra vieja (`q2-catalogo-1200`). «Mi cuenta» no se agranda (T-133, ya abierto), así que la ventana mínima y maximizada quedan cubiertas por CP-455 a 96 y 144 DPI, no por esta verificación |
| T-154, nunca una letra | El armador muestra la foto del evento (`q3-armador`) y «Agregar evento», un ícono por categoría (`q4-agregar`) |
| T-155 | «Mesas frente al escenario 1 disponible», igual que SQL (`q3-ficha-jazz`) |
| T-156 | Con la semilla de demostración no aparece «Cultural». Con una base de solo 2 eventos (`01` y `02`), los chips son Todas, Concierto y Deportivo (`q14-dos-eventos-catalogo`) |
| T-159, preventa | Se guarda en SQL (15/01/2027 20:00 y después 20:30). **El aviso de confirmación no se ve:** en la ventana real de 840 × 540, con los 3 sectores de Brisa Norte, hay que desplazarse hasta el botón, y el aviso queda arriba, fuera de la vista (`IsOffscreen=True`; `q8-tras-guardar`). Pasa a **T-162 (P2)** |
| Normalización de nombres | Alta con «juan cruz » y « riggio»: SQL guarda «Juan Cruz» y «Riggio», y la cabecera dice «Juan Cruz Riggio» (`q11-alta-datos`, `q13-cliente-nuevo-inicio`) |
| CP-104 y CP-16 | **CP-104:** solo cambia la preparación, con un titular por ronda; la contienda por el mismo QR y el conteo en SQL siguen iguales. **CP-16:** pasa el cuarto argumento y fija el respaldo nativo antes de mirar la grilla; conserva las mismas aserciones. Los demás cambios de pruebas acompañan cambios de comportamiento (muro con fotos, título con el entorno) |
| Acentos y «?» | Barrido de todos los textos de `Visual/`: 0 casos. Ningún caso en las pantallas recorridas |

## Qué no se verificó

- La ventana mínima y maximizada del catálogo: «Mi cuenta» no cambia de tamaño (T-133).
- La pantalla con escalado al 150 %.
- `EVENTAURA_BASE`: Codex no lo hizo; era opcional.

El recorrido exploratorio que siguió está en `docs/AUDITORIA-RECORRIDO-2026-12-04.md`.
