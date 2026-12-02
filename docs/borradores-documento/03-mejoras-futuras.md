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

[[DATO: lo que JC quiera sumar o quitar, y los P2 y P3 de `docs/TICKETS.md` que queden abiertos al congelar]]

**Pantallas de gestión en Windows Forms.** Las pantallas del cliente, el acceso y los paneles usan la vista web. Cuatro
pantallas de gestión siguen en Windows Forms, con el mismo tema visual: Administrar evento, Agregar evento y Agregar sector,
Listas de espera y Solicitar ser Organizador. Funcionan y tienen sus pruebas; pasarlas a la vista web es trabajo futuro.
*(Decisión de JC del 02/12: Listas de espera queda fuera de la entrega; las otras tres aparecen en el guion de demostración y
JC decide si quedan como están.)*
