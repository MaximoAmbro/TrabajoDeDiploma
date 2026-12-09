# Reanudar: dónde quedó el trabajo

**Se actualiza al cerrar cada sesión.** Es lo primero que lee la sesión siguiente (`CLAUDE.md` lo indica).

## Al 09/12/2026, 12:45: cerró la Sesión A (implementación)

**Ahora corresponde la Sesión B: verificación independiente, en una sesión nueva.** La Sesión B no confía en este
resumen: clona el candidato, corre las pruebas, reproduce en pantalla con `tools\IniciarDemostracion.ps1` y, si todo
cierra, etiqueta `muestra-6` y publica el tag. `main` sigue sin tocar (solo con el OK de JC).

- **Commit candidato:** el último de la rama `JC` que trae este archivo. El código y las pruebas son los de `96213c1`;
  después solo hay documentos.
- **Baterías:** 522/522 y 522/522 seguidas sobre `96213c1`, en clon limpio (09/12, 12:26 a 12:43). Logs en
  `docs/verificaciones/sesion-a-2026-12-09/bat-96213c1-*.log`.
- **Último tag:** `muestra-5` = `4179419`. No hay P1 ni P2 abiertos.

### Qué se cerró, con qué prueba

| Ticket | Arreglo | Prueba (rojo antes del arreglo) | Evidencia |
|---|---|---|---|
| T-190 | — (solo evidencia) | CP-428 sin `ResizeRedraw`: falla 3/3; con el arreglo, pasa 3/3 | `docs/verificaciones/t190/` |
| T-189 | `95fc31a` | `VerificarEscala.ps1` a 100 %: termina en 0 con el paquete máximo y captura solo la ventana | `docs/verificaciones/t189/` |
| T-187 | `8190755` | CP-471: el error del motivo junto al campo, en rojo, sin aviso flotante | `t187-rojo.log`, `t187-verde.log` |
| T-185 | `c5918b8` | CP-472: lectura de RPT-05 con 0, 1 y N (rojo 4 de 6) | `t185-*.log` |
| T-186 | `8028cbf` | CP-473: la casilla de RN-10 entra entera al mínimo (213 px contra 148) | `t186-rojo.log` |
| T-184 | `cb03a81` | CP-473: cada selector se anuncia con su rótulo («Hasta» antes) | `t184-rojo.log`, `t184-186-verde.log` |
| T-182 | `3321ee1` | CP-474: una vista que aparece sola bajo el puntero quieto ya no renueva la sesión | `t182-*.log` |

Los logs están en `docs/verificaciones/sesion-a-2026-12-09/`.

**Arnés de pruebas (no cambia lo que se exige):** la sesión corre dentro de la app de escritorio de Claude, que retiene
el primer plano, y Windows no se lo daba a las ventanas de las pruebas. `InterfazGrupoA.TraerAlFrente` lo pide: une un
instante la entrada con el hilo que tiene el frente y, si no alcanza, minimiza y restaura. Lo usan `Mostrar`,
`ActivarVentana` y `ExigirVentanaEventAura`. Esta última solo lo pide si el frente no es de ninguna ventana de
EventAura. Commits `58c00a8`, `12af922`, `6e4ef0e`, `11cf288` y `96213c1`.

**Qué tiene que mirar la Sesión B:** que esos cambios del arnés no oculten fallas reales. Por ejemplo, correr
CP-357, CP-408 y CP-420 y revisar que sigan exigiendo el frente antes de enviar entrada.

### Qué quedó sin hacer

- **T-166** (todos los errores a la vez en Pago, Solicitar ser Organizador y Agregar evento), **T-170 a T-173** y
  **T-188** (`CapturarReforma.ps1 -Respaldo`). Quedaron anotados como limitaciones conocidas en
  `docs/borradores-documento/03-mejoras-futuras.md`, salvo T-188, que es de herramientas.
- Capturas que cambian con `muestra-6`: Reportes (43), Reportes globales (45) y la 49 (Revisión con el motivo vacío),
  más la 42 con la cuenta de Hernán Vidal. Se toman desde el tag.
- El 150 % lo corre JC con `docs/PROCEDIMIENTO-150.md`.

### Comandos para retomar

```powershell
cd D:\proyectos\TrabajoDeDiploma; git status; git log --oneline -15
# Clon limpio:            git clone D:\proyectos\TrabajoDeDiploma C:\EA\<nombre>
# Compilar en el clon:    powershell -ExecutionPolicy Bypass -File tools\Proyecto.ps1 -Accion Compilar
# Batería en el clon:     powershell -ExecutionPolicy Bypass -File tools\Proyecto.ps1 -Accion Probar
# Demostración:           powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1
```
