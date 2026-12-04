using System;
using System.Linq;
using System.Drawing;
using Entidades;
using Negocio;
namespace Visual.Componentes
{
    public partial class FichaEvento : SuperficieTematica
    {
        private Evento evento;
        private int? elegido;
        private string descripcion;
        private System.Collections.Generic.IReadOnlyList<Evento> relacionados = Array.Empty<Evento>();
        private readonly EtiquetaAyuda descripcionNativa = new EtiquetaAyuda { Name = "descripcionFicha", AutoSize = true };
        private readonly Web.PanelWeb vistaWeb = new Web.PanelWeb { Name = "fichaEventoWeb", Visible = false };
        public event Action Volver;
        public event Action<Evento> Relacionado;
        public event Action<Evento,int?> Comprar;
        public FichaEvento()
        {
            InitializeComponent();
            Controls.Add(vistaWeb);
            contenido.Controls.Add(descripcionNativa);
            mapa.SizeChanged += (s, e) => descripcionNativa.MaximumSize = new Size(mapa.Width, 0);
            vistaWeb.BackColor = Tema.Fondo;
            vistaWeb.VistaLista += () => MostrarVista(true);
            vistaWeb.VistaNoDisponible += () => MostrarVista(false);
            vistaWeb.Mensaje += RecibirMensajeWeb;
            vistaWeb.Escape += () => Volver?.Invoke();
            volver.Click+=(s,e)=>Volver?.Invoke();comprar.Click+=(s,e)=>Comprar?.Invoke(evento,elegido);
            mapa.SectorElegido+=id=>{elegido=id;seleccion.Text="Elegiste "+GestorEventos.Instance.Sectores(evento.Id).Single(x=>x.Id==id).Nombre+". Podés ajustar la cantidad al armar el paquete.";};
        }
        public void Cargar(Evento dato)
        {
            evento=dato;elegido=null;portada.Cargar(dato.Nombre,dato.Categoria,dato.ImagenPortada);
            var local=GestorLocales.Instance.PorId(dato.IdLocal);
            titulo.Text=dato.Nombre;
            descripcion = GestorEventos.Instance.DescripcionPublica(dato.Id);
            relacionados = GestorEventos.Instance.Relacionados(dato, TarjetaEvento.CiudadDe(local?.Direccion));
            detalle.Text=dato.Fecha.ToString("dddd d 'de' MMMM · HH:mm",System.Globalization.CultureInfo.GetCultureInfo("es-AR"))+Environment.NewLine+
                (local==null?"":local.Nombre+Environment.NewLine+local.Direccion)+Environment.NewLine+Environment.NewLine+
                (dato.FinPreventa.HasValue && dato.FinPreventa.Value>DateTime.Now?"Preventa para suscriptores hasta "+dato.FinPreventa.Value.ToString("dd/MM HH:mm"):"Venta general")+Environment.NewLine+
                "Elegí un sector en el mapa para empezar tu paquete.";
            mapa.Cargar(GestorEventos.Instance.Sectores(dato.Id),GestorPaquetes.Instance.DisponiblesDe);
            mapa.Height=mapa.AltoParaTodosLosSectores;
            ActualizarModeloWeb();
            vistaWeb.Cargar("ficha-evento.html");
            seleccion.Top=mapa.Bottom+16;
            descripcionNativa.Visible = !string.IsNullOrWhiteSpace(descripcion);
            descripcionNativa.Text = descripcion;
            descripcionNativa.Location = new Point(16, seleccion.Bottom + 16);
            descripcionNativa.MaximumSize = new Size(mapa.Width, 0);
            seleccion.Text="Mapa orientativo: los sectores más caros están cerca del escenario.";
        }

        private void MostrarVista(bool web)
        {
            vistaWeb.Visible = web;
            contenido.Visible = !web;
            acciones.Visible = !web;
            if (web) vistaWeb.BringToFront();
        }

