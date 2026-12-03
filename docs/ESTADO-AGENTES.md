# Estado de los agentes

**Lo escribe solo Claude Code.** Codex lo lee al empezar y reporta sus cambios de estado a JC,
que se los pasa a Claude Code para que los anote. JC puede corregirlo cuando quiera.

Antes de empezar cualquier tarea, cada agente:
1. lee este archivo y `docs/TICKETS.md`;
2. confirma que el ticket es suyo y que no está bloqueado;
3. corre `git status`.

Si el ticket no es suyo, o si hay cambios sin commitear en su zona que no son de su sesión, no toca
nada y avisa a JC.

**Documento operativo:** `Pruebas/GUION-DEMOSTRACION.md` queda a cargo de Claude Code. Es
documentación y Claude Code está ejecutando el guion; Codex no lo modifica.

Última actualización: **03/12/2026, 01:15**, por Claude Code. Lo que sigue de «Turno» está al día. **El resto del archivo es del 26/11 y vale como antecedente:** lo vigente está en `docs/TICKETS.md` y `docs/CONGELAMIENTO-2026-12-01.md`.
archivo es del 26/11 y vale como antecedente:** lo vigente está en `docs/TICKETS.md` y `docs/CONGELAMIENTO-2026-12-01.md`.

---

## Turno

| | |
|---|---|
| **Codex** | Tanda de contenido de `muestra-4` cerrada en `deab854` (03/12, 18:17): portadas, filtros, mapa, RN-55 y T-149 a T-152. **Siguiente, en este orden: T-157, T-158 y T-159 (P1, la batería no pasa), T-153 y T-154 (P2).** Después: T-160 (repetir las intermitentes con el escritorio libre), T-155, T-156 y lo que quedó en `TestResults/*.patch` (relacionados de CP-450) |
| **Claude Code** | Fase 2 de `muestra-4`, 03/12 (`docs/verificaciones/verificacion-db7904a/LEEME.md`). En pantalla, sobre `db7904a`: catálogo, filtros, orden, mapa, tope de 6, T-146, T-147 y T-149 bien; abrió T-153 a T-156. Batería sobre `db7904a` y `deab854`: **ninguna corrida al 100 %** (487/490 la mejor), con 3 fallas fijas, T-157 a T-159. **No creó el tag ni hizo push.** Corrigió la semilla: ahora siempre hay eventos «este fin de semana» |
| **JC** | Pasarle a Codex T-157 a T-159 (P1) y T-153 y T-154 (P2). Decidir T-156 y, en T-157, si se puede ajustar la preparación de CP-104. Cuando Codex termine, pedir la verificación final y el tag. **Para usar la PC mientras un agente usa el escritorio, escribir «JC» en `.escritorio.lock`** |
| **Congelamiento** | Último tag: **`muestra-3` = `b577803`**. `muestra-4` **bloqueado** por T-153, T-154 y T-157 a T-159. Contenido listo: **06/12**. Duro: **07/12**. Entrega: **10/12** |
| **Ramas** | `JC`: lo posterior a `b577803` está **sin publicar**. Último tag publicado, `muestra-3` |

---

## La foto: dónde estamos

### Código

