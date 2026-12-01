# Decisiones de diseño y accesibilidad

**Notas.** Sale de `docs/PRINCIPIOS-DISENO.md` §9 y §10, `docs/AUDITORIA-VISUAL-2026-11-26.md` y
`Visual/Web/sistema.css`. **No dice «cumple WCAG»:** no se hizo una auditoría de conformidad. Dice qué criterios se
usaron y qué se midió.

## Texto para el documento

### Decisiones de diseño y accesibilidad

La interfaz se diseñó con las Pautas de Accesibilidad para el Contenido Web (WCAG) 2.2, nivel AA, como referencia. No se
realizó una evaluación de conformidad completa. Esta sección informa qué se decidió, por qué y qué se midió.

**Tamaño de los controles.** El criterio 2.5.8 pide que un objetivo para puntero mida al menos 24 × 24 píxeles CSS, con
excepciones como los enlaces dentro de un texto. EventAura usa 40 píxeles de alto para campos y botones, y 40 × 40 para
el ojo de las contraseñas. Se evaluaron los 44 píxeles del criterio 2.5.5, de nivel AAA, y se descartaron a propósito:
es una aplicación de escritorio que se usa con mouse o con panel táctil, y esa medida llevaba varios formularios por
encima del alto máximo de 790 píxeles fijado para RNF-03.

**Contraste.** El texto se diseñó para un contraste mínimo de 4,5:1, el del criterio 1.4.3. Se midió sobre los píxeles
reales, porque las pantallas de entrada tienen texto sobre una imagen. Esa medición mostró rótulos del
panel lateral entre 3,75 y 4,16:1. Se agregó un velo detrás del texto, y el peor caso, en dieciséis combinaciones de
pantalla y resolución, pasó a 4,51:1. También se corrigieron el texto secundario del botón principal de la bienvenida,
que daba 4,3:1, y los ejemplos dentro de los campos, que daban 3,35:1. Medido otra vez el 30/11 sobre `f73472b`: 4,51:1 en las
cuatro pantallas y tres tamaños. [[DATO: repetir sobre el código congelado]]

**La información no depende solo del color.** Cada estado lleva un texto o un ícono. El resultado del control de
ingreso se distingue por su mensaje, además de su color.

**Un solo ojo por campo.** Cada contraseña se muestra u oculta con un único control dentro del campo, en el mismo lugar
en todas las pantallas. Antes convivían una casilla «Mostrar contraseña», el ojo de la aplicación y el que agrega el
navegador. En las vistas web quedó solo el propio, con un nombre accesible que cambia con su estado.

**Diálogos propios.** Las confirmaciones usan un diálogo de la aplicación en lugar del cuadro de mensaje del sistema.
Los botones dicen la acción en lugar de «Sí» y «No». Cuando la acción no se puede deshacer, el foco inicial está en la
opción segura: en la baja de la suscripción, Enter no confirma. Escape cierra solo el diálogo.

**Teclado.** El recorrido se puede hacer con el teclado, y el elemento con foco tiene un anillo visible de 2 píxeles.
Escape vuelve a la pantalla anterior, y en el armador pregunta antes de descartar el paquete; se comprobó con teclado real sobre el código congelado.

**Movimiento.** Se usa para explicar un cambio, no como adorno. Las transiciones duran 120 milisegundos y ninguna
animación pasa de 300. Son pocas: la aparición de los avisos, el diálogo de la suscripción, la marca de la compra
confirmada y, en el armador, los renglones del desglose y el total que cuenta hasta su nuevo valor. Quien tiene activada
la preferencia de **reducir el movimiento** (`prefers-reduced-motion`) no ve ninguna: los cambios son inmediatos y la
información es la misma. El total tampoco depende de que la animación termine: si no corre, el valor exacto se escribe
igual.

**Lo que no se comprobó.** [[DATO: JC decide si se declara. No se recorrió con un lector de pantalla y el respaldo en
Windows Forms no se verificó a 144 DPI]]

### Para la bibliografía

> World Wide Web Consortium. (2023). Web Content Accessibility Guidelines (WCAG) 2.2. https://www.w3.org/TR/WCAG22/
>
> World Wide Web Consortium. Understanding Success Criterion 2.5.8: Target Size (Minimum).
> https://www.w3.org/WAI/WCAG22/Understanding/target-size-minimum.html
>
> World Wide Web Consortium. Media Queries Level 5: prefers-reduced-motion. https://www.w3.org/TR/mediaqueries-5/

[[DATO: fecha de consulta. Si se cita el método de movimiento: Kowalski, E., «Agents with Taste», leído el 25/11/2026]].
Conviene abrir los tres enlaces antes de pegarlos.
