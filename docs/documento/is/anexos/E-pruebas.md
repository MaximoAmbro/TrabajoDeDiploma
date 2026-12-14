# Anexo E — Prueba del software

## Estrategia

Tabla: Niveles de prueba

| Nivel | Qué se prueba | Cómo | Dónde |
|---|---|---|---|
| Integración con la base | Gestores y repositorios con SQL Server real | MSTest; la base `BddEventAura_Pruebas` se crea de cero en cada corrida y la prueba se niega a correr si la cadena no apunta a un catálogo `_Pruebas` | `Pruebas/` |
| Interfaz con entrada real | Formularios y vistas web reales | Teclado y mouse reales (SendInput), con comparación contra SQL | `Pruebas/PruebasInterfaz*.cs` |
| Seguridad | Autorización, contraseñas, códigos, inyección | Llamadas directas a la API de Negocio sin sesión o con otro perfil (anexo B) | `docs/AUDITORIA-SEGURIDAD-2026-12-01.md` |
| Mutación | Que la batería detecte cambios en reglas críticas | 73 de 77 mutantes detectados (94,8 %) sobre `65225e7`, 16/11 | `docs/INFORME-MUTACION-SEGURIDAD.md` |
| Usabilidad | Tiempo y satisfacción por perfil | Seis perfiles sobre la aplicación real | `docs/usabilidad/INFORME-USABILIDAD.md` |


Los casos no son unitarios puros: `GestorParametros` lee las reglas de la tabla `Parametros`, por lo que cada caso usa la base real por los mismos gestores que usa la aplicación. Se corren sin paralelismo y cada prueba arma sus datos con marcas que se borran antes y después.

## Prueba de unidad: caja blanca

Método elegido: `GestorCompras.ValidarTopeEntradasParaEvento(usuario, evento, cantidad)`, que aplica RN-55.

```
tope = TopeEntradasParaEvento(usuario, evento)           // nodo 1
si (cantidad > 0 && cantidad + tope.Activas > tope.Maximo) // nodos 2 y 3
    lanzar ReglaNegocioException("RN-55")                // nodo 4
fin                                                      // nodo 5
```

![Grafo de flujo de ValidarTopeEntradasParaEvento](../../../diagramas/prueba-grafo-tope.png)

La condición tiene dos predicados simples, así que la complejidad ciclomática es V(G) = 2 + 1 = 3: tres caminos independientes.

Tabla: Caminos básicos de ValidarTopeEntradasParaEvento

| Camino | Condición | Entrada de prueba (tope 6) | Resultado esperado |
|---|---|---|---|
| 1 | `cantidad > 0` falso | cantidad 0 | no lanza |
| 2 | `cantidad > 0` verdadero y suma ≤ tope | 4 activas, cantidad 2 | no lanza |
| 3 | ambos verdaderos | 4 activas, cantidad 3 | lanza RN-55 con «hasta 6 … ya tenés 4» |


Los tres caminos se ejecutan dentro de la batería: 570 de 570 sobre `muestra-8`, sin correcciones pendientes en este método. El camino 3 es el que cubre CP-447, con selector real de entradas y comparación con la base. El camino 1 lo cubre CP-50 (cero entradas) y el camino 2, cualquier compra dentro del tope, por ejemplo CP-11.

## Prueba de unidad: caja negra

Variable bajo prueba: cantidad de entradas que se suman en un evento (tope 6 por cliente y evento, parámetro `COMPRA_ENTRADAS_MAX`).

Tabla: Particiones y valores límite de RN-55

| Partición | Valores límite | Esperado | CP |
|---|---|---|---|
| Menor o igual que 0 | 0 | sin efecto | CP-50 |
| Dentro del tope (activas + cantidad ≤ 6) | 6 con 0 activas; 6 con 4 activas y 2 nuevas | se reserva | CA-04 |
| Fuera del tope (activas + cantidad > 6) | 7 con 0 activas; 3 nuevas con 4 activas | RN-55 y no se reserva | CP-447 |
| Concurrencia: dos compras simultáneas del mismo cliente | 4 + 4 en dos transacciones | una se rechaza | CP-448 |


## Batería automática

La batería creció con cada iteración (10 casos el 19/10, 318 el 17/11, 414 el 01/12, 513 el 08/12, 546 en `muestra-6`, 565 en `muestra-7`). La medida final es 570 de 570 en dos corridas seguidas sobre un clon limpio de la versión `muestra-8`, commit `f0800eb` (código idéntico a `0ff68df`), tras la verificación independiente del 13/12; los registros de las dos corridas están en `docs/verificaciones/b3/final/`; la verificación de `muestra-7` comprobó en pantalla y contra la base las pantallas de auditoría y resguardo, y la de `muestra-6` había recorrido el guion de demostración de punta a punta.

**Severidad.** P0 impide un recorrido principal (no se entrega con uno abierto); P1 impide o confunde una tarea; P2 se ve mal o incomoda y hay otro camino; P3 es un detalle. Una prueba que falla no siempre señala un defecto del producto: se clasifica por causa (defecto del producto, prueba frágil o datos de prueba) y, como regla del proyecto desde el 09/12, ninguna se resuelve quitando la comprobación.

**Lo que la batería no vio.** El 30/11, con la batería en 397 de 398, el recorrido manual encontró un defecto P0: en «Eventos del local» los botones se veían y no respondían, porque las pruebas comprobaban que el botón estuviera pero no lo usaban. Se corrigió y CP-395 ahora toca cada botón y mira su efecto. Por eso se conservan las dos verificaciones: la batería y el recorrido independiente sobre la aplicación real.

**Una corrida cuenta solo si se hace sobre un clon limpio** del commit que se entrega: el 29/11 la misma batería que pasaba en la carpeta de trabajo dio once fallas en una copia nueva.

**Defecto intermitente declarado.** CP-357 falló de forma intermitente en el catálogo (T-202, P2) mientras otro proceso usaba el escritorio. El ticket se cerró el 11/12: el arnés leía el foco antes de que WebView2 lo moviera; la prueba exige lo mismo que antes. El mismo 11/12 el autor corrigió T-204 (CP-475, arnés: la prueba mueve el puntero con una ventana propia al frente), T-205 (alta con el correo caído: el reintento retoma el alta sin verificar) y T-206 (lista nativa que asomaba tras «Aprobar y publicar»); la verificación independiente del 12/12 comprobó en pantalla T-205 (con un servidor de correo falso caído y el reintento), y las correcciones de T-204 y T-206 quedan cubiertas por las dos corridas completas del 13/12 (CP-475 y CP-493). En la misma jornada del 12/12 se detectaron y corrigieron T-213 (arnés, CP-148 dependía de la ventana al frente) y T-214 (el guion decía 34 eventos y la base de demostración tiene 52; CP-497 fija las cifras del guion).

## Usabilidad

Seis perfiles completaron la compra sin ayuda; tiempo promedio 2:35 y máximo 4:27; SUS 78,8 (el umbral del objetivo OE-4 es 68). El estudio es simulado por diseño y aceptado por la cátedra (aclaración A-1): los tiempos se miden sobre la aplicación real y de ellos se derivan los resultados por perfil.
