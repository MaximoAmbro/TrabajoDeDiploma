using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace Datos
{
    // T-219 — Resguardo y restauración (anexo de Trabajo de Diploma). Único lugar con BACKUP y RESTORE.
    // Los nombres de base no pueden ser parámetros de un CREATE/DROP: se validan con una expresión
    // estricta y se escriben con QUOTENAME. BACKUP y RESTORE sí reciben el nombre y la ruta como parámetros.
    internal sealed class RepositorioResguardo : RepositorioBase
    {
        private static readonly RepositorioResguardo Instancia = new RepositorioResguardo();
        public static RepositorioResguardo Instance { get { return Instancia; } }
        private RepositorioResguardo() { }

        private static readonly Regex NombreValido = new Regex(@"^[A-Za-z0-9_]{1,100}$");
        private const int Espera = 600;

        internal string NombreBase()
        {
            using (var conexion = AbrirConexion())
            using (var comando = CrearComando(conexion, "SELECT DB_NAME()"))
                return Convert.ToString(comando.ExecuteScalar());
        }

        // La cuenta del servicio de SQL Server, para darle permiso sobre la carpeta de resguardos.
        internal string CuentaDelServicio()
        {
            using (var conexion = AbrirConexion())
            using (var comando = CrearComando(conexion,
                "SELECT TOP 1 service_account FROM sys.dm_server_services WHERE servicename LIKE 'SQL Server (%' ORDER BY servicename"))
                return comando.ExecuteScalar() as string;
        }

        internal void Respaldar(string ruta, string descripcion)
        {
            using (var conexion = AbrirConexion())
            using (var comando = CrearComando(conexion,
                "DECLARE @Base sysname = DB_NAME(); BACKUP DATABASE @Base TO DISK = @Ruta WITH CHECKSUM, INIT, COPY_ONLY, NAME = @Nombre;"))
            {
                comando.CommandTimeout = Espera;
                AgregarParametro(comando, "@Ruta", ruta);
                AgregarParametro(comando, "@Nombre", descripcion.Length > 128 ? descripcion.Substring(0, 128) : descripcion);
                comando.ExecuteNonQuery();
            }
        }

        internal void Verificar(string ruta)
        {
            using (var conexion = AbrirConexion())
            using (var comando = CrearComando(conexion, "RESTORE VERIFYONLY FROM DISK = @Ruta WITH CHECKSUM;"))
            {
                comando.CommandTimeout = Espera;
                AgregarParametro(comando, "@Ruta", ruta);
                comando.ExecuteNonQuery();
            }
        }

        // Restaura el archivo en una base NUEVA (nunca sobre la que usa la aplicación), con sus archivos
        // en la carpeta de datos de la instancia y un nombre propio.
        internal void RestaurarComoCopia(string ruta, string copia)
        {
            ExigirNombre(copia);
            using (var conexion = AbrirConexion())
            {
                conexion.ChangeDatabase("master");
                using (var existe = CrearComando(conexion, "SELECT DB_ID(@Copia)"))
                {
                    AgregarParametro(existe, "@Copia", copia);
                    if (!(existe.ExecuteScalar() is DBNull)) throw new InvalidOperationException("Ya existe una base con el nombre de la copia: " + copia + ".");
                }
                var archivos = new List<(string Logico, string Tipo)>();
                using (var lista = CrearComando(conexion, "RESTORE FILELISTONLY FROM DISK = @Ruta;"))
                {
                    lista.CommandTimeout = Espera;
                    AgregarParametro(lista, "@Ruta", ruta);
                    using (var lector = lista.ExecuteReader())
                        while (lector.Read())
                            archivos.Add((Convert.ToString(lector["LogicalName"]), Convert.ToString(lector["Type"])));
                }
                string carpeta;
                using (var datos = CrearComando(conexion, "SELECT CAST(SERVERPROPERTY('InstanceDefaultDataPath') AS nvarchar(400))"))
                    carpeta = Convert.ToString(datos.ExecuteScalar());
                var sql = new System.Text.StringBuilder("RESTORE DATABASE @Copia FROM DISK = @Ruta WITH CHECKSUM, RECOVERY");
                using (var restaurar = CrearComando(conexion, string.Empty))
                {
                    restaurar.CommandTimeout = Espera;
                    for (int i = 0; i < archivos.Count; i++)
                    {
                        sql.Append(", MOVE @L").Append(i).Append(" TO @F").Append(i);
                        AgregarParametro(restaurar, "@L" + i, archivos[i].Logico);
                        AgregarParametro(restaurar, "@F" + i, System.IO.Path.Combine(carpeta,
                            copia + "_" + i + (archivos[i].Tipo == "L" ? ".ldf" : ".mdf")));
                    }
                    restaurar.CommandText = sql.Append(';').ToString();
                    AgregarParametro(restaurar, "@Copia", copia);
                    AgregarParametro(restaurar, "@Ruta", ruta);
                    restaurar.ExecuteNonQuery();
                }
            }
        }

        // Filas exactas por tabla de usuario (COUNT_BIG), para comparar la base con su resguardo.
        internal Dictionary<string, long> ContarFilas(string baseDatos = null)
        {
            if (baseDatos != null) ExigirNombre(baseDatos);
            var salida = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            using (var conexion = AbrirConexion())
            {
                if (baseDatos != null) conexion.ChangeDatabase(baseDatos);
                var tablas = new List<string>();
                using (var lista = CrearComando(conexion,
                    "SELECT QUOTENAME(s.name) + '.' + QUOTENAME(t.name) FROM sys.tables t JOIN sys.schemas s ON s.schema_id = t.schema_id WHERE t.is_ms_shipped = 0 ORDER BY 1"))
                using (var lector = lista.ExecuteReader())
                    while (lector.Read()) tablas.Add(lector.GetString(0));
                foreach (string tabla in tablas)
                    using (var contar = CrearComando(conexion, "SELECT COUNT_BIG(*) FROM " + tabla))
                    {
                        contar.CommandTimeout = Espera;
                        salida[tabla] = Convert.ToInt64(contar.ExecuteScalar());
                    }
            }
            return salida;
        }

        internal void EliminarBase(string baseDatos)
        {
            ExigirNombre(baseDatos);
            using (var conexion = AbrirConexion())
            {
                if (string.Equals(conexion.Database, baseDatos, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("No se borra la base que usa la aplicación.");
                conexion.ChangeDatabase("master");
                using (var comando = CrearComando(conexion,
                    "IF DB_ID(@Base) IS NOT NULL BEGIN " +
                    "DECLARE @sql nvarchar(400) = N'ALTER DATABASE ' + QUOTENAME(@Base) + N' SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE ' + QUOTENAME(@Base) + N';'; " +
                    "EXEC sys.sp_executesql @sql; END"))
                {
                    comando.CommandTimeout = Espera;
                    AgregarParametro(comando, "@Base", baseDatos);
                    comando.ExecuteNonQuery();
                }
            }
            SqlConnection.ClearAllPools();
        }

        private static void ExigirNombre(string baseDatos)
        {
            if (baseDatos == null || !NombreValido.IsMatch(baseDatos))
                throw new ArgumentException("Nombre de base no válido.");
        }
    }
}
