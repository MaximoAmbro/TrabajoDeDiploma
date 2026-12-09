# Mejoras futuras

**Notas.** El diseño del asiento exacto sale de `docs/DIMENSIONAMIENTO-MAPA-Y-ASIENTOS-2026-11-26.md`, donde se
dimensionó y se recomendó dejarlo afuera. Nada de esta sección está construido.

## Texto para el documento

### Mejoras futuras

**Asiento exacto (fila y número).** Hoy una entrada se compra por sector, y el sector controla su cupo. El mapa de la
pantalla es un esquema orientativo. La mejora permite elegir la butaca en los sectores numerados y deja los demás,
como el campo, igual que hoy.

*Datos.* Se agrega una tabla `Asientos`, con su sector, su fila y su número, únicos en conjunto; una marca `Numerado`
en `Sectores`, y una columna `ID_Asiento`, opcional, en `Entradas`. La garantía central es un **índice único
filtrado**:

```sql
CREATE UNIQUE INDEX UX_Entradas_Asiento ON Entradas (ID_Asiento)
    WHERE ID_Asiento IS NOT NULL AND Estado IN ('Pendiente', 'Confirmada');
```

Mientras una entrada está pendiente o confirmada, ninguna otra puede ocupar el mismo asiento. Cuando vence, se rechaza
el pago o se devuelve, la entrada cambia de estado, sale del índice y el asiento queda libre, sin otra operación.

*Dos compradores del mismo asiento.* Los dos lo ven libre y lo eligen. El primero inserta su entrada. Al segundo, el
índice le rechaza la inserción dentro de su transacción, y la base deshace todo, incluido el contador del sector. La
capa de datos traduce ese error a un mensaje del negocio: «Ese asiento lo acaba de reservar otra persona. Elegí otro.»
No hace falta un bloqueo adicional: lo garantiza la base, no la pantalla. Debe probarse con dos conexiones
simultáneas.

*Reglas.* La reserva de diez minutos (RN-15) pasa a reservar un asiento. En un sector numerado, la capacidad es su
cantidad de asientos, dentro del límite que ya fija RN-38, y no se modifica si tiene ventas. La prioridad de la lista
de espera sigue siendo por sector.

*Alcance.* Se estimó en nueve a doce días de trabajo, entre ocho y doce casos de prueba nuevos, y cambios en el
diagrama entidad-relación y en cuatro diagramas de clases. Por eso no entró en esta entrega.

**Recomendaciones personalizadas (RF-09).** Requerimiento de prioridad «podría tener», de ocho puntos, que no se
incluyó en ninguna iteración.

**Mapa con la forma real de cada sala.** Requiere que el local guarde su geometría. Hoy la base no la tiene, y
dibujarla a partir del nombre del sector sería inventarla.

**Integraciones reales.** El pago y el envío de los códigos por correo están simulados por diseño, con aceptación de la
cátedra. La mejora es reemplazarlos por un medio de pago y un servicio de correo. [[DATO: JC confirma la redacción
sobre lo simulado]]

**Una sola tabla de datos para todas las vistas (T-32).** Las tablas de gestión y las de reportes se construyen por
separado.

**Cobertura de pruebas.** Automatizar los intentos de escritura sobre datos de otro dueño que hoy están protegidos en
el código y no tienen caso propio, y probar los botones de las vistas web por su efecto y no solo por su presencia. En la
verificación del 30/11/2026 esa diferencia había dejado pasar botones que se veían y no respondían.

**Pantallas de gestión en Windows Forms.** Las pantallas del cliente, el acceso y los paneles usan la vista web. Tres
pantallas de gestión del Organizador y del Cliente (Administrar evento, Agregar evento y Agregar sector, y Solicitar ser
Organizador) siguen en Windows Forms, y Listas
de espera sigue en Windows Forms. Todas usan el mismo tema visual, funcionan y tienen sus pruebas. Pasar a la vista web
las que falten es trabajo futuro.

### Limitaciones conocidas de la versión entregada

Son defectos menores, registrados y sin efecto sobre las reglas de negocio. Ninguno impide completar una operación.

- **Ventanas de tamaño fijo.** «Mi cuenta» y el panel del Organizador no se agrandan ni se maximizan, y no bajan de
  1216 × 799 píxeles. Por eso la ficha del evento no se probó en ventanas más chicas (T-133, T-145).
- **Detalles visuales.** Solicitar ser Organizador tiene rótulos y campos desalineados (T-135). En la ficha puede
  aparecer una barra horizontal al elegir un sector, y quedan restos de dibujo después de un aviso (T-116). Pago no
  ocupa todo el ancho (T-87). En el Armador, el desglose esconde el cargo por servicio detrás de una segunda barra
  (T-88). En Crear administrador, los botones para ver la contraseña salen vacíos (T-84).
- **Accesibilidad de teclado.** En seis pantallas, el foco inicial queda en el documento o en el título y no en el
  primer campo (T-136). Los enlaces miden entre 19 y 21 píxeles de alto, no tienen letras de acceso y no se adaptan al
  modo de contraste alto de Windows (T-137).
- **Vista web.** El motor tarda unos 3 segundos en quedar listo en espera, no los 60 previstos. Quien vuelve después
  de más tiempo espera una carga nueva (T-92).
- **Escala de Windows.** La aplicación se verificó al 100 %. Al 150 % (144 DPI)
  [[DATO: «no se verificó» o el resultado de `docs/PROCEDIMIENTO-150.md`]].
- **Validaciones y sesión** (T-129, SEG-10 a SEG-21, detalladas en el capítulo de seguridad). Se aceptan un CBU de 22
  ceros, un CUIT con un prefijo inexistente, un mail sin formato válido y textos más largos que la columna; en ese
  último caso el aviso que se muestra es «No se pudo conectar con la base de datos», que no corresponde. Una solicitud
  de Organizador se acepta sin el correo verificado. La política de contraseñas acepta claves comunes. La sesión no
  vuelve a leer el perfil, y la inactividad se controla en la pantalla, no en `Negocio`. Ninguna se alcanza con un uso
  normal de la interfaz.
- **Un parámetro fijo en el código.** El tope de 5 códigos por hora está escrito en el código y no se lee de la tabla
  `Parametros` (T-141).
- **Listas de espera** quedó fuera de la migración a la vista web (decisión de JC del 02/12). Funciona en Windows Forms.
- **Formularios que marcan un error por vez.** Pago, Solicitar ser Organizador y Agregar evento muestran el primer
  error y, al corregirlo, el siguiente, en lugar de todos juntos (T-166).
- **Detalles de textos y estados vacíos.** En Solicitar ser Organizador el responsable se guarda tal como se escribe
  (T-170). Algunas confirmaciones del Administrador van en letra chica y algunos títulos de ventana no coinciden con
  el de la pantalla (T-171). La auditoría muestra nombres internos, como «TelefonoOrg» o «YaUsado» (T-172). Algunos
  estados vacíos repiten botones y Mis entradas y Mi suscripción muestran un doble marco de foco (T-173).

*(Notas para quien edita, no se pegan: la fuente es `docs/TICKETS.md`, al congelar `muestra-3`. Si un ticket se cierra
antes, se quita su renglón. Las decisiones vigentes: T-71 fuera de la entrega; T-84, T-87, T-88 y T-92 fuera del
congelamiento; P3 abiertos: T-129, T-133, T-135, T-136, T-137, T-141 y T-145; T-68, T-69 y T-73, pendientes de migrar.
T-116 también figura como fuera del congelamiento.)*