| Qué | Estado |
|---|---|
| Funcionalidad | RF-01 a RF-22, todos construidos salvo RF-09 (Won't have), con tres perfiles: Cliente, Organizador y Administrador de plataforma |
| Reglas | 52 vigentes (RN-01 a RN-54; RN-27 y RN-42 dadas de baja). **50 de 52 cubiertas** por pruebas |
| Batería | **364 ejecuciones según Codex** (dato que pasó JC el 26/11). **El último registro que encontré en `TestResults/` es de 363 de 363**, en `etapa2-final.trx` (25/11, 10:50). CP-364 entró después, en `9b36ac6` (25/11, 23:53), y desde entonces hubo cinco commits de interfaz. No encontré el `.trx` de la corrida de 364: que Codex diga el archivo y el commit |
| Números de caso | **Hay tres repetidos:** CP-198, CP-199 y CP-200 los usan dos pruebas cada uno, y CP-364 no tiene el comentario `// CP-xx`. Lo arregla T-31, antes de congelar |
| Mutación de las defensas de seguridad | 73 de 77 mutantes detectados, sobre `65225e7` |
| Interfaz | **14 pantallas con vista web** (abajo) y el resto en Windows Forms con la reforma del 24/11 |
| Congelamiento | **No congelado.** El cronograma lo ponía el 27/11; no llega (ver «Para la entrega») |

### Las vistas web: 14 pantallas, 8 páginas

| Desde | Pantallas | Página |
|---|---|---|
| 24/11, mañana | Catálogo, reportes y panel del Administrador | `catalogo.html`, `datos.html` |
| 24/11, tarde (`8bfd820` a `cff0b4e`) | Mis entradas (historial), Mis locales, Eventos del local, Control de ingreso, Auditoría, Revisión de eventos | `gestion.html` |
| 25/11 (`889e523`, `ec1af91`, `c2f80ca`) | **Las cinco integradas:** bienvenida, acceso, alta de cuenta, recuperación de la contraseña y armador del paquete (la compra) | `bienvenida`, `acceso`, `alta-cuenta`, `recuperar-clave`, `armador-paquete` |

- `compra.html`, `compra.css` y `compra.js` quedaron sin uso desde `c2f80ca`: es T-30, B-5.
- Las capas no cambian: `PanelWeb` recibe JSON ya calculado, la página no llega al negocio ni a los
  datos.
- Desde `5b6fd5a`, `PanelWeb` carga el motor de WebView2 por reflexión, así que la falta de las DLL cae
  al respaldo (T-03, en revisión).

### Los tres bloques de diseño aplicados (26/11)

La maqueta de `docs/disenos/` está commiteada en `0d46c05`. Codex la llevó a `Visual/Web/` en tres
commits:

| Commit | Qué | Verificado |
|---|---|---|
| `b4ae003` | Resumen del armador de 320 px (antes 360) | Total y botón a la vista a 960 × 700, 860 × 640 y 960 × 560 (Claude Code, 26/11) |
| `756d106` | Lo elegido se marca en neutro (`--seleccion`), no en violeta | En la maqueta |
| `b3a0d1b` | El muro de portadas rehecho, con el velo detrás del sobrerrótulo y del pie | 4,51:1 en el peor píxel (Claude Code, 26/11) |

**Falta una línea:** el velo de los pasos del alta (T-27). La P1 no va a la aplicación (JC, 26/11).

### La auditoría visual (26/11)

`docs/AUDITORIA-VISUAL-2026-11-26.md`, commiteada en `9086be3`. Se midieron 58 casos con Playwright sin
ventana: las vistas web a 1366 × 768, a 1280 × 720 y al área estimada dentro de WebView2.

| Gravedad | Qué | Ticket |
|---|---|---|
| Alta | A-1: en el historial, cada compra ocupa una pantalla entera (choque de la clase `.entrada`) | T-28 |
| Alta | A-2: los pasos pendientes del alta por debajo de 4,5:1 | T-27 |
| Media | M-1: el gráfico de barras corta el último renglón; M-3: más de cuatro trazos violeta | T-30, decide JC |
| Media | M-4 y M-5: dos contrastes de una línea | T-29 |
| Media | M-2: el desglose del armador no entra entero a 1280 × 720 | queda así (decisión de JC) |
| Baja | B-2 y B-3, de una línea | T-29 |

Limpio: cero errores de consola, ningún desborde horizontal ni superposición real. **No se midió:** 120 y
144 DPI, hover y presionado, ni las áreas reales dentro de la aplicación.

### El documento

Lo preparado sigue valiendo: `docs/CIERRE-DOCUMENTO.md` (inventario), `docs/LISTA-PARA-MAXIMO.md` (19
marcadores `[[...]]`, 22 avisos ⏸) y `tools/Cierre/Inventario.py`. Corrido el 26/11, el inventario da 31
lugares en 11 secciones, todos marcadores o bloques que se completan con el código congelado.

**Lo que cambió desde el 24/11 y lo agranda:** las páginas de pantallas (T-10 y T-11) se habían medido
con 4 vistas web. Ahora son 14, y entre ellas están el inicio de sesión, el alta y la compra, que son las
del instructivo. Además, las herramientas de capturas escriben en controles de Windows Forms que la
compra ya no muestra (T-10; leído en el código, sin ejecutar).

### Pruebas manuales abiertas

| ID | Qué | Ticket |
|---|---|---|
| JC-R10 | Escanear dos tickets con el celular (esta PC no tiene cámara) | T-15 |
| JC-R12 | Las pantallas sin WebView2, al 100 % y al 150 %: ahora son 14, no 4 | T-16 |
| (manual de Codex) | Enter en Suscripción, porque abre un modal | T-05 |
| (del encargo del 26/11) | El armador y las cuatro pantallas de entrada a 100 % y 150 %, y el historial con dos entradas | T-33 las pasa a `docs/PRUEBAS-PENDIENTES.md` |

---

## Para la entrega (26/11)

**Supuesto:** entrega el viernes 04/12/2026, el del cronograma de `PLAN-RENOVACION-VISUAL.md`. Si la fecha
es otra, JC la corrige acá.

**Para congelar el código falta:**
- **Las fallas de antes del congelamiento:** T-28 (el historial) y T-31 (los números repetidos). Son
  chicas.
- **Lo que está hecho y no verificado:** T-02, T-03, T-21 a T-26 y T-27. Ocho tickets están en revisión
  según el código, sin reporte de Codex desde el 24/11. Verificar los que importan para la defensa
  (T-03, T-23 y T-26) exige abrir la aplicación cuando Codex no trabaja.
- **Las decisiones de JC:** T-05, T-30 y T-32.
- **La condición real: que no entre más diseño.** Desde `1d05fc2` (24/11, 11:37) hubo 37 commits, 21 de
  ellos de interfaz. Cada cambio visual después del congelamiento rehace capturas y páginas.

**Del documento, con el código congelado:**

| Trabajo | Quién | Cuánto, sin optimismo |
|---|---|---|
| T-08: dos corridas de la batería | Codex y Claude Code | Medio día. Las pruebas de interfaz necesitan el escritorio libre, así que las corridas no se superponen con nada |
| T-09: marcadores y tablas | Claude Code | Medio día |
| T-12 y T-13: diagramas y WebView2 | Claude Code | Medio día |
| T-10: capturas | Codex o Claude Code | **1 a 2 días**, si las herramientas hay que adaptarlas a las vistas web |
| T-11: páginas de pantallas | Claude Code, con revisión de JC | **2 días**: el 24/11 era lo más largo con 4 vistas web, y ahora son 14 |
| T-17: el Word | Máximo | «Una tarde» era el cálculo del 24/11. **No sé cuánto aplicó ya** de `CORRECCIONES-DOCUMENTO.md` |

**Total después del congelamiento: unos 5 días de trabajo.** Contando desde el 04/12 hacia atrás, para
llegar hay que congelar el **sábado 28/11 como tarde**, y aun así no queda margen para la revisión final
de JC ni para el ensayo de la defensa. Lo que sigue dependiendo de personas: los datos de JC (T-14) y el
Word de Máximo.

---

## Quién hace qué

| Quién | Rol | Zona que modifica |
|---|---|---|
| JC (Juan Cruz Riggio) | Decide el alcance, habla con el docente y con Máximo, hace las pruebas manuales, revisa `git status` y autoriza commits y push | Todo, a mano |
| Claude Code | Revisión, documentación, matriz de trazabilidad, planificación y encargos para Codex | `docs/`, `tools/`, `CLAUDE.md`, `AGENTS.md` |
| Codex | Implementación y pruebas automáticas | `Visual/`, `Repo/`, `Datos/`, `Pruebas/`; `BaseDatos/` y Designer solo con autorización de JC |

Los tickets (`docs/TICKETS.md`) los escribe solo Claude Code. Codex informa el avance en su
reporte final (`Pruebas/RESULTADOS-TAREAS-CODEX-<fecha>.md`).

## Observaciones de este turno

- **Codex no dejó reporte desde el 24/11.** Del 24 a la tarde al 26/11 commiteó tres tandas: las seis
  migraciones a `gestion.html`, las cinco vistas integradas y los tres bloques de diseño. Hace falta un
  reporte con lo que cubren las pruebas nuevas, el commit de la corrida de 364 y las pruebas manuales que
  salen de ahí.
- **Playwright:** el MCP configurado abre una ventana de Edge visible, y le saca el foco a Codex. Claude
  Code mide con la librería de Playwright sin ventana (`channel: 'msedge'`), y solo cuando Codex no
  trabaja con ventanas.
- **`CLAUDE.md`, «Estado actual», sigue viejo:** dice 61 casos, 73 ejecuciones y no nombra WebView2. Se
  actualiza con T-13.
- **`Generar.ps1` necesita `pymupdf`**, instalado en `D:\jc-tools`: correr con
  `$env:PYTHONPATH = 'D:\jc-tools'`.

## Qué debería hacer el próximo agente

**Codex:**
1. T-28 y la línea que falta de T-27;
2. T-31, antes de cualquier otra prueba nueva;
3. T-29, si JC lo confirma;
4. un reporte en `Pruebas/RESULTADOS-TAREAS-CODEX-2026-11-26.md` que cubra todo desde el 24/11:
   - commits;
   - corrida de la batería, con su archivo;
   - números de caso;
   - pruebas manuales;
5. avisar cuando el código pueda congelarse (T-06).

No toques `docs/`: lo que tengas que decir sobre los tickets, ponelo en tu reporte.

**Claude Code:**
1. Cuando Codex termine:
   - T-33 y T-34;
   - borrar `docs/BORRADOR-ENCARGO-CODEX-2026-11-26.md`, cuando JC confirme que Codex terminó;
   - verificar sobre el ejecutable T-03, T-23 y T-26.
2. Con T-06 cerrado: T-08 (segunda corrida), T-09 a T-13, en ese orden. Antes de T-10, probar si las
   herramientas de capturas funcionan con las vistas web.
