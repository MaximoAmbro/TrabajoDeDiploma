# Para que decida JC (30/11/2026)

## Decidido por delegación el 01/12 (JC lo revisa)
- **T-02: se cierra.** El respaldo a 144 DPI queda declarado «no verificado»: era la recomendación de más abajo.
- **Entran al congelamiento:** T-114, y como P2 T-110 a T-113 y T-115. **Quedan afuera:** T-116, T-108, T-109, T-92, T-83, T-84, T-87 y T-88.
- **El congelamiento es `muestra-2`**: ocurre cuando se crea el tag.

## Lo que faltaba decidir (30/11, noche; ya está arriba)
- **T-114 (P1), lista de espera.** No está en la lista del congelamiento. **Recomendación: que entre**, con T-80. Es RF-10 y son dos líneas.
- **T-111, T-112 y T-113 (P2).** Una línea cada uno. Recomendación: T-112 y T-113 junto con T-80; T-111, declarado si no hay tiempo.
- **T-110 (P2), la batería y la instancia de Máximo.** Por `Proyecto.ps1` ya no puede pasar. Recomendación: la guarda, que es solo de `Pruebas/`.
- **T-02:** abajo. **Los 144 DPI** figuran como «no verificado»; procedimiento en `docs/PROCEDIMIENTO-150.md`.
- **T-29: decidido** (30/11): B-2 y B-3 se hacen; son de `Visual/`, van por Codex.

## T-29 · Cuatro hallazgos de una línea
- **Qué queda:** dos de cuatro. M-4 (texto del botón de la bienvenida) y M-5 (ejemplos de los campos) ya están en el código, con `c333776`.
- **Qué falta:** B-2, las etiquetas de estado de distinto alto en «Eventos del local», y B-3, la revisión de eventos que pierde los saltos de línea. Son una línea de CSS cada uno.
- **Recomendación:** **hacer los dos** si Codex ya tiene abierto `gestion.css`; si no, dejarlos como P3 declarados. Ninguno impide usar la pantalla.

## T-02 · Prueba automática del respaldo de WebView2
- **Qué está:** CP-359 pasa, y `CapturarReforma.ps1` **ya tiene** el parámetro `-Respaldo` (`1897a98`, 26/11). El congelamiento decía que no: era un error mío.
- **Qué falta:** la corrida a 144 DPI, que exige cambiar la escala de Windows con vos presente.
- **Recomendación:** **declarar 144 DPI como no verificado en el respaldo** y cerrar T-02. Es el plan B de una función que Windows 11 ya trae, y CP-359 cubre lo importante: que no falle.

## Archivos y carpetas para borrar a mano

Los creé yo. Claude Code no me dejó borrarlos, y no insistí. Con Visual.exe cerrado y sin Codex trabajando:

| Ruta | Qué es | Tamaño |
|---|---|---|
| `C:\EA\` | Clones limpios (`base`, `head`, `fin`, `n1`, `mut`, `cap` y `sd`), binarios copiados (`ajeno`, `carga`, `sindll` y `sinitext`), capturas y scripts | 2 GB o más |
| `%TEMP%\eaclon\` | Clon limpio del 27/11, que usa `tools/Carga` por omisión | 528 MB |
| `%TEMP%\banco-webview2\` y `%TEMP%\banco-*` | Banco de WebView2 y sus perfiles | menos de 100 MB |
| Base `BddEventAura_T56_Demostracion` | Base de prueba de esta verificación; quedó con reservas de T-103 | — |
| `Documentos\A1.Tickets EVENTAURA`: los PDF del 30/11 (EA-000327, EA-000329 y EA-000335) | Tickets de prueba de Paula Plata | — |

**No borrar** `BddEventAura_Demostracion`, ni `docs/BORRADOR-ENCARGO-CODEX-2026-11-26.md` hasta que Codex termine.
