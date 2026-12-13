using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Datos;

namespace Negocio
{
    public sealed class ResultadoResguardo
    {
        public string Archivo { get; set; }
        public long Tablas { get; set; }
        public long Filas { get; set; }
        public IReadOnlyList<string> Borrados { get; set; }
    }

    public sealed class ResultadoVerificacion
    {
        public string Archivo { get; set; }
        public long Tablas { get; set; }
        public long Filas { get; set; }
        public IReadOnlyList<string> Diferencias { get; set; }
        public bool Correcta => Diferencias.Count == 0;
    }

    // T-219 — Resguardo y restauración (anexo de Trabajo de Diploma; política en docs/RESGUARDO-Y-RESTAURACION.md).
    // Solo el Administrador. Cada resguardo es un BACKUP completo con CHECKSUM y, al lado, un archivo
    // «.filas.txt» con las filas de cada tabla en ese momento. Verificar restaura el archivo en una base
    // aparte, compara tabla por tabla con ese registro y la borra: nunca toca la base en uso.
    public sealed class GestorResguardo
    {
        private static readonly GestorResguardo Instancia = new GestorResguardo();
        public static GestorResguardo Instance { get { return Instancia; } }
        private GestorResguardo() { }

        public const string ExtensionFilas = ".filas.txt";
        public const string MensajeArchivoDanado = "El archivo de resguardo está dañado o incompleto: no sirve para restaurar.";

        public ResultadoResguardo Respaldar(string carpeta, int retener)
        {
            GestorSesion.Instance.RequerirAdministrador();
            if (retener < 1) throw new ArgumentException("Hay que conservar al menos un resguardo.");
            if (string.IsNullOrWhiteSpace(carpeta) || !Directory.Exists(carpeta))
                throw new ReglaNegocioException("RES-01", "La carpeta de resguardos no existe. Preparala con tools\\Resguardo.ps1 -Accion Preparar.");
            string nombre = RepositorioResguardo.Instance.NombreBase();
            string archivo = Path.Combine(Path.GetFullPath(carpeta), nombre + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff", CultureInfo.InvariantCulture) + ".bak");
            try
            {
                var filas = RepositorioResguardo.Instance.ContarFilas();
                RepositorioResguardo.Instance.Respaldar(archivo, "EventAura " + nombre);
                RepositorioResguardo.Instance.Verificar(archivo);
                EscribirFilas(archivo + ExtensionFilas, filas);
                var borrados = AplicarRetencion(carpeta, nombre, retener);
                GestorAuditoria.Instance.RegistrarCambio("Resguardo de la base", "Base", null, null,
                    Path.GetFileName(archivo) + " · " + filas.Count + " tablas · " + filas.Values.Sum() + " filas");
                return new ResultadoResguardo { Archivo = archivo, Tablas = filas.Count, Filas = filas.Values.Sum(), Borrados = borrados };
            }
            catch (Exception ex) when (!(ex is ReglaNegocioException))
            {
                GestorAuditoria.Instance.Registrar("Resguardo de la base", "Base", null, "Falló: " + GestorAuditoria.ErrorLegible(ex.GetType().Name));
                throw;
            }
        }

        public ResultadoVerificacion VerificarRestauracion(string archivo)
        {
            GestorSesion.Instance.RequerirAdministrador();
            if (string.IsNullOrWhiteSpace(archivo) || !File.Exists(archivo) || !File.Exists(archivo + ExtensionFilas))
                throw new ReglaNegocioException("RES-02", "No se encontró el resguardo o su registro de filas.");
            var esperadas = LeerFilas(archivo + ExtensionFilas);
            string copia = RepositorioResguardo.Instance.NombreBase() + "_Verificacion";
            try
            {
                try
                {
                    RepositorioResguardo.Instance.Verificar(archivo);
                    RepositorioResguardo.Instance.EliminarBase(copia);
                    RepositorioResguardo.Instance.RestaurarComoCopia(archivo, copia);
                }
                catch (Microsoft.Data.SqlClient.SqlException)
                {
                    GestorAuditoria.Instance.Registrar("Verificación de resguardo", "Base", null, "Falló: archivo dañado");
                    throw new ReglaNegocioException("RES-03", MensajeArchivoDanado);
                }
                var restauradas = RepositorioResguardo.Instance.ContarFilas(copia);
                var diferencias = esperadas.Keys.Union(restauradas.Keys, StringComparer.OrdinalIgnoreCase)
                    .OrderBy(t => t, StringComparer.OrdinalIgnoreCase)
                    .Where(t => !esperadas.TryGetValue(t, out long a) || !restauradas.TryGetValue(t, out long b) || a != b)
                    .Select(t => t + ": " + Valor(esperadas, t) + " en el resguardo, " + Valor(restauradas, t) + " restauradas")
                    .ToList();
                var resultado = new ResultadoVerificacion
                {
                    Archivo = archivo, Tablas = restauradas.Count, Filas = restauradas.Values.Sum(), Diferencias = diferencias
                };
                GestorAuditoria.Instance.RegistrarCambio("Verificación de resguardo", "Base", null, null,
                    Path.GetFileName(archivo) + " · " + resultado.Tablas + " tablas · " + resultado.Filas + " filas",
                    resultado.Correcta ? "Correcto" : "Con diferencias: " + diferencias.Count);
                return resultado;
            }
            finally { RepositorioResguardo.Instance.EliminarBase(copia); }
        }

        // Retención: quedan los «retener» resguardos más nuevos de esta base; los demás se borran con su registro.
        private static List<string> AplicarRetencion(string carpeta, string nombre, int retener)
        {
            var sobrantes = new DirectoryInfo(carpeta).GetFiles(nombre + "_*.bak")
                .Where(f => f.Name.Length == nombre.Length + 24)   // nombre_aaaaMMdd_HHmmss_fff.bak, no otra base con prefijo igual
                .OrderByDescending(f => f.Name, StringComparer.Ordinal).Skip(retener).ToList();
            var borrados = new List<string>();
            foreach (var f in sobrantes)
            {
                f.Delete();
                string filas = f.FullName + ExtensionFilas;
                if (File.Exists(filas)) File.Delete(filas);
                borrados.Add(f.Name);
            }
            return borrados;
        }

        private static string Valor(Dictionary<string, long> d, string t) => d.TryGetValue(t, out long v) ? v.ToString(CultureInfo.InvariantCulture) : "sin tabla";

        internal static void EscribirFilas(string ruta, Dictionary<string, long> filas)
        {
            var texto = new StringBuilder();
            foreach (var par in filas.OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase))
                texto.Append(par.Key).Append('\t').Append(par.Value.ToString(CultureInfo.InvariantCulture)).Append("\r\n");
            File.WriteAllText(ruta, texto.ToString(), new UTF8Encoding(false));
        }

        internal static Dictionary<string, long> LeerFilas(string ruta)
        {
            var filas = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
            foreach (string linea in File.ReadAllLines(ruta).Where(l => l.Contains('\t')))
            {
                string[] partes = linea.Split('\t');
                filas[partes[0]] = long.Parse(partes[1], CultureInfo.InvariantCulture);
            }
            return filas;
        }
    }
}
