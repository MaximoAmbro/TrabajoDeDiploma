# Supuestos del proyecto

Son los factores que se dieron por ciertos para planificar. Si alguno no se cumple, la tabla indica qué se ve afectado.

Tabla: Supuestos y su efecto si no se cumplen

| ID | Supuesto | Si no se cumple |
|---|---|---|
| S-01 | El proyecto es una práctica académica: no se pone en producción ni lo usan terceros | Habría que agregar cobro real, facturación, soporte y una política de datos personales |
| S-02 | El cliente (Ticketera Rosario S.A.) es ficticio. Sus necesidades salen de las minutas simuladas y no cambian de manera sustancial después de la iteración 1 | Cambios de alcance tardíos: se tratan como requerimientos nuevos, con estimación propia (así se trató RF-14 a RF-22) |
| S-03 | Los servicios complementarios (hospedaje, traslado, merchandising y VIP) se representan con datos de prueba, sin proveedores reales | Haría falta la integración con cada proveedor y la conciliación de pagos |
| S-04 | El pago se simula: una tarjeta terminada en 0000 se rechaza y cualquier otra válida se aprueba. Se generan un token y los últimos 4 dígitos | La integración real cambia la clase `PasarelaSimulada` por otra; el resto de la compra no cambia |
| S-05 | El servicio de correo usado para los códigos está disponible durante la demostración. Si no lo está, se usa la bandeja simulada | Sin red ni correo, se demuestra con la bandeja simulada (aclaración A-2) |
| S-06 | Las máquinas de prueba y de exposición tienen Windows 10 u 11, SQL Server y el componente WebView2 | Sin WebView2, las pantallas caen a su versión Windows Forms (CG-04) |
| S-07 | Los perfiles del estudio de usabilidad representan a los clientes reales. Son simulados, sobre tiempos medidos en la aplicación | Habría que repetir el estudio con personas antes de ponerlo en producción |
| S-08 | Los valores de las reglas (descuentos, cupos, plazos) son decisión del cliente y se pueden cambiar sin programar, en la tabla `Parametros` | Un cambio de valor no requiere código; un cambio de regla, sí |
| S-09 | La cátedra devuelve las entregas parciales a tiempo para corregirlas | Las correcciones se registran en la hoja de seguimiento cuando llegan |
| S-10 | Las herramientas gratuitas (Visual Studio Community, SQL Server Express y PlantUML) siguen disponibles durante el proyecto | Sin efecto en el costo; cambiaría el entorno de trabajo |
