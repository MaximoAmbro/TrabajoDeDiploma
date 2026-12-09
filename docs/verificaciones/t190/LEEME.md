# T-190: CP-428 falla sin el arreglo de T-89 (09/12/2026)

Claude Code. Clon limpio `C:\EA\t190` de `a041a3a` (código de `muestra-5`); nada de esto tocó el repositorio de trabajo.

| Corrida | Producto | CP-428 | Log |
|---|---|---|---|
| Rojo | Sin `ControlStyles.ResizeRedraw` en `Visual/Componentes/BarraSuperior.cs` (el arreglo de T-89, `c9e3f8c`), quitado solo en el clon | **Falla 3 de 3:** «La barra conserva píxeles que desaparecen recién al repintarla completa.» | `t190-rojo-1..3.log` |
| Verde | El mismo clon con el archivo restaurado (`git checkout`) | **Pasa 3 de 3** | `t190-verde-1..3.log` |

Conclusión: la versión de CP-428 que compara el cuadro ya presentado por DWM con el repintado (`57fa8e9`) sigue
detectando el defecto de T-89. No hizo falta endurecerla. Las rutas de usuario de los logs se reemplazaron por
`%USERPROFILE%`.
