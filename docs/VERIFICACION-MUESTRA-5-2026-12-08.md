# Verificación de `67145db` para `muestra-5` (08/12/2026)

Claude Code, Fase 2 sobre el último commit de Codex. Todo se ejecutó en un clon limpio de `67145db`
(`67145db9d45bb74ea0ed19e57ce0191a8913742c`), con la base de demostración armada por `tools/IniciarDemostracion.ps1`
(«Problemas: ninguno») y la aplicación apuntada a esa base; nunca a la instancia de Máximo. Cada resultado de pantalla
se comparó con SQL. Capturas: `docs/verificaciones/verificacion-67145db/`.

**Resultado:** sin P1 ni P2 abiertos y **513/513 en dos corridas seguidas**: se cumplen las condiciones 1 y 2 de
`docs/CONGELAMIENTO-2026-12-01.md`, y se etiqueta `muestra-5`.

## 0. Antes de empezar

- **Árbol:** limpio. Codex no dejó cambios sin commitear, así que no hizo falta guardar un parche.
- **Commits de Codex:** T-175 a T-181 en `127c6f8` … `67145db`. T-182 no se tocó.
- **Restos de pruebas:** dos procesos WebView2 huérfanos de la última batería de Codex (perfil
  `EventAura\WebView2-Pruebas-…`, padre vstest ya cerrado), cerrados por PID. No se tocó ningún otro proceso
  (WebView2 de Windows y de otras aplicaciones).
- **Lock vencido:** el de Codex («10:58 T-175 a T-181») se reemplazó por el de Claude Code.

## 1. Tickets verificados en pantalla

| Ticket | Qué se hizo | Qué se vio | SQL |
|---|---|---|---|
| T-175 | Galpón 17 (3000): sector de 5000; Campo 100; Pullman 2950; Pullman 2900 | «La capacidad del local es 3000; ya asignaste 0; quedan 3000.» bajo el campo, con foco en Capacidad. Con Campo cargado: «…ya asignaste 100; quedan 2900.» Con 2900: «Sector agregado correctamente.» | 0 sectores tras el 5000; 1 tras el 2950; 2 que suman 3000 al final |
| T-177 | Paula compra 1 Platea y 1 Campo de Brisa Norte | «Entrada 1 · Platea», «Entrada 2 · Campo»; total $ 71.012,50 ($ 65.000 − 5 % + 15 % de cargo) | Compra 565, Confirmada, 71012.50, sectores Platea y Campo |
| T-178 | Crear y publicar «Noche de prueba» y volver al panel | Galpón 17 pasa de «4 eventos» a «5 eventos»; «08/01 21:00 · 0 vendidas» en Próximos eventos | Publicado |
| T-179 | Devolver 1 y 2 entradas de la Gala (con seguro) y cancelar; Listas de espera | «Devolver 1 entrada», «Devolver 2 entradas», «¿Devolver 2 entradas?», «4 inscriptos, 0 con suscripción». Ningún «(s)» en el código | Las 5 entradas siguen Confirmadas |
| T-180 | Preventa «Habilitada», fecha vacía, **Guardar preventa** | «Ingresá la fecha y hora de fin de la preventa.» junto al campo, foco en el día; al destildar, el error se va | FinPreventa NULL |
| T-176 | Paula se anota en Clásico Rosarino; Hernán agrega un sector de 10; Paula entra | El aviso «Hay lugares disponibles en Clásico Rosarino…» sigue a los 40 s, con **Cerrar aviso**, y se va al cerrarlo | — |
| T-181 | RPT-05 sin tocar las fechas | Organizador: 04/01/2027 a 26/02/2027. Administrador: 08/11/2026 a 22/03/2027. Clásico Rosarino aparece | Son el primer y el último evento de cada alcance (4 y 43 eventos) |
| T-183 | Ficha de Clásico Rosarino | «El partido más esperado del año. Entradas por sector: los tres se agotaron en la preventa.» | Igual |

**Barrido de acentos, «?» y letras de relleno:**
- **En el código:** solo los nombres internos de controles en `.Designer.cs` (71, los mismos que en `60e8b35`;
  ninguno visible). Ningún plural con paréntesis.
- **En pantalla:** 0 textos sospechosos en 9 ventanas, en tamaño mínimo y, cuando se puede, maximizado: Mi cuenta,
  Mis entradas, Ficha, Inicio del Organizador, Administrar evento, Agregar sector con el error, Listas de espera y
  Reportes globales.

**No verificado:**
- T-182, que Codex no tocó;
- T-166 y T-170 a T-173, P3 que siguen abiertos;
- el 150 %.

## 2. Guiones

Se ensayaron en pantalla los pasos afectados:
- Agregar sector pasándose de la capacidad y después dentro del cupo;
- **Publicar** y la vuelta al inicio del Organizador;
- la lista de espera con su aviso;
- la compra con dos sectores;
- la devolución;
- RPT-05.

Cambios en `GUION-GRABACION.md` y `GUION-PRESENTACION.md`:
- vuelve la frase «el sistema me dice cuánto queda», como paso opcional de 15 segundos;
- RPT-05 se muestra sin tocar las fechas;
- se agrega el aviso de lugares disponibles, a mostrar **después** de RPT-05;
- salen de «Qué no tocar» T-175 y T-176, y entra T-186.

Los tiempos del resto del guion no cambian.

## 3. Hallazgos nuevos (todos P3; tickets abiertos, nada arreglado)

| Ticket | Dónde | Qué |
|---|---|---|
| T-184 | Reportes, Organizador y Administrador | Para UI Automation, el selector de reporte se llama «Hasta». A confirmar si es anterior a T-181 |
| T-185 | RPT-05, lectura | «1 de los 1 eventos no están agotados según RN-10» cuando el único evento con lista tiene cupo |
| T-186 | Reportes globales en el tamaño mínimo | El selector «Hasta» queda cortado y la casilla dice «Solo eventos». Maximizado se ve bien |

## 4. Corridas

| Commit | Corrida | Resultado | Horario | Duración |
|---|---|---|---|---|
| `67145db` | 1 | **513/513** | 08/12, 00:26 a 00:34 | 7,83 min |
| `67145db` | 2 | **513/513** | 08/12, 00:34 a 00:42 | 7,88 min |

Seguidas, desde el clon limpio, con la PC libre. Codex había corrido 513/513 sobre el mismo commit
(`TestResults/bateria-67145db.log`).

## 5. Para Codex

Codex cambió pruebas en el cierre (CP-116, CP-118, CP-357 y CP-428), con su motivo en `TestResults/codex-estado.md`:
- CP-118 busca el aviso nuevo;
- CP-428 sincroniza las capturas con DwmFlush;
- CP-357 espera el evento Shown.

Según su reporte, ninguno rebaja lo que se comprueba. Claude Code no revisó esos cambios: si JC quiere, los revisa
en la próxima tanda.
