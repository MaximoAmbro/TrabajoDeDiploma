using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using Entidades;
using Negocio;
namespace Visual
{
    public partial class frmEventosCliente : FormularioEventAura
    {
        public int IDUsuario;
        public string NombreUsuario;
        private List<Evento> eventosMostrados = new List<Evento>();
        private bool vistaTabla;
        private int revisionCatalogo;
        private Dictionary<Control, Point> posicionesBusqueda;
        private int altoBusqueda;
        private readonly Dictionary<int, Local> locales = new Dictionary<int, Local>();
        private bool fichaAbierta;
        internal string TituloActual => fichaAbierta ? "Ficha del evento" : "Eventos disponibles";
        private readonly Web.PanelWeb catalogoWeb = new Web.PanelWeb { Name = "catalogoWeb", EnfocarAlPreparar = false, Visible = false };
        private readonly Label avisoWeb = new Label { Name = "avisoCatalogoWeb", Dock = DockStyle.Top, Visible = false };
        private bool distribuyendoTarjetas;
        public frmEventosCliente()
        {
            InitializeComponent();
            tarjetas.BackColor = BackColor;
            PrepararFiltros();
            tarjetas.ClientSizeChanged += (s, e) => DistribuirCatalogo();
            btnVista.Click += (s, e) => MostrarVista(!vistaTabla);
            avisoWeb.Text = "Vista web no disponible. Podés seguir usando las tarjetas y la tabla.";
            avisoWeb.ForeColor = Tema.TextoSecundario;
            avisoWeb.Height = Tema.AltoCampo;
            pnlExplorar.Controls.Add(catalogoWeb);
            pnlExplorar.Controls.Add(avisoWeb);
            catalogoWeb.VistaLista += ActualizarVistaWeb;
            catalogoWeb.VistaNoDisponible += () =>
            {
                avisoWeb.Tag = true;
                ActualizarVistaWeb();
            };
            catalogoWeb.Escape += () =>
            {
                Message mensaje = default(Message);
                ProcessCmdKey(ref mensaje, Keys.Escape);
            };
            catalogoWeb.Mensaje += RecibirMensajeCatalogo;
            Shown += (s, e) => catalogoWeb.Cargar("catalogo.html");
        }
        private sealed class MensajeCatalogo
        {
            public string tipo { get; set; }
            public int id { get; set; }
            public int revision { get; set; }
            public int[] ids { get; set; }
        }

        private void RecibirMensajeCatalogo(string texto)
        {
            if (!catalogoWeb.Visible || fichaAbierta) return;
            var mensaje = new JavaScriptSerializer().Deserialize<MensajeCatalogo>(texto);
            if (mensaje?.tipo == "evento")
            {
                var evento = eventosMostrados.FirstOrDefault(item => item.Id == mensaje.id);
                if (evento != null) ElegirEvento(evento);
            }
            if (mensaje?.tipo == "limpiar")
            {
                btnLimpiar_Click(this, EventArgs.Empty);
                return;
            }
            if (mensaje?.tipo == "filtros" && mensaje.revision == revisionCatalogo &&
                mensaje.ids != null && mensaje.ids.Length <= eventosMostrados.Count)
            {
                var eventosPorId = eventosMostrados.ToDictionary(item => item.Id);
                MostrarFilas(mensaje.ids.Distinct().Where(eventosPorId.ContainsKey).Select(id => eventosPorId[id]));
                return;
            }
            if (mensaje?.tipo == "portadas" && mensaje.revision == revisionCatalogo &&
                mensaje.ids != null && mensaje.ids.Length <= 18)
            {
                var ids = new HashSet<int>(mensaje.ids);
                var portadas = eventosMostrados.Where(e => ids.Contains(e.Id) && e.ImagenPortada?.Length > 0)
                    .Select(e => new { id = e.Id, datos = Convert.ToBase64String(e.ImagenPortada) }).ToArray();
                catalogoWeb.Actualizar(new { revision = revisionCatalogo, portadas });
            }
        }

        private void PrepararFiltros()
        {
            var marco = new Panel { Name = "marcoBusqueda", Bounds = txtBuscar.Bounds, BackColor = Tema.Superficie };
            pnlBusqueda.Controls.Add(marco);
            marco.Controls.Add(txtBuscar);
            txtBuscar.BorderStyle = BorderStyle.None;
            txtBuscar.Font = Tema.Cuerpo;
            marco.Click += (s, e) => txtBuscar.Focus();
            void Distribuir()
            {
                Tema.EstiloSelector(marco);
                Tema.EstiloSelector(cmbCategoria);
                Tema.EstiloSelector(dtpDesde);
                int margen = Disposicion.Pixeles(this, Tema.Espacio.S);
                txtBuscar.SetBounds(margen, Math.Max(0, (marco.Height - txtBuscar.Height) / 2),
                    Math.Max(1, marco.Width - 2 * margen), txtBuscar.Height);
            }
            Load += (s, e) => Distribuir();
        }

