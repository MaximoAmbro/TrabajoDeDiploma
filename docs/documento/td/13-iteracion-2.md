# Iteración 2: publicación de eventos con revisión del primer evento (RF-21)

La segunda iteración es distinta de la primera: no vende nada, sino que controla **cuándo un evento llega al catálogo**. El Organizador decide cuándo publicar; el primer evento de cada organizador pasa por la revisión de un Administrador (RN-54). Cada nombre de clase, método, tabla, estado y regla se verificó contra `Repo/GestorEventos.cs`, `Datos/RepositorioEventos.cs` y `BaseDatos/01-esquema.sql`.

## Procesos de negocio

### Diagrama de actividad (punto a de la guía)

![Diagrama de actividad: publicación de un evento](../../diagramas/actividad-0-publicacion.png)

Tabla: Pasos del proceso de publicación

| Paso | Carril | Actividad | Regla |
|---|---|---|---|
| 1 | Organizador | Registra el local y crea el evento: queda en Borrador | RN-06 |
| 2 | Organizador | Agrega o corrige los sectores | RN-38 |
| 3 | Organizador | Publica: se exige al menos un sector con capacidad y una fecha futura | RN-06 |
| 4 | Sistema (decisión) | Si ya tuvo un evento aprobado, queda Publicado; si no, pasa a revisión | RN-54 |
| 5 | Administrador | Revisa el evento y lo aprueba o lo rechaza con un motivo de hasta 500 caracteres | RN-53, RN-54 |
| 6 | Organizador | Si fue rechazado, ve el motivo, corrige y vuelve a publicar; vuelve a revisión mientras no tenga un evento aprobado | RN-54 |


### Diagrama de transición de estados (punto b de la guía)

Los cuatro estados del evento son los de las constantes de `GestorEventos` y los del CHECK `CK_Eventos_Estado`: **Borrador, EnRevision, Publicado, Suspendido**.

![Estados del evento](../../diagramas/estados-evento.png)

Tabla: Transiciones del evento con su regla

| Transición | Evento que la dispara | Regla | Dónde se aplica |
|---|---|---|---|
| (inicio) → Borrador | El Organizador crea el evento | RN-06 | `GestorEventos` (alta, estado inicial) |
| Borrador → EnRevision | Publica y es su primer evento | RN-06, RN-54 | `Publicar` con `ActualizarEstadoSiEs(Borrador, EnRevision)` |
| Borrador → Publicado | Publica y ya tuvo un evento aprobado | RN-06, RN-54 | `Publicar` |
| EnRevision → Publicado | El Administrador aprueba; se marca `PrimerEventoAprobado` del organizador | RN-54 | `AprobarPrimerEvento` |
| EnRevision → Borrador | El Administrador rechaza con motivo; el motivo queda en `MotivoRechazo` | RN-54 | `RechazarPrimerEvento` |
| Borrador, EnRevision o Publicado → Suspendido | El Organizador suspende | RN-11 | `Suspender` (no exige estado de origen) |


Solo un evento Publicado y con fecha futura se muestra y se vende (RN-09). El código no tiene una operación que saque a un evento de Suspendido; se declara como limitación.

## Especificación del requerimiento core

Tabla: Especificación de RF-21

| Campo | Contenido |
|---|---|
| Identificador | RF-21 |
| Nombre | Publicación y revisión del primer evento |
| Actores | Organizador y Administrador de plataforma |
| Descripción | El Organizador publica cuando lo decide. El primer evento de cada organizador queda en revisión hasta que un Administrador lo aprueba o lo rechaza con motivo. El rechazado vuelve a Borrador con el motivo visible; si el organizador vuelve a publicarlo antes de tener un evento aprobado, vuelve a revisión. Tras la primera aprobación, las publicaciones siguientes son directas |
| Reglas | RN-06, RN-09, RN-11, RN-38, RN-48, RN-49, RN-53, RN-54 |
| Salidas | Evento en un estado válido; registro en auditoría de cada decisión |
| Criterios de aceptación | CA-12 a CA-17 (abajo) |


