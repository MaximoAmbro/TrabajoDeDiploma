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
                    Accion = registro.Accion,
                    Entidad = registro.Entidad,
                    EntidadId = registro.EntidadId,
                    Fecha = registro.Fecha,
                    Resultado = ResultadoLegible(registro.Resultado),
                    ValorAnterior = registro.ValorAnterior,
                    ValorNuevo = registro.ValorNuevo,
                    UsuarioNombre = registro.UsuarioNombre,
                    EntidadNombre = registro.EntidadNombre
                })
                .ToList();
        }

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
            const string prefijo = "Rechazado: ";
            if (resultado == null || !resultado.StartsWith(prefijo, StringComparison.Ordinal)) return resultado;
            string motivo = resultado.Substring(prefijo.Length).Trim();
            return Motivos.TryGetValue(motivo, out string legible) ? prefijo + legible : resultado;
        }
    }
}
