# Inventario de pantallas

Claude Code, 27/11/2026, sin JC. Es toda pantalla y ventana alcanzable, por rol, con qué tecnología
está hecha y si desentona con las demás. Sirve para decidir qué migrar o restilizar.

## Contra qué ejecutable

- **Ejecutable:** compilado del HEAD `c82e945` en un clon limpio, a las 18:11:59. El último commit
  de código de ese HEAD es `9977314`, de las 11:59, así que el ejecutable es posterior.
- **Base:** `BddEventAura_Demostracion`, a 96 DPI.
- **Cuando JC vio pantallas «viejas» en la verificación larga, no era un ejecutable viejo.** La
  copia que usé en la verificación de `muestra-1` era de las 12:12:29, compilada de `9977314`, y sus
  archivos `Web\` eran idénticos byte a byte a los del HEAD. Tampoco era el respaldo, que solo entra
  si falta el runtime de WebView2 y avisa «Vista web no disponible».
- **Lo que desentona son pantallas que siguen en WinForms**, con el diseño original y los colores de
  `Tema.cs`, al lado de las vistas web nuevas. Son la mayoría de las ventanas del Organizador y del
  Administrador, la ficha del evento y la compra confirmada.
- **Mi script de arranque copiaba el ejecutable una sola vez y lo reusaba.** Esta vez no causó
  nada, pero era un riesgo. Ahora recopia del clon cada vez que abre y anota el hash.

## Actualización del 30/11 (`b01c347`)

Ejecutable compilado en un clon limpio a las 00:46. **Qué cambió de tipo:**

| Pantalla | 27/11 | 30/11 | Estado |
|---|---|---|---|
| Ficha del evento | WinForms | **Web** (`ficha-evento.html`) | T-66 hecho; T-81 |
| Compra confirmada | WinForms | **Web** (`confirmacion.html`) | T-57 hecho; T-79 (P1) |
| Eventos en revisión | Mixta | **Web** (`gestion.html`) | T-58 hecho; T-80 |
| Control de ingreso | Mixta | **Web** (`gestion.html`) | T-75 hecho; T-80 |
| Eventos del local | Web con botones WinForms | **Web** con acciones propias | **T-78 (P0)** |
| Crear administrador | WinForms con casilla | WinForms con ojos | T-70; T-84 |
| Listas de espera | WinForms, combo violeta | WinForms, selección neutra | T-71 |
| Mis entradas | Mixta | Mixta, en curso de Codex | T-67; T-85 |
| `compra.html` | Muerta | **Borrada** (`7feea25`) | T-74 cerrado |

**Conteo sobre las 36 filas:** web 20 (antes 16), WinForms 13 (antes 15), mixtas 3 (antes 5; Mis entradas y los dos
Reportes). **Pendientes de migrar o restilizar:** Mis entradas, Reportes, Solicitudes, Administrar evento, Agregar evento
y sector, Registrar local y Solicitar ser Organizador. Codex tiene sin commitear trabajo en casi todas.

## Cómo se clasifica

| Columna | Valores |
|---|---|
| Tipo | **Web**: una vista de `Visual/Web` dentro de un `PanelWeb`. **WinForms**: controles de Windows Forms. **Mixta**: una vista web y controles WinForms en la misma pantalla |
| Tokens | Las vistas web enlazan `sistema.css`; las WinForms heredan `FormularioEventAura`, que aplica `Tema.cs`. «Sí» quiere decir que usa los dos juegos de tokens que le corresponden. Hay una sola excepción: `compra.html` |
| Edad | **Nueva**: migrada o rediseñada en noviembre, con el sistema de diseño. **Vieja**: diseño original, solo recoloreada por `Tema.cs` |
| Desentona | Comparada con las vistas web vecinas del mismo recorrido |
| Demo | Si aparece en el recorrido de demostración (`Pruebas/GUION-DEMOSTRACION.md`) |
| Nota | El puntaje de la auditoría del 27/11, cuando existe |

Lo que vi en pantalla tiene captura. Lo demás está clasificado por código y figura «por código».

## Antes de iniciar sesión

| Pantalla | Tipo | Tokens | Edad | Desentona | Demo | Nota | Acción |
|---|---|---|---|---|---|---|---|
| Bienvenida | Web (`bienvenida.html`) | Sí | Nueva | No | Sí | — | — · `verificaciones/inventario-2026-11-27/pre-bienvenida.png` |
| Acceso | Web (`acceso.html`) | Sí | Nueva | No | Sí | 8,0 | — |
| Crear cuenta | Web (`alta-cuenta.html`) | Sí | Nueva | No | Sí | 7,0 | T-54, ya abierto |
| Recuperar contraseña | Web (`recuperar-clave.html`) | Sí | Nueva | No | No | 7,0 | — |
| Aviso «la base está desactualizada» | WinForms, dentro del acceso | Sí | Vieja | Poco: solo aparece si falta un script | No | — | — (por código) |
| Respaldo sin WebView2: acceso, alta, recuperación, catálogo y las demás | WinForms | Sí | Vieja | Sí, a propósito: es el plan B | No | 6,0 | — (por diseño) |

## Cliente («Mi cuenta», un solo shell de 1200 × 760)

| Pantalla | Tipo | Tokens | Edad | Desentona | Demo | Nota | Acción |
|---|---|---|---|---|---|---|---|
| Shell: barra lateral y barra superior | WinForms | Sí | Nueva | No | Sí | — | — |
| Inicio | WinForms con tarjetas | Sí | Nueva | No: tarjetas propias con los colores de la web | Sí | 7,5 | — |
| Eventos disponibles (catálogo) | Web (`catalogo.html`) | Sí | Nueva | No | Sí | 7,5 | — |
| **Ficha del evento** (portada, mapa de sectores) | WinForms | Sí | Vieja | **Sí:** tipografía y botones WinForms entre el catálogo y el armador, los dos web | **Sí** | 5,5 | **T-66 (P1)** |
| Armador del paquete | Web (`armador-paquete.html`) | Sí | Nueva | No | Sí | 7,5 | T-53, ya abierto |
| Pago | Web (`pago.html`, desde `9977314`) | Sí | Nueva | No | Sí | 6,0 | — |
| **Compra confirmada** | WinForms | Sí | Vieja | **Sí, la que más:** pasos, recibo monoespaciado y lista de entradas | **Sí, cierra la compra** | 4,0 | T-57, ya abierto (P1) |
| **Mis entradas** | **Mixta:** tarjetas web (`gestion.html`) con «Volver» y «Devolver» en WinForms | Sí | Nueva a medias | **Sí:** unos 170 px vacíos entre el título y las tarjetas; «1 entradas»; al elegir una tarjeta no se ve ningún detalle y «Devolver» sigue gris | Sí | — | **T-67 (P1)** · `verificaciones/inventario-2026-11-27/cli-mis-entradas.png` |
| Mi suscripción, con sus modales | Web (`suscripcion.html`) | Sí | Nueva | No | Sí | 6,0 | T-47, T-50 y T-51, ya abiertos |
| Verificar correo, con sesión | Web (`alta-cuenta.html`, paso del código) | Sí | Nueva | Algo: un bloque gris vacío debajo del formulario | Sí (RN-43) | 5,0 | T-64, ya abierto |
| Cambiar contraseña | Web (`cambiar-clave.html`) | Sí | Nueva | No | No | 7,0 | — |
| **Solicitar ser Organizador** | WinForms, ventana aparte de 900 × 658 | Sí | Vieja | **Sí:** formulario WinForms encima del shell, con un hueco de 100 px en el medio | No | — | **T-73 (P2)** · `verificaciones/inventario-2026-11-27/cli-solicitud-organizador.png` |
| Diálogos propios (`DialogoEventAura`) | WinForms | Sí | Nueva | No | Sí | — | — (por código) |

## Organizador

| Pantalla | Tipo | Tokens | Edad | Desentona | Demo | Nota | Acción |
|---|---|---|---|---|---|---|---|
| Inicio («Tu espacio de organización») | **WinForms** con tarjetas `DatoPanel` | Sí | Nueva | No | Sí | 7,5 | — · *la auditoría la marcó web: es WinForms* |
| Mis locales | Web (`gestion.html`) en ventana aparte | Sí | Nueva | Algo: la ventana aparte | Sí | 5,0 | T-61, ya abierto; T-52 |
| Eventos del local | Web (`gestion.html`) en ventana aparte | Sí | Nueva | Algo | Sí | 5,0 | T-62, ya abierto |
| **Administrar evento** | WinForms, 840 × 508 | Sí | Vieja | **Sí:** grilla, selector de fecha y botones WinForms | **Sí** (publicar) | 6,0 | **T-68 (P2)** |
| **Agregar evento** / **Agregar sector** | WinForms | Sí | Vieja | **Sí** | **Sí** | 4,5 a 5,0 | **T-69 (P2)** |
| **Registrar local** | WinForms, 720 × 424 | Sí | Vieja | Sí, aunque es corto y prolijo | No | — | **T-72 (P3)** · `verificaciones/inventario-2026-11-27/org-Registrar-local.png` |
| Control de ingreso | **Mixta:** formulario web (`gestion.html`) con «Volver» WinForms suelto a media altura, en ventana aparte | Sí | Nueva a medias | Algo: el botón y unos 250 px vacíos debajo del resultado; «válido», «ya ingresó» y «otro evento» se ven con el mismo estilo neutro | Sí, desde T-56 | 5,0 | **T-75 (P2)** · `verificaciones/inventario-2026-11-27/t56-ingreso-*.png` |
| **Listas de espera** | WinForms, 840 × 508 | Sí | Vieja | **Sí:** grilla WinForms y un combo violeta sólido | Sí (lista de espera) | — | **T-71 (P2)** · `verificaciones/inventario-2026-11-27/org-Listas-de-espera.png` |
| Reportes | **Mixta:** datos y gráfico web (`datos.html`) en una ventana WinForms con filtros y botones WinForms | Sí | Nueva a medias | Sí | Sí | 4,5 | T-59, ya abierto (P1) |
| Cambiar contraseña | Web | Sí | Nueva | No | No | 7,0 | — |

## Administrador

| Pantalla | Tipo | Tokens | Edad | Desentona | Demo | Nota | Acción |
|---|---|---|---|---|---|---|---|
| Inicio (panel de plataforma) | Web (`datos.html`) dentro del shell WinForms | Sí | Nueva | No | Sí | 7,0 | — |
| **Solicitudes de organizador** | WinForms, ventana aparte | Sí | Vieja | **Sí:** lista WinForms con la selección azul de Windows | **Sí** | 5,0 | T-63, ya abierto |
| Eventos en revisión | **Mixta:** lista y detalle web (`gestion.html`) con «Aprobar», «Rechazar» y «Cerrar» WinForms, en ventana aparte de 823 px | Sí | Nueva a medias | **Sí:** la vista web queda cortada a la altura del campo del motivo y los botones WinForms flotan debajo | Sí, desde T-56 | 4,0 | T-58 y T-49, ya abiertos · `verificaciones/inventario-2026-11-27/t56-revision.png` |
| Auditoría | Web (`gestion.html`) en ventana aparte de 823 px | Sí | Nueva | Algo | Sí | 5,0 | T-60 y T-49, ya abiertos |
| Reportes globales | Mixta, igual que la del Organizador | Sí | Nueva a medias | Sí | Sí | 4,5 | T-59, ya abierto |
| **Crear administrador** | WinForms (el alta web no se usa en este modo) | Sí | Vieja | **Sí:** usa la casilla «Mostrar contraseña», que T-43 sacó de todas las vistas web | No | 5,0 | **T-70 (P2)** |
| Cambiar contraseña | Web | Sí | Nueva | No | No | 7,0 | — |

## Archivos sin pantalla

- **`Visual/Web/compra.html`**, con su `compra.css` y su `compra.js`, no lo carga nadie.
- Es la única vista que enlaza `tema.css` en vez de `sistema.css`.
- Si se carga por error, desentona. **T-74 (P3):** borrarla o migrarla.

## Prioridad para migrar o restilizar

Primero lo que entra en el recorrido de demostración; adentro, por cuánto desentona:

1. **Compra confirmada:** T-57, P1. Es el final de la compra.
2. **Ficha del evento:** T-66, P1. Queda en medio de dos vistas web.
3. **Mis entradas:** T-67, P1. Es mixta y tiene el hueco arriba.
4. **Reportes:** T-59, P1. Lo muestran el Administrador y el Organizador.
5. **Solicitudes de organizador:** T-63, P2.
6. **Administrar evento y Agregar evento / sector:** T-68 y T-69, P2.
7. **Listas de espera:** T-71, P2.
8. **Solicitar ser Organizador:** T-73, P2.
9. **Crear administrador:** T-70, P2.
10. **Control de ingreso:** T-75, P2.
11. **Registrar local:** T-72, P3.
12. **`compra.html`:** T-74, P3.

**Conteo de filas:** 36 en total.
- **Web: 16.**
- **WinForms: 15.** Cuentan el shell, los diálogos y el respaldo, que no se migran.
- **Mixtas: 5:** Mis entradas, los dos Reportes, Control de ingreso y Eventos en revisión. Las dos
  últimas se vieron con la semilla de T-56.

Una fila puede ser más de una ventana: Agregar evento y Agregar sector van juntas, y los modales
cuentan dentro de su pantalla.
- **Para migrar o restilizar:** 12 pantallas, en la lista de arriba.
- **Tickets nuevos:** T-66 a T-75. T-65 es el que nombró JC, de los procesos de las pruebas.
