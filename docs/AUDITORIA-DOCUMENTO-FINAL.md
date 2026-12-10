# Auditoría final del documento — Etapa 1 (solo lectura)

Claude Code, terminal de documentación, 10/12/2026, rama `JC-docs` (código idéntico a `JC` en `217bc4e`: `git diff`
vacío en `Visual/`, `Repo/`, `Datos/`, `Entidade/`, `BaseDatos/` y `Pruebas/`). No se modificó ningún archivo del
documento, del código ni de la base. No se corrió la batería ni se abrió la aplicación.

**Qué se leyó.** `Documentacion/EventAura_v2.pdf` entero, página por página (texto y las figuras de las pp. 47 a 49,
71 y 86 a 89, renderizadas); las tres consignas de parcial, la Carpeta modelo y los Requerimientos 2023; el prompt de
documentación de autoría no confirmada y el ejemplo de nota alta (un Parcial II de otra temática, leído completo; fuera
del repositorio, no se cita ni se nombra a su autor); `PLAN-DOCUMENTO`, `CIERRE-DOCUMENTO`,
`CHEQUEO-INSTRUMENTOS-DOCENTE`, `MATRIZ-COHERENCIA`, `DOCUMENTO-ENTREGABLE`, `ANEXOS-TECNICOS-T01-T08`, el encabezado y
el índice de `LISTA-PARA-MAXIMO` (3.500 líneas, no se releyó entrada por entrada), los cinco borradores y las fuentes
de `docs/diagramas/`; el esquema `BaseDatos/01-esquema.sql` con los scripts 05 a 17 y el código de `Entidade/`,
`Repo/`, `Datos/` y `Visual/` en lo que hacía falta para verificar.

**Advertencia de alcance.** La carpeta de referencia indicada no existe; los dos archivos se encontraron en la carpeta
de descargas de JC (bajados el 10/12). `CORRECCIONES-DOCUMENTO.md` (82 KB), `AUDITORIA-DOCUMENTO-CODIGO.md` (140 KB) y
`PARA-MAXIMO-DIAGRAMAS.md` (74 KB) se consultaron por sus conclusiones, no línea por línea.

---

## 0. Lo esencial en diez líneas

1. **El único documento que existe es la versión 2.4 del 28/09/2025, escrita para Trabajo de Campo I.** Carátula,
   encabezado y pie dicen «Trabajo de Campo I», «Año: 2025» y «completar». Describe un *prototipo en Figma*, no el
   sistema construido.
2. **Todo lo de después (versión 2.6) está preparado pero no aplicado**: `LISTA-PARA-MAXIMO.md` y los borradores. El
   fuente Word sigue sin aparecer desde el 04/11. Es el bloqueo número uno.
3. **Ni la 2.4 ni la 2.6 preparada encuadran el trabajo como Trabajo de Diploma.** La guía exige una iteración
   *distinta* de la de Ingeniería de Software y los anexos propios de Diploma: **Auditoría** y **Resguardo y
   restauración**. No hay segunda iteración core desarrollada ni anexo de resguardo; la auditoría existe en el código
   pero no registra valores originales ni el cierre de sesión.
4. La p. 89 (DER) está **en blanco**; la p. 45 anuncia una tabla de iteraciones que **no está**; las pp. 57 a 61
   muestran **pseudocódigo** que no es el código; las figuras de las pp. 86 a 88 no coinciden con el código.
5. Los diagramas nuevos de `docs/diagramas/` están bien y casi al día. Hay un desvío: la secuencia de reserva no
   muestra el tope de RN-55 (03/12). El DER no tiene `Eventos.Descripcion`.
6. **Patrones:** el código tiene Singleton (creacional) y Strategy (comportamiento: `IExportador`,
   `IEnviadorCodigos`, `IVerificadorIdentidad`). **No hay un patrón estructural documentado**, y la consigna pide uno de
   cada tipo. No hay Composite de permisos, ni State, ni Observer.
7. **Faltan tres piezas de gestión** que el ejemplo de nota alta sí tiene y la guía pondera: matriz de riesgos,
   métrica formal (puntos de función o de casos de uso) y métricas de seguimiento. Falta también la prueba de caja blanca
   con complejidad ciclomática.
8. **Recomendación:** dar por perdido el Word y armar el documento final desde cero. Usar como fuente lo ya verificado
   en `docs/`. La alternativa es aplicar 3.500 líneas de parches a un fuente que nadie tiene.
9. **Se puede avanzar sin JC** en casi todo. **Faltan sus datos** (comisión, turno, legajos, fechas, aportes y
   devolución del Parcial 1) y **sus decisiones** sobre la segunda iteración y la auditoría (sección 9).

---

## 1. Estado real

### 1.1 Versión del documento

| Pieza | Estado |
|---|---|
| `Documentacion/EventAura_v2.pdf` | **Versión 2.4, 28/09/2025, 112 páginas.** Armado con pypdf a partir de partes convertidas con LibreOffice. Lo único que existe |
| Versión 2.5 / 2.6 | **Solo como instrucciones**: `LISTA-PARA-MAXIMO.md` (página por página, con marcadores `[[...]]`), `CORRECCIONES-DOCUMENTO.md` y los borradores 01 a 05. **No hay constancia de que Máximo haya aplicado nada** (pregunta 1 de `PLAN-DOCUMENTO.md`, abierta desde el 06/12) |
| Fuente editable | **No aparece** (buscado el 04/11 en todo el equipo y en las ramas). Plan B en `DOCUMENTO-ENTREGABLE.md` |
| Parcial 2 de EventAura (27/10/2026) | Hay un entregable fuera del repositorio que declara un **Composite `GestorPermisos`** y un **Strategy `ServicioFidelizacion`**. **Ninguno de los dos existe en el código.** Si el docente lo tiene, puede comparar (pregunta 9.4) |

### 1.2 Qué cambió en el producto desde la 2.4

