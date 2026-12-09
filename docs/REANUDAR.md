# Reanudar: dónde quedó el trabajo

**Se actualiza al cerrar cada sesión.** Es lo primero que lee la sesión siguiente (`CLAUDE.md` lo indica).

## Al 09/12/2026, Sesión A (implementación), en curso

- **Rama:** `JC`. Publicada hasta `33adbbe`; lo posterior es local.
- **Último tag:** `muestra-5` = `4179419` (código de `67145db`), 513/513 ×2. `main` sin tocar.
- **Agente único:** Claude Code (Codex fuera de servicio). Reglas en `CLAUDE.md`, «Agente único».
- **No hay P1 ni P2 abiertos.**

### Plan de la Sesión A

| Bloque | Qué | Estado |
|---|---|---|
| 0 | Higiene, `CLAUDE.md`, este archivo | hecho |
| 1 | T-190 (CP-428 en rojo sin el arreglo de T-89) y T-189 (`VerificarEscala.ps1` a 100 %) | pendiente |
| 2 | T-187, T-185, T-184 y T-186, T-182, T-166, T-170 a T-173, T-188 | pendiente |
| 3 | Matriz, TICKETS, CONGELAMIENTO, PLAN-DOCUMENTO, dos baterías, push de `JC` (sin tag) | pendiente |

### Comandos para retomar

```powershell
cd D:\proyectos\TrabajoDeDiploma; git status; git log --oneline -10
# Clon limpio para pruebas:      git clone D:\proyectos\TrabajoDeDiploma C:\EA\<nombre>
# Compilar y probar en el clon:  powershell -ExecutionPolicy Bypass -File tools\Proyecto.ps1 -Accion Probar
# Una prueba sola:               vstest.console.exe Pruebas\bin\Debug\net48\Pruebas.dll /Tests:<NombreDelMetodo>
# Demostración:                  powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1
```
