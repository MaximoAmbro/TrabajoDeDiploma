# Notas de versión: `muestra-5`

**Para Máximo y para JC.** `muestra-5` es la versión definitiva para probar, presentar y tomar las capturas del
documento. Reemplaza a `muestra-4`, que era provisional.

## Qué es

- **Código:** el de `67145db` (07/12/2026), el último commit de Codex. El tag queda sobre el commit de documentación
  que sigue. Entre `67145db` y el tag solo hay documentos y herramientas (`docs/`, `tools/`, README).
- **Pruebas:** **513 de 513** en dos corridas seguidas sobre `67145db`, desde un clon limpio (08/12, 00:26 a 00:34 y
  00:34 a 00:42).
- **Verificado en pantalla**, sobre el ejecutable de un clon limpio y comparando con SQL:
  - `docs/AUDITORIA-RECORRIDO-2026-12-06.md`: recorrido exploratorio y ensayo completo de los dos guiones, sobre `60e8b35`;
  - `docs/VERIFICACION-MUESTRA-5-2026-12-08.md`: T-175 a T-181 y el barrido, sobre `67145db`.
- **Cómo probarla:** `docs/GUIA-PRUEBA-MAXIMO.md`. Un solo camino: `tools\IniciarDemostracion.ps1`.

## Qué trae respecto de `muestra-4`

- **Administrar evento:** el aviso de la preventa queda a la vista, aunque el evento tenga varios sectores (T-162).
- **Catálogo:** sin resultados ya no aparece el botón **Comprar** del catálogo viejo (T-163); la búsqueda no distingue
  tildes ni mayúsculas (`raices` encuentra «Raíces», T-167).
- **Solicitar ser Organizador:** avisa antes que, si la aprueban, la cuenta pierde el acceso a sus entradas y a su
  suscripción (RN-05), y no deja enviar la solicitud sin marcar «Entiendo y quiero continuar» (T-164).
- **Agregar evento:** con fecha pasada dice «La fecha del evento debe ser futura.»; con fecha futura, «Evento guardado
  como borrador…» (T-165).
- **Pago rechazado:** «Cupo liberado. Podés reintentar si queda cupo.», con el reloj «Reintento» (T-168).
- **Mis entradas:** **Ver QR** muestra el QR de cada entrada (T-169); «Devolver 1 entrada», «Devolver 2 entradas» (T-179).
- **Agregar sector:** si la suma supera la capacidad del local, no guarda y dice cuánto queda (T-175).
- **Compra confirmada:** el sector de cada entrada (T-177).
- **Inicio del Organizador:** cuenta el evento recién creado al volver (T-178).
- **Preventa sin fecha:** mensaje propio junto al campo (T-180).
- **Lista de espera:** el aviso de lugares disponibles queda en Inicio hasta cerrarlo (T-176).
- **RPT-05:** arranca con todo el historial (T-181).
- **Semilla:** Clásico Rosarino dice «Entradas por sector» (T-183).

## Defectos conocidos: no hace falta reportarlos

**Ningún P1 ni P2 abierto.**

### P3: detalles; no frenan

| Ticket | Qué vas a ver |
|---|---|
| T-166 | Los formularios marcan un error por vez: Pago, Solicitar ser Organizador y Agregar evento |
| T-170 | En Solicitar ser Organizador, el responsable se guarda tal como se escribe, sin normalizar |
| T-171 | Confirmaciones del Administrador en letra chica. Algunos títulos de ventana no coinciden con el de la pantalla |
| T-172 | Auditoría con nombres internos («Código emitido: TelefonoOrg», «Rechazado: YaUsado») |
| T-173 | Estados vacíos con botones repetidos; doble marco de foco en Mis entradas y Mi suscripción |
| T-182 | La sesión inactiva tarda más de 15 minutos en cerrarse si la aplicación cambió de pantalla sola (por ejemplo, al vencer una reserva) |
| T-184 | Reportes: el selector de reporte se anuncia «Hasta» a un lector de pantalla |
| T-185 | RPT-05 con un solo evento con cupo: «1 de los 1 eventos no están agotados» |
| T-186 | Reportes globales achicado al mínimo: se cortan «Hasta» y la casilla de RN-10 |
| T-133 | «Mi cuenta» y el panel del Organizador no se agrandan ni se maximizan |
| T-135, T-136, T-137 | Alineación en Solicitar ser Organizador, foco inicial en el título, enlaces chicos |
| T-116 | Ficha: barra horizontal al elegir un sector |
| T-108, T-109 | Botones del diálogo propio con el borde de abajo cortado; avisos que duran poco |
| T-91 | Si Windows cierra la ventana sin pasar por la X, el proceso puede quedar vivo |

### Fuera de la entrega, por decisión de JC

T-71 (Listas de espera del Organizador en Windows Forms), T-84 (los ojos de Crear administrador), T-87 (ancho del
Pago), T-88 (barra del cargo en el armador) y RF-09 (recomendaciones).

## Qué no se probó todavía

- **Escala de Windows al 150 %.** Lo hace JC con `docs/PROCEDIMIENTO-150.md`.
- **La prueba de Máximo con la guía:** es la última condición para congelar.

## Cómo reportar

Con la plantilla del punto 6 de `docs/GUIA-PRUEBA-MAXIMO.md`. Capturas solo de la ventana de EventAura
(Alt + Impr Pant), nunca del escritorio entero: el repositorio es público.
