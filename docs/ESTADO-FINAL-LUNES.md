# Estado final, lunes 14/12/2026

Escrito por Claude Code (terminal de código) a las 05:10 del 14/12, en la rama `JC-ajustes`, que salió del tag
`muestra-9`. JC viaja: todo lo que hace falta saber está acá y en los archivos que se citan.

## REPORTE (≤10 líneas)

1. **Se presenta `muestra-9`** (código `0ff68df`, 570/570 ×2, verificado por la B3). `JC-ajustes` reemplaza a esa
   versión solo si la B3 la verifica y crea un tag nuevo; si no, nada cambia para la defensa.
2. **T-239 (P2 de JC), Mis entradas:** con dos o más pedidos, el clic en otro pedido no cambiaba las entradas. Solo
   respondía el nombre del evento. Ahora responde toda la tarjeta y el teclado (Tab y Enter). CP-521, con entrada real y
   SQL: rojo sin el arreglo, verde con él.
3. **T-229, Iniciar sesión:** Tab va de Mail a Contraseña. Las capturas mostraron que el primer arreglo corría el
   formulario 2 a 3 px; quedó corregido. CP-522, rojo → verde en las dos partes.
4. **T-240, botones web:** esquinas de 4 px (tarjetas 6 px) y una sombra suave, solo con CSS. En 50 capturas antes y
   después solo cambian las esquinas y las horas.
5. **Baterías:** 572/572 dos veces en un clon limpio de GitHub (`d97b1bf`). Además rompí cada arreglo a propósito y su
   prueba dio rojo (`docs/verificaciones/ajustes/`).
6. **Descartado:** T-210 (pide cambiar alturas y mueve controles), espaciados y alineaciones, y `Tema.cs` (Windows
   Forms queda igual). La pasada «al mínimo» no se pudo hacer: la herramienta de capturas no achica la ventana.
7. **Falta de JC:** los datos marcados «DATO JC» del documento (`docs/LISTA-FINAL-PARA-MAXIMO.md`, rama `JC-docs`) y
   pasarle a Máximo, en privado, la contraseña de aplicación del correo real.
8. **Falta de Máximo:** leer `docs/EMPEZAR-ACA.md` y hacer las tres vueltas de ensayo que propone.

## Qué tag se presenta

| Situación | Tag |
|---|---|
| La B3 no etiquetó `JC-ajustes` | **`muestra-9`**; respaldo `muestra-8` (mismo código) |
| La B3 verificó `JC-ajustes` y creó un tag nuevo | Ese tag; respaldo `muestra-9` |

El README del tag más nuevo lo dice en su primera línea.

## Commits de `JC-ajustes`

| Commit | Qué |
|---|---|
| `f40b64e` | T-239 Mis entradas: toda la tarjeta elige el pedido; CP-521 |
| `15e91fc` | T-229 Tab de Mail a Contraseña; CP-522 y 118/118 pruebas vecinas |
| `126704c` | Log de CP-521 sin una ruta local |
| `0c06043` | T-229: el renglón conserva su alto y el formulario no se corre |
| `d97b1bf` | T-240 relieve de los botones (CSS) |
| `aa51633` | Baterías, rojos, matriz, CAMBIOS, TICKETS y REANUDAR |
| siguientes | `EMPEZAR-ACA.md`, este archivo y `docs/verificaciones/b3/LISTO-PARA-B3-AJUSTES.txt` |

## Tickets que siguen abiertos

- T-210 (P3): el resumen del armador a 1200 × 790 corta el último renglón, que se alcanza con la barra.
- P3 viejos de la lista de `docs/TICKETS.md`: T-109, T-116, T-133, T-135, T-136 y otros. No se tocaron en esta tanda.
- Los datos del documento (T-14, de JC).

## Para tener en cuenta

- `docs/verificaciones/ajustes/cp521-rojo.log` se publicó primero (en `f40b64e`) con una ruta temporal de Windows que
  incluye el usuario de la PC. Se sacó en `126704c`, pero queda en el historial porque no se reescribe sin force-push.
- Los guiones (`GUION-PRESENTACION`, `GUIA-PRUEBA-MAXIMO`) siguen escritos para `muestra-9`, con 570 pruebas. Si se
  presenta un tag nuevo, la cifra pasa a 572 y T-229 deja de ser un límite. Ninguno de los pasos del guion cambia.
