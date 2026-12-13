using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static Entidades.Evento;
namespace Negocio
{
    public partial class GestorEventos //Singleton
    {
        // Estados de un evento (docs/03-esquema-datos.md, CK_Eventos_Estado).
        public const string EstadoBorrador = "Borrador";
        public const string EstadoEnRevision = "EnRevision";
        public const string EstadoPublicado = "Publicado";
        public const string EstadoSuspendido = "Suspendido";

        // Valores admitidos en Eventos.Categoria (docs/03-esquema-datos.md). RF-03 filtra por ellos.
        public string DescripcionPublica(int idEvento) => RepositorioEventos.Instance.DescripcionPublica(idEvento);

        public IReadOnlyList<Evento> Relacionados(Evento evento, string ciudad) =>
            RepositorioEventos.Instance.Relacionados(evento.Id, evento.Categoria, ciudad, DateTime.Now);

        public static readonly IReadOnlyList<string> Categorias =
            Array.AsReadOnly(new[] { "Concierto", "Deportivo", "Teatro", "Cultural",
                "Stand-up", "Festival", "Infantil", "Danza", "Gastronomía" });

        private static GestorEventos _instance;

        public static GestorEventos Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GestorEventos();
                }
                return _instance;
            }
        }

        private GestorEventos() { }
    }
    public partial class GestorEventos //Lista
    {
        public string SectorA { get; set; }
        public string SectorB { get; set; }
        public string SectorC { get; set; }
        public string PrecioA { get; set; }
        public string PrecioB { get; set; }
        public string PrecioC { get; set; }
        public int TotalEntradas { get; set; }
    }
    public partial class GestorEventos //Metodos
    {
        // Guarda el evento sin sectores, en Borrador. Agregar sectores no lo publica: el organizador
        // debe elegir Publicar; si es su primer evento aprobado, queda EnRevision (RN-54).
        // Devuelve el Id generado.
        public int Crear(Evento e)
        {
            GestorSesion.Instance.RequerirOrganizador();
            ValidarEvento(e);
            ValidarFechaFutura(e.Fecha);
            RequerirLocalPropio(e.IdLocal);
            e.Sectores = new List<Sector>();
            e.Estado = EstadoBorrador;
            int id = RepositorioEventos.Instance.Insertar(e);
            GestorAuditoria.Instance.RegistrarCambio("Gestión de eventos: crear", "Evento", id, null, "Estado: " + EstadoLegible(EstadoBorrador) + " · «" + e.Nombre + "»");
            return id;
        }

        // RN-06: el evento se publica junto con sus sectores, y al menos uno debe tener capacidad.
        // Devuelve el Id generado.
        public int Publicar(Evento e)
        {
            GestorSesion.Instance.RequerirOrganizador();
            if (e == null)
            {
                throw new ArgumentNullException(nameof(e));
            }
            ValidarFechaFutura(e.Fecha);
            if (e.Id > 0) { Publicar(e.Id); return e.Id; }
            throw new ReglaNegocioException("RN-06", "Guardá el evento como borrador, agregale sectores y después elegí Publicar.");
        }

        // RN-06/RN-54: publicar es una acción explícita. La primera publicación de un
        // organizador nuevo queda en revisión; luego de una aprobación, las siguientes son directas.
        public void Publicar(int idEvento)
        {
            GestorSesion.Instance.RequerirOrganizador();
            RequerirEventoPropio(idEvento);
            Evento evento = RepositorioEventos.Instance.ObtenerPorId(idEvento);
            if (evento == null || evento.Estado != EstadoBorrador)
                throw new ReglaNegocioException("RN-06", "Solo podés publicar un evento que esté en borrador.");
            ValidarFechaFutura(evento.Fecha);
            List<Sector> sectores = RepositorioSectores.Instance.ObtenerPorEvento(idEvento);
            if (!sectores.Any(s => s != null && s.Capacidad > 0))
                throw new ReglaNegocioException("RN-06", "No se puede publicar el evento: necesita al menos un sector con capacidad mayor que cero.");
            VerificarCapacidadLocal(evento.IdLocal, 0, sectores.Sum(s => (long)s.Capacidad));
            string nuevoEstado = RepositorioEventos.Instance.OrganizadorYaTuvoEventoAprobado(GestorSesion.Instance.UsuarioActual.Id)
                ? EstadoPublicado : EstadoEnRevision;
            if (!RepositorioEventos.Instance.ActualizarEstadoSiEs(idEvento, EstadoBorrador, nuevoEstado))
                throw new ReglaNegocioException("RN-06", "El evento cambió mientras intentabas publicarlo. Actualizá la pantalla y volvé a intentarlo.");
            GestorAuditoria.Instance.RegistrarCambio("Gestión de eventos: " + (nuevoEstado == EstadoEnRevision ? "enviar a revisión" : "publicar"), "Evento", idEvento,
                "Estado: " + EstadoLegible(EstadoBorrador), "Estado: " + EstadoLegible(nuevoEstado));
        }

        public List<Evento> PendientesDeRevision()
        {
            GestorSesion.Instance.RequerirAdministrador();
            return RepositorioEventos.Instance.ObtenerPorEstado(EstadoEnRevision);
        }

        public void AprobarPrimerEvento(int idEvento)
        {
            GestorSesion.Instance.RequerirAdministrador();
            Evento evento = RepositorioEventos.Instance.ObtenerPorId(idEvento);
            if (evento == null || evento.Estado != EstadoEnRevision)
                throw new ReglaNegocioException("RN-54", "El evento ya no está pendiente de revisión.");
            if (!RepositorioEventos.Instance.AprobarPrimerEvento(idEvento))
                throw new ReglaNegocioException("RN-54", "El evento cambió mientras se revisaba. Actualizá la lista.");
            GestorAuditoria.Instance.RegistrarCambio("Gestión de eventos: aprobar primer evento", "Evento", idEvento,
                "Estado: " + EstadoLegible(EstadoEnRevision), "Estado: " + EstadoLegible(EstadoPublicado));
        }

        public void RechazarPrimerEvento(int idEvento, string motivo)
        {
            GestorSesion.Instance.RequerirAdministrador();
            if (string.IsNullOrWhiteSpace(motivo))
                throw new ReglaNegocioException("RN-54", "Escribí el motivo del rechazo.");
            motivo = motivo.Trim();
            if (motivo.Length > 500)
                throw new ReglaNegocioException("RN-54", "El motivo no puede superar los 500 caracteres.");
            Evento evento = RepositorioEventos.Instance.ObtenerPorId(idEvento);
            if (evento == null || evento.Estado != EstadoEnRevision)
                throw new ReglaNegocioException("RN-54", "El evento ya no está pendiente de revisión.");
            if (!RepositorioEventos.Instance.RechazarPrimerEvento(idEvento, motivo))
                throw new ReglaNegocioException("RN-54", "El evento cambió mientras se revisaba. Actualizá la lista.");
            GestorAuditoria.Instance.RegistrarCambio("Gestión de eventos: rechazar primer evento", "Evento", idEvento,
                "Estado: " + EstadoLegible(EstadoEnRevision), "Estado: " + EstadoLegible(EstadoBorrador) + " · Motivo: " + motivo, motivo);
        }

        // RN-11: un evento con entradas vendidas no se borra. Lanza la excepción sin tocar nada;
        // el formulario ofrece Suspender en su lugar.
        public void Eliminar(int idEvento)
        {
            GestorSesion.Instance.RequerirOrganizador();
            RequerirEventoPropio(idEvento);
            if (RepositorioEventos.Instance.ContarEntradas(idEvento) > 0)
            {
                throw new ReglaNegocioException("RN-11",
                    "El evento tiene entradas vendidas: no se puede eliminar, solo suspender.");
            }
            Evento eliminado = RepositorioEventos.Instance.ObtenerPorId(idEvento);
            if (!RepositorioEventos.Instance.Eliminar(idEvento))
            {
                throw new InvalidOperationException("No se encontró ningún evento con ese ID.");
            }
            GestorAuditoria.Instance.RegistrarCambio("Gestión de eventos: eliminar", "Evento", idEvento,
                eliminado == null ? null : "«" + eliminado.Nombre + "» · Estado: " + EstadoLegible(eliminado.Estado), "Eliminado");
        }

        // RN-11: alternativa a Eliminar. Vale tenga o no entradas vendidas.
        public void Suspender(int idEvento)
        {
            GestorSesion.Instance.RequerirOrganizador();
            RequerirEventoPropio(idEvento);
            string estadoAnterior = RepositorioEventos.Instance.ObtenerPorId(idEvento)?.Estado;
            if (!RepositorioEventos.Instance.ActualizarEstado(idEvento, EstadoSuspendido))
            {
                throw new InvalidOperationException("No se encontró ningún evento con ese ID.");
            }
            GestorAuditoria.Instance.RegistrarCambio("Gestión de eventos: suspender", "Evento", idEvento,
                "Estado: " + EstadoLegible(estadoAnterior), "Estado: " + EstadoLegible(EstadoSuspendido));
        }

        // RN-10: todos los sectores vendieron su capacidad. Ahí se habilita la lista de espera.
        public bool EstaAgotado(int idEvento)
        {
            Evento evento = RepositorioEventos.Instance.ObtenerPorId(idEvento);
            if (evento == null) return false;
            if (GestorSesion.Instance.HaySesion &&
                GestorSesion.Instance.UsuarioActual.TipoUsuario == "Organizador")
                RequerirEventoPropio(idEvento);
            else if ((!GestorSesion.Instance.HaySesion ||
                GestorSesion.Instance.UsuarioActual.TipoUsuario == "Cliente") &&
                evento.Estado != EstadoPublicado) return false;
            return RepositorioEventos.Instance.EstaAgotado(idEvento);
        }

        // RN-39: fija o saca (null) la preventa de un evento ya creado.
        public void CambiarPreventa(int idEvento, DateTime? finPreventa)
        {
            GestorSesion.Instance.RequerirOrganizador();
            RequerirEventoPropio(idEvento);
            Evento evento = RepositorioEventos.Instance.ObtenerPorId(idEvento);
            if (evento == null)
            {
                throw new InvalidOperationException("No se encontró ningún evento con ese ID.");
            }
            DateTime? preventaAnterior = evento.FinPreventa;
            evento.FinPreventa = finPreventa;
            ValidarPreventa(evento);
            RepositorioEventos.Instance.ActualizarPreventa(idEvento, finPreventa);
            GestorAuditoria.Instance.RegistrarCambio("Gestión de eventos: preventa", "Evento", idEvento,
                PreventaLegible(preventaAnterior), PreventaLegible(finPreventa));
        }

        public void CambiarCategoria(int idEvento, string categoria)
        {
            GestorSesion.Instance.RequerirOrganizador();
            RequerirEventoPropio(idEvento);
            ValidarCategoria(categoria);
            string categoriaAnterior = RepositorioEventos.Instance.ObtenerPorId(idEvento)?.Categoria;
            if (!RepositorioEventos.Instance.ActualizarCategoria(idEvento, categoria))
                throw new InvalidOperationException("No se encontró el evento para guardar su categoría.");
            GestorAuditoria.Instance.RegistrarCambio("Gestión de eventos: categoría", "Evento", idEvento,
                "Categoría: " + (string.IsNullOrWhiteSpace(categoriaAnterior) ? "sin categoría" : categoriaAnterior), "Categoría: " + categoria);
        }

        public void CambiarImagenPortada(int idEvento, byte[] imagen)
        {
            GestorSesion.Instance.RequerirOrganizador();
            RequerirEventoPropio(idEvento);
            if (imagen != null && imagen.Length > 512 * 1024)
                throw new ArgumentException("La portada preparada supera el límite de 512 KB.");
            if (!RepositorioEventos.Instance.ActualizarImagenPortada(idEvento, imagen))
                throw new InvalidOperationException("No se encontró el evento para guardar su portada.");
            GestorAuditoria.Instance.RegistrarCambio("Gestión de eventos: portada", "Evento", idEvento, null, imagen == null ? "Sin portada" : "Portada nueva");
        }

        // RN-07
        public long CapacidadTotal(int idEvento)
        {
            return Sectores(idEvento).Sum(s => (long)s.Capacidad);
        }

        // RN-09: solo eventos Publicado con fecha posterior a la actual. Borrador y Suspendido
        // no son visibles para el cliente.
        public List<Evento> Vigentes()
        {
            return RepositorioEventos.Instance.ObtenerPorEstadoPosterioresA(EstadoPublicado, DateTime.Now);
        }

        public List<(Sector Sector, int Disponible)> DisponibilidadCatalogo(IEnumerable<int> eventos)
            => RepositorioSectores.Instance.DisponibilidadParaEventos(eventos);

        public HashSet<int> PublicacionesRecientes()
            => RepositorioEventos.Instance.PublicadosDesde(DateTime.UtcNow.AddDays(-14));

        // RF-03 + RN-09: solo eventos Publicado con fecha futura. Los filtros nulos o vacíos
        // no filtran. El texto se busca en el nombre del evento y en el nombre y la dirección del local.
        public List<Evento> Buscar(string texto, string categoria, DateTime? desde)
        {
            texto = string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
            categoria = string.IsNullOrWhiteSpace(categoria) ? null : categoria;
            return RepositorioEventos.Instance.Buscar(EstadoPublicado, DateTime.Now, texto, categoria, desde);
        }

        // Devuelve null si no existe.
        public Evento ObtenerPorId(int idEvento)
        {
            Evento evento = RepositorioEventos.Instance.ObtenerPorId(idEvento);
            if (evento == null) return null;
            if (GestorSesion.Instance.HaySesion && GestorSesion.Instance.UsuarioActual.TipoUsuario == "Organizador")
                RequerirEventoPropio(idEvento);
            else if ((!GestorSesion.Instance.HaySesion ||
                GestorSesion.Instance.UsuarioActual.TipoUsuario == "Cliente") &&
                evento.Estado != EstadoPublicado) return null;
            return evento;
        }

        public int EntradasVendidas(int idEvento)
        {
            GestorSesion.Instance.RequerirOrganizador();
            RequerirEventoPropio(idEvento);
            return RepositorioEntradas.Instance.VendidasDeEvento(idEvento);
        }

        public List<Evento> PorLocal(int idLocal)
        {
            Local local = RepositorioLocales.Instance.ObtenerPorId(idLocal);
            if (local == null) return new List<Evento>();
            GestorSesion.Instance.RequerirOrganizadorDeLocal(local.IdPropietario);
            return RepositorioEventos.Instance.ObtenerPorLocal(idLocal);
        }

        public List<Sector> Sectores(int idEvento)
        {
            Evento evento = RepositorioEventos.Instance.ObtenerPorId(idEvento);
            if (evento == null) return new List<Sector>();
            if (GestorSesion.Instance.HaySesion && GestorSesion.Instance.UsuarioActual.TipoUsuario == "Organizador")
                RequerirEventoPropio(idEvento);
            else if ((!GestorSesion.Instance.HaySesion ||
                GestorSesion.Instance.UsuarioActual.TipoUsuario == "Cliente") &&
                evento.Estado != EstadoPublicado) return new List<Sector>();
            return RepositorioSectores.Instance.ObtenerPorEvento(idEvento);
        }

        public void AgregarSector(int idEvento, Sector s)
        {
            GestorSesion.Instance.RequerirOrganizador();
            if (s == null)
            {
                throw new ArgumentNullException(nameof(s));
            }
            ValidarSector(s);
            Evento evento = RepositorioEventos.Instance.ObtenerPorId(idEvento);
            if (evento == null)
            {
                throw new InvalidOperationException("No se encontró ningún evento con ese ID.");
            }
            RequerirEventoPropio(idEvento);
            List<Sector> actuales = Sectores(idEvento);
            VerificarCapacidadLocal(evento.IdLocal, actuales.Sum(x => (long)x.Capacidad), s.Capacidad);

            s.IdEvento = idEvento;
            // Cargar un sector nunca publica: la transición es explícita por RN-06.
            s.Id = RepositorioSectores.Instance.Insertar(s);
            GestorAuditoria.Instance.RegistrarCambio("Gestión de eventos: sector", "Evento", idEvento, null, SectorLegible(s));
        }

        public void EliminarSector(int idSector)
        {
            GestorSesion.Instance.RequerirOrganizador();
            Sector sector = RepositorioSectores.Instance.ObtenerPorId(idSector);
            if (sector == null)
            {
                throw new InvalidOperationException("No se encontró ningún sector con ese ID.");
            }
            RequerirEventoPropio(sector.IdEvento);
            if (RepositorioSectores.Instance.ContarEntradas(idSector) > 0)
            {
                throw new InvalidOperationException(
                    "El sector tiene entradas vendidas: no se puede eliminar.");
            }

            // RN-06 es un invariante: un evento publicado no puede quedarse sin sector con capacidad.
            Evento evento = RepositorioEventos.Instance.ObtenerPorId(sector.IdEvento);
            bool quedaOtroConCapacidad = Sectores(sector.IdEvento)
                .Any(s => s.Id != idSector && s.Capacidad > 0);
            if (evento != null && evento.Estado == EstadoPublicado
                && sector.Capacidad > 0 && !quedaOtroConCapacidad)
            {
                throw new ReglaNegocioException("RN-06",
                    "No se puede eliminar el sector: es el último con capacidad mayor que cero de un evento publicado.");
            }

            if (!RepositorioSectores.Instance.Eliminar(idSector))
            {
                throw new InvalidOperationException("No se encontró ningún sector con ese ID.");
            }
            GestorAuditoria.Instance.RegistrarCambio("Gestión de eventos: eliminar sector", "Evento", sector.IdEvento, SectorLegible(sector), "Eliminado");
        }

        // T-218: valores de Auditoría en castellano, como los ve el organizador.
        internal static string EstadoLegible(string estado)
        {
            if (estado == EstadoEnRevision) return "En revisión";
            return string.IsNullOrWhiteSpace(estado) ? "desconocido" : estado;
        }

        private static string PreventaLegible(DateTime? fin) =>
            fin == null ? "Sin preventa" : "Preventa hasta " + fin.Value.ToString("dd/MM/yyyy HH:mm", System.Globalization.CultureInfo.GetCultureInfo("es-AR"));

        private static string SectorLegible(Sector s) =>
            "Sector " + s.Nombre + " · capacidad " + s.Capacidad.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("es-AR")) +
            " · $ " + s.Precio.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("es-AR"));

        // RN-38: la suma de capacidades de los sectores no supera la capacidad del local.
        // Si en el futuro se modifica la capacidad de un sector, pasar como ocupada la suma sin ese sector.
        private static void VerificarCapacidadLocal(int idLocal, long capacidadOcupada, long capacidadNueva)
        {
            Local local = RepositorioLocales.Instance.ObtenerPorId(idLocal);
            if (local == null)
            {
                throw new InvalidOperationException("No se encontró el local del evento.");
            }
            if (capacidadOcupada + capacidadNueva > local.Capacidad)
            {
                long disponible = Math.Max(0L, local.Capacidad - capacidadOcupada);
                throw new ReglaNegocioException("RN-38",
                    $"La capacidad del local es {local.Capacidad}; ya asignaste {capacidadOcupada}; quedan {disponible}.");
            }
        }

        private static void RequerirLocalPropio(int idLocal)
        {
            Local local = RepositorioLocales.Instance.ObtenerPorId(idLocal);
            if (local == null)
                throw new InvalidOperationException("No se encontró el local del evento.");
            GestorSesion.Instance.RequerirOrganizadorDeLocal(local.IdPropietario);
        }

        private static void RequerirEventoPropio(int idEvento)
        {
            Evento evento = RepositorioEventos.Instance.ObtenerPorId(idEvento);
            if (evento == null)
                throw new InvalidOperationException("No se encontró ningún evento con ese ID.");
            RequerirLocalPropio(evento.IdLocal);
        }

        private static void ValidarEvento(Evento e)
        {
            if (e == null)
            {
                throw new ArgumentNullException(nameof(e));
            }
            if (string.IsNullOrWhiteSpace(e.Nombre))
            {
                throw new ArgumentException("El evento debe tener nombre.");
            }
            ValidarCategoria(e.Categoria);
            ValidarPreventa(e);
        }

        private static void ValidarCategoria(string categoria)
        {
            if (!Categorias.Contains(categoria))
            {
                throw new ArgumentException(
                    "El evento debe tener categoría: " + string.Join(", ", Categorias) + ".");
            }
        }

        // RN-39: una preventa que termina después del evento dejaría la venta entera solo para
        // suscriptores.
        private static void ValidarPreventa(Evento e)
        {
            if (e.FinPreventa.HasValue && e.FinPreventa.Value >= e.Fecha)
            {
                throw new ArgumentException("La preventa tiene que terminar antes de la fecha del evento.");
            }
        }

        private static void ValidarFechaFutura(DateTime fecha)
        {
            if (fecha <= DateTime.Now)
                // Claude Code: asignar el identificador RN definitivo a esta regla antes de congelar.
                throw new ReglaNegocioException("RN-09", "La fecha del evento debe ser futura.");
        }

        private static void ValidarSector(Sector s)
        {
            if (s == null || string.IsNullOrWhiteSpace(s.Nombre))
            {
                throw new ArgumentException("El sector debe tener nombre.");
            }
            if (s.Capacidad < 0 || s.Precio < 0)
            {
                throw new ArgumentException("La capacidad y el precio del sector no pueden ser negativos.");
            }
            if (s.Capacidad > GestorLocales.CapacidadMaxima)
                throw new ReglaNegocioException("RN-38", GestorLocales.MensajeCapacidadMaxima);
        }

    }

}
    
