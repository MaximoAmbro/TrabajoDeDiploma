# Notas de versión: `muestra-5`

**Para Máximo y para JC.** `muestra-5` es la versión definitiva para probar, presentar y tomar las capturas del
documento. Reemplaza a `muestra-4`, que era provisional.

> **Estado al 06/12, 20:00: el tag todavía no existe.** Falta que JC decida T-175 (ver abajo). Estas notas describen
> el código candidato, `60e8b35`, ya verificado.

## Qué es

- **Código:** el de `60e8b35` (06/12/2026), el último commit de Codex. El tag queda sobre el commit de documentación
  que sigue. Entre `60e8b35` y el tag solo hay documentos y herramientas (`docs/`, `tools/`, README).
- **Pruebas:** **506 de 506** en dos corridas seguidas sobre `60e8b35`, desde un clon limpio (06/12, 19:52 a 19:59 y 19:59 a 20:07).
- **Verificado en pantalla**, sobre el ejecutable de un clon limpio y comparando con SQL, con un recorrido exploratorio
  de una hora y el ensayo completo de los dos guiones: `docs/AUDITORIA-RECORRIDO-2026-12-06.md`.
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
- **Mis entradas:** **Ver QR** muestra el QR de cada entrada (T-169).

## Defectos conocidos: no hace falta reportarlos

### P2

| Ticket | Dónde | Qué vas a ver |
|---|---|---|
| T-175 | Organizador · Agregar sector | Si la suma de los sectores supera la capacidad del local, **Agregar sector** no guarda, pero tampoco muestra ningún mensaje. **JC decide si queda en P2 o baja a P3** |

### P3: detalles; no frenan

| Ticket | Qué vas a ver |
|---|---|
| T-166 | Los formularios marcan un error por vez: Pago, Solicitar ser Organizador y Agregar evento |
| T-170 | En Solicitar ser Organizador, el responsable se guarda tal como se escribe, sin normalizar |
| T-171 | Confirmaciones del Administrador en letra chica. Algunos títulos de ventana no coinciden con el de la pantalla |
| T-172 | Auditoría con nombres internos («Código emitido: TelefonoOrg», «Rechazado: YaUsado») |
| T-173 | Estados vacíos con botones repetidos; doble marco de foco en Mis entradas y Mi suscripción |
| T-176 | «Hay lugares disponibles en…» al iniciar sesión se borra a los 6 segundos y no queda en Inicio |
| T-177 | Compra confirmada lista «Entrada 1», sin sector |
| T-178 | Inicio del Organizador no muestra el evento recién creado hasta volver a iniciar sesión |
| T-179 | «Devolver 1 entrada(s)», «4 inscripto(s)» |
| T-180 | Preventa habilitada sin fecha: la validación del navegador, «Rellena este campo.» |
| T-181 | RPT-05 sale vacío con las fechas que trae: hay que llevar «Hasta» al año próximo |
| T-182 | La sesión inactiva tarda más de 15 minutos en cerrarse si la aplicación cambió de pantalla sola (por ejemplo, al vencer una reserva) |
| T-183 | La descripción de Clásico Rosarino dice «Entradas numeradas»: se vende por sector |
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