Tabla: Criterios de aceptación de RF-21

| ID | Criterio verificable | Reglas | Casos |
|---|---|---|---|
| CA-12 | Un evento sin sectores con capacidad mayor que cero no se publica y sigue en Borrador | RN-06 | CP-205 |
| CA-13 | La primera publicación de un organizador pasa a EnRevision: no aparece en el catálogo y la venta se rechaza | RN-54, RN-09 | CP-204 |
| CA-14 | Solo un Administrador revisa; un Organizador que intenta aprobar o rechazar es rechazado | RN-53, RN-48 | CP-198, CP-204 |
| CA-15 | Rechazar exige un motivo no vacío de hasta 500 caracteres; sin motivo el evento sigue en EnRevision y la pantalla lo avisa debajo del campo | RN-54 | CP-198, CP-471 |
| CA-16 | El rechazado vuelve a Borrador, conserva y muestra el motivo, no aparece ni vende, y al volver a publicar entra otra vez en revisión | RN-54 | CP-199 |
| CA-17 | Aprobado el primer evento, la segunda publicación del organizador es directa | RN-54 | CP-204 |


## Guion de la interfaz de usuario

![Administrar evento: publicar](../../capturas/final/administrar-evento.png)

Tabla: Guion de la publicación y la revisión

| N.º | Pantalla y elemento | Qué hace | Regla |
|---|---|---|---|
| 1 | Agregar evento: nombre, fecha, local y categoría | Crea el evento en Borrador | RN-06 |
| 2 | Administrar evento: sectores y preventa | Agrega o quita sectores y fija la preventa | RN-38 |
| 3 | Administrar evento: Publicar | Pasa a EnRevision o a Publicado según el organizador | RN-54 |
| 4 | Eventos del local (`frmEventosLocal`): estado y motivo | Muestra el estado del evento y el motivo del rechazo | RN-54 |
| 5 | Revisión de eventos: lista | El Administrador elige el evento pendiente | RN-53 |
| 6 | Revisión de eventos: Aprobar y publicar | Publica el evento | RN-54 |
| 7 | Revisión de eventos: motivo y Rechazar y devolver | Devuelve a Borrador con el motivo | RN-54 |


![Revisión de eventos pendientes](../../capturas/final/revision.png)

![Rechazo con motivo](../../capturas/final/revision-motivo.png)

## Análisis de requisitos: modelo de casos de uso

En los diagramas, «Consultar mis locales» es parte de CU-10 y «Exportar reporte a PDF» extiende CU-08 (catálogo del capítulo 10).

![Casos de uso del Organizador](../../diagramas/casos-uso-organizador.png)

![Casos de uso del Administrador](../../diagramas/casos-uso-administrador.png)

Tabla: Justificación de las relaciones

| Relación | Tipo | Justificación |
|---|---|---|
| Gestionar sectores → Gestionar eventos | extend | Solo ocurre cuando el organizador agrega o quita un sector |
| Publicar evento (Organizador) y Revisar el primer evento (Administrador) | sin relación | Son casos de uso de actores distintos; se encadenan por el estado EnRevision, no por include ni extend |


Tabla: Especificación del CU Publicar evento

| Campo | CU «Publicar evento» |
|---|---|
| Actor | Organizador |
| Precondiciones | Sesión de Organizador (RN-48); el evento es de uno de sus locales (RN-49); está en Borrador |
| Flujo principal | 1. Elige Publicar. 2. El sistema valida fecha futura, al menos un sector con capacidad y la capacidad del local. 3. Si ya tuvo un evento aprobado, el evento queda Publicado; si no, queda EnRevision. 4. Se registra en auditoría |
| Alternativos | 2a. Falta un sector con capacidad: RN-06. 2b. El evento cambió mientras tanto: aviso y se vuelve a intentar |
| Postcondición | Evento Publicado o EnRevision |


