# B3, lunes 14/12/2026: veredicto final

**Se presenta con `muestra-10`; respaldo: `muestra-9`.** `main` queda en la documentación final con el código de `muestra-10`.

| Qué | Valor |
|---|---|
| Tag final | `muestra-10` (objeto `a591e9f`) sobre `cd8488c`, rama `B3-muestra-10`. Código `d97b1bf` (`muestra-9` + T-239, T-229, T-240) |
| `main` | avance directo (sin fusión ni force-push) de `2db272e` a la punta de `JC-docs` (`8228063`) más este archivo |
| Baterías | 572/572 y 572/572 en clon limpio, PC libre (`lunes/aj-bateria1.log`, `aj-bateria2.log`); 368 métodos, 572 ejecuciones por reflexión |
| Rojos | T-239 → CP-521; T-229 orden → CP-522; T-229 alto → CP-522 (`lunes/aj-rojo.log`) |
| Pantallas | 50 normales y 50 al mínimo contra `muestra-9`, sin cortes ni controles corridos; guion completo y Mis entradas con 3 pedidos contrastados con SQL (`lunes/`) |
| `main` contra `muestra-10` | 0 archivos `.cs`, `.sql`, `.config`, `.html`, `.js`, `.css`, `.csproj` ni `.ps1`; solo `docs/` (diagramas, fuentes y PDF del documento; `docs/documento/armar.py` arma los PDF) |
| PDF | `docs/documento/salida/EventAura_IngenieriaDeSoftware.pdf` (120 págs.) y `EventAura_TrabajoDeDiploma.pdf` (118 págs.); nombran `muestra-10` y 572 |
| Secretos y datos | sin claves, tokens, correos reales ni rutas locales en el árbol de `main` ni en el texto de los PDF; los nombres que aparecen son los de los dos autores |

## Hallazgos

- **P2, privacidad (historial, no árbol):** `f40b64e` y `15e91fc` de `JC-ajustes` publicaron una ruta con el usuario de Windows en un log. Por eso
  `muestra-10` se armó sobre un commit de la B3 con el mismo árbol que `b9866c7` y padre `muestra-9`: ni el tag ni `main` contienen esos commits.
  Sugerencia: borrar la rama `JC-ajustes` de GitHub.
- **P3, historial viejo:** el historial de `main` ya traía esa ruta en `.trx` antiguos (86 commits anteriores a hoy), y `JC-docs` suma 6 más
  (`Pruebas/EVIDENCIA-CIERRE-DEFINITIVO-2026-11-16/bateria-final.trx`, ya saneado en el árbol). Quitarlo exigiría reescribir el historial (force-push): no se hizo.
- **P3, ya estaba:** en Mis entradas, al elegir un pedido el foco vuelve al principio de la vista.
- **Nota:** la B3 cerró por PID una copia de demostración en `%LOCALAPPDATA%\EventAura\Demostracion` que no estaba segura de haber abierto.
- **Pendiente del equipo:** `docs/LISTA-FINAL-PARA-MAXIMO.md` (datos del documento por completar).
