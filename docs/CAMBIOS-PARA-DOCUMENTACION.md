# Cambios del código que afectan al documento

Lo escribe la terminal de código; lo toma la terminal de documentación (rama `JC-docs`). Una línea por cambio.

| Fecha | Qué cambió | Ticket | Commit | Qué sección del documento afecta |
|---|---|---|---|---|
| 10/12 | La actividad en una vista web renueva la sesión solo si Windows registró mouse o teclado reales en los últimos 1,5 s; una pantalla que reaparece sola (por ejemplo, la Ficha al vencer la reserva) ya no la renueva | T-182 | `323c1dd` | RN-46 (inactividad), descripción de SEG-07 y del control de sesión; casos de prueba (CP-475 nuevo) |
| 10/12 | El código de verificación y el de recuperación pueden llegar por **correo real** (SMTP, Gmail, 587, STARTTLS) en texto y HTML, remitente «EventAura»; si el envío falla: «No pudimos enviar el correo. Revisá tu conexión y reintentá.», el código no se gasta y no descuenta del límite | T-199 | `647da99` | RF-01 (alta y verificación), RN-44, manejo de excepciones, arquitectura (Strategy `IEnviadorCodigos`: simulado o SMTP); casos CP-476 a CP-478 |
| 10/12 | Con correo real, las pantallas de acceso, alta y recuperación dejan de decir «correo simulado» | T-199 | `647da99` | Instructivo de usuario y capturas de alta y recuperación (el texto cambia solo en modo real) |
| 10/12 | El lanzador acepta `-CorreoReal -Remitente <cuenta>` (pide la contraseña de aplicación, que vive solo en memoria) y `-Simulado` | T-199 | `e16c68e` | Instructivo de instalación y de la demostración; seguridad (manejo de secretos) |
| 10/12 | **Limitación:** el SMS del teléfono del Organizador sigue simulado (archivo en `BandejaSimulada`) en los dos modos de correo | T-199 | `647da99` | Limitaciones y trabajo futuro; RN-51 |
| 10/12 | Catálogo: con 0 resultados ya no queda el chip de categoría de la búsqueda anterior | T-197 | `3902bb7` | Capturas del catálogo vacío, si las hay |
| 10/12 | Armador: el contador «0 de N» va en un solo renglón | T-198 | `aa18116` | Capturas del armador (Cliente Oro) |
| 10/12 | Reportes: en las lecturas el «$» queda unido al importe (espacio duro) | T-193 | `ce44d61` | RPT-05 en el anexo de reportes (texto de la lectura) |
| 10/12 | Mis entradas dice «con seguro» / «sin seguro» (antes «seguro Sí/No»); Administrar evento dice «En revisión» (antes «EnRevision») | T-196 | `4815c95` | Instructivo y capturas de Mis entradas y de Administrar evento |
| 10/12 | `errores.log` anota la carga de cada pantalla una vez (antes, una línea por segundo con el Pago abierto) | T-195 | `744b237` | Manejo de excepciones y registro (`docs/EXCEPCIONES.md`) |
| 10/12 | **Limitaciones que quedan:** T-191 (Reportes globales achicada y después maximizada se dibuja en tramos), T-192 (los selectores de fecha se anuncian con su valor), T-194 (carrera del arnés), y de T-196 el aviso del código de correo errado, el color del error de CUIT y el aviso al agregar un sector | T-191, T-192, T-194, T-196 | — | Limitaciones conocidas |
