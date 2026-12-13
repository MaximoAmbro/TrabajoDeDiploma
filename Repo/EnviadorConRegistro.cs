using System;

namespace Negocio
{
    // T-209 — patrón Decorator (GoF, estructural). Envuelve a cualquier IEnviadorCodigos (SMTP real o
    // simulado) con la misma interfaz y le agrega el registro en Auditoría de cada intento de envío,
    // salga bien o mal. El enviador envuelto no se entera: quien llama sigue viendo un IEnviadorCodigos.
    // Nunca se registra el código ni la contraseña del SMTP: solo el destinatario, el propósito, el
    // canal y, si falla, el error dicho en castellano (T-220). Un fallo se registra y se vuelve a lanzar sin cambiarlo.
    public sealed class EnviadorConRegistro : IEnviadorCodigos
    {
        public const string Accion = "Envío de correo";

        public IEnviadorCodigos Envuelto { get; }

        public EnviadorConRegistro(IEnviadorCodigos envuelto)
        {
            Envuelto = envuelto ?? throw new ArgumentNullException(nameof(envuelto));
        }

        public void Enviar(string correo, string proposito, string codigo, DateTime venceEl)
        {
            string canal = Envuelto is EnviadorSimulado ? "simulado" : "correo real";
            try
            {
                Envuelto.Enviar(correo, proposito, codigo, venceEl);
            }
            catch (Exception ex)
            {
                Registrar(correo, GestorAuditoria.ResultadoEnvio(proposito, canal, (ex.InnerException ?? ex).GetType().Name));
                throw;
            }
            Registrar(correo, GestorAuditoria.ResultadoEnvio(proposito, canal, null));
        }

        private static void Registrar(string correo, string resultado)
        {
            // La auditoría nunca impide ni altera el envío: si no se puede escribir, el envío sigue su curso.
            try { GestorAuditoria.Instance.Registrar(Accion, "Correo", null, resultado, null, correo); }
            catch (Exception) { }
        }
    }
}
