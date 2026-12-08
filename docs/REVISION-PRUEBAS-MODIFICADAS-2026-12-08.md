# Revisión de las pruebas modificadas por Codex (`60e8b35` → `67145db`)

Claude Code, 08/12/2026, a pedido de JC. Leí el código y no ejecuté nada: comparé con `git diff 60e8b35 67145db --
Pruebas/` las cuatro pruebas que Codex cambió al cerrar la tanda, y además `127c6f8` (T-175), que reescribe una
comprobación de CP-75.

El criterio es si la prueba sigue exigiendo lo mismo: la misma aserción sobre el mismo estado, con la misma clase de
entrada (real o simulada). Se debilita si tiene menos pasos o menos aserciones, si una espera puede ocultar un fallo o
si pasa a una ruta simulada.

**Resultado: ninguna se debilitó.** Las 19 líneas borradas de `Pruebas/` en la tanda son textos o comportamientos que el
producto cambió a propósito (T-175, T-176, T-177 y T-179), y cada una tiene una comprobación igual o más estricta en su
lugar. No hace falta ningún ticket P2. Para CP-428 queda un pedido de evidencia, T-190 (P3).

## Por prueba

| Prueba | Qué cambió | Veredicto |
|---|---|---|
| **CP-116** (`PruebasTextoBotones.cs`, botones que no recortan su texto) | Los textos de prueba de `btnDevolver` pasan de «Devolver 1 entrada(s)» y «Devolver 6 entrada(s)» a «Devolver 1 entrada» y «Devolver 6 entradas», los textos reales desde T-179 | **Igual de exigente.** La medición del ancho no cambió y sigue probando el texto más largo posible, el del máximo de entradas |
| **CP-118** (`PruebasListaEsperaCliente.cs`, fila «liberado») | Antes exigía un diálogo «Lista de espera» con el nombre del evento al iniciar sesión. Ahora exige que **no** aparezca ningún diálogo (`DialogosPrueba.Comprobar` registra error ante cualquier diálogo inesperado) y que el aviso de Inicio (`avisoDisponibilidadCliente`) esté visible y contenga el nombre del evento | **Igual de exigente, adaptada a T-176.** Mismo estado (cupo liberado), misma entrada (`PerformClick` antes y después) y la misma condición: el aviso nombra el evento. Suma una comprobación (que se vea). Las otras cinco filas no cambiaron |
| **CP-357** (`PruebasInteraccionPantallas.cs`, teclado y geometría de 26 ventanas) | Antes de buscar los paneles de cada formulario espera el evento `Shown`, porque Agregar evento y Agregar sector agregan su `PanelWeb` en `Shown`. `Esperar` falla por tiempo si `Shown` no llega | **Igual de exigente.** No saca pasos ni aserciones: espera el momento en que la ventana está armada. Antes podía medir el respaldo nativo durante el cambio a WebView2, que no es lo que ve el usuario. Lo que el usuario ve en esa transición ya figura como limitación en el guion («usar el teclado durante la transición») |
| **CP-428** (`PruebasInteraccionPantallas.cs`, barra del Organizador al cambiar de ancho, T-89) | Antes comparaba el cuadro tomado apenas después de agrandar la ventana con el de un repintado completo. Ahora toma ese mismo cuadro y, después de `DwmFlush`, otro con el cambio de tamaño ya presentado. Compara el presentado con el repintado (también tras `DwmFlush`). La diferencia entre el inmediato y el presentado solo se escribe en la salida | **Igual de exigente en lo que ve el usuario, con una salvedad.** El defecto de T-89 son píxeles viejos que quedan hasta un repintado completo: siguen en el cuadro presentado y la aserción los detecta. Lo que dejó de fallar es una diferencia que dura menos de un cuadro de DWM, que es de la captura y no de la pantalla. **Salvedad:** no hay corrida que muestre que la versión nueva sigue en rojo sin el arreglo de T-89 (`ResizeRedraw`). Se pide en T-190 |
| CP-75 (`PruebasGrupoAPropietario.cs`, en `127c6f8`) | Antes exigía el diálogo «Capacidad disponible para este evento: 1000.». Ahora exige que no haya diálogo, que el error quede junto al campo con «La capacidad del local es 1000; ya asignaste 0; quedan 1000.», con foco en Capacidad y sin tapar el rótulo siguiente, y sigue comprobando que no se creó ningún sector | **Más exigente** (T-175) |

## Otras líneas borradas en la tanda

- **«Entrada 1» en `lstArchivos`:** pasa a «Entrada 1 · <sector>» (T-177, CP-466 compara con SQL).
- **«2 inscripto(s)…» en Listas de espera:** pasa al plural correcto (T-179).
- **CP-365:** el clic por JavaScript sobre la casilla de devolución pasa a `ClicWebReal` con la ventana en primer plano. Ahora prueba 1 y 2 entradas, el diálogo y que SQL no cambie al cancelar: **más exigente**.

## Qué no se hizo

- No se corrió ninguna de estas pruebas para esta revisión. Las dos baterías del 08/12 sobre `67145db` las pasaron
  todas (513/513 ×2, `docs/VERIFICACION-MUESTRA-5-2026-12-08.md`).
- No se probó CP-428 en rojo: necesita quitar `ResizeRedraw` en `Visual/`, que no es zona de Claude Code.
