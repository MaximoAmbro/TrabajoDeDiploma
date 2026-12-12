# Glosario {-}

| Término | Significado en este documento |
|---|---|
| Armador | Pantalla donde el cliente arma el paquete |
| Batería | Conjunto de pruebas automáticas que se corre completo |
| Bloqueo por cliente | `sp_getapplock` con un recurso por cliente: serializa las reservas de un mismo cliente |
| CA | Criterio de aceptación verificable (CA-01…) |
| CP | Caso de prueba (CP-01…), registrado en `docs/04-casos-prueba.md` |
| Cupo | Lugares libres de un sector: capacidad menos entradas confirmadas y reservas vigentes |
| CU | Caso de uso |
| DER | Diagrama de entidad-relación |
| Entrada | Una unidad comprada, con su QR; una fila de la tabla `Entradas` |
| Estrategia (Strategy) | Patrón que permite cambiar un comportamiento por otra implementación de una interfaz |
| Gestor | Clase de la capa de negocio que aplica reglas; es Singleton |
| ICONIX | Método de análisis con diagrama de robustez (frontera, control, entidad) entre casos de uso y secuencias |
| Muestra | Etiqueta de git de una versión verificada (`muestra-1` a `muestra-6`) |
| Nivel de fidelidad | Bronce, Plata u Oro según las compras confirmadas en una ventana móvil de 12 meses |
| OE | Objetivo específico medible (OE-1…) |
| Paquete | Lo que el cliente arma antes de confirmar; no se persiste |
| Pasarela | Servicio que aprueba o rechaza el cobro; aquí simulada |
| Preventa | Período en que solo compran los suscriptores (RN-39) |
| RF, RNF, RN | Requerimiento funcional, no funcional y regla de negocio |
| Repositorio | Clase de la capa de datos que encapsula el SQL de una entidad |
| Reserva | Cupo apartado por 10 minutos hasta el pago (RN-15) |
| SMTP | Protocolo de envío de correo, usado para los códigos |
| Singleton | Patrón que garantiza una sola instancia de una clase |
| SUS | Escala de usabilidad de 0 a 100 |
| WebView2 | Componente de Microsoft que muestra páginas web dentro de una aplicación de escritorio |
| Bitácora | Registro de la actividad de los usuarios; en EventAura, la tabla `Auditoria` |
| Decorator | Patrón estructural que agrega una responsabilidad envolviendo un objeto con la misma interfaz |
| RPO, RTO | Pérdida máxima de datos y tiempo máximo de recuperación que admite la política de resguardo |

