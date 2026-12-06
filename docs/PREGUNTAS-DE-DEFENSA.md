# Preguntas de defensa: las 40 más probables

**Para Máximo, que presenta solo.** Cada respuesta tiene entre 3 y 6 líneas y cita dónde está la evidencia en el
repositorio. Nada de esto es una promesa: donde algo no está hecho o tiene un límite, la respuesta lo dice. Si el
jurado pregunta algo que no está acá, la respuesta honesta es «no lo sé con certeza; queda anotado», no una
suposición.

Escrito por Claude Code el 06/12/2026 sobre el código de `muestra-4` (`7c51812`). Las cifras de pruebas son las de la
batería del 06/12 sobre `60e8b35`, el código candidato a `muestra-5`: **506 de 506 en dos corridas seguidas**.

**Cómo leer las rutas:** `Repo/GestorCompras.cs` es código; `docs/02-reglas-negocio.md` define las reglas RN-xx;
`docs/04-casos-prueba.md` define los casos CP-xx; `docs/MATRIZ-TRAZABILIDAD.md` liga una cosa con la otra.

---

## A. Arquitectura

**1. ¿Por qué Windows Forms con WebView2, y no una aplicación web o WPF?**
La cátedra pide una aplicación de escritorio en capas. Con los controles estándar de Windows Forms, el armado del
paquete (varias elecciones que cambian un mismo total y un mapa de sectores) obligaba a dibujar cada control a mano.
WebView2 permite cambiar **una pantalla por vez** sin tocar Negocio ni Datos. WPF obligaba a rehacer todas las
pantallas y sus pruebas, y una aplicación web agregaba un servidor, sesiones y despliegue. Detalle:
`docs/borradores-documento/01-vistas-web-locales.md`, y los límites de Windows Forms medidos en
`docs/PLAN-RENOVACION-VISUAL.md`, secciones 1 y 2.

**2. Si hay páginas web, ¿no se rompe la arquitectura en capas?**
No. La página no conoce al negocio ni a la base. El formulario en C# pide los datos a los gestores y se los pasa a la
página como JSON. La página dibuja y devuelve mensajes simples con `chrome.webview.postMessage` (por ejemplo «se eligió
el evento 12»), que atiende el formulario (`Visual/Web/PanelWebMotor.cs`, `Recibir`). No se expone ningún objeto de la
aplicación al JavaScript, y las reglas se vuelven a verificar en Negocio aunque la página ya las haya mostrado.

**3. ¿Qué pasa si la PC no tiene WebView2?**
La aplicación abre igual. Cada pantalla web conserva su versión en Windows Forms: es la pantalla de siempre sin la
capa web encima. La clase que usa los tipos de WebView2 se carga por reflexión, así que si falta una DLL, la falla
queda contenida (`Visual/Web/PanelWeb.cs`). Lo prueba CP-359, que borra físicamente las DLL de una copia y comprueba
que cada vista cae a su respaldo. **Límite:** el respaldo no se verificó con la escala de Windows al 150 % (T-02).

**4. ¿Cuáles son las capas y cómo saben que se respetan?**
Visual (WinForms) → Negocio (gestores, carpeta `Repo/`) → Datos (repositorios) → SQL Server, con Entidades como POCOs
sin lógica (`CLAUDE.md`, «Arquitectura»). `SqlCommand` y el texto SQL existen solo en `Datos/`. Negocio no referencia
`System.Windows.Forms`: devuelve resultados o lanza `ReglaNegocioException` con el número de regla
(`Repo/ReglaNegocioException.cs`). Es parte de la definición de terminado de cada tarea: «no hay SQL fuera de Datos».

**5. ¿Por qué Singleton en gestores y repositorios? ¿No complica las pruebas?**
Lo pide la cátedra, y el estilo viene del proyecto original (`GestorCompras.Instance`, `RepositorioSectores.Instance`).
Sí complica: no hay un punto donde inyectar un doble de prueba. Por eso las pruebas son de **integración** contra una
base real, `BddEventAura_Pruebas`, que se recrea en cada corrida (`docs/04-casos-prueba.md`, recuadro inicial). Se
decidió así a conciencia y está escrito: «no se abrió un seam para las pruebas».

