# Revisión de las capturas publicadas (01/12/2026)

El repositorio es público. Claude Code miró cada imagen y buscó en el historial.

## 1. La captura con la conversación de la aplicación de Claude
**Nunca se commiteó ni se publicó.** Era `alta-codigo.png`, del 30/11 a las 21:58, y se sobrescribió a las 22:23.
- `alta-codigo.png` tiene **una sola versión** en todo el historial (`1daeba6`, commit `dd1a61e`, 22:36) y se miró: es la pantalla «Verificá tu correo», sin nada encima.
- Los 824 objetos de imagen o documento que se alcanzan desde todas las ramas y etiquetas (`git rev-list --all --objects`) incluyen una sola `alta-codigo.png`.
- Los doce objetos locales sin referencia (`git fsck --unreachable`) son texto y código, ninguno es una imagen.
- En GitHub (`git ls-remote`): `JC` estaba en `0f2bf43`. `main`, `ambro`, `respaldo`, `muestra-1` y los tres pedidos de cambio son anteriores al 30/11.

## 2. Otra cosa que sí estaba publicada
**Catorce capturas mostraban el escritorio completo** (diez de `carga-2026-11-27/antes`, en `6207f1b`, y cuatro `rn52-*` de `guion-2026-11-27`, en `492513e`):
las terminales de Claude Code y de Codex con su texto, la barra de tareas con los programas abiertos y la ruta `C:\Users\JUANCR~1`. Se leyeron seis a
tamaño completo y las otras ocho en miniatura: son comandos y mensajes de trabajo del proyecto. No se vieron contraseñas, correos personales ni mensajes de
terceros. **Siguen en el historial de git** (los commits viejos); en la rama ya no están.

## Cuántas había y qué se hizo

| Qué se veía | Imágenes | Qué se hizo |
|---|---|---|
| Escritorio completo: terminales y barra de tareas | 14 | Recorte a la ventana de EventAura |
| Aviso de la barra de tareas sobre la ventana («Grupo \| Claude…», «Acceso Rápido - Opera») y franjas | 16 | Recorte de abajo y de los bordes |
| Franjas de 1 a 7 px con otra ventana detrás (texto de terminal), borde invisible de Windows | 169 | Recorte de los bordes y esquinas rellenas |
| Borde de 1 px y esquinas, con restos de texto de otra ventana en algunas; incluye 49 de las 50 del documento | 97 | Recorte de 2 px y esquinas rellenas |
| Ruta con el usuario de Windows (`C:\Users\JUAN CRUZ`), dentro de la aplicación | 3 (contadas arriba) | Renglón tapado |
| Sin nada ajeno | 52 | Sin cambios |

Miradas: **348** en `docs/` (246 de `docs/verificaciones/`, 50 del documento y 52 de otras), **35** diagramas, **656** fuera de `docs/`. Modificadas: **296**.
Además, doce archivos de texto tenían la ruta con el usuario: ahora dice `%USERPROFILE%`.

## Lo que no toqué
- **`Pruebas/` (Codex):** son imágenes de los controles, sin escritorio detrás. Dos (`U09-ULTIMO-2026-11-16/100` y `/150`, `u09-confirmacion.png`) muestran la
  ruta con el usuario y varias, «Juan Cruz» como nombre de un usuario de prueba. Ticket T-117. Se miraron en miniatura.
- **`image-1.png` y `zzExtra/image-1.png`:** una foto de un estadio, de Máximo (primer commit). Es ajena a EventAura; no la usa nadie. Decide JC.
- Los PDF y los `.docx` publicados no se revisaron.

## Para que no vuelva a pasar
`tools/Carga/Guarda.ps1`: toda captura se recorta al borde visible de la ventana, se rellenan las esquinas, se deja afuera la barra de tareas y, antes y después
de copiar, se comprueba que toda la superficie sea de `Visual.exe`. Si no, no se guarda. Vale para `Tomar.ps1`, `Uia.ps1` y `Fotogramas.ps1`.

## Historial: decisión de JC, 01/12

**No se reescribe el historial ni se fuerza el push por las catorce capturas viejas del escritorio.** Quedan en los commits `6207f1b` y `492513e`, a la vista de quien
los abra; en la rama ya están recortadas. Lo que muestran es trabajo del proyecto y la ruta con el usuario de Windows; no se vieron contraseñas, correos personales ni
mensajes de terceros. Ningún agente vuelve a proponerlo sin que JC lo pida.

**T-117, hecho por Codex (`8c291e9`):** las dos `u09-confirmacion.png` dicen «Guardadas en Documentos.» (miradas) y ningún texto de `Pruebas/` tiene la ruta. Queda
«Juan Cruz» como nombre de un usuario de prueba (`CapturasTandaVisual.cs:69`): decide JC.

### La propuesta que se descartó
Borrar esas versiones viejas exige reescribir el historial desde el 24/11 (`git filter-repo`) y **forzar el push**. Cambian todos los hash desde ahí, y hay que
rehacer `muestra-1` y los clones de Máximo y pedirle a GitHub que limpie su caché. **Recomiendo no hacerlo**: lo visible es trabajo del proyecto. Si JC quiere
hacerlo, con Máximo avisado, con una copia completa del repositorio y **antes** de citar hashes en el documento.
