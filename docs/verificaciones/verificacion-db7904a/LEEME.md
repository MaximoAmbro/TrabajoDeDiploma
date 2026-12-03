# Verificación de `muestra-4`, 03/12/2026 (Fase 2)

Claude Code, ejecutando la aplicación real sobre clones limpios. Cada clon se compiló con `tools\Proyecto.ps1`, y la
base de demostración, `*_M4_Demostracion` en `.\SQLEXPRESS`, se armó con `tools\RearmarDemostracion.ps1`. No se usó la
instancia de Máximo. Clics y teclas reales por UI Automation, siempre con el guardián del escritorio. Cada dato
visto en pantalla se comparó con SQL.

- **En pantalla:** `db7904a`, el commit que dejó Codex junto con `.codex-listo`.
- **Después:** Codex hizo tres commits más (`840d023`, `4299297` y `deab854`). Sobre `deab854` se repitieron la
  batería y lo que cambiaba en pantalla: la descripción en la ficha y el ejemplo de la bienvenida y del armador.

## Resultado: **no hay tag `muestra-4`**

La batería **no pasa** en ninguno de los dos commits. Hay tres fallas fijas, abiertas como P1, y dos P2 de pantalla.

| Commit | Corrida | Total | Correctas | Con error |
|---|---|---|---|---|
| `db7904a` | 1 | 488 | 483 | CP-197, CP-104, CP-408, CP-437, CP-16 |
| `db7904a` | 2 | 488 | 484 | CP-197, CP-104, CP-437, CP-16 |
| `deab854` | 1 | 490 | 485 | CP-104, CP-440, CP-437, CP-382, CP-16 |
| `deab854` | 2 | 490 | 487 | CP-104, CP-437, CP-16 |

- **Fallas fijas:**
  - **CP-104:** T-157, por RN-55.
  - **CP-16:** T-158, por la firma de `CargarEventos`.
  - **CP-437:** T-159, «Guardar preventa».
- **CP-197:** fallaba en `db7904a` por la migración `17-descripcion-eventos.sql` de Claude Code (`849e0fd`), que no
  estaba registrada en `VerificadorEsquema`. Desde `840d023` pasa.
- **CP-408, CP-440 y CP-382:** fallaron una vez cada una y pasaron en la otra corrida (T-160).

Logs: `bateria-*-corrida-*.log`, con las rutas locales reemplazadas.

## Qué se verificó ejecutando

| Tema | Resultado |
|---|---|
| Catálogo | «34 eventos», igual que SQL (publicados con fecha futura). Las 34 tarjetas tienen foto: se recorrieron con «Ver más» y desplazando (`hoja-scroll-*.jpg`). No hay letras de relleno ni portadas rotas, y los 3 agotados quedan al final |
| Chips de categoría | Igual que SQL: Concierto 6, Deportivo 4, Teatro 4, Stand-up 5, Festival 4, Infantil 4, Danza 4, Gastronomía 3 y Cultural 0 |
| Filtros | Igual que SQL. **Ciudad:** Buenos Aires 6, Córdoba 5, Mendoza 3, Paraná 1, Rosario 14, Santa Fe 5. **Hasta $ 15.000:** 20. **Solo disponibles:** 31. **Este mes:** 15. **Fin de semana:** 0 (ver abajo). **Concierto + Rosario + $ 30.000:** 4. **Precio 1:** estado vacío con «Limpiar filtros» |
| Orden | Los primeros tres de «Menor precio», «Mayor precio» y «Fecha más lejana» son los mismos que da SQL |
| Buscador | `jazz` da 1 evento y `Brisa` da 1 |
| Mapa de sectores | Cinco fichas comparadas con SQL: nombre, precio y cupo de cada sector, ordenados del más caro al más barato, cada vez más anchos y más claros. «Escenario» en conciertos y festivales y «Cancha» en deportivos. En el agotado, los tres sectores dicen «Agotado» y aparece **Ver lista de espera** |
| Tope de 6 (RN-55) | **7 en una compra:** el «+» se detiene en 6 con «Llegaste al máximo de 6». **4 + 3:** se pagaron 4 (SQL: 1 compra confirmada, 4 entradas). Al volver al armador: «Podés comprar hasta 6 entradas por evento; ya tenés 4.», «0 de 2», y el «+» se detiene en 2. SQL: ninguna compra ni reserva nueva |
| T-146 | Evento nuevo sin sectores: «Este evento todavía no tiene sectores. Agregá uno para ofrecer entradas.» |
| T-147 | Al publicar, el aviso verde no tapa «Cambiar portada» |
| T-149 | El alta ofrece las nueve categorías. Se creó un evento en Stand-up, se lo pasó a Gastronomía (SQL lo guarda), se le agregó un sector y se lo publicó. El reporte «Por categoría» muestra las ocho categorías |
| T-150 y T-151 (`deab854`) | La ficha de Brisa Norte muestra la descripción guardada en SQL. El armador y la bienvenida ya no dicen «Duki» |
| Ruta del guion | Control de ingreso: `EA-HOY-2-02` da «Ingreso válido. Bienvenido.» y el contador pasa de 4 a 5; al repetirlo, «La entrada ya ingresó el…»; un código de otro evento da «La entrada corresponde a otro evento.». Además se abrieron, sin error inesperado: Panel del administrador, Reportes globales, Auditoría, Eventos en revisión (2), Inicio de Paula, Mis entradas, Mi suscripción, Solicitar ser Organizador y la bienvenida |
| Acentos y «?» | 22 vistas recorridas, más un barrido de todos los textos de `Visual/`: 0 casos |

## Hallazgos nuevos

- **T-153 (P2):** detrás del catálogo web asoman los bordes de la barra vieja, y los filtros de categoría y de
  fecha están duplicados (`p1-catalogo.jpg` y `p5-catalogo-grande.jpg`).
- **T-154 (P2):** el armador muestra la inicial del evento en lugar de su portada (`p11-tope-4-mas-3.jpg`).
  «Agregar evento» hace lo mismo antes de elegir imagen (`p15-registrado.jpg`).
- **T-155 (P3):** el mapa dice «1 disponibles».
- **T-156 (P3):** el chip «Cultural» lleva a un catálogo vacío.
- **De la semilla (zona de Claude Code), ya corregido:** no había ningún evento «este fin de semana». Ahora los
  títeres caen el sábado y la feria el domingo de la semana en que se arma la base. La comprobación agrega
  «Eventos del catálogo en los próximos 7 días».

## Qué no se verificó

- El rechazo del servidor por RN-55 cuando dos ventanas compran a la vez. Lo cubren CP-447 y CP-448, que pasaron en
  las cuatro corridas.
- CP-437 a mano.
- La pantalla con escalado al 150 %.
- La parte de CP-450 que Codex dejó fuera del commit: eventos relacionados.
