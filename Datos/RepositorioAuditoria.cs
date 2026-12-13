using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace Datos
{
    internal sealed class RepositorioAuditoria : RepositorioBase
    {
        private static readonly RepositorioAuditoria Instancia = new RepositorioAuditoria();
        public static RepositorioAuditoria Instance { get { return Instancia; } }
        private RepositorioAuditoria() { }

        internal void Registrar(int? usuarioId, string usuarioMail, string accion, string entidad, int? entidadId, string resultado,
            string valorAnterior = null, string valorNuevo = null)
        {
            // T-218: con una base sin 18-auditoria-valores.sql se registra igual, sin los valores.
            bool conValores = TieneValores();
            string sql = conValores
                ? "INSERT dbo.Auditoria(UsuarioID,UsuarioMail,Accion,Entidad,EntidadID,Resultado,ValorAnterior,ValorNuevo) VALUES(@UsuarioID,@Mail,@Accion,@Entidad,@EntidadID,@Resultado,@Anterior,@Nuevo)"
                : "INSERT dbo.Auditoria(UsuarioID,UsuarioMail,Accion,Entidad,EntidadID,Resultado) VALUES(@UsuarioID,@Mail,@Accion,@Entidad,@EntidadID,@Resultado)";
            using (var conexion = AbrirConexion())
            using (var comando = CrearComando(conexion, sql))
            {
                AgregarParametro(comando, "@UsuarioID", usuarioId);
                AgregarParametro(comando, "@Mail", usuarioMail);
                AgregarParametro(comando, "@Accion", accion);
                AgregarParametro(comando, "@Entidad", entidad);
                AgregarParametro(comando, "@EntidadID", entidadId);
                AgregarParametro(comando, "@Resultado", resultado);
                if (conValores)
                {
                    AgregarParametro(comando, "@Anterior", valorAnterior);
                    AgregarParametro(comando, "@Nuevo", valorNuevo);
                }
                comando.ExecuteNonQuery();
            }
        }

        // Una consulta por base: la respuesta se guarda por cadena de conexión.
        private readonly System.Collections.Concurrent.ConcurrentDictionary<string, bool> valoresPorBase =
            new System.Collections.Concurrent.ConcurrentDictionary<string, bool>();

        private bool TieneValores()
        {
            string clave;
            using (var sinAbrir = Conexion.Instance.Crear()) clave = sinAbrir.ConnectionString;
            if (valoresPorBase.TryGetValue(clave, out bool tiene) && tiene) return true;
            using (var conexion = AbrirConexion())
            {
                using (var comando = CrearComando(conexion, "SELECT CASE WHEN COL_LENGTH('dbo.Auditoria','ValorAnterior') IS NULL OR COL_LENGTH('dbo.Auditoria','ValorNuevo') IS NULL THEN 0 ELSE 1 END"))
                    tiene = Convert.ToInt32(comando.ExecuteScalar()) == 1;
                valoresPorBase[clave] = tiene;
                return tiene;
            }
        }

        internal List<RegistroAuditoria> Consultar(DateTime desde, DateTime hasta, string accion, string usuario = null)
        {
            // T-218: filtro por usuario (parte del correo o del nombre) y nombres legibles: el de la persona y
            // el del evento afectado. Sin las columnas de 18-auditoria-valores.sql, los valores salen vacíos.
            string valores = TieneValores() ? "a.ValorAnterior,a.ValorNuevo" : "CAST(NULL AS NVARCHAR(400)),CAST(NULL AS NVARCHAR(400))";
            string sql = @"SELECT TOP (500) a.ID,a.UsuarioID,a.UsuarioMail,a.Accion,a.Entidad,a.EntidadID,a.Fecha,a.Resultado," + valores + @",
       NULLIF(LTRIM(RTRIM(CONCAT(u.Nombre,' ',u.Apellido))),''),
       CASE WHEN a.Entidad='Evento' THEN e.Nombre END
FROM dbo.Auditoria a
LEFT JOIN dbo.Usuario u ON u.ID=a.UsuarioID
LEFT JOIN dbo.Eventos e ON a.Entidad='Evento' AND e.ID=a.EntidadID
WHERE a.Fecha>=@Desde AND a.Fecha<@Hasta AND (@Accion IS NULL OR a.Accion=@Accion)
  AND (@Usuario IS NULL OR a.UsuarioMail LIKE @Usuario ESCAPE '\' OR CONCAT(u.Nombre,' ',u.Apellido) LIKE @Usuario ESCAPE '\')
ORDER BY a.Fecha DESC,a.ID DESC";
            var salida = new List<RegistroAuditoria>();
            using (var conexion = AbrirConexion())
            using (var comando = CrearComando(conexion, sql))
            {
                AgregarParametro(comando, "@Desde", AFechaUtc(desde));
                AgregarParametro(comando, "@Hasta", AFechaUtc(hasta));
                AgregarParametro(comando, "@Accion", string.IsNullOrWhiteSpace(accion) ? null : accion.Trim());
                AgregarParametro(comando, "@Usuario", string.IsNullOrWhiteSpace(usuario) ? null
                    : "%" + usuario.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_").Replace("[", "\\[") + "%");
                using (var lector = comando.ExecuteReader())
                    while (lector.Read()) salida.Add(new RegistroAuditoria
                    {
                        Id = lector.GetInt64(0), UsuarioId = lector.IsDBNull(1) ? (int?)null : lector.GetInt32(1),
                        UsuarioMail = lector.IsDBNull(2) ? null : lector.GetString(2), Accion = lector.GetString(3),
                        Entidad = lector.IsDBNull(4) ? null : lector.GetString(4), EntidadId = lector.IsDBNull(5) ? (int?)null : lector.GetInt32(5),
                        Fecha = lector.GetDateTime(6), Resultado = lector.GetString(7),
                        ValorAnterior = lector.IsDBNull(8) ? null : lector.GetString(8),
                        ValorNuevo = lector.IsDBNull(9) ? null : lector.GetString(9),
                        UsuarioNombre = lector.IsDBNull(10) ? null : lector.GetString(10),
                        EntidadNombre = lector.IsDBNull(11) ? null : lector.GetString(11)
                    });
            }
            return salida;
        }

        private static DateTime AFechaUtc(DateTime fecha)
        {
            if (fecha.Kind == DateTimeKind.Utc) return fecha;
            if (fecha.Kind == DateTimeKind.Unspecified)
                fecha = DateTime.SpecifyKind(fecha, DateTimeKind.Local);
            return fecha.ToUniversalTime();
        }
    }
}
