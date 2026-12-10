using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.Versioning;

namespace Visual.Vendedor
{
    public partial class frmAdministrarEvento : FormularioEventAura
    {
        private readonly Web.PanelWeb administrarWeb = new Web.PanelWeb { Name = "administrarEventoWeb", Dock = DockStyle.None, Visible = false };
        private readonly Label avisoWeb = new Componentes.EtiquetaAyuda
        {
            Name = "avisoAdministrarEventoWeb", Text = "Vista web no disponible. Se muestra el formulario de Windows Forms.", AutoSize = true, Visible = false
        };
        private readonly ComboBox cmbCategoriaEvento = new ComboBox
        {
            Name = "cmbCategoriaEvento", AccessibleName = "Categoría", DropDownStyle = ComboBoxStyle.DropDownList,
            Bounds = new Rectangle(24, 172, 352, 32)
        };
        private Control[] respaldo;
        private Visual.Componentes.EstadoVacio estadoSinSectores;
        private readonly Button btnPublicar = new Componentes.BotonPrimario { Name = "btnPublicarEvento", Text = "Publicar", Location = new Point(184, 444), Size = new Size(240, 40) };
        public int IDUsuario; public int IDlocal; public int IDEvento;
        public string NombreUsuario;
        public string NombreLocal;
        public string NombreEvento { get; set; }

        public frmAdministrarEvento()
        {
            InitializeComponent();
            var rotuloCategoria = new Componentes.EtiquetaRotulo { Text = "Categoría", AutoSize = true, Location = new Point(24, 152) };
            var guardarCategoria = new Componentes.BotonSecundario
            {
                Name = "btnGuardarCategoria", Text = "Guardar categoría", Bounds = new Rectangle(400, 168, 208, 36)
            };
            cmbCategoriaEvento.Items.AddRange(GestorEventos.Categorias.ToArray<object>());
            guardarCategoria.Click += (s, e) => GuardarCategoria(cmbCategoriaEvento.SelectedItem as string);
            Controls.AddRange(new Control[] { rotuloCategoria, cmbCategoriaEvento, guardarCategoria });
            dtpFinPreventa.Top = 228;
            btnGuardarPreventa.Top = 222;
            Shown += (s, e) =>
            {
                ColocarTitulo(label1);
                Tema.EstiloSelector(cmbCategoriaEvento);
                ColocarRotulo(rotuloCategoria, cmbCategoriaEvento);
                ColocarRotulo(lblPreventa, dtpFinPreventa);
                AjustarVistaWeb();
                administrarWeb.Cargar("administrar-evento.html");
            };
            Controls.Add(btnPublicar);
            btnPublicar.Click += (s, e) => PublicarEvento();
            AcceptButton = btnAgregarSector;
            estadoSinSectores = new Visual.Componentes.EstadoVacio { Name = "estadoSinSectores", Visible = false };
            estadoSinSectores.AjustarA(dgvSectores);
            estadoSinSectores.Cargar("Este evento todavía no tiene sectores. Agregá uno para ofrecer entradas.", "Agregar sector");
            estadoSinSectores.Accion += () => AbrirAltaSector();
            Controls.Add(estadoSinSectores);
            respaldo = Controls.Cast<Control>().ToArray();
            Controls.Add(administrarWeb);
            Controls.Add(avisoWeb);
            administrarWeb.VistaLista += () =>
            {
                foreach (Control control in respaldo.Where(c => !(c is Componentes.BarraSuperior) && c != label1))
                    control.Hide();
            };
            administrarWeb.VistaNoDisponible += () =>
            {
                foreach (Control control in respaldo.Where(c => !(c is Componentes.BarraSuperior)))
                    control.Show();
                CargarPreventa();
                CargarDGV();
                avisoWeb.Location = new Point(label1.Left, ClientSize.Height - avisoWeb.Height);
                avisoWeb.Show();
                avisoWeb.BringToFront();
            };
            administrarWeb.Mensaje += RecibirMensajeWeb;
            administrarWeb.Escape += () => Close();
            SizeChanged += (s, e) => AjustarVistaWeb();
        }
        private void AjustarVistaWeb()
        {
            if (!IsHandleCreated || label1 == null) return;
            int arriba = label1.Bottom;
            administrarWeb.Bounds = new Rectangle(0, arriba, ClientSize.Width, Math.Max(0, ClientSize.Height - arriba));
        }