**6. ¿Qué otros patrones usaron?**
- **Strategy:**
  - en el envío de códigos, con `IEnviadorCodigos` (pregunta 15);
  - en la exportación de reportes, con `IExportador` (`Repo/IExportador.cs`). El exportador a PDF vive en Visual porque
    iText es de presentación.
- **Template Method:** `Reporte` es abstracta (`Repo/Reporte.cs`). Cada uno de los cinco reportes completa
  `Encabezados`, `Obtener` y `Lectura`.

**Composite** (permisos, anexo T04) y **Observer** (idiomas, anexo T05) **no están construidos**:
`docs/ANEXOS-TECNICOS-T01-T08.md` lo dice y estima su costo.

**7. ¿Por qué hay proyectos en .NET Framework 4.8 y otros en netstandard2.0?**
La interfaz es Windows Forms sobre .NET Framework 4.8. Entidades, Datos y Negocio están en netstandard2.0: no dependen
de Windows y se podrían reutilizar desde otra interfaz. El costo apareció en un lugar concreto: `Rfc2898DeriveBytes`
de netstandard2.0 no permite elegir SHA-256, así que PBKDF2 se implementó siguiendo la RFC 2898
(`Repo/Seguridad.cs`, comentario de la línea 78).

**8. ¿Dónde están los números de las reglas: el 15 %, los 10 minutos, el tope de 6?**
En la tabla `Parametros`, nunca escritos en el código (`docs/02-reglas-negocio.md`, «Parámetros configurables»).
`GestorParametros` los lee. Cambiar el cargo por servicio o los minutos de reserva es un cambio de dato, no de
programa. **Excepción conocida:** el tope de 5 códigos por hora está escrito en `GestorCodigosCorreo.cs` (T-141, P3,
abierto).

## B. Reglas de negocio

**9. ¿Cómo se calcula el total de un paquete?**
1. El descuento por nivel se aplica **solo** sobre las entradas (RN-21).
2. Se suman los servicios, sin descuento.
3. El cargo por servicio es el 15 % del subtotal de entradas ya descontado; los servicios no lo generan.
4. El seguro es por entrada.

La fórmula está en `docs/02-reglas-negocio.md`, «Orden de cálculo del descuento». Ejemplo del guion: 2 entradas de
Campo para un cliente Plata, con hotel, traslado y seguro, dan $ 121.625 (`Pruebas/GUION-DEMOSTRACION.md`, sección 3).
Lo prueban CP-05 y CP-11.

**10. ¿Cómo funciona el nivel de fidelidad, y por qué se «congela»?**
El nivel es Bronce, Plata u Oro según las compras confirmadas y no reembolsadas de los últimos 12 meses (RN-19 y RN-24),
y da 0 %, 5 % o 7,5 % (RN-20). Se guarda en el cliente y se copia a cada compra (`NivelAplicado`). Así, un cambio de
nivel rige desde la operación siguiente (RN-22) y no a mitad de una compra (RN-16). Lo prueban CP-01 a CP-10, los
casos que define el documento.

**11. ¿Por qué la suscripción no da un descuento?**
Al principio sí lo daba (RN-27, acumulable hasta el 20 %), y se dio de baja por inviabilidad económica. Hoy los
beneficios son en especie (RN-37):
- seguro sin cargo;
- preventa (RN-39);
- prioridad en la lista de espera (RN-35).

El análisis de cuánto se resigna con el seguro sin cargo está en `docs/02-reglas-negocio.md`, «Análisis económico»,
con su ajuste por parámetro. CP-10 prueba que la suscripción no suma porcentaje.

**12. ¿Cómo es la devolución?**
Por entrada, y solo si la compra se hizo con seguro, hasta 48 horas antes del evento (RN-28 y RN-29):
- **se devuelve** el precio congelado menos su parte del descuento;
- **no se devuelven** el cargo por servicio ni la prima;
- los servicios se devuelven solo si no queda ninguna entrada en la compra.

