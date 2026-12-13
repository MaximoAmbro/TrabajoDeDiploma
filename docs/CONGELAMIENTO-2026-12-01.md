# Congelamiento del código: CONGELADO el 01/12/2026 con `muestra-2`

**Vigente (06/12): sin fecha fija.** El congelamiento lo declara JC cuando se cumple el criterio de abajo. Las fechas
del 06/12, 07/12 y 10/12 quedaron sin efecto; el cronograma se conserva como antecedente.

Lista para mirar el **30/11**. Cada renglón se contesta con **sí** o **no**, sin interpretar. Se congela
el 01/12 solo si los quince dicen sí. Con un solo no, no se congela, y JC decide qué hacer.

Escrita por Claude Code el 26/11 a pedido de JC. Los tickets están en `docs/TICKETS.md`.

## Congelado: 01/12/2026, 02:20

**`muestra-2` = `7cc5c992d5d778715787f2b40395d630e744031b`.** El último commit que toca código es `49e4976`; después hay `tools/` y `docs/`.
**15 sí y 0 no.** Batería desde un clon limpio y contra `.\SQLEXPRESS`: **414 de 414** (`docs/verificaciones/verificacion-2026-12-01/`). **P0: ninguno. P1: ninguno.**
Cerraron T-80, T-114, T-29 (B-2 y B-3), T-110, T-111, T-112, T-113 y T-115; T-52 se repitió desde cada pantalla. Nuevos, fuera de `muestra-2`: T-117 (P3), **T-118 (P2)** y T-119 (P3).
Capturas del documento: las 50 del 100 % se tomaron sobre ese código (`docs/LISTA-CAPTURAS.md`); las 2 del 150 % las hace JC.
Los renglones 3, 4, 6, 6a, 6b y 6c **se repitieron el 01/12 sobre ese código** y siguen en sí (abajo). 144 DPI: **no verificado** (`docs/PROCEDIMIENTO-150.md`). El renglón 12 (T-02) se decidió por delegación: JC lo revisa.

## Criterio vigente para congelar (JC, 06/12)

No hay fecha de entrega fija: manda la calidad. **El congelamiento lo declara JC**, y solo cuando se cumplen las
tres condiciones:

1. **Ni P1 ni P2 abiertos** en `docs/TICKETS.md`. Un P3 abierto no frena, pero queda listado en la nota de
   versión del tag para que nadie lo reporte de nuevo.
2. **Dos baterías completas seguidas al 100 %**, en un clon limpio del commit que se va a etiquetar. Una corrida
   cortada porque alguien usó el teclado o el mouse no cuenta.
3. **La guía probada por Máximo:** Máximo recorrió `docs/GUIA-PRUEBA-MAXIMO.md` en su PC, desde el tag, con
   `tools\IniciarDemostracion.ps1`, y lo que encontró quedó cerrado o anotado con prioridad.

**Versiones:**
- **`muestra-4`:** provisional, para que Máximo empiece a probar. Tiene 4 P2 conocidos (T-162 a T-165, en
  `docs/NOTAS-MUESTRA-4.md`).
- **`muestra-5`:** la candidata a definitiva. Se etiqueta solo si se cumplen las condiciones 1 y 2. La 3 se
  cumple con Máximo probando `muestra-5`.

**Estado al 10/12 (candidato a `muestra-6`; código congelado el 11/12 a la noche):**
- Condición 1: **cumplida en código.** T-182 (P2) cerrado con CP-475 y comprobado en la aplicación real; T-199 (P2,
  correo real) cerrado en código con CP-476 a CP-478 (falta la evidencia manual de JC). Sin otros P1 ni P2.
- Condición 2: **no cumplida todavía.** Sobre `2caf11b`: 528/530 y 528/530; fallan solo CP-148 y CP-408 porque la
  terminal de documentación retuvo el primer plano (no cuentan). Repetir con la PC libre.
- Condición 3: pendiente; Máximo prueba desde `muestra-6`, que crea la Sesión B.

**Estado al 09/12, 12:45 (candidato a `muestra-6`):**
- Condición 1: **cumplida.** Sin P1 ni P2. En la Sesión A se cerraron T-182, T-184 a T-187, T-189 y T-190, cada uno con
  su prueba en rojo antes del arreglo (`docs/verificaciones/sesion-a-2026-12-09/`).
- Condición 2: **cumplida** sobre `96213c1`: 522/522 y 522/522, seguidas, en clon limpio (09/12, 12:26 a 12:43).
- Condición 3: pendiente; Máximo prueba desde `muestra-6`.
- **`muestra-6` no está etiquetado:** lo etiqueta la Sesión B después de verificar en una sesión nueva.

