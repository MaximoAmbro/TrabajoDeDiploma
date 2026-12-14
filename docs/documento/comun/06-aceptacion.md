# Criterios de aceptación del producto

El cliente acepta el producto si se cumplen los criterios generales y los criterios del requerimiento core de la
iteración. Cada criterio es **verificable**: tiene un número, un umbral o una condición observable, y uno o más casos de
prueba automatizados que lo comprueban. Los casos se ejecutan contra la base de datos real, los de pantalla sobre los formularios reales, y se corren sobre el código
que se entrega (Anexo E). Cada requerimiento funcional, además, tiene su propio criterio en el capítulo de
requerimientos.

## Criterios generales

Tabla: Criterios generales de aceptación

| ID | Tipo | Criterio | Cómo se verifica |
|---|---|---|---|
| CG-01 | Funcionalidad | Los 21 requerimientos funcionales clasificados *Must*, *Should* o *Could* (todos menos RF-09) están construidos y cada uno tiene al menos un caso de prueba | Matriz de trazabilidad (Anexo I) |
| CG-02 | Corrección | La batería completa da **100 % correcto en dos corridas seguidas** sobre el código que se entrega | Corrida doble sobre `muestra-10`: 572/572 y 572/572 (14/12) |
| CG-03 | Rendimiento de uso | El flujo de compra se completa en **menos de 5 minutos** (RNF-01) | Estudio de usabilidad (Anexo E) |
| CG-04 | Tecnología | Corre en Windows 10 u 11 con .NET Framework 4.8 y SQL Server. Sin el componente WebView2, las pantallas web caen a su versión Windows Forms sin error | CP-359 (respaldo de WebView2) |
| CG-05 | Presentación | Ningún formulario supera los **790 px de alto**, y la compra es usable con la escala de Windows al 125 % y al 150 % | CP-12, CP-25 |
| CG-06 | Seguridad | Ninguna tabla guarda el número completo de tarjeta ni una contraseña legible. Cinco intentos fallidos bloquean la cuenta 15 minutos | CP-32, casos de RN-04 (Anexo B) |
| CG-07 | Integridad | Cada estado de compra, de entrada y de evento que escribe el código lo admite una restricción `CHECK` de la base, que rechaza cualquier otro | CP-110 y siguientes |
| CG-08 | Documentación | El documento y el código coinciden en clases, métodos, estados y restricciones, y los nombres se comprueban contra el código con un script | Anexo I |

## Criterios del requerimiento core: armado de paquetes personalizados (RF-05)

Los importes de los ejemplos son los de la semilla de prueba. Los parámetros (6 entradas, 10 minutos, 5 % y 7,5 %) se
leen de la tabla `Parametros`, no están escritos en el código.

Tabla: Criterios de aceptación de RF-05, con sus reglas y sus casos de prueba

| ID | Criterio verificable | Reglas | Casos |
|---|---|---|---|
| CA-01 | El total del resumen es exactamente entradas − descuento por nivel + servicios + cargo del 15 % sobre las entradas con descuento + seguro. Ejemplo de referencia: Plata, 2 entradas de $25.000 y hospedaje de $45.000 dan **$99.625** | RN-20, RN-21 | CP-11 |
| CA-02 | El descuento por nivel (Bronce 0 %, Plata 5 %, Oro 7,5 %) se aplica **solo a las entradas**, nunca a los servicios, al cargo ni al seguro | RN-20, RN-21 | CP-01 a CP-05 |
| CA-03 | Un paquete sin entradas no se puede comprar: «Comprar» y el seguro quedan deshabilitados hasta elegir una entrada | RN-13 | CP-50 |
| CA-04 | No se aceptan más entradas que el cupo libre del sector, ni más de **6 por operación** sumando sectores | RN-08, RN-12 | CP-31 |
| CA-05 | Un cliente no puede llegar a más de **6 entradas por evento**, sumando sus compras confirmadas, sus reservas vigentes y la operación en curso, aunque dos operaciones suyas se hagan a la vez. El rechazo no crea compra ni reserva | RN-55 | CP-447, CP-448 |
| CA-06 | Solo se pueden agregar los servicios que el evento tiene habilitados; un servicio de otro evento se rechaza y el paquete queda como estaba | RN-14 | CP-57 |
| CA-07 | Al iniciar el pago, el cupo queda reservado **10 minutos**. Si vence, la compra pasa a Vencida, el cupo vuelve y no se cobra nada | RN-15 | CP-34, CP-43 |
| CA-08 | El precio se congela al iniciar la compra: un cambio de tarifa posterior no cambia lo que se cobra | RN-16 | CP-07 |
| CA-09 | Con pago aprobado, la compra queda Confirmada y cada entrada tiene un QR distinto (`EA-` y 32 dígitos hexadecimales). Con pago rechazado, el cupo se libera de inmediato | RN-17, RN-18, RN-32 | CP-32, CP-33 |
| CA-10 | El seguro solo se ofrece durante la compra, a $5.000 por entrada. Al suscriptor no se le cobra; en una preventa, solo el suscriptor puede iniciar la compra | RN-28, RN-37, RN-39 | CP-41, CP-79, CP-61 |
| CA-11 | Con títulos de 100 caracteres, cuatro servicios y seguro, el resumen muestra completos cada importe y el total, sin superponerse, también al 125 % y al 150 % | RNF-02, RNF-03 | CP-13, CP-25 |

Los criterios de la segunda iteración (RF-21, CA-12 a CA-17) se detallan en el capítulo de esa iteración, que corresponde a la entrega de Trabajo de Diploma.