        protected override void OnShown(EventArgs e)
        {
            if (!TopLevel)
            {
                label2.Visible = false;
                int espacioTitulo = Disposicion.Pixeles(this, 36);
                foreach (Control filtro in pnlBusqueda.Controls)
                    if (filtro != label2) filtro.Top -= espacioTitulo;
                pnlBusqueda.Height -= espacioTitulo;
            }
            posicionesBusqueda = pnlBusqueda.Controls.Cast<Control>().ToDictionary(c => c, c => c.Location);
            altoBusqueda = pnlBusqueda.Height;
            base.OnShown(e);
            if (TopLevel) Disposicion.AjustarAreaVisible(this);
        }
        private const string TodasLasCategorias = "Todas";

        private void frmEventosCliente_Load(object sender, EventArgs e)
        {
            dgveventos.ReadOnly = true;
            dgveventos.AllowUserToAddRows = false;
            dgveventos.AllowUserToDeleteRows = false;
            dgveventos.RowHeadersVisible = false;
            dgveventos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgveventos.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgveventos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            cmbCategoria.Items.Add(TodasLasCategorias);
            cmbCategoria.Items.AddRange(GestorEventos.Categorias.ToArray<object>());
            cmbCategoria.SelectedIndex = 0;
            PonerTextoGuia(txtBuscar, "Evento o dirección del local");
            CargarEventos(null, null, null);
            txtBuscar.Select();
        }

