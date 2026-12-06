using Entidades;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Web.Script.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Visual.Vendedor;

namespace Visual.Propietario
{
    public partial class frmAgregarEvento : FormularioEventAura
    {
        private byte[] _imagenPortada;
        private readonly Web.PanelWeb altaWeb = new Web.PanelWeb { Name = "agregarEventoWeb", Visible = false };
        private const string FormatoFechaWeb = "yyyy-MM-dd'T'HH:mm";
        public int IDUsuario; public int IDlocal; public string NombreUsuario; public string NombreLocal;
        public frmAgregarEvento()
        {
            InitializeComponent();
            Shown += (s, e) =>
            {
                Tema.AplicarFondoDeFormulario(this);
                dtEvento.Format = DateTimePickerFormat.Custom;
                dtEvento.CustomFormat = "dd/MM/yyyy HH:mm";
                DateTime ahora = DateTime.Now;
                dtEvento.Value = new DateTime(ahora.Year, ahora.Month, ahora.Day, ahora.Hour, 0, 0).AddHours(1);
                ColocarTitulo(label3);
                int margen = Disposicion.Pixeles(this, Tema.Espacio.XXL);
                txtNombre.Left = dtEvento.Left = cmbCategoria.Left = dtpFinPreventa.Left = margen;
                foreach (Control campo in new Control[] { dtEvento, cmbCategoria, dtpFinPreventa })
                {
                    Tema.EstiloSelector(campo);
                    campo.Width = Disposicion.Pixeles(this, Tema.AnchoCampo);
                }
                ColocarCampo(label1, txtNombre);
                ColocarRotulo(label2, dtEvento);
                int filaValidacion = Disposicion.Pixeles(this, Tema.Espacio.XL);
                cmbCategoria.Top += filaValidacion;
                dtpFinPreventa.Top += filaValidacion;
                btnRegistrar.Top += filaValidacion;
                lblVolver.Top += filaValidacion;
                ColocarRotulo(lblCategoria, cmbCategoria);
                ColocarRotulo(lblPreventa, dtpFinPreventa);
                ColocarRotulo(lblPortada, btnElegirPortada);
                Disposicion.AlinearAccionesFormulario(this, txtNombre, btnRegistrar, lblVolver);
                int izquierda = btnRegistrar.Left;
                btnRegistrar.Left = lblVolver.Left;
                lblVolver.Left = izquierda;
                ReconfigurarTeclado();
                altaWeb.Actualizar(new
                {
                    fecha = dtEvento.Value.ToString(FormatoFechaWeb, CultureInfo.InvariantCulture),
                    preventa = dtpFinPreventa.Value.ToString(FormatoFechaWeb, CultureInfo.InvariantCulture),
                    categorias = GestorEventos.Categorias
                });
                altaWeb.CargarFormulario(this, label3, "agregar-evento.html");
            };
            altaWeb.Mensaje += RecibirMensajeWeb;
            altaWeb.Escape += () => Close();
            // Items y no DataSource: con DataSource, WinForms preselecciona el primer valor al
            // mostrarse y la categoría dejaría de ser una elección explícita.
            cmbCategoria.Items.AddRange(GestorEventos.Categorias.ToArray<object>());
            txtNombre.TextChanged += (s, e) => portadaEvento.Cargar(string.IsNullOrWhiteSpace(txtNombre.Text) ? "Tu evento" : txtNombre.Text, CategoriaActual(), _imagenPortada);
            cmbCategoria.SelectedIndexChanged += (s, e) => portadaEvento.Cargar(string.IsNullOrWhiteSpace(txtNombre.Text) ? "Tu evento" : txtNombre.Text, CategoriaActual(), _imagenPortada);
            txtNombre.TextChanged += (s, e) => ValidacionCampo.Limpiar(txtNombre);
            cmbCategoria.SelectedIndexChanged += (s, e) => ValidacionCampo.Limpiar(cmbCategoria);
            dtEvento.ValueChanged += (s, e) => ValidacionCampo.Limpiar(dtEvento);
        }

        private sealed class MensajeWeb
        {
            public string tipo { get; set; }
            public string nombre { get; set; }
            public string categoria { get; set; }
            public string fecha { get; set; }
            public string preventa { get; set; }
        }