La devolución libera el cupo y puede abrir la ventana de prioridad de la lista de espera. Lo prueban CP-59, CP-101,
CP-111, CP-133 y CP-365.

**13. ¿Qué es la preventa?**
Mientras la fecha actual sea anterior a `Eventos.FinPreventa`, solo un cliente con suscripción activa puede comprar ese
evento. Los demás lo ven en el catálogo, pero no pueden comprar (RN-39). La configura el Organizador en Administrar
evento. Lo prueban CP-61, CP-69, CP-81, CP-82 y CP-437. **Defecto abierto:** con 3 sectores, el aviso de «preventa
guardada» queda fuera de la vista (T-162, P2).

**14. ¿Por qué el primer evento de un organizador pasa por revisión?**
Un organizador recién aprobado todavía no tiene historia en la plataforma. Su primera publicación queda en revisión,
sin aparecer en el catálogo ni vender, hasta que el Administrador la aprueba. Un rechazo necesita motivo y devuelve el
evento a Borrador. Después de la primera aprobación, publica directo (RN-54). Lo prueban CP-74, CP-82, CP-198,
CP-199 y CP-204.

## C. Patrón Strategy: el envío de códigos

**15. Explicá el Strategy del envío de códigos.**
- **La interfaz:** `IEnviadorCodigos` (`Repo/IEnviadorCodigos.cs`) tiene un solo método, `Enviar(correo, propósito,
  código, vence)`.
- **Dos estrategias:**
  - `EnviadorSimulado`, en Negocio, escribe el mensaje en la bandeja simulada;
  - `EnviadorSmtp`, en `Visual/EnviadorSmtp.cs`, manda un correo real.
- **Quién elige:** al arrancar, `SeleccionEnviadorCodigos.Actual` toma SMTP solo si están definidas las cinco
  variables `EVENTAURA_SMTP_*` (CP-208).

Quien pide un código (`GestorCodigosCorreo`) no sabe cuál se usa. Agregar SMS real sería otra clase, sin tocar al
gestor.

**16. ¿Los correos y SMS son reales?**
En la demostración, no. Sin las variables SMTP, los códigos van a `%LOCALAPPDATA%\EventAura\BandejaSimulada`, un
archivo por destinatario (RN-43). El SMS del teléfono del Organizador **siempre** es simulado, aun con SMTP, porque no
hay un proveedor de SMS integrado (`SeleccionEnviadorCodigos.Para`). Es un límite declarado; el pago también es
simulado (`Repo/PasarelaSimulada.cs`).

## D. Concurrencia y cupos

**17. Dos clientes compran la última entrada de un sector al mismo tiempo. ¿Qué pasa?**
Uno solo la obtiene. La reserva suma la cantidad con **un único `UPDATE` condicional**: solo actualiza si la capacidad,
menos lo vendido y lo reservado, alcanza (`Datos/RepositorioSectores.cs`, `Reservar`). La comprobación y la escritura
son una sola sentencia, así que SQL Server no deja que las dos pasen. El que llega segundo recibe «no alcanza el
cupo», y su transacción no deja nada escrito (RN-08). Lo prueban CP-31 y CP-33.

**18. ¿Y si alguien reserva y nunca paga?**
La reserva dura 10 minutos (RN-15). Al confirmar fuera de plazo, la compra pasa a Vencida y el cupo vuelve
(CP-34 y CP-43). Un pago rechazado lo libera en el acto (RN-32, CP-33). Salir del pago con «Cancelar pago» o con
Escape también lo devuelve (CP-406). La hora la pone SQL Server, no la PC: si el reloj de la aplicación está adelantado,
el resultado no cambia (CP-443, T-148).

**19. El tope de 6 entradas por evento, ¿se puede saltear con dos ventanas a la vez?**
No. RN-55 suma:
- las entradas ya confirmadas;
- las pendientes con reserva vigente;
- las de la operación en curso.

