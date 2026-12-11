using System;
using Entidades;
using Microsoft.Data.SqlClient;

namespace Datos
{
    internal sealed class RepositorioUsuarios : RepositorioBase
    {
        private static RepositorioUsuarios _instance;

        public static RepositorioUsuarios Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new RepositorioUsuarios();
                }
                return _instance;
            }
        }

        private RepositorioUsuarios() { }

        // Devuelve null si no existe ningún usuario con ese mail.
        public Usuario ObtenerPorMail(string mail)
        {
            const string consulta =
                "SELECT ID, Nombre, Apellido, Mail, Contraseña, TipoUsuario, IntentosFallidos, BloqueadoHasta " +
                "FROM Usuario WHERE Mail = @Mail";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, consulta))
            {
                AgregarParametro(comando, "@Mail", mail);
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (!lector.Read())
                    {
                        return null;
                    }
                    return new Usuario
                    {
                        Id = Convert.ToInt32(lector["ID"]),
                        Nombre = LeerString(lector, "Nombre"),
                        Apellido = LeerString(lector, "Apellido"),
                        Mail = LeerString(lector, "Mail"),
                        Contraseña = LeerString(lector, "Contraseña"),
                        TipoUsuario = LeerString(lector, "TipoUsuario"),
                        IntentosFallidos = Convert.ToInt32(lector["IntentosFallidos"]),
                        BloqueadoHasta = LeerFechaNula(lector, "BloqueadoHasta")
                    };
                }
            }
        }

        // Nivel persistido en Usuario.Nivel (RN-22: se lee, no se recalcula). Bronce si no existe.
        public NivelFidelidad ObtenerNivel(int idUsuario)
        {
            const string consulta = "SELECT Nivel FROM Usuario WHERE ID = @ID";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, consulta))
            {
                AgregarParametro(comando, "@ID", idUsuario);
                object valor = comando.ExecuteScalar();
                NivelFidelidad nivel;
                return valor != null && Enum.TryParse(valor.ToString(), out nivel) ? nivel : NivelFidelidad.Bronce;
            }
        }

        public bool ExisteMail(string mail)
        {
            const string consulta = "SELECT COUNT(*) FROM Usuario WHERE Mail = @Mail";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, consulta))
            {
                AgregarParametro(comando, "@Mail", mail);
                return Convert.ToInt32(comando.ExecuteScalar()) > 0;
            }
        }

        // RN-05: inserta en Usuario y en la tabla correspondiente al perfil dentro de una transacción.
        // Lanza RegistroDuplicadoException si el mail ya existe (UQ_Usuario_Mail, RN-01).
        public int Insertar(Usuario usuario, NivelFidelidad nivel)
        {
            const string insertarUsuario =
                "INSERT INTO Usuario (Nombre, Apellido, Mail, Contraseña, TipoUsuario, Nivel, CorreoVerificado) " +
                "OUTPUT INSERTED.ID " +
                "VALUES (@Nombre, @Apellido, @Mail, @Contraseña, @TipoUsuario, @Nivel, @CorreoVerificado)";
            const string insertarCliente = "INSERT INTO Cliente (ID) VALUES (@ID)";
            const string insertarOrganizador = "INSERT INTO Propietario (ID) VALUES (@ID)";
            const string insertarAdministrador = "INSERT INTO Administrador (ID) VALUES (@ID)";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlTransaction transaccion = conexion.BeginTransaction())
            {
                try
                {
                    int id;
                    using (SqlCommand comando = CrearComando(conexion, insertarUsuario, transaccion))
                    {
                        AgregarParametro(comando, "@Nombre", usuario.Nombre);
                        AgregarParametro(comando, "@Apellido", usuario.Apellido);
                        AgregarParametro(comando, "@Mail", usuario.Mail);
                        AgregarParametro(comando, "@Contraseña", usuario.Contraseña);
                        AgregarParametro(comando, "@TipoUsuario", usuario.TipoUsuario);
                        AgregarParametro(comando, "@Nivel", nivel.ToString());
                        AgregarParametro(comando, "@CorreoVerificado", usuario.TipoUsuario != "Cliente");
                        id = Convert.ToInt32(comando.ExecuteScalar());
                    }

                    // Negocio ya validó RN-05 antes de insertar.
                    string insertarPerfil = usuario.TipoUsuario == "Organizador"
                        ? insertarOrganizador
                        : usuario.TipoUsuario == "Administrador" ? insertarAdministrador : insertarCliente;
                    using (SqlCommand comando = CrearComando(conexion, insertarPerfil, transaccion))
                    {
                        AgregarParametro(comando, "@ID", id);
                        comando.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                    return id;
                }
                catch (SqlException ex)
                {
                    transaccion.Rollback();
                    if (EsViolacionUnicidad(ex))
                    {
                        throw new RegistroDuplicadoException("Ya existe un usuario con ese mail.", ex);
                    }
                    throw;
                }
                catch
                {
                    transaccion.Rollback();
                    throw;
                }
            }
        }

        public bool CorreoVerificado(int idUsuario)
        {
            const string consulta = "SELECT CorreoVerificado FROM dbo.Usuario WHERE ID=@ID";
            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, consulta))
            {
                AgregarParametro(comando, "@ID", idUsuario);
                object resultado = comando.ExecuteScalar();
                return resultado != null && resultado != DBNull.Value && Convert.ToBoolean(resultado);
            }
        }

        // T-205: retoma el alta de un cliente cuyo correo todavía no se verificó; guarda los datos y la contraseña del reintento.
        // La condición va en el mismo UPDATE para que una verificación simultánea no se pise. Devuelve el ID, o 0 si no hay
        // un cliente sin verificar con ese mail.
        public int RetomarAltaSinVerificar(string mail, string nombre, string apellido, string contrasena)
        {
            const string consulta =
                "UPDATE dbo.Usuario SET Nombre=@Nombre, Apellido=@Apellido, Contraseña=@Contraseña, IntentosFallidos=0, BloqueadoHasta=NULL " +
                "OUTPUT inserted.ID WHERE Mail=@Mail AND TipoUsuario='Cliente' AND CorreoVerificado=0";
            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, consulta))
            {
                AgregarParametro(comando, "@Nombre", nombre);
                AgregarParametro(comando, "@Apellido", apellido);
                AgregarParametro(comando, "@Contraseña", contrasena);
                AgregarParametro(comando, "@Mail", mail);
                object id = comando.ExecuteScalar();
                return id == null || id == DBNull.Value ? 0 : Convert.ToInt32(id);
            }
        }

        // Devuelve false si no existe ningún usuario con ese mail.
        public bool ActualizarContrasena(string mail, string contrasena)
        {
            const string consulta = "UPDATE Usuario SET Contraseña = @Contraseña WHERE Mail = @Mail";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, consulta))
            {
                AgregarParametro(comando, "@Contraseña", contrasena);
                AgregarParametro(comando, "@Mail", mail);
                return comando.ExecuteNonQuery() > 0;
            }
        }

        public (int Intentos, DateTime? BloqueadoHasta) AcumularIntentoFallido(int idUsuario, int maximo, DateTime ahora, DateTime hasta)
        {
            const string consulta = @"
UPDATE u WITH (UPDLOCK)
SET IntentosFallidos = siguiente.Intentos,
    BloqueadoHasta = CASE WHEN u.BloqueadoHasta > @Ahora THEN u.BloqueadoHasta
                          WHEN siguiente.Intentos >= @Maximo THEN @Hasta ELSE NULL END
OUTPUT inserted.IntentosFallidos, inserted.BloqueadoHasta
FROM dbo.Usuario AS u
CROSS APPLY (VALUES (CASE WHEN u.BloqueadoHasta > @Ahora THEN u.IntentosFallidos
                         WHEN u.BloqueadoHasta IS NOT NULL THEN 1
                         WHEN u.IntentosFallidos >= @Maximo - 1 THEN @Maximo
                         ELSE u.IntentosFallidos + 1 END)) AS siguiente(Intentos)
WHERE u.ID = @ID";
            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, consulta))
            {
                AgregarParametro(comando, "@ID", idUsuario);
                AgregarParametro(comando, "@Maximo", maximo);
                AgregarParametro(comando, "@Ahora", ahora);
                AgregarParametro(comando, "@Hasta", hasta);
                using (SqlDataReader lector = comando.ExecuteReader())
                    return lector.Read() ? (lector.GetInt32(0), LeerFechaNula(lector, "BloqueadoHasta")) : (0, null);
            }
        }

        public bool ReiniciarIntentosSinBloqueoActivo(int idUsuario, DateTime ahora)
        {
            const string consulta =
                "UPDATE dbo.Usuario SET IntentosFallidos = 0, BloqueadoHasta = NULL " +
                "WHERE ID = @ID AND (BloqueadoHasta IS NULL OR BloqueadoHasta <= @Ahora)";
            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, consulta))
            {
                AgregarParametro(comando, "@ID", idUsuario);
                AgregarParametro(comando, "@Ahora", ahora);
                return comando.ExecuteNonQuery() == 1;
            }
        }

        // RN-04
        public void ActualizarIntentos(int idUsuario, int intentosFallidos, DateTime? bloqueadoHasta)
        {
            const string consulta =
                "UPDATE Usuario SET IntentosFallidos = @Intentos, BloqueadoHasta = @BloqueadoHasta WHERE ID = @ID";

            using (SqlConnection conexion = AbrirConexion())
            using (SqlCommand comando = CrearComando(conexion, consulta))
            {
                AgregarParametro(comando, "@Intentos", intentosFallidos);
                AgregarParametro(comando, "@BloqueadoHasta", bloqueadoHasta);
                AgregarParametro(comando, "@ID", idUsuario);
                comando.ExecuteNonQuery();
            }
        }
    }
}
