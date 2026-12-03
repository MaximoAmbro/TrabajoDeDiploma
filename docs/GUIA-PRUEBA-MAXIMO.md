# Guía para probar EventAura (`muestra-3`)

Para JC y Máximo. Cada uno la prueba en su PC, por separado. Lleva unos 20 minutos la primera vez y 10 las siguientes.
Los pasos 1 a 3 se ejecutaron el 01/12/2026 desde GitHub, en una carpeta nueva: clonar 9 s, compilar 4 s más (con los
paquetes ya descargados; la primera vez tarda más) y armar la base 1 s.

**Qué es `muestra-3`:** el commit `b577803`, del 03/12. Batería: **462 de 462** en dos corridas seguidas, desde un clon limpio. El
código del tag no tiene P0, P1 ni P2 abiertos. Trae los arreglos de la auditoría de seguridad del 01/12, el pulido de 10 pantallas
y el foco del acceso (T-144). Administrar evento, Agregar evento y sector y Solicitar ser Organizador siguen en Windows Forms.
*(Si en el clon del paso 1 esta guía dice `[[COMMIT]]`, es la copia del tag: vale la de la rama `JC` en GitHub.)*

## 1. Clonar en una carpeta corta

```powershell
git clone -b muestra-3 https://github.com/MaximoAmbro/TrabajoDeDiploma.git C:\EventAura
cd C:\EventAura
git rev-parse --short HEAD      # tiene que decir b577803
```

- Git avisa «refs/tags/muestra-3 … is not a commit!» y «detached HEAD»: **es normal**, porque es una etiqueta.
- La carpeta tiene que ser corta (`C:\EventAura`). Con una ruta larga no compila.
- Es una copia aparte: no toca tu carpeta de trabajo ni tu `App.config`.

## 2. Compilar

```powershell
& 'C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe' SistemaEntradas.sln -restore -p:RestorePackagesConfig=true -p:Configuration=Debug -v:minimal -nologo
```

También sirve abrir `SistemaEntradas.sln` en Visual Studio y usar **Compilar → Compilar solución**. Con otra edición,
cambiá `Community` por la tuya. Requisitos y detalles, en el `README.md`.

## 3. Armar la base y apuntar la aplicación

Cambiá `.\SQLEXPRESS` por tu instancia (la de tu PC; la de Máximo está en `Visual/App.config`):

```powershell
powershell -ExecutionPolicy Bypass -File tools\RearmarDemostracion.ps1 -Servidor '.\SQLEXPRESS'
```

- **Borra y vuelve a crear `BddEventAura_Demostracion`.** No toca `BddEventAura` ni `BddEventAura_Pruebas`.
- Al final tiene que decir: 2 con el ingreso abierto, 8 entradas `EA-HOY` sin usar, una tabla de eventos por categoría
  con **TOTAL 42** (40 de cartelera y 2 en revisión), **34 eventos futuros en el catálogo** y **«Problemas: ninguno»**.
- **Hacelo el mismo día que probás:** el control de ingreso cierra 12 horas después de que empieza el evento.

Después abrí `Visual\bin\Debug\Visual.exe.config` con el Bloc de notas y, en `connectionString`, poné tu instancia en
`Data Source=` y `BddEventAura_Demostracion` en `Initial Catalog=`.

Abrí **`Visual\bin\Debug\Visual.exe` con doble clic**, nunca desde Visual Studio.

## 4. Cuentas

| Perfil | Mail | Contraseña |
|---|---|---|
| Cliente (Plata) | `plata@eventaura.com` | `Cliente123` |
| Cliente (Oro) | `oro@eventaura.com` | `Cliente123` |
| Organizador | `organizador@eventaura.com` | `Cliente123` |
| Administrador | `admin@eventaura.com` | `Admin1234` |

Cinco contraseñas mal bloquean la cuenta 15 minutos. Quince minutos sin usar la aplicación cierran la sesión.
**Tarjeta de prueba:** `Paula Plata`, `4111 1111 1111 1111`, `12/29`, `123`. La terminada en `0000` se rechaza. Nunca una real.

## 5. El recorrido de 10 minutos

La columna «Qué mirar» es lo que tiene que pasar. Si algo no pasa, anotalo con la plantilla del punto 7.

### Cliente (5 minutos): `plata@eventaura.com`

