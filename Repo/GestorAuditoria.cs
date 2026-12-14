using System;
using System.Collections.Generic;
using System.Linq;
using Datos;

namespace Negocio
{
    public sealed class GestorAuditoria
    {
        private static readonly GestorAuditoria Instancia = new GestorAuditoria();
        public static GestorAuditoria Instance { get { return Instancia; } }
        private GestorAuditoria() { }

        internal void Registrar(string accion, string entidad = null, int? entidadId = null, string resultado = "Correcto", int? usuarioId = null, string usuarioMail = null)
        {
            RegistrarCambio(accion, entidad, entidadId, null, null, resultado, usuarioId, usuarioMail);
        }

        // T-218: una modificación guarda el valor que había y el que quedó, en castellano y sin datos sensibles.
        internal void RegistrarCambio(string accion, string entidad, int? entidadId, string anterior, string nuevo,
            string resultado = "Correcto", int? usuarioId = null, string usuarioMail = null)
        {
            var sesion = GestorSesion.Instance.UsuarioActual;
            Datos.RepositorioAuditoria.Instance.Registrar(usuarioId ?? sesion?.Id, Limitar(usuarioMail ?? sesion?.Mail, 150), Limitar(accion, 80),
                Limitar(entidad, 80), entidadId, Limitar(resultado, 200), Limitar(anterior, 400), Limitar(nuevo, 400));
        }

        private static string Limitar(string valor, int maximo)
        {
            return valor == null || valor.Length <= maximo ? valor : valor.Substring(0, maximo);
        }

        public List<RegistroAuditoria> Consultar(DateTime desde, DateTime hasta, string accion, string usuario = null)
        {
            GestorSesion.Instance.RequerirAdministradorParaAuditoria();
            if (hasta <= desde) throw new ArgumentException("El fin del período debe ser posterior al inicio.");
            return RepositorioAuditoria.Instance.Consultar(desde, hasta, accion, usuario)
                .Select(registro => new RegistroAuditoria
                {
                    Id = registro.Id,
                    UsuarioId = registro.UsuarioId,
                    UsuarioMail = registro.UsuarioMail,
                    Accion = AccionLegible(registro.Accion),
                    Entidad = registro.Entidad,
                    EntidadId = registro.EntidadId,
                    Fecha = registro.Fecha,
                    Resultado = ImporteSinCorte(ResultadoLegible(registro.Resultado)),
                    ValorAnterior = ImporteSinCorte(registro.ValorAnterior),
                    ValorNuevo = ImporteSinCorte(registro.ValorNuevo),
                    UsuarioNombre = registro.UsuarioNombre,
                    EntidadNombre = registro.EntidadNombre
                })
                .ToList();
        }

        // T-225: al mostrarlo, el «$» va unido a su importe por un espacio que no corta (vale para lo ya guardado).
        private static string ImporteSinCorte(string texto) => texto?.Replace("$ ", "$\u00A0");

        // T-207: el control de ingreso guarda el motivo con el nombre interno (MotivoIngreso). Se muestra en castellano, con
        // espacios y tildes; vale también para los registros ya guardados.
        private static readonly Dictionary<string, string> Motivos = new Dictionary<string, string>
        {
            { "Valido", "válida" }, { "YaUsado", "ya utilizada" }, { "Reembolsado", "reembolsada" }, { "NoConfirmado", "no confirmada" },
            { "OtroEvento", "otro evento" }, { "Inexistente", "inexistente" }, { "FueraDeHorario", "fuera de horario" },
            { "NoAutorizado", "no autorizado" }
        };

        public static string ResultadoLegible(string resultado)
        {
            if (resultado == null) return null;
            const string prefijo = "Rechazado: ";
            if (resultado.StartsWith(prefijo, StringComparison.Ordinal))
            {
                string motivo = resultado.Substring(prefijo.Length).Trim();
                return Motivos.TryGetValue(motivo, out string legible) ? prefijo + legible : resultado;
            }
            // T-220: envíos que T-209 guardó con el nombre interno: «Enviado: Recuperacion (simulado)» y
            // «Falló: Recuperacion (correo real, EnvioCorreoException)».
            var envio = System.Text.RegularExpressions.Regex.Match(resultado, @"^(Enviado|Falló): (\w+) \(([^,)]+)(?:, (\w+))?\)$");
            if (envio.Success)
                return envio.Groups[1].Value == "Enviado"
                    ? ResultadoEnvio(envio.Groups[2].Value, envio.Groups[3].Value, null)
                    : ResultadoEnvio(envio.Groups[2].Value, envio.Groups[3].Value, envio.Groups[4].Success ? envio.Groups[4].Value : "Exception");
            var falla = System.Text.RegularExpressions.Regex.Match(resultado, @"^Falló: (\w+(Exception))$");
            return falla.Success ? "Falló: " + ErrorLegible(falla.Groups[1].Value) : resultado;
        }

        // T-220: la Acción «Código emitido: Recuperacion» se guardaba con el propósito interno.
        public static string AccionLegible(string accion)
        {
            const string prefijo = "Código emitido: ";
            if (accion == null || !accion.StartsWith(prefijo, StringComparison.Ordinal)) return accion;
            return prefijo + PropositoLegible(accion.Substring(prefijo.Length).Trim());
        }

        private static readonly Dictionary<string, string> Propositos = new Dictionary<string, string>
        {
            { "Verificacion", "Verificación de correo" }, { "Recuperacion", "Recuperación de contraseña" },
            { "RecuperacionSinCuenta", "Recuperación de contraseña (correo sin cuenta)" }, { "TelefonoOrg", "Código por SMS" }
        };

        public static string PropositoLegible(string proposito) =>
            proposito != null && Propositos.TryGetValue(proposito, out string legible) ? legible : proposito;

        private static readonly Dictionary<string, string> Errores = new Dictionary<string, string>
        {
            { "EnvioCorreoException", "servidor de correo sin respuesta" }, { "SmtpException", "servidor de correo sin respuesta" },
            { "SqlException", "error de la base de datos" }, { "IOException", "error al leer o escribir el archivo" },
            { "UnauthorizedAccessException", "sin permiso sobre la carpeta" }
        };

        // Nunca se muestra el nombre de una clase: los errores no previstos se dicen como «error inesperado».
        public static string ErrorLegible(string tipoError) =>
            tipoError != null && Errores.TryGetValue(tipoError, out string legible) ? legible : "error inesperado";

        public static string ResultadoEnvio(string proposito, string canal, string tipoError) =>
            tipoError == null
                ? "Enviado: " + PropositoLegible(proposito) + " (" + canal + ")"
                : "No se pudo enviar: " + PropositoLegible(proposito) + " (" + canal + " · " + ErrorLegible(tipoError) + ")";
    }
}