**Estado al 13/12, 07:30: `muestra-6` creado** sobre `8a1e0e1` por la Sesión B3 (verificación independiente).
- Condición 1: cumplida. T-213 y T-214 cerrados y verificados; abiertos solo P3 (T-215 a T-217).
- Condición 2: cumplida sobre `8a1e0e1`: 546/546 y 546/546, seguidas, en clon limpio `C:\EA\vb9` (13/12, 06:30 a 06:47).
  Detalle: `docs/verificaciones/b3/LEEME.md`.
- Condición 3: Máximo prueba desde `muestra-6`. La rama `JC` quedó en `8a1e0e1` (fast-forward); `main`, sin tocar.

**Estado al 08/12, 01:00 (antecedente):**
- Condición 1: **cumplida.** T-175 (P2) cerrado y verificado en pantalla sobre `67145db`, con T-176 a T-181 (P3) y
  T-183. Quedan abiertos solo P3, listados en `docs/NOTAS-MUESTRA-5.md`, entre ellos T-184 a T-186, nuevos.
- Condición 2: **cumplida** sobre `67145db`: 513/513 y 513/513, seguidas, en clon limpio (08/12, 00:26 a 00:42).
  Detalle: `docs/VERIFICACION-MUESTRA-5-2026-12-08.md`.
- Condición 3: pendiente; Máximo prueba desde `muestra-5`.
- **`muestra-5` creado el 08/12** sobre el commit de documentación que sigue a `67145db`; entre los dos solo hay
  `docs/`, `tools/` y README. El congelamiento lo declara JC cuando se cumpla la condición 3.

**Antecedente, 06/12, 20:00:** T-175 (P2) abierto; 506/506 ×2 sobre `60e8b35`; sin tag.

**`main`:** se actualiza a la versión final **solo con el OK explícito de JC**, con fast-forward desde el tag
final (`git merge --ff-only <tag>`). Nunca con un merge que mezcle commits fuera del tag ni con `push --force`.

## Cronograma hasta la entrega (antecedente: sin efecto desde el 06/12)

JC probó `muestra-3` y la encontró vacía para una demostración: pocos eventos, sin fotos y pocos filtros. Se
agrega una tanda de contenido (`muestra-4`) y el congelamiento duro pasa del 05/12 al **07/12**.

| Fecha | Qué |
|---|---|
| **03/12 a 05/12** | **Tanda de contenido, `muestra-4`.** Claude Code: semilla de demostración con 40 eventos en ocho categorías, una portada por evento (`docs/CREDITOS-IMAGENES.md`), una sola orden para rearmarla y su comprobación por SQL. Codex, en la interfaz: filtros nuevos, orden, mapa de sectores y el tope de 6 entradas por cliente y por evento. Cuando Codex deja `.codex-listo`, Claude Code verifica en un clon limpio, corre dos baterías al 100 % y, si no queda ningún P1 ni P2, crea `muestra-4` y hace el push |
| **06/12** | **Contenido listo:** semilla, portadas, filtros y documentos de la tanda, cerrados. JC prueba con `docs/GUIA-PRUEBA-MAXIMO.md` y le pasa `muestra-4` a Máximo. Se toman las capturas nuevas (`docs/PLAN-DOCUMENTO.md`) |
| **07/12** | **Congelamiento duro:** desde ese día solo se corrigen errores bloqueantes |
| **10/12** | Entrega |

Antecedente, el cronograma del 02/12 a la noche:

| Fecha | Qué |
|---|---|
| **Noche del 02/12 al 03/12** | **`muestra-3` candidato.** Codex cierra T-144 y anota «CANDIDATO muestra-3: <hash>» en `TestResults/codex-estado.md`. Después migra a la vista web T-68, T-69 y T-73. Claude Code verifica en un clon limpio, corre dos baterías al 100 %, y si no queda ningún P1 ni P2, crea el tag y hace el push. Lo migrado que salga peor o inconsistente no entra: se etiqueta el último commit bueno. T-68, T-69 y T-73 sin migrar no bloquean |
| 03/12 a 04/12 | JC prueba con `docs/GUIA-PRUEBA-MAXIMO.md`, le pasa el tag a Máximo y hace `docs/PROCEDIMIENTO-150.md`. Se vuelven a tomar las capturas al 100 % con el tag |
| 05/12 | Congelamiento duro (pasó al 07/12) |

## `muestra-3`: CREADO el 03/12/2026, 01:10, en `b577803`