        private void ActualizarModeloWeb()
        {
            if (evento == null) return;
            var local = GestorLocales.Instance.PorId(evento.IdLocal);
            int indice = PortadaEvento.ColorDeCategoria(evento.Categoria);
            var sectores = GestorEventos.Instance.Sectores(evento.Id).OrderByDescending(s => s.Precio).ThenBy(s => s.Id).Select(s => new
            {
                id = s.Id, nombre = s.Nombre, importe = s.Precio,
                precio = s.Precio.ToString("C0", System.Globalization.CultureInfo.GetCultureInfo("es-AR")),
                disponibles = Math.Max(0, GestorPaquetes.Instance.DisponiblesDe(s.Id)),
                seleccionado = elegido == s.Id
            }).ToArray();
            vistaWeb.Actualizar(new
            {
                vista = "fichaEvento", id = evento.Id, nombre = evento.Nombre, categoria = evento.Categoria,
                fecha = evento.Fecha.ToString("dddd d 'de' MMMM · HH:mm", System.Globalization.CultureInfo.GetCultureInfo("es-AR")),
                local = local?.Nombre ?? "", direccion = local?.Direccion ?? "", descripcion,
                venta = evento.FinPreventa.HasValue && evento.FinPreventa.Value > DateTime.Now
                    ? "Preventa para suscriptores hasta " + evento.FinPreventa.Value.ToString("dd/MM HH:mm") : "Venta general",
                imagen = evento.ImagenPortada == null ? null : Convert.ToBase64String(evento.ImagenPortada),
                portada = ColorTranslator.ToHtml(Tema.PaletaPortadas[indice]),
                portadaFinal = ColorTranslator.ToHtml(Tema.PaletaPortadas[(indice + 2) % Tema.PaletaPortadas.Length]),
                sectores, puedeComprar = sectores.Any(s => s.disponibles > 0),
                relacionados = relacionados.Select(e => new
                {
                    id = e.Id, nombre = e.Nombre, categoria = e.Categoria,
                    fecha = e.Fecha.ToString("dd/MM · HH:mm")
                })
            });
        }

        private void RecibirMensajeWeb(string texto)
        {
            var tipo = System.Text.RegularExpressions.Regex.Match(texto ?? "", "\\\"tipo\\\"\\s*:\\s*\\\"([^\\\"]*)\\\"");
            if (!tipo.Success) return;
            if (tipo.Groups[1].Value == "volver") { Volver?.Invoke(); return; }
            if (tipo.Groups[1].Value == "seleccionarSector")
            {
                var match = System.Text.RegularExpressions.Regex.Match(texto, "\\\"id\\\"\\s*:\\s*(\\d+)");
                if (match.Success && int.TryParse(match.Groups[1].Value, out int id) &&
                    GestorEventos.Instance.Sectores(evento.Id).Any(s => s.Id == id) && GestorPaquetes.Instance.DisponiblesDe(id) > 0)
                {
                    elegido = id;
                    seleccion.Text = "Elegiste " + GestorEventos.Instance.Sectores(evento.Id).Single(s => s.Id == id).Nombre + ". Podés ajustar la cantidad al armar el paquete.";
                    ActualizarModeloWeb();
                }
                return;
            }
            if (tipo.Groups[1].Value == "relacionado")
            {
                var dato = Newtonsoft.Json.Linq.JObject.Parse(texto)["id"];
                if (dato?.Type == Newtonsoft.Json.Linq.JTokenType.Integer &&
                    int.TryParse(dato.ToString(), out int id) && relacionados.Any(x => x.Id == id))
                {
                    var destino = GestorEventos.Instance.ObtenerPorId(id);
                    if (destino != null && destino.Estado == GestorEventos.EstadoPublicado && destino.Fecha > DateTime.Now)
                        Relacionado?.Invoke(destino);
                }
            }
            if (tipo.Groups[1].Value == "comprar") Comprar?.Invoke(evento, elegido);
        }
    }
}