        // RF-03. Buscar aplica siempre RN-09: solo eventos Publicado con fecha futura.
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string categoria = cmbCategoria.Visible && cmbCategoria.SelectedIndex > 0 ? cmbCategoria.SelectedItem.ToString() : null;
            DateTime? desde = dtpDesde.Visible && dtpDesde.Checked ? dtpDesde.Value.Date : (DateTime?)null;
            CargarEventos(txtBuscar.Text, categoria, desde);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            cmbCategoria.SelectedIndex = 0;
            dtpDesde.Checked = false;
            CargarEventos(null, null, null, reiniciarFiltros: true);
        }

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // sin el "ding" del TextBox de una línea
                btnBuscar.PerformClick();
            }
        }

        private void MostrarVista(bool tabla)
        {
            vistaTabla = tabla;
            tarjetas.Visible = !tabla;
            dgveventos.Visible = tabla;
            ActualizarAccionesCatalogo();
            btnVista.Text = tabla ? "Ver tarjetas" : "Ver como tabla";
            ActualizarVistaWeb();
        }

        private void ActualizarAccionesCatalogo()
        {
            bool hayFilas = dgveventos.Rows.Count > 0;
            btnComprar.Visible = vistaTabla && hayFilas;
            btnVista.Visible = btnVista.Enabled = hayFilas || vistaTabla;
        }

        private void ActualizarVistaWeb()
        {
            Text = TituloActual;
            NavegacionCliente.ActualizarTitulo(this);
            label2.Text = "Eventos disponibles";
            label2.Visible = !NavegacionCliente.Activa;
            bool mostrarTarjetas = !vistaTabla && !fichaAbierta;
            bool vistaWebDisponible = catalogoWeb.Preparado && avisoWeb.Tag == null;
            catalogoWeb.Visible = mostrarTarjetas && vistaWebDisponible;
            tarjetas.Visible = mostrarTarjetas && !catalogoWeb.Visible;
            avisoWeb.Visible = mostrarTarjetas && avisoWeb.Tag != null;
            if (catalogoWeb.Visible) catalogoWeb.BringToFront();
            if (avisoWeb.Visible) avisoWeb.SendToBack();
            DisponerBusqueda(vistaWebDisponible);
            tarjetas.TabStop = !catalogoWeb.Visible && mostrarTarjetas;
            foreach (var tarjeta in tarjetas.Controls.OfType<Componentes.TarjetaEvento>())
            {
                tarjeta.TabStop = false;
                foreach (Button accion in tarjeta.Controls.OfType<Button>())
                    accion.TabStop = !catalogoWeb.Visible;
            }
        }

        private void DisponerBusqueda(bool compacta)
        {
            if (posicionesBusqueda == null) return;
            pnlBusqueda.SuspendLayout();
            try
            {
                if (compacta)
                {
                    indicadorPasos.Visible = btnLimpiar.Visible = cmbCategoria.Visible = dtpDesde.Visible = false;
                    Control buscar = pnlBusqueda.Controls["marcoBusqueda"];
                    int margen = Disposicion.Pixeles(this, Tema.Espacio.S);
                    int arriba = label2.Visible ? label2.Bottom + margen : margen;
                    int alto = Math.Max(buscar.Height, btnBuscar.Height);
                    buscar.Top = arriba + (alto - buscar.Height) / 2;
                    btnBuscar.Location = new Point(buscar.Right + margen, arriba + (alto - btnBuscar.Height) / 2);
                    pnlBusqueda.Height = arriba + alto + margen;
                }
                else
                {
                    foreach (var posicion in posicionesBusqueda) posicion.Key.Location = posicion.Value;
                    pnlBusqueda.Height = altoBusqueda;
                    indicadorPasos.Visible = btnLimpiar.Visible = cmbCategoria.Visible = dtpDesde.Visible = true;
                }
            }
            finally { pnlBusqueda.ResumeLayout(); }
            // Los marcos de Tema se pintan fuera del rectángulo de cada selector.
            // Ocultarlos invalida el control, pero no sus píxeles exteriores.
            pnlBusqueda.Invalidate(true);
        }

        private void DistribuirCatalogo()
        {
            if (distribuyendoTarjetas) return;
            distribuyendoTarjetas = true;
            tarjetas.SuspendLayout();
            try
            {
                CentrarEstadoSinResultados();
                Componentes.TarjetaEvento.DistribuirGrilla(tarjetas,
                    tarjetas.Width - SystemInformation.VerticalScrollBarWidth);
            }
            finally
            {
                tarjetas.ResumeLayout(true);
                distribuyendoTarjetas = false;
            }
        }

        private void CentrarEstadoSinResultados()
        {
            var estado = tarjetas.Controls["estadoSinResultados"] as Componentes.EstadoVacio;
            if (estado == null) return;
            var area = new Rectangle(tarjetas.Padding.Left, tarjetas.Padding.Top,
                Math.Max(1, tarjetas.ClientSize.Width - tarjetas.Padding.Horizontal),
                Math.Max(1, tarjetas.ClientSize.Height - tarjetas.Padding.Vertical));
            estado.AjustarA(area);
        }

        private void CargarEventos(string texto, string categoria, DateTime? desde, bool reiniciarFiltros = false)
        {
            bool preservarOpciones = !string.IsNullOrWhiteSpace(texto);
            List<Evento> eventos = GestorEventos.Instance.Buscar(texto, categoria, desde);
            var disponibilidad = GestorEventos.Instance.DisponibilidadCatalogo(eventos.Select(ev => ev.Id));
            var sectoresPorEvento = disponibilidad.ToLookup(item => item.Sector.IdEvento);
            var cupos = disponibilidad.ToDictionary(item => item.Sector.Id, item => item.Disponible);
            eventos = eventos.Select((evento, indice) => new
                {
                    Evento = evento, Indice = indice,
                    Agotado = !sectoresPorEvento[evento.Id].Any(item => item.Disponible > 0)
                })
                .OrderBy(item => item.Agotado)
                .ThenBy(item => item.Agotado ? DateTime.MaxValue : item.Evento.Fecha)
                .ThenBy(item => item.Indice)
                .Select(item => item.Evento)
                .ToList();
            eventosMostrados = eventos;
            revisionCatalogo++;
            locales.Clear();
            foreach(Control anterior in tarjetas.Controls.Cast<Control>().ToArray()) anterior.Dispose();
            tarjetas.Controls.Clear();
            if (eventos.Count == 0)
            {
                catalogoWeb.Actualizar(new { revision = revisionCatalogo, eventos = Array.Empty<object>(), categorias = GestorEventos.Categorias, reiniciarFiltros, preservarOpciones });
                var estado=new Componentes.EstadoVacio { Name = "estadoSinResultados" };
                estado.Cargar("No encontramos eventos con esos filtros. Probá con otro nombre o limpiá los filtros.", "Limpiar filtros");
                estado.Accion += () => btnLimpiar_Click(this, EventArgs.Empty);
                estado.Margin = Padding.Empty;
                tarjetas.Controls.Add(estado);
                dgveventos.DataSource = null;
                MostrarVista(false);
                CentrarEstadoSinResultados();
                dgveventos.Visible = false;
                return;
            }

            foreach (int idLocal in eventos.Select(ev => ev.IdLocal).Distinct())
                locales[idLocal] = GestorLocales.Instance.PorId(idLocal);
            MostrarFilas(eventos);
            var publicacionReciente = GestorEventos.Instance.PublicacionesRecientes();
            foreach(var ev in eventos) {
                var tarjeta=new Componentes.TarjetaEvento();
                tarjeta.Cargar(ev, locales[ev.IdLocal], sectoresPorEvento[ev.Id].Select(item => item.Sector),
                    cupos, publicacionReciente.Contains(ev.Id));
                tarjeta.VerEntradas+=ElegirEvento;
                tarjetas.Controls.Add(tarjeta);
            }
            catalogoWeb.Actualizar(new
            {
                revision = revisionCatalogo,
                categorias = GestorEventos.Categorias,
                reiniciarFiltros,
                preservarOpciones,
                eventos = tarjetas.Controls.OfType<Componentes.TarjetaEvento>().Select(tarjeta => tarjeta.ModeloWeb()).ToArray()
            });
            MostrarVista(vistaTabla);
            DistribuirCatalogo();
        }

        private void MostrarFilas(IEnumerable<Evento> eventos)
        {
            dgveventos.DataSource = eventos
                .Select(ev =>
                {
                    locales.TryGetValue(ev.IdLocal, out Local local);
                    return new
                    {
                        ID = ev.Id,
                        ev.Nombre,
                        ev.Fecha,
                        ev.Categoria,
                        Ubicacion = local?.Direccion,
                        Complejo = local?.Nombre
                    };
                })
                .ToList();
            ActualizarAccionesCatalogo();
            if (!dgveventos.Columns.Contains("ID")) return;
            dgveventos.Columns["ID"].Visible = false;
            dgveventos.Columns["Categoria"].HeaderText = "Categoría";
            dgveventos.Columns["Ubicacion"].HeaderText = "Ubicación";
            dgveventos.Columns["Nombre"].FillWeight = 160;
            dgveventos.Columns["Ubicacion"].FillWeight = 140;
            dgveventos.Columns["Complejo"].FillWeight = 140;
        }

        internal void ElegirEvento(Evento elegido)
        {
            var fila=dgveventos.Rows.Cast<DataGridViewRow>().FirstOrDefault(f=>Convert.ToInt32(f.Cells["ID"].Value)==elegido.Id);
            if (fila == null) return;
            dgveventos.CurrentCell=fila.Cells["Nombre"];
            MostrarFicha(elegido);
        }

        private void MostrarFicha(Evento elegido)
        {
            var ficha=new Componentes.FichaEvento {Name="fichaEvento",Dock=DockStyle.Fill};
            ficha.Cargar(elegido);
            fichaAbierta = true;
            ActualizarVistaWeb();
            tarjetas.Visible=false;dgveventos.Visible=false;pnlBusqueda.Visible=false;pnlAcciones.Visible=false;
            pnlExplorar.Controls.Add(ficha);ficha.BringToFront();
            ficha.Volver+=()=>{ficha.Dispose();fichaAbierta=false;pnlBusqueda.Visible=true;pnlAcciones.Visible=true;MostrarVista(vistaTabla);};
            ficha.Comprar+=(ev,sector)=>AbrirCompra(ev.Id,sector);
            ficha.Relacionado += destino =>
            {
                ficha.Dispose();
                MostrarFicha(destino);
            };
        }

        private void AbrirCompra(int idEvento,int? sector=null)
        {
            var compra=new FrmCompraCliente {IDUsuario=IDUsuario,IDEvento=idEvento,NombreUsuario=NombreUsuario,SectorInicial=sector};
            if (NavegacionCliente.Navegar(compra)) return;
            AbrirSecundaria(compra);
        }

        // Texto guía dentro del TextBox (EM_SETCUEBANNER): .NET Framework no tiene PlaceholderText.
        [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private static void PonerTextoGuia(TextBox caja, string texto)
        {
            const int EM_SETCUEBANNER = 0x1501;
            SendMessage(caja.Handle, EM_SETCUEBANNER, new IntPtr(1), texto);
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            if (vistaTabla && dgveventos.CurrentRow != null && dgveventos.Columns.Contains("ID"))
                AbrirCompra(Convert.ToInt32(dgveventos.CurrentRow.Cells["ID"].Value));
        }

        // --------------------------------------LLAMADO A OTROS FORMULARIOS--------------------------------------
        private void btnVolver_Click(object sender, EventArgs e)
        {
            if (NavegacionCliente.Inicio()) return;
            if (VolverALaVentanaOrigen()) return;
            frmMenuCliente frm = new frmMenuCliente();
            frm.IDUsuario = IDUsuario;
            frm.NombreUsuario = NombreUsuario;
            frm.Show();
            this.Hide();
        }

    }
}