Para que dos operaciones del mismo cliente no lean el mismo saldo, la transacción toma un bloqueo exclusivo por
cliente con `sp_getapplock` (`Datos/RepositorioCompras.cs`, `BloquearReservasDeCliente`). CP-448 lanza dos reservas
simultáneas del mismo cliente en sectores distintos: una se rechaza.

**20. ¿Cómo funciona la prioridad de la lista de espera?**
La lista se ordena primero por quienes se anotaron con suscripción y después por orden de inscripción. La condición se
congela al inscribirse (RN-35, CP-84). Cuando un sector vuelve a tener lugar, durante 15 minutos solo pueden comprarlo
los suscriptores inscriptos. Esa comprobación va en la misma transacción que la reserva, con `UPDLOCK, HOLDLOCK`, para
que no haya un hueco entre «hay prioridad» y «reservo» (`RepositorioSectores.Reservar`). Lo prueban CP-125, con 8
variantes, y CP-443.

**21. ¿Qué impide que los sectores sumen más que la capacidad del local?**
RN-38, que se verifica en Negocio al agregar un sector (`Repo/GestorEventos.cs`, `VerificarCapacidadLocal`). El rechazo
informa la capacidad disponible. Lo prueban CP-60, CP-75, CP-414, CP-415, CP-432 y CP-439. **Límite honesto:** es una
lectura seguida de una inserción, sin bloqueo. El riesgo es bajo porque solo el Organizador dueño agrega sectores a su
evento, pero no hay un caso con dos altas simultáneas.

**22. ¿Un QR se puede usar dos veces si dos puertas lo escanean a la vez?**
No. El ingreso es un `UPDATE ... WHERE FechaIngreso IS NULL` (`Datos/RepositorioEntradas.cs`, `RegistrarIngreso`):
solo una puerta lo cambia. CP-104 lo prueba con diez puertas que escanean el mismo código a la vez, cien rondas:
en cada una, exactamente un ingreso válido y nueve «ya usado», contado en la base.

## E. Seguridad y auditoría

**23. ¿Cómo guardan las contraseñas?**
Con PBKDF2 y HMAC-SHA256, 310.000 iteraciones y una sal aleatoria por usuario (`Repo/Seguridad.cs`). Un hash viejo,
con menos iteraciones, se reconoce y se vuelve a calcular al iniciar sesión (`Repo/GestorUsuarios.cs`,
`NecesitaActualizar`). Una contraseña nueva cumple RN-02 y un
puntaje de fortaleza (RN-47). La recuperación usa las mismas validaciones y el mismo hash (RN-44).

**24. ¿Qué pasa con alguien que prueba contraseñas?**
Después de 5 intentos fallidos seguidos, la cuenta se bloquea 15 minutos (RN-04, con valores de `Parametros`). Al
cambiar la contraseña, el rechazo no revela si el correo existe, si la contraseña es incorrecta o si la cuenta está
bloqueada (RN-40). CP-422 prueba intentos **simultáneos**: la cuenta queda en 5 y
bloqueada, sin que la concurrencia se coma intentos (T-122).

**25. ¿Guardan los datos de la tarjeta?**
No. Se guardan solo los últimos 4 dígitos y un token (RN-30, `Repo/PasarelaSimulada.cs`). La pasarela es simulada:
- la tarjeta terminada en 0000 se rechaza;
- las demás con formato válido se aprueban.

Cada intento queda registrado con su estado (RN-31). Lo prueban CP-32 y CP-369.

**26. ¿Cómo evitan que un cliente vea o modifique datos de otro?**
La sesión (`Repo/GestorSesion.cs`, `SesionAutenticada`) guarda la identidad verificada al iniciar sesión, y cada
operación privada la compara con el titular (RN-41). No acepta como prueba un objeto `Usuario` modificado por quien
llama. CP-113 cambia el perfil del objeto a mano y no logra elevar permisos. CP-91 intenta devolver la compra de otro y
se rechaza. Para el Organizador, RN-48 y RN-49 limitan todo a sus propios locales.

