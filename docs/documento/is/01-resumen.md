# Resumen ejecutivo {-}

**Qué es EventAura.** Es un sistema de venta de entradas para espectáculos de Rosario. Su diferencial es el **armado
personalizado de paquetes**: en una sola operación, el cliente compra la entrada y le suma hospedaje, traslado,
merchandising o una experiencia VIP, con un precio final conocido antes de pagar. El sistema premia al cliente que vuelve,
con descuentos por nivel (Bronce, Plata y Oro) y una suscripción con beneficios. Además, abre la plataforma a los
organizadores locales y controla la publicación: el primer evento de cada organizador lo revisa la ticketera.

**Qué se construyó.** Una aplicación de escritorio para Windows en cuatro capas (presentación, negocio, datos y
entidades) sobre SQL Server. Incluye diecisiete vistas web locales dentro de Windows Forms. Tiene **21 requerimientos
funcionales construidos** de 22 (RF-09 quedó fuera por priorización), **53 reglas de negocio** vigentes, **21 casos de
uso** y tres perfiles: cliente, organizador y administrador.

**Qué contiene esta entrega.** Los puntos 1 a 11 de la guía, del nombre a los requerimientos, con:
- objetivos medibles, con umbral y plazo;
- criterios de aceptación enlazados a casos de prueba;
- matriz de riesgos;
- costos y métricas de seguimiento tomadas del repositorio.

Después viene la **iteración 1**, la del requerimiento core **armado de paquetes personalizados (RF-05)**, con toda su
cadena: procesos, especificación, guion de la interfaz, casos de uso, dominio, robustez, secuencias, clases, código y
modelo de datos. Los anexos cubren Arquitectura, Seguridad, Métricas, Riesgos, Prueba del Software, Patrones de Diseño,
Reporte e Instructivo, más la verificación del propio documento y la trazabilidad.

**Cómo se verificó.**
- **Batería automática:** [[CIFRA: batería sobre `muestra-6`; última medida 537 de 537 sobre el candidato `4b8c092` (10/12), segunda corrida pendiente; si el sábado 12/12 a mediodía no existe `muestra-6`, se cierra con 513 de 513 de `muestra-5` y se declara en las aclaraciones]]. Incluye pruebas de interfaz con entrada real de teclado y mouse, comparadas con la base.
- **Cobertura de reglas:** 51 de las 53 reglas vigentes (96,2 %) tienen al menos un caso.
- **Prueba de mutación:** la batería detecta 73 de 77 defectos sembrados.
- **Recorrido independiente:** cada versión `muestra-N` la recorre una sesión distinta de la que la implementó.

**Resultados frente a los objetivos.**
- El flujo de compra lleva **2 min 35 s** en promedio (máximo 4 min 27 s; el objetivo era menos de 5 min).
- El cuestionario de usabilidad da **SUS 78,8** (objetivo ≥ 68), con perfiles simulados sobre mediciones reales.
- En la base no hay ningún número completo de tarjeta ni ninguna contraseña legible.

**Lo que se declara (sección de aclaraciones):**
- el pago y los mensajes de texto son simulados;
- el correo se usa solo para los códigos de un solo uso;
- la auditoría no registra el cierre de sesión ni los valores anteriores de cada cambio;
- los perfiles son fijos, sin grupos ni permisos configurables;
- el caso de negocio y las minutas son simulados.

**Costo.** El alcance construido equivale a **368 horas** de ingeniería. Con un valor hora de $30.500 [[DATO JC:
confirmar]], cuesta **$11.224.000**.