| Min. | Pantalla | Qué hacés | Qué mirar |
|---|---|---|---|
| 0:00 | Bienvenida y acceso | **Iniciar sesión** y, **sin hacer clic**, escribí la cuenta de Paula; Enter | Lo que escribís aparece en «Mail». Entra sin pantalla negra. La contraseña no se ve; el ojo la muestra |
| 0:45 | Inicio | Leé las tarjetas | «Plata», 5 % de descuento, próximas entradas, lista de espera. Nada cortado |
| 1:15 | Eventos disponibles | Buscá `jazz`, **Ver entradas** | 34 eventos sin filtro, cada uno con su foto; con `jazz`, uno, con pocas entradas. «Ver entradas» se ve entero |
| 1:45 | Ficha del evento | Elegí el sector, **Armar paquete** | El mapa marca el sector elegido y cuántas quedan |
| 2:15 | Armador | Sumá una entrada y, si hay, un servicio. **Continuar al pago** | El total cambia al tocar; descuento 5 %, cargo 15 %. El aviso del seguro no empuja el botón |
| 3:00 | Pago | **Seguir sin seguro**, datos de prueba, **Pagar** | La barra del vencimiento se pone sola; el reloj baja desde 10:00 |
| 3:45 | Compra confirmada | Leé, **Abrir carpeta** y **Volver a eventos** | Pedido `EA-…`, total, «•••• 1111». Se abre la carpeta con un PDF por entrada |
| 4:15 | Mis entradas | Mirá el pedido recién hecho | Está arriba, con sus entradas. Sin seguro, no deja devolver |
| 4:40 | Mi suscripción | **Mensual**, **Contratar**, y Esc en el cuadro; después, de nuevo y confirmá | Esc cierra solo el cuadro. Al confirmar: «Plan Mensual activo» |
| 5:00 | Clásico Rosarino | Buscalo, **Ver entradas**, **Ver lista de espera**, **Anotarme** | Dice agotado y deja anotarse. Después, «Ya estás en la lista de espera» |

### Organizador (2 minutos): **Cerrar sesión** y `organizador@eventaura.com`

| Min. | Pantalla | Qué hacés | Qué mirar |
|---|---|---|---|
| 5:45 | Inicio | Mirá los indicadores | Son solo de sus locales |
| 6:00 | Control de ingreso | Elegí **Peña de los viernes**, escribí `EA-HOY-1-02`, Enter; y otra vez el mismo | «Ingreso válido. Bienvenido.» y después «La entrada ya ingresó el…» |
| 6:40 | Control de ingreso | Elegí **Cumbia en el andén** y escribí `EA-HOY-1-04`. Después, **Registrar ingreso** con el campo vacío | «La entrada corresponde a otro evento.» Con el campo vacío, el foco vuelve al campo y el escaneo siguiente funciona |
| 7:00 | Mis locales | **Mis locales**, **Galpón 17**, **Ver eventos**, **Administrar Evento**; cerrá cada una con la X | La X vuelve a la pantalla anterior; no cierra la aplicación |

### Administrador (3 minutos): **Cerrar sesión** y `admin@eventaura.com`

| Min. | Pantalla | Qué hacés | Qué mirar |
|---|---|---|---|
| 7:45 | Panel de plataforma | Mirá los indicadores y los pendientes | Carga en menos de un segundo |
| 8:00 | Eventos en revisión | **Ciclo de cantautoras del río**: **Aprobar y publicar**. En el otro, rechazá sin motivo | El aprobado sale de la lista. Sin motivo: «Escribí el motivo del rechazo.» |
| 8:45 | Solicitudes de organizador | Elegí una y leé los datos | Responsable, CUIT, local, CBU y la imagen adjunta |
| 9:15 | Registro de auditoría | Buscá la aprobación recién hecha | Está, con el correo y la hora de la PC |
| 9:40 | Reportes globales | RPT-01, **Generar**, **Exportar PDF** | Gráfico y tabla; el PDF queda en `Documentos\A1.Reportes EVENTAURA` |

## 6. Ya anotado: no hace falta reportarlo

| Qué vas a ver | Ticket |
|---|---|
| «Mi cuenta» y el panel del Organizador no se agrandan ni se maximizan | T-133 |
| Solicitar ser Organizador: rótulos y campos un poco desalineados | T-135 |
| Al abrir algunas pantallas, el foco queda en el título y no en el primer campo: hacé clic en el campo | T-136 |
| Los enlaces son chicos, no tienen letra de acceso y no cambian con el contraste alto de Windows | T-137 |
| Ficha: barra horizontal al elegir un sector; restos de dibujo después de un aviso | T-116 |
| Pago: la vista no ocupa todo el ancho | T-87 |
| Armador: el desglose esconde el cargo en una barra propia | T-88 |
| Crear administrador: los dos ojos salen como un cuadro vacío | T-84 |
| Listas de espera (Organizador) sigue en Windows Forms, con el mismo tema | T-71 |
| Las animaciones no se ven si Windows las tiene apagadas | Configuración de Windows |

**Con escala de Windows al 150 % nadie lo probó todavía.** Si tu PC está al 150 %, decilo en el reporte.

## 7. Plantilla para reportar un problema

Copiá esto, uno por problema. Máximo se los pasa a JC.

```text
PROBLEMA N.º __            Quién: ______   Fecha y hora: ______
Pantalla:
Cuenta con la que entré:
Qué hice (paso por paso):
1.
2.
Qué esperaba:
Qué pasó (texto exacto del mensaje, si hubo):
¿Se repite? siempre / a veces / una sola vez
Escala de Windows (100 / 125 / 150 %):
Captura: solo la ventana de EventAura (Alt + Impr Pant)
```

- **La captura, con Alt + Impr Pant**: copia solo la ventana activa. No mandes el escritorio completo: el repositorio es público.
- Si la aplicación se cerró sola o mostró «Ocurrió un error inesperado», sumá las últimas líneas de
  `%LOCALAPPDATA%\EventAura\errores.log`. Ese archivo no guarda contraseñas ni códigos.
- Para empezar de cero, cerrá la aplicación y repetí el paso 3.