**27. ¿Qué registra la auditoría?**
- **Qué:** inicio de sesión, cambio de contraseña, compras, devoluciones, control de ingreso, gestión de eventos y
  solicitudes.
- **Con qué datos:** usuario, acción, entidad, fecha y resultado (RN-45).
- **Quién la consulta:** solo el Administrador, con filtros por período y acción.

Lo prueban CP-174, CP-424 y CP-425. **Límite conocido (T-172, P3):** algunas acciones salen con nombres internos
(«Código emitido: TelefonoOrg»), y el pago rechazado no figura como acción propia.

**28. ¿Cómo protegen los códigos de verificación?**
- Son de un solo uso.
- Se guardan como hash con sal, no en texto (`Repo/GestorCodigosCorreo.cs`).
- Vencen a los 10 minutos y admiten 5 intentos (RN-44, valores de `Parametros`).
- No se emiten más de 5 por hora por cuenta (CP-423).

Emitir uno nuevo invalida el anterior. Para que dos pedidos simultáneos no pasen el tope por hora, la emisión toma
un bloqueo con `sp_getapplock` (`Datos/RepositorioCodigosCorreo.cs`, `EmitirSiHayCupo`).

**29. ¿Inyección SQL?**
Todo el SQL usa parámetros. Es una regla del proyecto (`CLAUDE.md`, regla 5) y no hay SQL fuera de `Datos/`. Se hizo
una revisión de seguridad completa el 01/12: los hallazgos, SEG-xx, y sus arreglos están en
`docs/AUDITORIA-SEGURIDAD-2026-12-01.md`. Las validaciones que quedaron abiertas son P3 (T-129).

**30. ¿Qué pasa si alguien deja la sesión abierta?**
A los 15 minutos sin actividad se cierra, con un aviso 60 segundos antes (RN-46, `SESION_INACTIVIDAD_MIN` y
`SESION_AVISO_SEG`). La actividad dentro de las páginas web también cuenta (CP-413). CP-174 lo prueba con 2 minutos
configurados: avisa a los 90 segundos y cierra a los 120, no antes.

## F. Perfiles y RN-05

**31. ¿Por qué una cuenta tiene un solo perfil?**
RN-05: Cliente, Organizador o Administrador, excluyentes. Simplifica la autorización: cada pantalla y cada gestor
comprueban un perfil, no una combinación. **Costo conocido (T-164, P2):** un Cliente aprobado como Organizador deja de
ver sus entradas y su suscripción. **Decisión de JC (06/12):** la regla no cambia; la solicitud va a avisarlo y a pedir
confirmación antes de enviarse. En `muestra-4` todavía no avisa.

**32. ¿Por qué el Administrador no es dueño de locales? ¿Y los permisos finos?**
Para separar a quien opera la plataforma de quien vende: el Administrador revisa, aprueba y audita, pero no vende
(RN-05 y RN-34). Hoy los perfiles son fijos. El árbol de permisos con Composite que pide el anexo T04 **no está
construido**: reemplazaría cada comprobación de perfil por una de permisos, y se estimó en 20 a 30 horas
(`docs/ANEXOS-TECNICOS-T01-T08.md`).

## G. Pruebas y trazabilidad

**33. ¿Qué pruebas tienen? ¿Por qué de integración y no unitarias?**
Son 506 ejecuciones en MSTest (`Pruebas/`), todas contra SQL Server, y muchas abren las pantallas reales. Son de
integración porque los gestores son singletons que leen la tabla `Parametros`: no hay dónde inyectar un doble. Cada
corrida:
- borra y recrea `BddEventAura_Pruebas`;
- corre una prueba por vez;
- borra los datos que creó.

Se niega a correr si la base no termina en `_Pruebas`, así que la de trabajo queda a salvo (README, «Cómo correr las
pruebas»).

