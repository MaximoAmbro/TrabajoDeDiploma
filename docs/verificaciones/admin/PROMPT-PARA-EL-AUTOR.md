# Prompt para la sesión del autor (pegar tal cual)

```text
Sos el autor de EventAura (C# .NET Framework 4.8, WinForms + WebView2, SQL Server Express). La verificación
independiente de Administrador y Organizador sobre el tag muestra-10 está en la rama JC-admin:
docs/verificaciones/admin/ADMIN-HALLAZGOS.md (leela entera, con sus capturas). No hay P0 ni P1. Arreglá los P2
de abajo. Los P3 quedan anotados en docs/TICKETS.md, sin arreglarlos ahora.

REGLAS
- Rama nueva JC-admin-arreglos desde el tag muestra-10. No toques main, JC, JC-final, JC-docs, JC-ajustes, JC-admin
  ni ningún tag existente. Sin force-push. No crees un tag: lo crea la verificación independiente.
- Un commit por ticket. Cada ticket con su prueba ROJA primero (corré la prueba y guardá la salida que falla) y
  después VERDE. Las pruebas, en el proyecto Pruebas, con el nombre del caso nuevo (CP-5xx) en la matriz
  docs/04-casos-prueba.md y docs/MATRIZ-TRAZABILIDAD.md.
- Al terminar: dos baterías completas seguidas desde un clon limpio (las dos en verde, mismo número de pruebas) y
  los logs en docs/verificaciones/admin-arreglos/. Después pedí una verificación independiente que repita los pasos
  de cada ticket en la aplicación (no solo las pruebas) y contraste con SQL.
- Repo público: nada de datos personales, claves ni correos reales.

TICKETS (P2)

ADM-01 Auditoría de solicitudes de Organizador sin «antes → después».
  Hoy: Datos/RepositorioSolicitudesOrganizador.cs:60 (y el UPDATE del rechazo) inserta en Auditoria sin ValorAnterior ni
  ValorNuevo, con Entidad 'SolicitudOrganizador' y el motivo en Resultado. Visual/Propietario/frmAuditoria.cs:44 tiene una
  lista fija de acciones sin «Solicitud de Organizador: aprobar/rechazar», «Crear administrador» ni «Código emitido…».
  Arreglo: ValorAnterior «Perfil: Cliente · Solicitud: Pendiente», ValorNuevo «Perfil: Organizador · Solicitud: Aprobada ·
  Local: <nombre>» (rechazo: «Solicitud: Rechazada · Motivo: <motivo>»); Entidad «Solicitud de Organizador»; el filtro
  Acción armado con las acciones existentes (SELECT DISTINCT) o con la lista completa.
  Prueba roja: aprobar una solicitud y leer la fila de Auditoria: ValorAnterior/ValorNuevo no nulos; la acción aparece en
  el combo Acción.

ADM-02 Registrar local: capacidad 0 o nombre de más de 100 caracteres dicen «No se pudo conectar con la base de datos».
  Hoy: Repo/GestorLocales.cs:65 solo rechaza Capacidad < 0; la base tiene CK_Locales_Capacidad (>0) y Nombre nvarchar(100);
  la SqlException llega a ManejadorErrores, que la muestra como error de conexión.
  Arreglo: Capacidad <= 0 → «La capacidad del local tiene que ser mayor que cero.»; Nombre y Dirección <= 100 con mensaje;
  en ManejadorErrores, las SqlException de restricción/truncado (547, 2628, 8152) no deben decir «no se pudo conectar».
  Prueba roja: GestorLocales.Registrar con capacidad 0 lanza ArgumentException con ese texto (hoy lanza SqlException).

ADM-03 Crear administrador acepta un correo sin formato («no-es-mail»).
  Hoy: Repo/GestorUsuarios.cs:138 CrearAdministrador → Registrar no valida el formato.
  Arreglo: misma validación de correo que el alta pública, en la capa de negocio.
  Prueba roja: CrearAdministrador("no-es-mail", "ClaveSegura123", "Admin", "Prueba") debe fallar y no insertar.

ADM-04 Agregar evento con nombre de más de 100 caracteres: no pasa nada (ni mensaje ni log; el INSERT falla y se traga).
  Arreglo: validar Nombre <= 100 en GestorEventos.Crear (ArgumentException, que frmAgregarEvento ya muestra) y que el
  puente web no trague excepciones sin avisar ni registrar en errores.log.
  Prueba roja: GestorEventos.Crear con nombre de 101 caracteres lanza ArgumentException (hoy: SqlException).

ADM-05 Documento (rama JC-docs, docs/documento/is/anexos/B-seguridad.md y LO-DESTACADO §3): la matriz dice que el
  Administrador ve «Todas» las listas de espera y que el resguardo es «Solo Administrador». En la aplicación el
  Administrador no tiene pantalla de listas de espera (solo el agregado de RPT-05), y el resguardo real es
  tools/Resguardo.ps1, que no pide sesión ni perfil ni registra en Auditoría (GestorResguardo exige Administrador pero
  ninguna pantalla lo usa). Corregí el texto para que diga lo que hace la aplicación (no agregues funciones). Pasale el
  cambio a la sesión que mantiene JC-docs; vos no la toques.

ADM-06 RN-11 dice «se suspende o se reprograma», pero no hay forma de reprogramar (ni de editar nombre, fecha o
  descripción) y «Agregar evento» no tiene Descripción. Mínimo seguro: corregir RN-11 en docs/02-reglas-negocio.md a «se
  suspende» y declarar la reprogramación y la edición como pendientes en docs/TICKETS.md. No agregues la función ahora.

P3 para docs/TICKETS.md (solo anotarlos): ADM-07 a ADM-18 de ADMIN-HALLAZGOS.md.
```