**`muestra-3` = `b57780327143307edd73c31249f8ef2c03abbad6`.** Código de Codex `e1bd119` (T-144) y documentación de la Fase 1. **Batería: 462 de 462 en dos
corridas seguidas** (la 3 y la 4), desde un clon limpio (`docs/verificaciones/verificacion-b577803/`). La corrida 2 dio
461/462 por CP-125: es T-148, P3, una carrera que ya existía; la prueba no se tocó. **El código del tag no tiene P0, P1 ni P2 abiertos.**

- T-144 cierra (acceso, alta y recuperar, con entrada real).
- **Quedan fuera** las migraciones de T-68, T-69 y T-73 (`1928744` a `b9de1b4`), que están en la rama `JC` después del tag.
  T-69 y T-73 funcionan. T-68 tiene **T-146 (P2): tildes perdidas** en Administrar evento, y como es el primer commit de los
  cuatro, ninguno entra. Sin migrar no bloquean (regla de JC). Cuando Codex arregle T-146, se verifica y se decide si va un `muestra-4` antes del 05/12.
- Riesgo aceptado: la instancia SQL de Máximo en commits viejos y en los `App.config`.

## `muestra-3`, tercer intento (02/12, `abb785d`): no se creó

Cierran T-138, T-77, T-139, T-140, T-142, T-143 y T-134. El pulido de las 10 pantallas no empeora ninguna. **Frenan:** T-144 (P2, regresión del foco del acceso: Codex)
y T-68, T-69 y T-73 (P2 por la regla de JC, porque aparecen en el guion: decide JC). **Batería: 459 de 459 en dos corridas seguidas** sobre `abb785d`, en clon limpio.

**Riesgo aceptado (JC, 02/12):** la instancia SQL de Máximo queda en commits viejos y en los `App.config`; no se reescribe el historial.

## `muestra-3`, segundo intento (01/12, `64573ae`): no se creó

T-120 a T-128, T-130, T-132 y T-89 cierran. **Quedan T-77 (P2, del 27/11, reproducido hoy) y T-138 (P2, nuevo):** el arreglo de T-131 dejó inalcanzable el menú lateral con el teclado. Los dos los arregla Codex. Aparte, son P2 «de inventario» sin decisión: T-68, T-69, T-71 y T-73 (pantallas que siguen en Windows Forms): decide JC. **Batería: 439 de 439 en dos corridas seguidas** sobre `e3653c9`, en clon limpio; una anterior se cortó porque otra ventana tomó el frente y no se cuenta.

## `muestra-3`, primer intento (01/12): no se creó

Candidato: `8f45226` (último código, `2900801`: T-117, T-118, T-119 y el pulido de Codex). **Batería: 417 de 417** en un clon limpio, en una corrida (14:09); dos corridas
anteriores dieron 416 porque otra ventana tomó el frente y la prueba se negó a enviar teclas (`docs/verificaciones/verificacion-8f45226/`).
**P0: ninguno. P1: dos, T-120 y T-126,** que ya estaban en `muestra-2`. La condición de JC era 100 % **y** ningún P0 ni P1, así que no hay tag.
Cuando Codex cierre los dos: verificar ejecutando, batería y `muestra-3`. El congelamiento definitivo es el 05/12.

## Segunda vuelta de los renglones 3, 4, 6, 6a, 6b y 6c: 01/12, sobre `muestra-2`

Claude Code, ejecutando el `Visual.exe` de un clon limpio del tag (`7cc5c99`, producto `49e4976`), base `BddEventAura_T56_Demostracion`, 96 DPI.
Salidas en `docs/verificaciones/congelamiento-2026-12-01/`. **Los seis siguen en sí.**

| # | Qué se midió | Resultado |
|---|---|---|
| 3 | Copia sin `itext*.dll` (0 archivos), Reportes globales, **Exportar PDF** | «Falta un archivo necesario para generar el PDF. Repará la carpeta de EventAura y volvé a exportar.» `errores.log`: 1.925.732 bytes antes y después |
| 4 | Área cliente de Reportes | Organizador 1100 × **720** (ventana 759). Administrador, dentro del panel, 1184 × **721** |
| 6 | Texto sobre la foto, sin ventana, 4 pantallas de entrada y 3 tamaños | Peor texto **4,51:1** en las doce; ninguno por debajo |
| 6a | Cuenta nueva sin verificar | Aviso de RN-43, **Verificar correo**, código, «Correo verificado. Ya podés iniciar la compra.» y compra **Confirmada** (EA-000337), en el mismo proceso |
| 6b | Recorrido del pago, dos veces seguidas | EA-000335 y EA-000336, Confirmadas. El proceso sigue; registro de cierres 3 → 3 |
| 6c | Ojos, cambio de contraseña, suscripción, armador y agotados | Ojos: acceso 1, alta 2, recuperación 2, cambio 3; casillas 0. Cambio dentro de «Mi cuenta». Suscripción y armador web. El único agotado, último de los 25 |