**34. ¿Cómo prueban la interfaz?**
Las pruebas abren los formularios reales, escriben, hacen clic, responden los cuadros de diálogo y miden posiciones.
Algunas comprueban lo que dibuja la página web (`Pruebas/PruebasInteraccionPantallas.cs`, `PruebasInterfaz.cs`). Además,
cada versión etiquetada se verifica **en pantalla** desde un clon limpio, con clics y teclas reales, y se compara lo
que se ve con la base: por ejemplo, `docs/verificaciones/verificacion-7c51812/LEEME.md`.

**35. ¿Cómo se relaciona cada regla con sus pruebas?**
Con `docs/MATRIZ-TRAZABILIDAD.md`, generada desde el catálogo de casos y el código: 51 de las 53 reglas vigentes tienen
al menos un caso. **Las dos sin caso automático:**
- **RN-07**, la capacidad total como suma de sectores, que es una derivación;
- **RN-33**, los importes en pesos, que es de formato.

Hay seis reglas con un solo caso. La matriz liga por mención: no mide cuánto de la regla cubre cada caso.

**36. ¿Cómo saben que las pruebas detectan errores, y no que solo pasan?**
Con pruebas de mutación sobre las defensas de seguridad: se rompieron a propósito 77 defensas, y la batería detectó
73, el 94,8 %, sobre `65225e7` (`docs/INFORME-MUTACION-SEGURIDAD.md`, sección 0). Las que sobrevivieron en la primera
medición dieron lugar a casos nuevos (CP-126 a CP-145). La regla fue no sacar ninguna mutación del denominador
después de ver que sobrevivía.

**37. ¿Hubo pruebas con usuarios?**
Hubo pruebas manuales de JC y de Máximo, por perfil (`docs/COMO-SE-PROBO.md` y `docs/PRUEBAS-PENDIENTES.md`). Hubo
también recorridos exploratorios de usuario nuevo, como el del 04/12 (`docs/AUDITORIA-RECORRIDO-2026-12-04.md`). El
estudio de usabilidad es **simulado**, como aceptó la cátedra: mide la interfaz real y deriva los resultados por perfil
(`docs/usabilidad/INFORME-USABILIDAD.md`). No hubo usuarios externos.

## H. Decisiones, límites y futuro

**38. ¿Qué límites conocidos tiene hoy?**
Los defectos abiertos, con prioridad, están en `docs/NOTAS-MUESTRA-4.md`. Además de esos:
- el pago, los correos y los SMS son simulados;
- «Mi cuenta» no se agranda (T-133);
- con la escala de Windows al 150 % no se verificó;
- RF-09, las recomendaciones personalizadas, quedó fuera del alcance;
- los anexos T04 (permisos) y T05 (idiomas) no están construidos.

**39. ¿Qué harían distinto?**
Tres cosas que salieron caras y están documentadas:
1. **Un punto de inyección en Negocio desde el principio**, para tener pruebas unitarias rápidas además de las de
   integración.
2. **Decidir la interfaz híbrida antes**, no a mitad del proyecto: mantener una vista web y su respaldo en Windows
   Forms duplica pantallas.
3. **Controlar el texto visible con una prueba automática desde el día uno:** se perdieron tildes en una versión
   (T-146) y recién después se agregó el barrido que lo controla.

**40. ¿Cuál es el trabajo futuro más importante?**
**Butacas numeradas:** hoy se compra por sector, y el mapa es orientativo. El diseño ya está hecho:
- una tabla `Asientos`;
- una marca `Numerado` en el sector;
- un índice único filtrado sobre las entradas pendientes o confirmadas, que garantiza en la base que dos personas no
  ocupen la misma butaca, sin un bloqueo adicional.

Se estimó en 9 a 12 días (`docs/borradores-documento/03-mejoras-futuras.md` y
`docs/DIMENSIONAMIENTO-MAPA-Y-ASIENTOS-2026-11-26.md`). Después vienen un proveedor de pago y de SMS reales, que
encajan como otra estrategia, y los anexos T04 y T05.

---

## Si no sabés la respuesta

Decí qué parte sí sabés y dónde está escrito, y ofrecé mostrarlo en el repositorio. Las preguntas sobre «cuánto
cubre» una prueba se contestan con la matriz y la medición de mutación, no con un porcentaje inventado.