| Tema | 2.4 dice | Hoy (código `217bc4e`) |
|---|---|---|
| Naturaleza del producto | Prototipo navegable en Figma, «sin backend» (pp. 9, 18, 21, 24, 40, 41, 45) | Aplicación de escritorio construida: Windows Forms con 17 vistas web locales (WebView2, `Visual/Web/*.html`), cuatro capas y SQL Server |
| Tecnología | «Windows Forms y ASP.NET Core» (p. 9) | No hay ASP.NET Core |
| Requerimientos | RF-01 a RF-13 | **RF-01 a RF-22**; RF-09 queda como Won't have. Los nuevos son verificación del correo, recuperación de la contraseña, auditoría, protección de la sesión y de la contraseña, mapa de sectores, portadas, solicitud para ser Organizador, publicación con revisión del primer evento y tres perfiles |
| Reglas | 36 vigentes (RN-01 a RN-37) | **53 vigentes, RN-01 a RN-55**, con RN-27 y RN-42 dadas de baja. **RN-55** (03/12) fija un tope de 6 entradas por cliente y por evento, sumando compras |
| Perfiles | Cliente y Administrador (RN-05) | **Cliente, Organizador y Administrador** (`CK_Usuario_TipoUsuario`, script 11), más el circuito de solicitud y la aprobación del primer evento (scripts 12 a 15) |
| Estados del evento | «Publicado, Agotado, Cancelado» (p. 58) | `Borrador`, `EnRevision`, `Publicado` y `Suspendido` (`CK_Eventos_Estado`) |
| Correo | W-03 lo excluye; «se envía por correo» (p. 40) | `EnviadorSmtp` (Strategy sobre `IEnviadorCodigos`), elegido por entorno (`c6d54a2`, `db02dd4`). **Según JC, el correo real por SMTP está en curso en la terminal de código.** El SMS sigue simulado. `03-mejoras-futuras.md` todavía dice «correo simulado» |
| Auditoría | No existe (W, T06 como trabajo futuro) | Tabla `Auditoria`, trigger `TR_Auditoria_SoloAltas` (RN-45) y consulta del Administrador. Registra el inicio de sesión, las compras, la gestión de eventos, el control de ingreso y las cuentas. **No registra el cierre de sesión ni los valores anteriores** (ver 2.3) |
| Pruebas | 10 casos (CP-01 a CP-10), cobertura del 22,2 % | **522 ejecuciones**, 522/522 dos veces sobre `96213c1` (09/12). Catálogo hasta **CP-474**, con 333 identificadores. 51 de 53 reglas con caso (faltan RN-07 y RN-33). Mutación: 73 de 77 |
| Estado de cierre | — | **`muestra-5` es el último tag** (`4179419`). **`muestra-6` está pendiente** porque se reabrió T-182 (la vista que vuelve sola tras vencer la reserva renueva la sesión). T-191 a T-198 son P3. La batería final y las capturas 42, 43, 45 y 49 esperan `muestra-6` |

### 1.3 Secciones del PDF que hoy dicen algo desactualizado o falso

