# Notas de versión: `muestra-4` (provisional)

**Para Máximo y para JC.** `muestra-4` es una versión **provisional**: sale ahora para que Máximo empiece a
probar. La definitiva será `muestra-5`, cuando cierren los P2 de abajo.

## Qué es

- **Código:** el de `7c51812` (04/12/2026), el último commit de Codex de esa tanda. El tag queda sobre el
  commit de documentación que sigue. Entre `7c51812` y el tag solo hay documentos y herramientas
  (`docs/`, `tools/`): nada en `Visual/`, `Repo/`, `Datos/` ni `Pruebas/`.
- **Pruebas:** **500 de 500** en dos corridas seguidas sobre `7c51812`, desde un clon limpio
  (04/12, 12:17 a 12:24 y 12:24 a 12:31).
- **Verificado en pantalla**, sobre el ejecutable y comparando con SQL: `docs/verificaciones/verificacion-7c51812/LEEME.md`.
- **Recorrido de usuario nuevo** (85 minutos, 4 perfiles): `docs/AUDITORIA-RECORRIDO-2026-12-04.md`.
- **Cómo probarla:** `docs/GUIA-PRUEBA-MAXIMO.md`. Un solo camino: `tools\IniciarDemostracion.ps1`.

## Qué trae respecto de `muestra-3`

- **Base de demostración:** 40 eventos de cartelera en ocho categorías y seis ciudades, 34 futuros en el
  catálogo. Cada uno tiene descripción y foto de licencia libre (`docs/CREDITOS-IMAGENES.md`). Se arma con una sola
  orden, que la comprueba por SQL.
- **Catálogo:**
  - filtros combinables (categoría, ciudad, fechas, precio);
  - orden;
  - «Ver más»;
  - una portada por evento;
  - cupo visible.
- **Ficha del evento:** mapa orientativo de sectores con el resumen del sector y eventos relacionados.
- **Tope de 6 entradas por cliente y por evento** (RN-55), sumando lo ya comprado y lo reservado.
- **Pantallas pasadas a la vista web:**
  - Administrar evento;
  - Agregar evento;
  - Agregar sector;
  - Solicitar ser Organizador.
- **Barra de título:** dice la pantalla y la base, por ejemplo «Mi cuenta · Demostración». Con la base de
  trabajo dice «· Trabajo».
- **Nombres:** se guardan con mayúscula inicial y sin espacios de más («juan cruz » queda «Juan Cruz»).
- **Tildes:** las tildes perdidas en `muestra-3` están restauradas (T-146), y hay un barrido automático
  que lo controla.

## Defectos conocidos: no hace falta reportarlos

Si ves algo de esta lista, ya está anotado. Igual sirve que digas si **te frenó** la demostración.

### P2: frenan la versión definitiva (`muestra-5`)

| Ticket | Dónde | Qué vas a ver |
|---|---|---|
| T-162 | Organizador · Administrar evento | Con un evento de 3 sectores, al **Guardar preventa** se guarda, pero el aviso de confirmación queda arriba, fuera de la vista: hay que desplazarse para verlo |
| T-163 | Cliente · Eventos disponibles | Con una búsqueda sin resultados (por ejemplo `zzzz`) aparece un botón **Comprar** de más. Al tocarlo sale un aviso verde, «Elegí un evento de la lista…» |
| T-164 | Cliente que pide ser Organizador | Al ser aprobado deja de ver «Mis entradas» y «Mi suscripción»: es la regla RN-05, una cuenta tiene un solo perfil. **Decisión de JC:** la regla no cambia; la solicitud va a avisarlo antes de enviarse. En `muestra-4` todavía no avisa |
| T-165 | Organizador · Agregar evento | Con una fecha pasada, «Registrar» no muestra ningún mensaje y no guarda. Con una fecha futura guarda, pero no se ve «Evento guardado como borrador» |

### P3: detalles; no frenan

| Ticket | Qué vas a ver |
|---|---|
| T-166 | Los formularios marcan un error por vez: Pago, Solicitar ser Organizador y Agregar evento |
| T-167 | La búsqueda distingue tildes: `raices` no encuentra «Raíces». Con 0 resultados la sugerencia habla de categoría, ciudad o fechas |
| T-168 | Pago rechazado: dice «Se liberaron las entradas» y el reloj de la reserva sigue corriendo |
| T-169 | Compra confirmada lista «Entrada 1» sin sector. Mis entradas muestra el código en texto y no el QR, y dice «devuelto $ 0,00» en una compra sin devolución |
| T-170 | En Solicitar ser Organizador, el responsable se guarda tal como se escribe, sin normalizar |
| T-171 | Confirmaciones del Administrador en letra chica. Algunos títulos de ventana no coinciden con el de la pantalla («Registrar evento» / «Agregar evento») |
| T-172 | Registro de auditoría con nombres internos («Código emitido: TelefonoOrg») y un teléfono en la columna «Correo» |
| T-173 | Estados vacíos con botones repetidos («Ver eventos» y «Explorar eventos»); doble marco de foco en Mis entradas y Mi suscripción |
| T-133 | «Mi cuenta» y el panel del Organizador no se agrandan ni se maximizan |
| T-135 | Solicitar ser Organizador: rótulos y campos un poco desalineados |
| T-136 | Al abrir algunas pantallas, el foco queda en el título y no en el primer campo |
| T-137 | Enlaces chicos, sin letra de acceso y sin contraste alto |
| T-116 | Ficha: barra horizontal al elegir un sector; restos de dibujo después de un aviso |
| T-108, T-109 | Botones del diálogo propio con el borde de abajo cortado; avisos que duran poco |
| T-91 | Si Windows cierra la ventana sin pasar por la X, el proceso puede quedar vivo |

### Fuera de la entrega, por decisión de JC

| Ticket | Qué |
|---|---|
| T-71 | Listas de espera del Organizador: funciona, pero sigue en Windows Forms |
| T-84 | Crear administrador: los dos ojos de contraseña salen como un cuadro vacío |
| T-87 | Pago: la vista no ocupa todo el ancho |
| T-88 | Armador: el cargo por servicio queda detrás de una segunda barra |
| RF-09 | Recomendaciones personalizadas: nunca entró en el alcance |

## Qué no se probó todavía

- **Escala de Windows al 150 %.** Si tu PC está al 150 %, decilo en el reporte.
- La sesión que vence a los 15 minutos, los reportes, la devolución y las listas de espera **no se recorrieron
  en esta versión** como usuario nuevo. Tienen pruebas automáticas, pero un recorrido tuyo suma.
- La ventana mínima y maximizada del catálogo: «Mi cuenta» no cambia de tamaño (T-133).

## Cómo reportar

Con la plantilla del punto 6 de `docs/GUIA-PRUEBA-MAXIMO.md`. Capturas solo de la ventana de EventAura
(Alt + Impr Pant), nunca del escritorio entero: el repositorio es público.