**Pero apareció algo que esas condiciones no miraban:** la auditoría de seguridad encontró dos P1 en `muestra-2`, **T-120** y **T-126**
(`docs/AUDITORIA-SEGURIDAD-2026-12-01.md`). T-126 toca el renglón 6b: la aplicación se cierra sola al vencer la inactividad, y es compatible con T-38.
**`muestra-2` sigue siendo el tag que era, con dos P1 conocidos después.**

## Estado al 30/11, 22:40 (antecedente)

Claude Code, sobre `6261e43`, ejecutando la aplicación desde un clon limpio. **No se congela: 13 sí y 2 no** (renglones 11 y 12).
Son quince renglones: 12 numerados y tres con letra. **Batería: 407 de 407. P0: ninguno. P1 abiertos: dos.** `muestra-2` no se creó.
Los renglones 3, 4, 6, 6a, 6b y 6c no se repitieron: valen con la fecha que dice cada uno.

| Ticket | Qué |
|---|---|
| T-80 | Esc no responde en Mis locales recién abierta: regresión de `30289d6`, en la misma tanda que arregló las otras cuatro |
| T-114 | Desde las tarjetas no se llega a la lista de espera de un evento agotado (RF-10). Encontrado al tomar las capturas |

T-103, T-104, T-105, T-106, T-107 y T-86 cerraron. P2 nuevos: T-110 a T-113 y T-115.

**Decisiones de JC (30/11):** el congelamiento pasa al **03/12** y entran solo T-103 a T-107, T-80 y T-86. T-83, T-84, T-87 y T-88 quedan como mejoras futuras.
T-05 se cierra sin más cambios. De T-29 se hacen B-2 y B-3 (Codex). 144 DPI: no verificado hasta que JC lo haga (`docs/PROCEDIMIENTO-150.md`).

**Decisiones delegadas por JC (01/12):** T-114 entra, y como P2 entran T-110, T-111, T-112, T-113 y T-115. Quedan afuera T-116, T-108, T-109, T-92, T-83, T-84, T-87 y T-88.
T-02: decidida por delegación; JC la revisa (renglón 12). **El congelamiento ocurre cuando Claude Code crea el tag `muestra-2`**, no en una fecha.

## Las quince condiciones

**A. Fallas que hoy están abiertas.** Las comprueba Claude Code **ejecutando la aplicación**, no
leyendo el código ni el reporte de Codex. Se usa el método de `docs/VERIFICACION-EJECUTABLE-2026-11-26.md`.

| # | Ticket | Se mira así | ¿Sí? |
|---|---|---|---|
| 1 | T-26 | Como Paula, desde «Mi cuenta» sin agrandar la ventana: Eventos disponibles → Ver entradas (Duki) → Armar paquete → Continuar al pago → Pagar. Termina con la compra **Confirmada** en la base. **Sí**, con «Muestra de cine rosarino»: EA-000335, Confirmada, con su PDF (`6261e43`) |
| 2 | T-26 | En esa ventana de 1200 × 760 se ven **enteros**: las tarjetas del catálogo con «Volver» y «Ver como tabla», «Armar paquete» en la ficha, y el total y «Continuar al pago» en el armador. **Sí:** «Ver entradas» termina en y = 657 y la vista en 677 (T-86); «Armar paquete», el total y «Continuar al pago», a la vista (`6261e43`) |
| 3 | T-22 | En una copia sin `itext*.dll`, «Exportar PDF» de Reportes **no** dice «Ocurrió un error inesperado», y `errores.log` no crece. **Sí**, ejecutado sin `itext*.dll`: dice qué falta y el registro crece 0 bytes (`f73472b`) |
| 4 | T-36 | `frmReportes`, abierto, tiene `ClientSize.Height` de **790 o menos**. **Sí:** la ventana mide 759 px de alto en pantalla; el diseño, 720 (30/11) |
| 5 | T-28 | En el historial web, con una compra de dos entradas, los dos renglones y «Devolver» se ven **juntos, sin desplazar**. **Sí:** dos entradas en y = 585 y 628 y «Devolver» en 662, de 799; un solo «Devolver» (`f73472b`) |
| 6 | T-27 | En los pasos del alta, el texto sobre la foto tiene contraste de **4,5:1 o más**, medido con Playwright sin ventana. **Sí:** peor texto 4,51:1, en las 4 pantallas de entrada a 3 tamaños (`f73472b`) |
| 6a | T-39 | Con una cuenta que salió del alta sin verificar: desde el aviso de RN-43 se pide el código, se verifica y se compra **sin cerrar sesión**. **Sí**, 26/11 (`06a9451`). No se repitió el 30/11 |
| 6b | T-38 | O el cierre inesperado tiene causa con archivo y línea y está corregido, o JC repitió dos veces el recorrido del pago con el registro de cierre de T-38 y la aplicación no se cerró. **Sí**, por decisión de JC del 27/11 («no reproducible fuera del depurador»). T-52 es una explicación probable, no probada (T-38) |
| 6c | T-43 y T-44 | Verificados ejecutando la aplicación: el ojo en las cuatro pantallas de contraseña (sin la casilla web), el cambio de contraseña dentro de «Mi cuenta», «Mi suscripción» web, el armador y el catálogo con los agotados al final. **Sí**, 26/11. Quedan los ojos sin ícono de Crear administrador (T-84) |