| Pp. | Sección | Qué está mal |
|---|---|---|
| 1 | Carátula | «Trabajo de campo», 2025, comisión, turno y legajos sin completar, «Maximo» sin tilde. No dice versión ni nombre del documento |
| 2 a 5 (pie y encabezado) | Todas | «Materia: Trabajo de Campo I», «Año: 2025», «versión 2.4», legajos «completar». El nombre de sección es incorrecto en las pp. 47 a 49 y 86 a 89 |
| 6 | Historial | Termina en 2.4; cinco versiones con la misma fecha |
| 7 y 8 | Resumen ejecutivo | Treinta y seis reglas, diez pruebas, cobertura del 22,2 %, «sesiones simuladas a repetir» |
| 9 | Descripción | «ASP.NET Core»; «entre junio y diciembre de 2025» |
| 9 a 11 | Objetivos | Medibles contra un *prototipo en Figma*. OE-3, OE-5 y OE-6 son funciones del sistema. OE-5 habla de HTTPS |
| 12 a 14 | Interesados | Falta Juan Cruz Riggio. Faltan el Organizador y el Administrador como roles. El «Soporte técnico» figura como de la UAI |
| 15 a 17 | Cronograma | «Fecha estimada: x» nueve veces; fases de «prototipo» y «reportes simulados» |
| 18 a 20 | Criterios de aceptación | Navegadores, Figma y responsive; «recomendaciones» (RF-09 es Won't) |
| 20 y 21 | Supuestos | «Sin backend real», «prototipo navegable» |
| 22 a 24 | RF y RNF | Trece RF; RNF-03 de navegadores |
| 25 a 27 | Reglas | 36; RN-05 con dos perfiles; faltan RN-38 a RN-55 |
| 33 | Parámetros | Tabla desalineada: los valores no corresponden a su fila |
| 35 a 38 | Priorización | Trece RF y 78 puntos; W-03 (correo) contradice el SMTP |
| 39 a 45 | Minutas y prototipos | Duplicados (dos copias). El cliente ficticio es «Pablo Arrieta» en las minutas y «Jorge Gastón Gómez» en los interesados. «Desarrollados en Figma». Hay una «pantalla de carrito» que no existe |
| 40 y 41 | Descripción funcional y alcance | Sitio web responsive, motor de recomendaciones, reclamos de seguros y sistema de tickets de soporte: nada de eso existe |
| 45 | Iteraciones | «En la siguiente tabla…» **y no hay tabla** |
| 47 a 49 | Guion de interfaz | Capturas viejas. «Locales, vehículos, conductor» no son del dominio |
| 50 | Instructivo | «Servicios, seguro y descuento aún no implementados»: hoy lo están |
| 52 y 53 | Figuras 1 a 4 | «Espacio reservado para captura» (las capturas están en `docs/capturas/`) |
| 57 a 61 | Implementación | Pseudocódigo con clases que no existen (`ItemPaquete`, `Recomendacion`, `GestorAutenticacion`) y estados que no existen |
| 62 a 67 | Lógica de descuento | El `CHECK` tiene tres estados contra cuatro en la base. El código «ilustrativo» no es el real. La secuencia en texto llama a métodos inexistentes. «Del mismo modo que GestorClientes» |
| 68 a 70 | Pruebas | Diez casos con `Fake.*` que no son las pruebas reales |
| 71 | Casos de uso | Diagrama viejo: «include» hacia un actor (la pasarela), CU de locales, «Administrador (vendedor)» |
| 72 a 85 | CU-01 a CU-08 | Lenguaje de prototipo, «puntos», «recomendaciones». Faltan CU-09 a CU-21 |
| 86 a 88 | Dominio, clases, secuencia, estados, robustez, dominio actualizado y actividad | No coinciden con el código: `ControladorCompra`, `ServicioNivel`, `double`, `Carrito`, estados «Disponible/Vendida». La robustez está dibujada como secuencia. La actividad pone al sistema como actor, sin carriles |
| 89 | DER | **Página en blanco** |
| 90 a 97 | Usabilidad | Las sesiones son simuladas (aceptado). Hay que relacionarlas con el rediseño (U-01 a U-13 en `docs/usabilidad/`) |
| 98 a 105 | A02 | Clase `Filtro` y `Lectura()` que no existen; SQL de RPT-01 viejo. El código de exportación no es el de `Visual/ExportadorPDF.cs` |
| 106 a 109 | Matriz | 13 RF, 36 RN y 10 CP: totalmente desactualizada |
| 110 y 111 | Conclusiones | «22,2 %», «desarrollar T01 a T08 como trabajo futuro» |
| 112 | Bibliografía | Falta lo técnico nuevo (WebView2, PBKDF2, WCAG) |

---

## 2. Cumplimiento de la guía oficial

La consigna de los parciales tiene **13 puntos más formalidades**. Los Requerimientos 2023 agregan lo propio del
**Trabajo de Diploma**: una iteración distinta y los anexos de Auditoría, Resguardo y restauración, un patrón, un
reporte y un instructivo. La columna **2.4** juzga el PDF actual. La columna **Preparado** juzga lo que hay en `docs/`
listo para pegar. Horas de una persona, estimadas.

### 2.1 Formalidades

| Ítem | 2.4 | Preparado | Qué falta | Horas |
|---|---|---|---|---|
| Portada con los datos del examen (Facultad, Carrera, Alumno, Sede, Asignatura, Turno, Profesor, Fecha, Parcial N.°) | **Falta** (p. 1: TC I, 2025, «completar») | Parcial (LISTA p. 1: año 2026; espera comisión, turno y legajos) | Rehacerla como Trabajo de Diploma, con los datos de JC | 0,5 |
| Resumen ejecutivo | Completo, pero con cifras viejas (pp. 7 y 8) | Parcial (cifras con marcadores) | Cifras de `muestra-6` y mención de la iteración de Diploma | 1 |
| Índice con números de página | Completo (pp. 2 a 5) | Se regenera | Generarlo al final | 0,3 |
| Encabezado y pie | Parcial (en todas, pero con datos falsos) | Parcial | Materia, comisión, turno, legajos, año, versión y nombre de sección correcto | 0,5 |
| Numeración de figuras y tablas | **Falta** (solo las figuras 1 a 4; unas 73 tablas sin número) | Falta | Numerar todo y agregar índice de figuras | 1,5 |
| Consideraciones, aclaraciones y conclusiones | Parcial (pp. 110 y 111, viejas) | Parcial (`03-mejoras-futuras.md`) | Conclusiones sobre el producto real y la iteración de Diploma | 1 |
| Bibliografía | Completa, incompleta en lo técnico | Parcial | Sumar las fuentes de los borradores 01 y 04 | 0,3 |
| Hoja de seguimiento | Completa (p. 6), sin fechas reales | Parcial (fila 2.6) | Filas de Diploma y una fila explícita con lo corregido de la devolución del Parcial 1 | 0,5 |

### 2.2 Los 13 puntos

| # | Punto | 2.4 | Preparado | Qué falta | Horas |
|---|---|---|---|---|---|
| 1 | Nombre | Completo | — | — | 0 |
| 2 | Siglas | Completo (EVAU, p. 9) | — | — | 0 |
| 3 | Descripción (200 palabras como máximo) | Parcial: menciona ASP.NET y 2025 | Completo (B-01) | — | 0,2 |
| 4 | Objetivos medibles y no funcionales | **Falta**: medibles contra Figma; OE-3, 5 y 6 son funciones | Completo (I-1) | Rehacer el «cuándo» con fechas reales | 0,5 |
| 5 | Alcance, inclusiones y exclusiones | Parcial (sin formato de inclusiones y exclusiones; promete funciones inexistentes) | Completo (B-10) | Sumar el Organizador, la auditoría y el correo | 0,5 |
| 6 | Interesados (todos los campos) | Parcial: falta JC y el cliente tiene dos nombres | Parcial (I-2) | Pasar a tabla, como el ejemplo; sumar Organizador y Administrador | 1 |
| 7 | Cronograma de hitos | **Falta**: «x» nueve veces | Falta (espera fechas) | Fechas reales por iteración, con **recursos, costos y métricas de seguimiento** | 2 |
| 8 | Criterios de aceptación (generales y por core, verificables) | Parcial: vagos, de prototipo | Parcial (B-07, B-08, B-18) | Tabla CA-xx por core con umbral y caso CP-xx que lo prueba | 2 |
| 9 | Supuestos | Parcial (de prototipo) | Completo (B-14, B-15) | — | 0,2 |
| 10 | Restricciones | Parcial (de prototipo) | Completo (B-12, B-13) | **Matriz de riesgos** (probabilidad, impacto, mitigación y responsable) | 1,5 |
| 11 | Minutas, prototipos y especificación de RF | Parcial: duplicado y contradictorio | Parcial | Una sola copia; tabla RF con actor, reglas y validaciones (22 RF) | 2 |
| 12 | Iteraciones y artefactos del core (a, b, 1 a 6) | **Parcial**: la tabla falta; el DER está en blanco; los diagramas no coinciden con el código | Completo para el **core de Trabajo de Campo** (armado de paquetes) | Ver 2.3: **falta la iteración core de Diploma** | 12 a 16 |
| 13 | Hoja de seguimiento | Parcial | Parcial | Ver formalidades | — |

### 2.3 Lo propio del Trabajo de Diploma (Requerimientos 2023)

| Exigencia | Estado | Evidencia | Qué falta | Horas |
|---|---|---|---|---|
| **Una segunda iteración completa, distinta de la de Ingeniería de Software** | **Falta** | La 2.4 y la 2.6 desarrollan un solo core: RF-05, armado de paquetes. Es el de Trabajo de Campo | Elegir el core de Diploma y desarrollar a, b y 1 a 6. Candidato natural, porque ya existe y tiene estados y reglas propios: **la publicación de eventos con revisión del primer evento** (RF-20/RF-21, RN-54, estados `Borrador → EnRevision → Publicado/Borrador`, `Suspendido`) | 12 a 16 |
| **Anexo Auditoría** (trazabilidad con valores originales; inicio y cierre de sesión; reportes) | **Parcial** | Tabla `Auditoria` (usuario, acción, entidad, fecha y resultado) y trigger de solo altas. Se audita el inicio de sesión (`GestorUsuarios.cs:60`). **`GestorSesion.Cerrar()` no audita.** No hay valores anteriores ni posteriores de ninguna entidad | Documentar lo real con sus artefactos (DER, trigger, clases 6b y secuencia). Para la trazabilidad con valores originales y el cierre de sesión, **decide JC**: implementar en la terminal de código o declararlo como limitación | 3 (doc.) |
| **Anexo Resguardo y restauración** (políticas, medio, frecuencia, responsable e instructivos) | **Falta** | No hay nada en la aplicación ni en el documento. Solo el backup manual del 04/11 | Políticas con ventajas y desventajas (completo, diferencial y log), instructivo de resguardo y de restauración con herramientas de SQL Server (la guía lo permite) y verificación con `RESTORE VERIFYONLY`. **JC tiene que correrlo una vez** para que la evidencia sea real | 3 |
| Patrón de diseño implementado (anexo) | Parcial | Singleton y Strategy existen (`clases-8a`, `8b`, `8d`) | Ficha con tipo GoF, problema, motivo y código real (como el ejemplo) | 2 |
| Al menos 3 patrones GoF, uno de cada tipo | **Parcial: falta el estructural** | Singleton (creacional), Strategy (comportamiento). Repository y la jerarquía de reportes no son GoF estructurales | Verificar en el código si alguno califica de verdad (por ejemplo, `PanelWeb` sobre `PanelWebMotor`). **No se documenta uno que no exista** | 1 a 2 (Opus) |
| Reporte implementado (anexo, con gráfico) | Completo en el código; viejo en el PDF | A02 preparado | Pegar el A02 corregido y la captura con gráfico | 1 |
| Instructivo del core de Diploma | **Falta** | Solo existe el de armado de paquetes | Instructivo de «Publicar un evento», con capturas de `muestra-5` | 2 |
| Seguridad (usuarios, grupos y permisos) | Parcial | Tres perfiles fijos; no hay grupos ni permisos | Declararlo como alcance y limitación (no se agrega funcionalidad sin JC) | 0,5 |
| Métrica (puntos de función, de casos de uso o de historia) | **Falta** | Hay puntos MoSCoW relativos (78 pts = 312 h), no un conteo formal | Conteo por puntos de casos de uso sobre los 21 CU, con su estimación y su comparación con lo real | 2 |
| Prueba de caja blanca (ruta básica y complejidad ciclomática) y de caja negra | **Falta la blanca** | 522 ejecuciones, todas de caja negra o de integración | Grafo de flujo de un método real (`GestorCompras.Confirmar`), V(G), rutas y casos CP que las recorren | 2 (Opus) |

---

## 3. Formato de la Carpeta modelo

Medido sobre el PDF con PyMuPDF.

| Requisito | Pedido | Actual (2.4) | Desvío |
|---|---|---|---|
| Tipografía | Arial: 12 el cuerpo, 13 los subtítulos y 14 los títulos | **Liberation Serif 11** el cuerpo; títulos Bold de 13 y 20. Hay páginas en EB Garamond, Roboto Mono y Times | **No cumple** |
| Márgenes | Izquierdo 3, derecho 2, superior 4 e inferior 1,5 cm | El cuerpo empieza a 72 pt (**2,54 cm**) del borde izquierdo y llega a 523 pt (derecho de unos 2,58 cm). El encabezado arranca a unos 0,8 cm del borde superior | **No cumple** el izquierdo; el resto hay que medirlo en el Word |
| Encabezado (todas menos la carátula) | Universidad y Facultad, materia, docente, localización, comisión y turno, año, título, alumno, **legajo**, sección, número de página; logo, fecha y versión en la plantilla | Está, pero dice **«Trabajo de Campo I»**, «Comisión: completar», «Turno: completar», **«Año: 2025»**, legajos sin completar. No tiene logo ni fecha. La sección es incorrecta en 7 páginas | **No cumple** en el contenido |
| Pie | Número de página centrado | Centrado | Cumple |
| Carátula | Sistema, alumno, localización, comisión, turno, año, docente, nombre del documento y versión | Falta comisión, turno, legajos y versión. Año 2025. «Informe complementario al trabajo de campo I» | **No cumple** |
| Índice | Todos los títulos con sus páginas | Completo, pero con secciones duplicadas (dos «Definición de requerimientos», dos «Minutas») | Parcial |
| Historial de revisión | Fecha, versión, autor y descripción | Está | Cumple (fechas reconstruidas) |
| Apéndices | Al final, uno por documento, con letra | Los anexos (A02, usabilidad, matriz) están intercalados y sin letra | **No cumple** |
| Figuras y tablas | Numeradas, legibles | Solo las figuras 1 a 4 numeradas, y son marcos vacíos. Diagramas sin epígrafe. El DER, en blanco | **No cumple** |
| Ortografía | Correcta | «pefrsonalizados» (p. 41), «deberan» (p. 20), «Caso de usos importantes» (p. 72) | Parcial |

**Nota:** el ejemplo de nota alta tampoco usa Arial (usa Carlito y Caladea). No hay evidencia de que el docente
penalice la tipografía. Aun así, si se rehace el documento, cuesta lo mismo hacerlo con la norma.

---

## 4. Comparación con el ejemplo de nota alta

**Igual / Mejor / Peor** compara la 2.4 y, entre paréntesis, lo preparado.

| Ítem | Ejemplo | EventAura | Juicio |
|---|---|---|---|
| Requerimientos core con la cadena completa | **Dos** (una iteración cada uno), de la actividad al código y el DER, con una tabla «punto de la consigna → sección» por core | Uno (paquetes); en la 2.4 la cadena está rota (DER en blanco, diagramas falsos) | **Peor** (preparado: igual para un core, peor por la falta del segundo) |
| Objetivos medibles | Los nuevos con umbral y plazo («100 fichas al cierre de la iteración 4», «menos del 5 %», «7 días») | Medibles contra un prototipo; tres son funciones | **Peor** (preparado: igual) |
| Criterios de aceptación por core | Tabla CA-01 a CA-10 por core, que cita las RN | Generales y vagos; los D-1 a D-7 del descuento son buenos pero de un solo módulo | **Peor** (preparado: parcial) |
| Matriz de riesgos | R01 a R12 con probabilidad, impacto y mitigación | **No hay** | **Peor** |
| Minutas | Seis, con fecha, participantes, objetivo, temas, conclusiones y pendientes | Dos, duplicadas, una sin fecha, con nombres que se contradicen | **Peor** |
| Interesados | Tabla de 15 con todos los campos | Siete en viñetas; falta JC | **Peor** (preparado: casi igual) |
| Tiempo, costo y métricas de seguimiento | Horas por actividad (162 h), recursos y 10 métricas de seguimiento | Puntos MoSCoW (312 h) y costo con valor hora (preparado). **Sin métricas de seguimiento** | **Mejor** en estimación (factibilidad económica y costo), **peor** en métricas |
| Secuencias por capas | Capas rotuladas, **mensajes numerados**, alt, loop y opt, transacción y reversión | Preparado: tres secuencias con alt y opt sobre métodos reales, **sin numerar**, sin la capa web ni la base como línea de vida, y la 1 sin RN-55 | **Peor** en forma, **mejor** en veracidad (cada método existe) |
| Clases: navegabilidad, multiplicidad y estereotipos | Un diagrama apaisado con estereotipos de patrón («Context», «abstract») y roles en el extremo | Preparado: once vistas por capa, con navegabilidad y multiplicidad; los patrones en vistas aparte | **Igual**; mejor en legibilidad (vistas chicas) |
| Texto de cada patrón | Problema, solución, beneficio, tipo GoF, figura y código | Preparado: Singleton y Strategy con su código; falta el estructural | **Peor** (falta un tipo) |
| DER con tabla de relaciones y restricciones | Tabla relación → cardinalidad → FK, más las restricciones (UNIQUE y CHECK con la RN que cubren) | 2.4: en blanco. Preparado: cuatro vistas con PK, FK, UQ y CK | **Peor** en la 2.4; preparado **igual** si se agrega la tabla de relaciones |
| Hoja de seguimiento | 24 filas fechadas, incluida la corrección según la devolución del Parcial 1 | 11 filas, con fechas reconstruidas; no menciona la devolución | **Peor** |
| Tabla «punto de la consigna → sección» | Sí, una por core | No | **Peor** |
| Legibilidad de figuras | Diagramas grandes, algunos al límite | 2.4: robustez y secuencia ilegibles a 100 %. Preparado: 8,5 pt o más (verificado el 17/11) | **Mejor** lo preparado |
| Pruebas | 143 controles de punta a punta | 522 ejecuciones, mutación y verificación independiente | **Mucho mejor** (no está en la 2.4) |
| Factibilidad económica | No hay | Modelo de contribución, punto de equilibrio y ventana | **Mejor** (diferencial) |

**Lectura.** EventAura tiene más producto y más verificación que el ejemplo. Pierde en lo que el docente ve primero:
la estructura de dos iteraciones, las tablas de gestión (riesgos, métricas y CA por core) y la coherencia visible del
PDF.

---

## 5. Verificación contra el código

### 5.1 Capas y nombres

- **Capas reales:** `Visual` (WinForms, más `Visual/Web` con WebView2 y `PanelWeb`) → `Negocio` (carpeta `Repo/`,
  gestores Singleton) → `Datos` (repositorios Singleton sobre `RepositorioBase`, único lugar con SQL) → SQL Server.
  `Entidade` contiene POCOs y enums. Se contaron 36 gestores y repositorios, todos con constructor privado e `Instance`.
- **Secuencias preparadas:** las 15 operaciones nombradas existen en el código (por ejemplo `Iniciar`, `Confirmar`,
  `Cobrar`, `Rereservar`, `MarcarVencidas` y `ReevaluarNivel`). `Iniciar` y `Confirmar` se llaman desde
  `FrmCompraCliente.cs:420` y `frmPago.cs:162`, igual que en el diagrama.
- **Desvío:** `secuencia-compra-1-reserva.puml` (18/11) muestra `GestorPaquetes.Validar(p)`. Hoy `Iniciar` llama a
  `GestorFidelizacion.ObtenerCliente` y a `PrepararParaCompra(p, tope)`, que valida RN-55 con
  `ValidarTopeEntradasParaEvento` (`GestorCompras.cs:66-68`). **La secuencia está mal, no el código.**
- **2.4, pp. 61, 67, 87 y 102 a 105:** `GestorAutenticacion`, `ControladorCompra`, `ServicioNivel`,
  `RegistrarCompra(resumen)`, `Reporte.Lectura()` y `Filtro` **no existen**. **El documento está mal.**

### 5.2 Estados: las cuatro listas y las transiciones

| Entidad | Diagrama | Clase o enum | Base | Código | Transiciones |
|---|---|---|---|---|---|
| Entrada | Pendiente, Confirmada (sin ingreso / ingresada), Reembolsada, Vencida | `EstadoEntrada` | `CK_Entradas_Estado` | Igual | **Coinciden** con los `UPDATE` condicionados: Pendiente→Confirmada (`RepositorioCompras.cs:362`), Pendiente→Vencida (:511-515, :564-576), Confirmada sin ingreso→Reembolsada (:262-263, `FechaIngreso IS NULL`). El rechazo libera el cupo sin cambiar el estado (Pendiente→Pendiente). **2.4, p. 87: falso** (Disponible, Reservada, Vendida y Cancelada) |
| Compra | No tiene diagrama propio | `EstadoCompra` (los mismos cuatro) | `CK_Compras_Estado` | Igual | **2.4, p. 63: falso** (tres estados) |
| Pago | — | `EstadoPago` (Aprobado, Rechazado) | `CK_Pagos_Estado` | Igual | Sin transiciones (se inserta el resultado) |
| Evento | **No tiene diagrama** | **No hay enum:** son constantes de texto en `GestorEventos.cs:15-18` | `CK_Eventos_Estado` (Borrador, EnRevision, Publicado, Suspendido) | Borrador→Publicado o EnRevision (:103); EnRevision→Publicado (`RepositorioEventos.cs:145`); EnRevision→Borrador con motivo (:166); →Suspendido | **Es el ciclo de vida del core de Diploma.** Falta el diagrama; la clase lo muestra como `string` |
| Solicitud de Organizador | No tiene | `string` | `CK_SolicitudesOrganizador_Estado` (Pendiente, Aprobada, Rechazada) y una pendiente por usuario (`UX_..._Pendiente`) | Igual | Falta el diagrama si entra en la iteración de Diploma |
| Suscripción | — | `Activa` (bit) | `UX_Suscripcion_Activa` filtrado | Igual | No hace falta diagrama |

### 5.3 DER contra el script

- **Coinciden** en las cuatro vistas `er-1` a `er-4`: PK, FK (incluida `FK_Locales_Propietario → Usuario(ID)`), UQ
  (`UQ_Usuario_Mail`, `UX_Entradas_CodigoQR`, `UX_Seguros_ID_Entrada`, `UX_ListaEspera`, `UX_Suscripcion_Activa`,
  `UX_SolicitudesOrganizador_Pendiente`) y CK (TipoUsuario, Estado de Entradas, Compras, Pagos, Eventos y Solicitudes;
  `Ultimos4`, `CantidadVendida = 1`, Capacidad). Usuario→Cliente, Propietario y Administrador son 1 : 0..1 con PK·FK:
  es correcto.
- **Desvío:** `er-1` no tiene `Eventos.Descripcion NVARCHAR(400)` (script 17, 03/12). **El diagrama está mal.**
- **Falta para igualar al ejemplo:** la tabla «relación → cardinalidad → FK» y la lista de restricciones con la RN
  que cubre cada una. Los datos están en los comentarios del script.
- **2.4, p. 63:** `CK_Compras_Estado` con tres valores. **El documento está mal.**

### 5.4 Patrones que existen de verdad

| Patrón | Tipo GoF | Dónde | ¿Documentado? |
|---|---|---|---|
| Singleton | Creacional | Los 36 gestores y repositorios (`private static readonly … Instancia`, constructor privado) | Sí (`clases-8a`) |
| Strategy | Comportamiento | `IExportador`/`ExportadorPDF`; `IEnviadorCodigos`/`EnviadorSimulado`/`EnviadorSmtp`; `IVerificadorIdentidad` con su versión simulada y la externa | Sí (`8b`, `8d`); conviene sumar `EnviadorSmtp` |
| Repository | No es GoF | `Datos/Repositorio*` | Sí (`8a`) |
| Herencia de reportes | No es GoF; `Reporte` es abstracta, sin método plantilla | `Repo/Reporte*.cs` | Sí (`8c`), sin presentarla como patrón: es correcto |
| **Estructural (Facade, Proxy, Adapter…)** | — | **No hay uno documentado.** Candidato a revisar: `PanelWeb` envuelve `PanelWebMotor` (WebView2) con respaldo | **No** |
| Composite, State, Observer | — | **No existen** (los perfiles son texto fijo; los estados son enums o texto) | No: correcto. **No hay que documentarlos** |

---

## 6. Errores frecuentes y comprobaciones de coherencia, sobre el documento actual

Se corrieron sobre la **2.4**, que es el documento que existe. La última columna dice cómo queda lo preparado,
verificado hoy contra el código actual. No se copiaron resultados viejos.

### 6.1 Los 16 errores frecuentes

| # | Error | 2.4 | Dónde | Preparado, hoy |
|---|---|---|---|---|
| 1 | Atributo FK más línea | **Falla** | p. 86 (`Cliente.nivel` con línea a NivelUsuario), p. 88 (id en todas las clases) y pp. 57 a 61 | Pasa |
| 2 | Multiplicidad faltante o en dependencias | **Falla** | p. 88: herencias de `ProductoServicio`; varias asociaciones sin multiplicidad en un extremo | Pasa |
| 3 | Composición mal usada | Pasa (no hay) | — | Pasa (no hay) |
| 4 | Navegabilidad invertida | **No evaluable**: no hay flechas | p. 86 | Pasa |
| 5 | 1:N dibujado 1:1 sin UNIQUE | **No evaluable**: el DER está en blanco | p. 89 | Pasa (Seguro 0..1 con `UX_Seguros_ID_Entrada`) |
| 6 | N:M sin intermedia | **No evaluable** | p. 89 | Pasa (`ServiciosEvento`, `CompraServicios`) |
| 7 | Herencia por conveniencia | **Falla** | p. 88: `Entrada` hereda de `ProductoServicio` | Pasa |
| 8 | include/extend al revés o sin condición | **Falla** | p. 71: include hacia el actor Pasarela; ningún extend | Pasa (vistas por actor) |
| 9 | Robustez con conexiones prohibidas | **Falla** | p. 88: dibujada como secuencia, con mensajes del actor al control | Pasa (verificado hoy: Actor–Boundary, Boundary–Control, Control–Control y Control–Entity) |
| 10 | Secuencia que no coincide con el código | **Falla** | pp. 67 y 87 | **Falla leve:** la secuencia 1 no tiene RN-55 (5.1) |
| 11 | Clases de software en el dominio | Pasa en el conceptual; dudoso en el actualizado (`Carrito`) | p. 88 | Pasa |
| 12 | El sistema como actor o carril | **Falla** | p. 89: la actividad sin carriles («Mostrar pantalla…») | Pasa (actividades 0 a 3 con carriles de negocio; revisar la 0 de publicación) |
| 13 | Estados distintos entre listas | **Falla** | pp. 63 y 87 contra la base | Pasa para Entrada; **falta Evento** |
| 14 | Objetivos que son funciones o no medibles | **Falla** | OE-3, OE-5 y OE-6 | Pasa (I-1) |
| 15 | Patrón nombrado sin estructura en el diagrama | **Falla** | p. 64: «singleton» sin diagrama | Pasa para lo nombrado; **falta el estructural** |
| 16 | Figuras ilegibles a 100 % | **Falla** | pp. 87 y 88 (secuencia y robustez minúsculas); p. 89 vacía | Pasa en los diagramas (8,5 pt). La figura 1 del instructivo queda a 7,2 pt por decisión |

**Resultado sobre la 2.4: 11 fallan, 2 pasan y 3 no se pueden evaluar.** Lo preparado: 14 pasan y 2 fallan leve (10 y
el patrón de la 15).

### 6.2 Las 10 comprobaciones de coherencia

| # | Comprobación | 2.4 | Preparado, hoy |
|---|---|---|---|
| 1 | RF core → CU, robustez, secuencia y código | **No** (no hay DER; el código es pseudocódigo) | Sí para RF-05; **no hay core de Diploma** |
| 2 | Estados idénticos en las cuatro listas **y en las transiciones** | **No** | Sí para Entrada (las transiciones se verificaron hoy en el SQL); **Evento sin diagrama** |
| 3 | Clases del dominio en el diagrama de clases | **No** (`Carrito`, `ProductoServicio` y `Hospedaje` no existen) | Sí, con el párrafo de equivalencias |
| 4 | Misma multiplicidad en dominio, clases y DER | **No evaluable** (DER en blanco) | Sí |
| 5 | FK y línea a la vez | **No** | Sí |
| 6 | Toda 1:1 con UNIQUE | **No evaluable** | Sí |
| 7 | Composición con cascada o baja lógica | Sí (no hay) | Sí (no hay) |
| 8 | Métodos de la secuencia en las clases y el código | **No** | Sí: los 15 existen; falta `ValidarTopeEntradasParaEvento` en la secuencia 1 |
| 9 | Nombres consistentes y glosario | **No** (Pablo Arrieta / Jorge Gómez; Administrador / Propietario / Organizador). No hay glosario | Parcial: falta el **glosario** (G03 de la Carpeta modelo lo pide) |
| 10 | Devolución del Parcial 1 en la hoja de seguimiento | **Bloqueada**: no hay devolución | Bloqueada |

---

## 7. Lo que el docente probablemente pregunte o marque, por riesgo

1. **«Esto es Trabajo de Campo, ¿dónde está la iteración de Diploma?»**: carátula, encabezado y un solo core. Es
   determinante para la aprobación (el 60 % de los ítems).
2. **«¿Dónde está la auditoría con los valores anteriores y el cierre de sesión? ¿Y el resguardo?»**: son los dos
   anexos que la guía pide para Diploma.
3. **El DER en blanco y los diagramas que no coinciden con el código** (pp. 86 a 89), si llega una versión 2.4
   remendada. El docente «corrige con mucho detalle los diagramas».
4. **«Dijeron que era un prototipo en Figma»** frente a una aplicación construida: contradicción en todo el texto.
5. **Patrones: uno de cada tipo GoF.** Falta el estructural. Y si el docente tiene el Parcial 2 del 27/10, que
   declaraba Composite y Strategy en clases que no existen, va a preguntar dónde están.
6. **Estimación y gestión:** no hay matriz de riesgos, métrica formal ni métricas de seguimiento. El cronograma tiene
   «x». Pesan en «estimaciones de tiempos y costos» y en «técnicas avanzadas de gestión».
7. **Criterios de aceptación que no se pueden verificar** y la tabla de iteraciones vacía (p. 45).
8. **Datos simulados** (usabilidad y minutas): la cátedra los acepta, pero hay que poder defender que la medición es
   sobre la aplicación real (`docs/usabilidad/`).
9. **Formato:** comisión «completar», año 2025, tipografía, márgenes, figuras sin número y anexos sin letra.
10. **En la exposición:** qué hizo cada integrante, cómo se usó la IA, por qué WebView2, por qué no hay correo real o
    sí lo hay, y T-182 si se ve en la demostración.

---

## 8. Plan hasta el domingo 13/12

### 8.1 Decisión previa (JC, hoy)

**Recomiendo el plan B, armar el documento nuevo, y no esperar el Word.** Los motivos:
- el fuente no apareció en cinco semanas;
- la lista de parches tiene 3.500 líneas;
- el documento tiene que cambiar de materia y de estructura de todos modos (dos iteraciones, anexos de Diploma).

Cómo: un fuente nuevo, versionado en `docs/documento-final/`. Markdown por capítulo, con estilos de la Carpeta modelo,
convertido a DOCX y PDF. Toma el texto ya verificado de `LISTA-PARA-MAXIMO`, `CORRECCIONES`, los borradores y las
fuentes de diagramas, y sigue la **estructura de los 13 puntos**, como el ejemplo, no las páginas de la 2.4. Lo que la
2.4 tiene bien (factibilidad económica, usabilidad y A02) se traslada.

### 8.2 Diez acciones, por impacto sobre esfuerzo

| # | Acción | Impacto | Horas | Modelo | ¿Necesita a JC o a Máximo? |
|---|---|---|---|---|---|
| 1 | **Esqueleto del documento nuevo** con la estructura de la guía (formalidades, puntos 1 a 13, dos iteraciones y apéndices A a F con letra), estilos de la Carpeta modelo, encabezado y pie con marcadores de datos | Muy alto | 3 | Sonnet | No (los datos van como marcadores) |
| 2 | **Volcar las secciones ya verificadas** (puntos 1 a 11, reglas RN-01 a RN-55, RF-01 a RF-22, factibilidad, usabilidad, A02 corregido, seguridad, mejoras futuras), en una sola copia, sin lenguaje de prototipo | Muy alto | 5 | Sonnet | No |
| 3 | **Iteración 1 (Trabajo de Campo, paquetes):** los artefactos a, b y 1 a 6 con los diagramas de `docs/diagramas/`. Corregir la secuencia 1 (RN-55) y el `er-1` (Descripcion), numerar los mensajes y agregar la tabla «punto de la consigna → sección» | Muy alto | 3 | **Opus** (diagramas) y Sonnet (pegado) | No |
| 4 | **Iteración 2 (Diploma): publicación de eventos con revisión del primer evento.** Actividad, estados del Evento con la regla en cada transición, especificación del core, guion con capturas, CU y su especificación, dominio, robustez, dominio actualizado, secuencia, clases, código real y DER parcial. Todo derivado del código | **Crítico** | 10 a 12 | **Opus** | Que JC confirme el core (pregunta 9.1) |
| 5 | **Anexo Auditoría** sobre lo real (tabla, trigger, consulta, clases 6b y secuencia del registro), con la limitación declarada o la mejora | Crítico | 3 | Opus (secuencia) y Sonnet | Decisión de JC (9.2) |
| 6 | **Anexo Resguardo y restauración** (políticas, medio, retención, frecuencia, responsable e instructivos con SQL Server) | Crítico | 3 | Sonnet | JC corre el backup y la restauración una vez (evidencia) |
| 7 | **Gestión:** matriz de riesgos (R-01 a R-10 con indicadores), cronograma con fechas reales, métricas de seguimiento y conteo por puntos de casos de uso | Alto | 4 | Sonnet (Opus para el conteo) | Fechas reales (9.6) |
| 8 | **Patrones y pruebas:** fichas GoF de Singleton y Strategy; evaluar con el código si hay un estructural genuino; caja blanca de `GestorCompras.Confirmar` (grafo, V(G) y rutas con sus CP) | Alto | 4 | **Opus** | No |
| 9 | **Cierre de cifras** con `muestra-6` (522 o más), la matriz regenerada y los criterios de aceptación CA-xx por core con su CP; glosario | Medio | 2 | Sonnet | `muestra-6` de la terminal de código; si no llega el sábado, se cierra con `muestra-5` y se declara |
| 10 | **Formalidades y armado:** carátula, índice, índice de figuras, numeración, hoja de seguimiento con la devolución del Parcial 1, conversión a PDF y lectura de cada figura a 100 % | Alto | 3 | Sonnet | Datos de portada (9.5) y devolución (9.3) |

**Total estimado: 40 a 44 h** de agente más unas 3 h de JC, repartidas así:
- **jueves y viernes:** 1, 2, 3 y 4;
- **sábado:** 5 a 8;
- **domingo:** 9 y 10, y la revisión de JC.

Si no da el tiempo, se recorta en este orden: el conteo de la 7, la caja blanca de la 8 y el glosario.

### 8.3 Lotes por modelo

- **Opus 5.5:** la secuencia 1 y el `er-1`; toda la iteración 2 (los diagramas salen del código); la secuencia de
  auditoría; decidir si existe un patrón estructural; la caja blanca; el conteo de casos de uso; la revisión final de
  coherencia (sección 6 sobre el documento nuevo).
- **Sonnet 5.5:** el esqueleto y los estilos; el volcado de texto ya verificado; la matriz de riesgos y las métricas;
  el anexo de resguardo; las formalidades; las cifras; la conversión y el armado.

### 8.4 Qué se hace sin datos y qué espera

| Sin datos de JC ni de Máximo | Espera a JC o a Máximo |
|---|---|
| Acciones 1, 2, 3 y 8 completas; la 4 (si se confirma el core); la 5 y la 6 en texto; la 7 salvo las fechas | El Word fuente, solo si aparece hoy. Portada: comisión, turno, legajos y fecha de entrega. Fechas reales de hitos. Aportes por integrante. Duración de la exposición. Devolución del Parcial 1. Valor hora (hoy es un supuesto de $30.500). La evidencia de un backup y una restauración. El resultado del 150 %. La decisión sobre la auditoría y el SMTP |

---

## 9. Preguntas para JC y Máximo

1. ¿Aceptan como **core de Diploma** la **publicación de eventos con revisión del primer evento** (Organizador →
   Administrador)? ¿O prefieren la solicitud para ser Organizador?
2. **Auditoría:** ¿la terminal de código agrega el registro del cierre de sesión y el historial con valores anteriores
   de una entidad (por ejemplo `Eventos`)? ¿O se declara como limitación? (Es funcionalidad nueva: solo con tu OK.)
3. ¿Hay **devolución del Parcial 1**, o del Parcial 2? ¿Qué marcó el docente?
4. ¿Se entregó al docente el **Parcial 2 del 27/10** (Composite `GestorPermisos`, Strategy `ServicioFidelizacion`)? Si
   se entregó, hay que explicar en la hoja de seguimiento por qué el diseño final cambió.
5. Comisión, turno, legajos de los dos, fecha de entrega y número de examen para la carátula. Un archivo de Máximo
   sugiere «5TN»: ¿se confirma?
6. Fechas reales de las iteraciones o entregas (para el cronograma y el historial).
7. ¿Aparece el **Word fuente**? Si no aparece hoy, ¿vamos con el documento nuevo (8.1)?
8. ¿Qué hizo cada integrante, y cómo se declara el uso de agentes de IA?
9. ¿Cuántos minutos dura la exposición, y hay preguntas?
10. ¿El correo por SMTP queda real en la entrega, o se declara simulado?
11. ¿Se confirma el valor hora de $30.500 para el costo?
12. ¿Podés correr una vez el backup y la restauración que va a describir el anexo (unos 10 minutos)?
13. Si `muestra-6` no está el sábado, ¿cerramos las cifras con `muestra-5` y lo declaramos?