Tabla: Especificación del CU Revisar el primer evento

| Campo | CU «Revisar el primer evento» |
|---|---|
| Actor | Administrador |
| Precondiciones | Sesión de Administrador; el evento está EnRevision |
| Flujo principal | 1. El sistema lista los eventos en revisión. 2. El Administrador aprueba. 3. El evento queda Publicado y el organizador queda marcado con su primer evento aprobado. 4. Se registra en auditoría |
| Alternativos | 2a. Rechaza con un motivo: el evento vuelve a Borrador con el motivo. 2b. Rechaza sin motivo o con más de 500 caracteres: se rechaza la acción (RN-54) |
| Postcondición | Evento Publicado o Borrador con motivo |


## Análisis de requisitos: modelo de dominio

El dominio de esta iteración es chico: Organizador (propietario de locales), Local, Evento y Sector, y el Administrador que revisa. Se muestra en el dominio actualizado.

![Dominio actualizado: organización](../../diagramas/dominio-actualizado-3-organizacion.png)

## Análisis del diseño preliminar

### Diagrama de robustez

![Robustez de publicar y revisar un evento](../../diagramas/robustez-publicar-evento.png)

Tabla: Objetos del diagrama de robustez

| Objeto | Tipo | Clase o archivo real |
|---|---|---|
| Pantalla administrar evento | Frontera | `Visual/Propietario/frmAdministrarEvento.cs` |
| Pantalla de revisión | Frontera | `Visual/Propietario/frmRevisarEventos.cs` con la vista `Visual/Web/gestion.js` |
| GestorEventos | Control | `Repo/GestorEventos.cs` |
| GestorSesion | Control | `Repo/GestorSesion.cs` (`RequerirOrganizador`, `RequerirAdministrador`) |
| GestorAuditoria | Control | `Repo/GestorAuditoria.cs` |
| Evento, Sector, Local, Propietario | Entidad | tablas `Eventos`, `Sectores`, `Locales`, `Propietario` |


## Diseño detallado

### Diagramas de secuencia

![Secuencia: publicar un evento](../../diagramas/secuencia-publicar-1-organizador.png)

![Secuencia: revisar el primer evento](../../diagramas/secuencia-publicar-2-revision.png)

La actualización de estado es condicional (`ActualizarEstadoSiEs`, `WHERE Estado = origen`): si dos personas actúan a la vez sobre el mismo evento, solo una gana y la otra recibe el aviso «el evento cambió».

### Diagrama de clases

![Clases de negocio de administración](../../diagramas/clases-5-negocio-administracion.png)

## Implementación

Tabla: Archivos de RF-21

| Capa | Archivo | Qué implementa |
|---|---|---|
| Visual | `Visual/Propietario/frmAdministrarEvento.cs` | Publicar y mostrar el motivo |
| Negocio | `Repo/GestorEventos.cs` | `Publicar`, `PendientesDeRevision`, `AprobarPrimerEvento`, `RechazarPrimerEvento`, `Suspender` |
| Datos | `Datos/RepositorioEventos.cs` | `ActualizarEstadoSiEs`, `AprobarPrimerEvento` (en una transacción con `Propietario.PrimerEventoAprobado`), `RechazarPrimerEvento` |
| Base | `BaseDatos/13-revision-primer-evento.sql`, `14-primer-evento-aprobado.sql`, `15-motivo-rechazo-evento.sql` | Estados, marca del organizador y motivo |


![DER: seguridad y organizadores](../../diagramas/er-4-seguridad-organizadores.png)

Tabla: Restricciones de RF-21

| Restricción | Tabla | Qué garantiza |
|---|---|---|
| `CK_Eventos_Estado` | Eventos | Borrador, EnRevision, Publicado o Suspendido |
| `PrimerEventoAprobado` (BIT, por defecto 0) | Propietario | Distingue el primer evento de los siguientes |
| `MotivoRechazo` (NVARCHAR 500) | Eventos | Conserva el motivo para el Organizador |

