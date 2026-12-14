# Objetivos del proyecto

## Objetivo general

Informatizar la venta de entradas de una ticketera de Rosario para que el cliente compre, en una sola operación y con un
precio conocido de antemano, la entrada y los servicios que la acompañan. La ticketera tiene que poder fidelizar a sus
clientes y controlar a los organizadores que publican en ella, sin vender más lugares que los disponibles ni guardar
datos que la expongan.

El objetivo se considera alcanzado si, al **13/12/2026** (plazo de los objetivos; la versión entregada, `muestra-10`, los mantiene), se cumplen los seis objetivos
específicos de la tabla siguiente, medidos con los instrumentos que ahí se indican.

## Objetivos específicos

Están en infinitivo y se desprenden del objetivo general. Cada uno tiene un indicador con umbral y plazo, y se traza a
los requerimientos que lo satisfacen. No enuncian funciones del sistema: dicen **qué resultado** tiene que lograr el
proyecto. Las funciones están en el capítulo de requerimientos.

Tabla: Objetivos específicos, indicadores y estado al 13/12/2026

| ID | Objetivo | Indicador y umbral | Plazo | Cómo se mide | Requerimientos | Estado al 13/12 |
|---|---|---|---|---|---|---|
| OE-1 | Reducir el tiempo que le lleva a un cliente comprar un espectáculo con sus servicios | Tarea completa (buscar, armar un paquete con un servicio, pagar y obtener el QR) en **menos de 5 min** para el 100 % de los perfiles del estudio, sin asistencia | 08/12/2026 | Estudio del caso: tiempos estimados sobre las acciones medidas en la aplicación (Anexo E) | RF-03 a RF-07, RNF-01 | **Cumple** en la validación del caso: 6 de 6 perfiles, máximo 4 min 27 s, promedio 2 min 35 s |
| OE-2 | Asegurar que cada cliente pague exactamente lo que se le mostró | **0 diferencias** entre el total del resumen, el importe cobrado y el registrado, en el 100 % de los casos de compra automatizados | 13/12/2026 | Casos de prueba que comparan la interfaz con la base (CP-11, CP-32, CP-79) | RF-05 a RF-08 | Cumple en `muestra-8` |
| OE-3 | Evitar la sobreventa y el acaparamiento de entradas | **0 ventas por encima de la capacidad** de un sector y **0 clientes con más de 6 entradas** por evento, incluso con operaciones simultáneas | 13/12/2026 | CP-31, CP-33 y CP-448 (dos transacciones a la vez) | RF-04, RF-05 | Cumple en `muestra-8` |
| OE-4 | Lograr una interfaz que un cliente sin experiencia use sin ayuda | **SUS ≥ 68** (promedio de referencia del método) y ningún perfil con calificación «inaceptable» | 08/12/2026 | Cuestionario SUS del estudio (Anexo E). Perfiles del caso | RNF-01, RNF-02 | **Cumple** en la validación del caso: SUS 78,8 |
| OE-5 | Proteger los datos de clientes y organizadores | **0 números completos de tarjeta** y **0 contraseñas legibles** en la base; **100 %** de los inicios de sesión y de las operaciones sensibles registrados en la auditoría | 13/12/2026 | Consulta a la base y casos de prueba de seguridad (Anexo B) | RF-06, RF-14 a RF-17 | Cumple en `muestra-8`, con el cierre de sesión incluido |
| OE-6 | Entregar un producto cuyas reglas estén demostradas | **≥ 95 %** de las reglas vigentes con al menos un caso automatizado, y la batería **100 % correcta en dos corridas seguidas** sobre el código que se entrega | 13/12/2026 | Matriz de trazabilidad y corrida doble de la batería | Todos | **Cumplido (13/12):** 51 de 53 reglas (96,2 %); 570/570 dos veces sobre `muestra-8`; 572/572 sobre `muestra-10` (14/12) |

**Por qué estos umbrales.**

- OE-1 toma los 5 minutos de RNF-01, que es el tiempo que el patrocinador pidió en la primera reunión.
- OE-4 usa 68, el promedio publicado del cuestionario SUS: por debajo de 68 la interfaz es peor que la media.
- OE-6 deja el 5 % de margen para reglas que no se pueden automatizar con sentido. Por ejemplo, RN-33 dice que todos los
  importes son en pesos: es una convención, no un comportamiento.
