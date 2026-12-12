## Decorator (estructural): diseñado, pendiente de código

[[PENDIENTE CÓDIGO: `EnviadorConRegistro`, ticket T-209. Las clases de esta sección marcadas como nuevas no existen todavía en la versión documentada]]

**Tipo.** GoF, estructural.

**Problema.** El envío de un código por correo o SMS puede fallar, y hoy cada canal se ocupa solo de enviar. Agregar el registro del envío dentro de `EnviadorSimulado` y de `EnviadorSmtp` repetiría el mismo código en dos clases de proyectos distintos.

**Dónde se aplicaría.** La interfaz existente `IEnviadorCodigos` (`Repo/IEnviadorCodigos.cs`), con `Enviar(correo, proposito, codigo, venceEl)`, es el componente. Los componentes concretos son los dos enviadores actuales. `EnviadorConRegistro` (nueva) implementa la misma interfaz, guarda una referencia a otro `IEnviadorCodigos`, delega el envío y registra el resultado sin guardar el código. `SeleccionEnviadorCodigos.Actual` recibiría el enviador envuelto.

**Motivo.** Sumar la responsabilidad sin modificar los enviadores ni a quienes los usan: los gestores siguen viendo solo la interfaz.