        private void MostrarDatosWeb(Evento evento, IReadOnlyList<Sector> sectores)
        {
            if (evento == null) return;
            int color = Componentes.PortadaEvento.ColorDelNombre(evento.Nombre);
            administrarWeb.Actualizar(new
            {
                nombre = evento.Nombre,
                categoria = evento.Categoria,
                categorias = GestorEventos.Categorias,
                estado = evento.Estado == GestorEventos.EstadoEnRevision ? "En revisión" : evento.Estado, // T-196
                color = ColorTranslator.ToHtml(Tema.PaletaPortadas[color]),
                imagen = evento.ImagenPortada == null ? null : Convert.ToBase64String(evento.ImagenPortada),
                preventa = evento.FinPreventa?.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture),
                puedePublicar = evento.Estado == GestorEventos.EstadoBorrador,
                sectores = sectores.Select(s => new { id = s.Id, nombre = s.Nombre, capacidad = s.Capacidad, precio = s.Precio.ToString("C2") }).ToArray()
            });
        }

        private sealed class MensajeWeb
        {
            public string tipo { get; set; }
            public int id { get; set; }
            public string preventa { get; set; }
            public string categoria { get; set; }
        }

        private void RecibirMensajeWeb(string json)
        {
            MensajeWeb mensaje = new JavaScriptSerializer().Deserialize<MensajeWeb>(json);
            switch (mensaje?.tipo)
            {
                case "volver": btnVolver_Click1(this, EventArgs.Empty); break;
                case "publicar": PublicarEvento(); break;
                case "categoria": GuardarCategoria(mensaje.categoria); break;
                case "portada": btnElegirPortada_Click(this, EventArgs.Empty); break;
                case "agregar": AbrirAltaSector(); break;
                case "eliminar":
                    if (GestorEventos.Instance.Sectores(IDEvento).Any(s => s.Id == mensaje.id)) EliminarSector(mensaje.id);
                    break;
                case "guardar":
                    DateTime fecha;
                    if (string.IsNullOrEmpty(mensaje.preventa)) GuardarPreventa(null);
                    else if (DateTime.TryParseExact(mensaje.preventa, new[] { "yyyy-MM-dd'T'HH:mm", "yyyy-MM-dd'T'HH:mm:ss" },
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha)) GuardarPreventa(fecha);
                    break;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            frmEventosLocal form = new frmEventosLocal();
            form.IDlocal = IDlocal;
            form.NombreUsuario = NombreUsuario;
            form.IDUsuario = IDUsuario;
            form.NombreLocal = NombreEvento;
            AbrirSecundaria(form);
        }
        private void frmAgregarEventoLocal_Load(object sender, EventArgs e)
        {
            lblEvento.Text = NombreEvento;
            CargarPreventa();
            CargarPortada();
            CargarDGV();
        }

        private void MostrarAviso(string aviso, bool error = false)
        {
            if (administrarWeb.Preparado) administrarWeb.Actualizar(new { aviso, error });
            else AvisosEnPantalla.Mostrar(this, aviso, error);
        }

        private void GuardarCategoria(string categoria)
        {
            try
            {
                GestorEventos.Instance.CambiarCategoria(IDEvento, categoria);
                CargarPortada();
                CargarDGV();
                MostrarAviso("Categoría actualizada.");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is ReglaNegocioException)
            {
                MostrarAviso(ex.Message, error: true);
            }
        }

        private void PublicarEvento()
        {
            try
            {
                GestorEventos.Instance.Publicar(IDEvento);
                Evento actualizado = GestorEventos.Instance.ObtenerPorId(IDEvento);
                CargarDGV();
                MostrarAviso(actualizado.Estado == GestorEventos.EstadoEnRevision
                    ? "El primer evento se envió a revisión del Administrador."
                    : "El evento ya está publicado y aparece en el catálogo.");
            }
            catch (ReglaNegocioException ex) { MostrarAviso(ex.Message, error: true); }
            catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException) { MostrarAviso(ex.Message); }
        }

        private void CargarPortada()
        {
            Evento evento = GestorEventos.Instance.ObtenerPorId(IDEvento);
            if (evento != null) portadaEvento.Cargar(evento.Nombre, evento.Categoria, evento.ImagenPortada);
        }

        private void btnElegirPortada_Click(object sender, EventArgs e)
        {
            using (var selector = new OpenFileDialog { Title = "Elegí una portada", Filter = "Imágenes|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Todos los archivos|*.*" })
            {
                if (selector.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    byte[] imagen;
                    using (var archivo = System.IO.File.OpenRead(selector.FileName)) imagen = ImagenEventoCodec.Preparar(archivo);
                    GestorEventos.Instance.CambiarImagenPortada(IDEvento, imagen);
                    CargarPortada();
                    CargarDGV();
                }
                catch (ArgumentException ex) { MostrarAviso(ex.Message); }
                catch (InvalidOperationException ex) { MostrarAviso(ex.Message); }
            }
        }

