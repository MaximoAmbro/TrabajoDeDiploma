## Decorator (estructural)

**Tipo.** GoF, estructural.

**Problema.** El envío de un código por correo o SMS puede fallar, y cada canal se ocupa solo de enviar. Agregar el registro del envío dentro de `EnviadorSimulado` y de `EnviadorSmtp` repetiría el mismo código en dos clases de proyectos distintos.

**Dónde se aplica.** La interfaz `IEnviadorCodigos` (`Repo/IEnviadorCodigos.cs`), con `Enviar(correo, proposito, codigo, venceEl)`, es el componente; `EnviadorSmtp` y `EnviadorSimulado` son los componentes concretos. `EnviadorConRegistro` (`Repo/EnviadorConRegistro.cs`) implementa la misma interfaz, guarda una referencia a otro `IEnviadorCodigos`, delega el envío y registra el intento en Auditoría, salga bien o mal, sin guardar el código ni la contraseña. `SeleccionEnviadorCodigos.Para(proposito)` entrega siempre el enviador envuelto; si el envío falla, el error se registra y se vuelve a lanzar, y si no se puede escribir la auditoría, el envío sigue.

**Motivo.** Sumar la responsabilidad sin modificar los enviadores ni a quienes los usan: `GestorCodigosCorreo` sigue viendo solo la interfaz.

**Código del patrón.** `Repo/EnviadorConRegistro.cs` (se omiten los comentarios y el cálculo del canal):

```
public sealed class EnviadorConRegistro : IEnviadorCodigos
{
    public IEnviadorCodigos Envuelto { get; }

    public void Enviar(string correo, string proposito, string codigo, DateTime venceEl)
    {
        try { Envuelto.Enviar(correo, proposito, codigo, venceEl); }
        catch (Exception ex)
        {
            Registrar(correo, GestorAuditoria.ResultadoEnvio(proposito, canal, (ex.InnerException ?? ex).GetType().Name));
            throw;
        }
        Registrar(correo, GestorAuditoria.ResultadoEnvio(proposito, canal, null));
    }
}
```

**Evidencia.** CP-498 (envío correcto, con el servidor caído y simulado) y CP-512 (lo que se ve en pantalla).

![Decorator: envío de códigos con registro](../../../diagramas/clases-8e-patron-decorator.png)
