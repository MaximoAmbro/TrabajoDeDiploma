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
| 1 | T-190 (CP-428 en rojo sin el arreglo de T-89) y T-189 (`VerificarEscala.ps1` a 100 %) | **hecho** (`f79e6e8`, `95fc31a`, `ec2ead1`) |
| 2 | T-187, T-185, T-184 y T-186, T-182, T-166, T-170 a T-173, T-188 | **en curso:** hechos T-187 (CP-471), T-185 (CP-472), T-186 y T-184 (CP-473). Sigue T-182 |
| 3 | Matriz, TICKETS, CONGELAMIENTO, PLAN-DOCUMENTO, dos baterías, push de `JC` (sin tag) | pendiente |

### Notas de la sesión

- **Primer plano:** con la sesión corriendo en la app de escritorio de Claude, Windows no le daba el frente a las
  ventanas de las pruebas («Primer plano ajeno a EventAura»). Se arregló el arnés (`58c00a8`, `12af922`): `Mostrar` y
  `ActivarVentana` minimizan y restauran si no reciben el frente. Las pruebas siguen exigiéndolo antes de enviar entrada.
- Evidencia de rojo y verde de cada ticket: `docs/verificaciones/sesion-a-2026-12-09/`.
- Para correr una o varias pruebas en un clon se usó `C:\EA\m8\Una.ps1 -Clon C:\EA\s1 -Tests <Metodo1,Metodo2> -Log <archivo> -Compilar`
  (fuera del repositorio): compila, apunta la configuración del clon a `.\SQLEXPRESS` y corre vstest.

### Comandos para retomar

```powershell
cd D:\proyectos\TrabajoDeDiploma; git status; git log --oneline -10
# Clon limpio para pruebas:      git clone D:\proyectos\TrabajoDeDiploma C:\EA\<nombre>
# Compilar y probar en el clon:  powershell -ExecutionPolicy Bypass -File tools\Proyecto.ps1 -Accion Probar
# Una prueba sola:               vstest.console.exe Pruebas\bin\Debug\net48\Pruebas.dll /Tests:<NombreDelMetodo>
# Demostración:                  powershell -ExecutionPolicy Bypass -File tools\IniciarDemostracion.ps1
```