        private void RecibirMensajeWeb(string json)
        {
            MensajeWeb mensaje = new JavaScriptSerializer().Deserialize<MensajeWeb>(json);
            switch (mensaje?.tipo)
            {
                case "volver": VolverAlListado(); break;
                case "portada":
                    btnElegirPortada_Click(this, EventArgs.Empty);
                    altaWeb.Actualizar(new { portada = _imagenPortada == null ? null : Convert.ToBase64String(_imagenPortada) });
                    break;
                case "registrar":
                    txtNombre.Text = mensaje.nombre ?? "";
                    cmbCategoria.SelectedIndex = cmbCategoria.Items.IndexOf(mensaje.categoria ?? "");
                    if (!LeerFechaWeb(dtEvento, mensaje.fecha, "fecha")) return;
                    dtpFinPreventa.Checked = mensaje.preventa != null;
                    if (dtpFinPreventa.Checked && !LeerFechaWeb(dtpFinPreventa, mensaje.preventa, "fin-preventa")) return;
                    btnRegistrar_Click(this, EventArgs.Empty);
                    break;
            }
        }

        private bool LeerFechaWeb(DateTimePicker selector, string valor, string campo)
        {
            DateTime fecha;
            if (DateTime.TryParseExact(valor, FormatoFechaWeb, CultureInfo.InvariantCulture, DateTimeStyles.None, out fecha)
                && fecha >= selector.MinDate && fecha <= selector.MaxDate)
            {
                selector.Value = fecha;
                return true;
            }
            altaWeb.Actualizar(new { campo, error = "Ingresá una fecha y hora válidas." });
            return false;
        }

        private void InformarCampo(Control nativo, string campo, string error)
        {
            if (altaWeb.Preparado) altaWeb.Actualizar(new { campo, error });
            else
            {
                ValidacionCampo.Mostrar(nativo, error);
                nativo.Focus();
            }
        }

        private string CategoriaActual() => cmbCategoria.SelectedItem == null ? "Portada generada" : cmbCategoria.SelectedItem.ToString();

        private void btnElegirPortada_Click(object sender, EventArgs e)
        {
            using (var selector = new OpenFileDialog { Title = "Elegí una portada", Filter = "Imágenes|*.png;*.jpg;*.jpeg;*.bmp;*.gif|Todos los archivos|*.*" })
            {
                if (selector.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var archivo = System.IO.File.OpenRead(selector.FileName)) _imagenPortada = ImagenEventoCodec.Preparar(archivo);
                    portadaEvento.Cargar(string.IsNullOrWhiteSpace(txtNombre.Text) ? "Tu evento" : txtNombre.Text, CategoriaActual(), _imagenPortada);
                }
                catch (ArgumentException ex) { Avisos.Informativo(this, ex.Message); }
            }
        }

        // El evento se guarda en Borrador y se vuelve al listado. Agregar sectores no lo publica:
        // desde Administrar evento, el organizador elige Publicar cuando haya capacidad disponible.
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                InformarCampo(txtNombre, "nombre", "Escribí el nombre del evento.");
                return;
            }
            if (cmbCategoria.SelectedItem == null)
            {
                InformarCampo(cmbCategoria, "categoria", "Seleccioná la categoría del evento.");
                return;
            }

            Evento evento = new Evento
            {
                Nombre = txtNombre.Text.Trim(),
                Fecha = dtEvento.Value,
                IdLocal = IDlocal,
                Categoria = cmbCategoria.SelectedItem.ToString(),
                // RN-39: destildado = sin preventa.
                FinPreventa = dtpFinPreventa.Checked ? dtpFinPreventa.Value : (DateTime?)null,
                ImagenPortada = _imagenPortada
            };

            try
            {
                GestorEventos.Instance.Crear(evento);
            }
            catch (ReglaNegocioException ex) when (ex.Regla == "RN-09")
            {
                InformarCampo(dtEvento, "fecha", ex.Message);
                return;
            }
            catch (ReglaNegocioException ex)
            {
                Avisos.Regla(this, "Crear evento", ex);
                return;
            }
            catch (ArgumentException ex)
            {
                Avisos.Informativo(this, ex.Message);
                return;
            }
            var listado = VolverAlListado();
            listado.ConfirmarBorrador();
        }

        private void lblVolver_Click(object sender, EventArgs e)
        {
            VolverAlListado();
        }

        private frmEventosLocal VolverAlListado()
        {
            var origen = Retorno as frmEventosLocal;
            if (origen != null && !origen.IsDisposed)
            {
                Retorno = null;
                origen.CargaEventos();
                origen.Show();
                origen.Activate();
                Close();
                return origen;
            }
            frmEventosLocal frm = new frmEventosLocal();
            frm.NombreUsuario = NombreUsuario;
            frm.IDlocal = IDlocal;
            frm.IDUsuario = IDUsuario;
            frm.NombreLocal = NombreLocal;
            frm.Retorno = Retorno;
            frm.Show(); this.Hide();
            return frm;
        }

        // ------------------------------------- metodo -------------------------------------
    }
}