        // RN-39: destildado = sin preventa.
        private void CargarPreventa()
        {
            Evento evento = GestorEventos.Instance.ObtenerPorId(IDEvento);
            if (evento != null && evento.FinPreventa.HasValue)
            {
                dtpFinPreventa.Value = evento.FinPreventa.Value;
                dtpFinPreventa.Checked = true;
            }
            else
            {
                dtpFinPreventa.Checked = false;
            }
        }

        private void btnGuardarPreventa_Click(object sender, EventArgs e)
        {
            GuardarPreventa(dtpFinPreventa.Checked ? dtpFinPreventa.Value : (DateTime?)null);
        }

        private void GuardarPreventa(DateTime? fin)
        {
            try
            {
                GestorEventos.Instance.CambiarPreventa(IDEvento, fin);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
            {
                CargarPreventa();
                CargarDGV();
                MostrarAviso(ex.Message);
                return;
            }
            CargarDGV();
            MostrarAviso(fin.HasValue
                ? $"Preventa para suscriptores hasta el {fin.Value:dd/MM/yyyy HH:mm}."
                : "El evento quedó sin preventa: pueden comprar todos los clientes.");
        }
        public void CargarDGV()
        {
            Evento evento = GestorEventos.Instance.ObtenerPorId(IDEvento);
            List<Sector> sectores = GestorEventos.Instance.Sectores(IDEvento);
            MostrarDatosWeb(evento, sectores);
            if (administrarWeb.Preparado) return;
            cmbCategoriaEvento.SelectedItem = evento?.Categoria;
            btnPublicar.Visible = evento != null && evento.Estado == GestorEventos.EstadoBorrador;
            if (sectores.Count == 0)
            {
                dgvSectores.Visible = false;
                estadoSinSectores.Visible = true;
                btnAgregarSector.Visible = false;
                btnEliminarSector.Visible = false;
                return;
            }

            estadoSinSectores.Visible = false;
            dgvSectores.Visible = true;
            btnAgregarSector.Visible = true;
            btnEliminarSector.Visible = true;
            dgvSectores.DataSource = sectores
                .Select(s => new { ID = s.Id, s.Nombre, s.Capacidad, s.Precio })
                .ToList();
            dgvSectores.Columns["ID"].Visible = false;
            dgvSectores.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvSectores.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
        }

        private void btnAgregarSector_Click(object sender, EventArgs e) => AbrirAltaSector();

        private void AbrirAltaSector()
        {
            frmAgregarSector frm = new frmAgregarSector();
            frm.IDlocal = IDlocal;
            frm.NombreUsuario = NombreUsuario;
            frm.IDUsuario = IDUsuario;
            frm.IDEvento = IDEvento;
            frm.NombreEvento = NombreEvento;
            frm.NombreLocal=NombreLocal;
            AbrirSecundaria(frm);
        }
        private void btnEliminarSector_Click(object sender, EventArgs e)
        {
            if (dgvSectores.CurrentRow != null && dgvSectores.Columns.Contains("ID"))
            {
                EliminarSector(Convert.ToInt32(dgvSectores.CurrentRow.Cells["ID"].Value));
            }
            else
            {
                Avisos.Informativo(this, "Elegí un sector antes de eliminarlo.");
            }
        }
        private void EliminarSector(int idSector)
        {
            try { GestorEventos.Instance.EliminarSector(idSector); }
            catch (ReglaNegocioException ex) { MostrarAviso(ex.Message, error: true); }
            catch (InvalidOperationException ex) { MostrarAviso(ex.Message); }
            CargarDGV();
        }

        private void btnVolver_Click1(object sender, EventArgs e)
        {
            var origen = Retorno as frmEventosLocal;
            if (VolverALaVentanaOrigen())
            {
                origen?.CargaEventos();
                return;
            }
            frmEventosLocal frmEventosLocal = new frmEventosLocal();
            frmEventosLocal.IDlocal = IDlocal;
            frmEventosLocal.IDUsuario = IDUsuario;
            frmEventosLocal.NombreUsuario = NombreUsuario;
            frmEventosLocal.NombreLocal = NombreLocal;
            frmEventosLocal.Show(); this.Hide();
        }
    }
}
