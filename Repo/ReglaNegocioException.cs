using System;

namespace Negocio
{
    // Excepción de dominio: una regla de negocio rechazó la operación.
    // El formulario la atrapa y muestra Message al usuario.
    public class ReglaNegocioException : Exception
    {
        public string Regla { get; }

        public ReglaNegocioException(string regla, string mensaje)
            : base(mensaje)
        {
            Regla = regla;
        }
    }
}

namespace Negocio
{
    // El proveedor de correo no aceptó el envío (sin conexión, credenciales mal, servidor caído).
    // El código no se guarda: el anterior sigue valiendo y el intento no descuenta del límite por hora (T-123).
    public sealed class EnvioCorreoException : ReglaNegocioException
    {
        public const string MensajeUsuario = "No pudimos enviar el correo. Revisá tu conexión y reintentá.";

        public EnvioCorreoException() : base("CORREO", MensajeUsuario) { }
    }
}
