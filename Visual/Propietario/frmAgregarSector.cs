using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Web.Script.Serialization;
using Entidades;
using Negocio;

namespace Visual.Vendedor
{
    public partial class frmAgregarSector: FormularioEventAura
    {
        public string NombreUsuario; public int IDlocal; public int IDEvento; public string NombreLocal; public int IDUsuario;
        public string NombreEvento;
        private readonly Web.PanelWeb altaWeb = new Web.PanelWeb { Name = "agregarSectorWeb", Visible = false };
        public frmAgregarSector()
        {
            InitializeComponent();
            Shown += (s, e) =>
            {
                Tema.AplicarFondoDeFormulario(this);
                ColocarTitulo(label1);
                txtNombre.Left = txtCapacidad.Left = txtPrecio.Left = Disposicion.Pixeles(this, Tema.Espacio.XXL);
                ColocarCampo(label6, txtNombre);
                ColocarCampo(lblmail, txtCapacidad);
                int espacioAviso = Disposicion.Pixeles(this, Tema.Espacio.XL);
                txtPrecio.Top += espacioAviso;
                btnregistrarse.Top += espacioAviso;
                lblVolver.Top += espacioAviso;
                ColocarCampo(label5, txtPrecio);
                Disposicion.AlinearAccionesFormulario(this, txtPrecio, btnregistrarse, lblVolver, apilar: true);
                int separacion = Disposicion.Pixeles(this, Tema.Espacio.L);
                int margen = Disposicion.Pixeles(this, Tema.Espacio.XXL);
                int ancho = (ClientSize.Width - 2 * margen - separacion) / 2;
                int filaAcciones = (btnregistrarse.Top + lblVolver.Top) / 2;
                lblVolver.SetBounds(margen, filaAcciones, ancho, lblVolver.Height);
                btnregistrarse.SetBounds(margen + ancho + separacion, filaAcciones, ancho, btnregistrarse.Height);
                ReconfigurarTeclado();
                altaWeb.Actualizar(new { nombreEvento = NombreEvento });
                altaWeb.CargarFormulario(this, label1, "agregar-sector.html");
            };
            altaWeb.Mensaje += RecibirMensajeWeb;
            altaWeb.Escape += () =>
            {
                (Retorno as frmAdministrarEvento)?.CargarDGV();
                Close();
            };
            txtNombre.TextChanged += (s, e) => ValidacionCampo.Limpiar(txtNombre);
            txtCapacidad.TextChanged += (s, e) => ValidacionCampo.Limpiar(txtCapacidad);
            txtPrecio.TextChanged += (s, e) => ValidacionCampo.Limpiar(txtPrecio);
        }

        private sealed class MensajeWeb
        {
            public string tipo { get; set; }
            public string nombre { get; set; }
            public string capacidad { get; set; }
            public string precio { get; set; }
        }

        private void RecibirMensajeWeb(string json)
        {
            MensajeWeb mensaje = new JavaScriptSerializer().Deserialize<MensajeWeb>(json);
            switch (mensaje?.tipo)
            {
                case "volver": lblVolver_Click(this, EventArgs.Empty); break;
                case "registrar":
                    txtNombre.Text = mensaje.nombre ?? "";
                    txtCapacidad.Text = mensaje.capacidad ?? "";
                    txtPrecio.Text = mensaje.precio ?? "";
                    btnregistrarse_Click(this, EventArgs.Empty);
                    break;
            }
        }

        private void InformarCampo(Control nativo, string campo, string error, int? ancho = null)
        {
            if (altaWeb.Preparado) altaWeb.Actualizar(new { campo, error });
            else
            {
                ValidacionCampo.Mostrar(nativo, error, ancho);
                nativo.Focus();
            }
        }

        private void btnregistrarse_Click(object sender, EventArgs e)
        {
            if (Comprobarcampos () == true)
            {
                Sector sector;
                if (!LeerSector(out sector))
                {
                    return;
                }
                try
                {
                    // Agregar un sector no publica el evento; la publicación es una acción explícita.
                    GestorEventos.Instance.AgregarSector(IDEvento, sector);
                    Avisos.Informativo(this, "Sector agregado correctamente. Ya podés asignarle entradas.");
                    txtCapacidad.Clear(); txtNombre.Clear(); txtPrecio.Clear();
                    if (altaWeb.Preparado) altaWeb.Actualizar(new { limpiar = true });
                }
                catch (ReglaNegocioException ex) when (ex.Regla == "RN-38")
                {
                    InformarCampo(txtCapacidad, "capacidad", ex.Message, ClientSize.Width - 2 * txtCapacidad.Left);
                }
                catch (ReglaNegocioException ex)
                {
                    Avisos.Regla("Agregar sector", ex);
                }
                catch (Exception ex) when (ex is InvalidOperationException || ex is ArgumentException)
                {
                    Avisos.Informativo(this, ex.Message);
                }
            }
        }

        private void lblVolver_Click(object sender, EventArgs e)
        {
            var origen = Retorno as frmAdministrarEvento;
            if (origen != null && !origen.IsDisposed)
            {
                Retorno = null;
                origen.CargarDGV();
                origen.Show();
                origen.Activate();
                Close();
                return;
            }
            frmAdministrarEvento form = new frmAdministrarEvento();
            form.IDlocal = IDlocal;
            form.IDEvento = IDEvento;
            form.NombreEvento = NombreEvento;
            form.NombreUsuario = NombreUsuario;
            form.NombreLocal = NombreLocal;
            form.IDUsuario = IDUsuario;
            form.Retorno = Retorno;
            form.Show(); this.Hide();
        }

        // ------------------------------------- metodos -------------------------------------
        public bool Comprobarcampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text)) { InformarCampo(txtNombre, "nombre", "Escribí el nombre del sector."); return false; }
            if (string.IsNullOrWhiteSpace(txtCapacidad.Text)) { InformarCampo(txtCapacidad, "capacidad", "Ingresá la capacidad del sector."); return false; }
            if (string.IsNullOrWhiteSpace(txtPrecio.Text)) { InformarCampo(txtPrecio, "precio", "Ingresá el precio del sector."); return false; }
            return true;
        }

        // El precio acepta coma o punto decimal ("12500,50" o "12500.50"), sin separador de miles.
        private bool LeerSector(out Sector sector)
        {
            sector = null;
            int capacidad;
            if (!int.TryParse(txtCapacidad.Text.Trim(), out capacidad))
            {
                InformarCampo(txtCapacidad, "capacidad", "Usá un número entero para la capacidad.");
                return false;
            }
            if (capacidad > GestorLocales.CapacidadMaxima)
            {
                InformarCampo(txtCapacidad, "capacidad", GestorLocales.MensajeCapacidadMaxima);
                return false;
            }
            decimal precio;
            string textoPrecio = txtPrecio.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(textoPrecio, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out precio))
            {
                InformarCampo(txtPrecio, "precio", "Escribí un precio, por ejemplo 12500,50.");
                return false;
            }
            sector = new Sector
            {
                Nombre = txtNombre.Text.Trim(),
                Capacidad = capacidad,
                Precio = precio
            };
            return true;
        }
    }
}