**B. Pruebas automáticas.**

| # | Ticket | Se mira así | ¿Sí? |
|---|---|---|---|
| 7 | T-31 | CP-359 **pasa**. **Sí**: pasa sola y en la batería del HEAD (30/11) |
| 8 | T-06 | Hay un registro de batería completa en `TestResults/` que cumple tres cosas: **cero fallas**, el hash anotado es igual a `git rev-parse HEAD`, y se corrió después del último commit que toca `Visual/`, `Repo/`, `Datos/` o `Pruebas/`. **Sí:** 414 de 414 sobre `7cc5c99`, en un clon limpio y contra `.\SQLEXPRESS`; registro en `docs/verificaciones/verificacion-2026-12-01/`. El último commit de código es `49e4976` |
| 9 | — | Cada prueba nueva desde el 24/11 tiene su fila en `docs/04-casos-prueba.md`, y ningún `CP-xx` se repite en los `[TestMethod]`. **Sí** sobre `49e4976`: CP-407 a CP-409 registradas, sin números repetidos |

**C. Decisiones de JC, anotadas en `docs/TICKETS.md`.** Cuando la decisión es hacer algo, ese algo cuenta
recién cuando está hecho y comprobado como en A.

| # | Ticket | Se mira así | ¿Sí? |
|---|---|---|---|
| 10 | T-05 | Codex entregó la lista de puntos, JC decidió cuáles entran, y los que entran están hechos. **Sí:** JC lo cerró el 30/11 sin más cambios |
| 11 | T-37 y T-29 | Está anotado: si el alta y la recuperación avisan sin la vista web, y si los cuatro hallazgos de T-29 entran. Si entran, están hechos. **Sí:** T-37 y T-29 hechos; B-2 y B-3, comprobados en la aplicación (`49e4976`) |
| 12 | T-02 | O bien `CapturarReforma.ps1` tiene el parámetro del respaldo y se corrió a 144 DPI, o bien JC anotó que los dos quedan declarados como no hechos. **Sí:** el parámetro `-Respaldo` existe (`1897a98`) y el respaldo a 144 DPI queda declarado **no verificado**; T-02 se cierra así. Decidida por delegación el 01/12; JC la revisa |

**Y además**, que no es una condición más: `git status` muestra limpias `Visual/`, `Repo/`, `Datos/` y
`Pruebas/`, salvo los dos `App.config` protegidos. Si no, el hash del renglón 8 no es el código que se entrega.

## Lo que no hace falta para congelar

- **T-32 (P4, una sola tabla).** Entra solo si los quince renglones están en sí antes del 29/11. Si entra,
  los renglones 8 y 9 se vuelven a mirar después.
- **Se hacen con el código ya congelado:** T-04 (la carpeta de la defensa) y T-08 a T-13 (batería final,
  marcadores, capturas, páginas, diagramas y arquitectura).
- **Las pruebas manuales de JC:** T-15 (escanear los tickets) y T-16 (las pantallas sin WebView2).

## Cuidado con los tiempos

- **Los renglones 1 a 6c necesitan el escritorio.** Claude Code no puede ejecutarlos mientras Codex trabaja
  con ventanas, así que el 30/11 tiene que haber un rato en que Codex esté parado. Lo mismo vale para la
  batería del renglón 8, que abre formularios reales.
- **Si el congelamiento se corre, el tiempo sale del documento.** La entrega del 10/12 no se mueve, así que
  cada día de atraso es un día menos para T-08 a T-13 y para la tarde de Máximo en Word (T-17).
