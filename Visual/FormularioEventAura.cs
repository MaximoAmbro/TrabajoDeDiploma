using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data.Common;
using System.Linq;
using System.Windows.Forms;

namespace Visual
{
    // Base de los formularios de EventAura. Si el usuario cierra la última ventana visible,
    // termina la aplicación: antes quedaba un proceso sin ventanas (hallazgo U-01).
    public class FormularioEventAura : Form
    {
        public Form Retorno { get; set; }
        private string etiquetaDeBase;

        internal static string EtiquetaDeBase(string cadena)
        {
            if (string.IsNullOrWhiteSpace(cadena)) return null;
            try
            {
                var parametros = new DbConnectionStringBuilder { ConnectionString = cadena };
                if (!parametros.TryGetValue("Initial Catalog", out object baseConfigurada) &&
                    !parametros.TryGetValue("Database", out baseConfigurada)) return null;
                string catalogo = Convert.ToString(baseConfigurada);
                if (string.IsNullOrWhiteSpace(catalogo)) return null;
                if (catalogo.EndsWith("_Demostracion", StringComparison.OrdinalIgnoreCase)) return "Demostración";
                if (catalogo.EndsWith("_Pruebas", StringComparison.OrdinalIgnoreCase)) return "Pruebas";
                return "Trabajo";
            }
            catch (ArgumentException) { return null; }
        }

        private static string LeerEtiquetaDeBase()
        {
            try
            {
                return EtiquetaDeBase(ConfigurationManager
                    .ConnectionStrings["Visual.Properties.Settings.BddEventAura"]?.ConnectionString);
            }
            catch (ConfigurationErrorsException) { return null; }
        }

        internal static string AgregarEtiquetaDeBase(string titulo) => AgregarEtiqueta(titulo, LeerEtiquetaDeBase());

        private static string AgregarEtiqueta(string titulo, string etiqueta)
        {
            if (string.IsNullOrEmpty(etiqueta)) return titulo;
            string sufijo = " · " + etiqueta;
            return titulo?.EndsWith(sufijo, StringComparison.Ordinal) == true ? titulo :
                (string.IsNullOrWhiteSpace(titulo) ? "EventAura" : titulo) + sufijo;
        }

        protected override void OnTextChanged(EventArgs e)
        {
            string titulo = AgregarEtiqueta(Text, etiquetaDeBase);
            if (titulo != Text) Text = titulo;
            else base.OnTextChanged(e);
        }

        public FormularioEventAura()
        {
            Font = Tema.Cuerpo;
            BackColor = Tema.Superficie;
            Icon = Tema.Icono;
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                if (TopLevel)
                {
                    etiquetaDeBase = LeerEtiquetaDeBase();
                    Text = AgregarEtiqueta(Text, etiquetaDeBase);
                }
                Tema.Normalizar(this);
            }
            base.OnLoad(e);
            if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                ReconfigurarTeclado();
                Tema.DefinirAccionPrincipal(this);
                FijarTamanoSiNoEsAdaptable();
            }
        }

        protected void AvisarRespaldoWeb()
        {
            var barra = Controls.OfType<Componentes.BarraSuperior>().FirstOrDefault();
            int margen = Disposicion.Pixeles(this, Tema.Espacio.XXL);
            var aviso = new Componentes.EtiquetaAyuda
            {
                Name = "avisoEntradaWeb", AutoSize = true, AccessibleRole = AccessibleRole.Alert,
                Text = "Vista web no disponible. Podés continuar en este formulario.",
                Location = new System.Drawing.Point(margen, barra?.Bottom ?? margen)
            };
            Controls.Add(aviso);
            aviso.BringToFront();
        }

        protected void ColocarTitulo(Label titulo)
        {
            titulo.Left = Disposicion.Pixeles(this, Tema.Espacio.XXL);
            titulo.Top = Disposicion.Pixeles(this, Tema.AltoBarraSuperior + Tema.Espacio.L);
        }

        protected void ColocarRotulo(Label rotulo, Control campo)
        {
            int separacion = Disposicion.Pixeles(this, Tema.Espacio.XS);
            rotulo.Font = Tema.Rotulo;
            rotulo.AutoSize = true;
            rotulo.Left = campo.Left;
            rotulo.Top = campo.Top - rotulo.Height - separacion;
        }

        protected void ColocarCampo(Label rotulo, TextBox campo)
        {
            campo.AutoSize = false;
            campo.Size = new System.Drawing.Size(Disposicion.Pixeles(this, Tema.AnchoCampo),
                Disposicion.Pixeles(this, Tema.AltoCampo));
            ColocarRotulo(rotulo, campo);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            BeginInvoke((MethodInvoker)(() =>
            {
                if (TopLevel)
                {
                    var area = Screen.FromControl(this).WorkingArea;
                    int minimoAncho = MinimumSize.Width > 0 ? MinimumSize.Width : Width;
                    int minimoAlto = MinimumSize.Height > 0 ? MinimumSize.Height : Height;
                    MinimumSize = new System.Drawing.Size(Math.Min(area.Width, minimoAncho), Math.Min(area.Height, minimoAlto));
                    if (Width > area.Width || Height > area.Height)
                        Size = new System.Drawing.Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height));
                }
                if (DescendientesEnOrden(this).OfType<Web.PanelWeb>().Any(p => p.Visible && p.Preparado && p.EnfocarAlPreparar))
                    return;
                Control primerCampo = DescendientesEnOrden(this)
                    .FirstOrDefault(c => EsCampoInicial(c) && c.Visible && c.Enabled && c.CanFocus);
                if (primerCampo != null) primerCampo.Focus();
            }));
        }

        internal Panel LateralDeNavegacion()
        {
            for (Control padre = this; padre != null; padre = padre.Parent)
            {
                if (padre is Form && padre.Controls["navegacionLateral"] is Panel lateral && lateral.Visible)
                    return lateral;
            }
            return null;
        }

        internal bool TabularDesde(Control origen, bool adelante)
        {
            Panel lateral = LateralDeNavegacion();
            if (lateral == null) return false;

            for (Control siguiente = GetNextControl(origen, adelante); siguiente != null;
                siguiente = GetNextControl(siguiente, adelante))
            {
                if (origen != null && (origen.Contains(siguiente) || siguiente.Contains(origen))) continue;
                if (siguiente == lateral || lateral.Contains(siguiente)) continue;
                if (SeleccionarParada(siguiente, adelante)) return true;
            }
            return lateral.SelectNextControl(null, adelante, true, false, false);
        }

        private static bool SeleccionarParada(Control candidato, bool adelante)
        {
            if (!candidato.TabStop || !candidato.CanSelect) return false;
            if (candidato is Web.PanelWeb web)
            {
                if (!web.Preparado) return false;
                web.EnfocarVista(adelante);
                return true;
            }
            if (candidato is ContainerControl) return false;
            for (Control padre = candidato.Parent; padre != null; padre = padre.Parent)
                if (padre is Web.PanelWeb) return false;
            candidato.Select();
            return true;
        }

        protected override bool ProcessTabKey(bool forward)
        {
            Panel lateral = LateralDeNavegacion();
            if (TopLevel && lateral != null && lateral.ContainsFocus)
            {
                Control actual = lateral.Controls.Cast<Control>().FirstOrDefault(c => c.ContainsFocus);
                if (lateral.SelectNextControl(actual, forward, true, false, false)) return true;
                for (Control siguiente = GetNextControl(null, forward); siguiente != null;
                    siguiente = GetNextControl(siguiente, forward))
                    if (siguiente != lateral && !lateral.Contains(siguiente) && SeleccionarParada(siguiente, forward))
                        return true;
            }
            if (!TopLevel)
            {
                Control origen = ActiveControl;
                while (origen is ContainerControl contenedor && contenedor.ActiveControl != null)
                    origen = contenedor.ActiveControl;
                if (TabularDesde(origen, forward)) return true;
            }
            return base.ProcessTabKey(forward);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape && CancelButton == null)
            {
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected void ReconfigurarTeclado()
        {
            OrdenarTabulacion(this);
            if (AcceptButton == null && !EsMenuPrincipal())
            {
                var botones = DescendientesEnOrden(this).OfType<Button>().ToArray();
                string[] preferidos = { "btninicio", "btnregistrarse", "btnconfirmar", "btnPagar", "btnComprar", "btnGenerar", "btnBuscar", "btnRegistrar", "btnPublicarEvento", "btnEnviarSolicitud", "btnConfirmarCorreo", "btnAprobarPrimerEvento", "btnContratar", "aprobar", "btnAceptar" };
                foreach (string nombre in preferidos)
                {
                    Button boton = botones.FirstOrDefault(b => string.Equals(b.Name, nombre, StringComparison.OrdinalIgnoreCase) && b.Enabled && b.Visible);
                    if (boton != null) { AcceptButton = boton; break; }
                }
                if (AcceptButton == null)
                {
                    var principales = botones.Where(b => b.Enabled && b.Visible && b is Componentes.BotonPrimario).ToArray();
                    if (principales.Length == 1) AcceptButton = principales[0];
                }
            }
            if (CancelButton == null)
            {
                var botones = DescendientesEnOrden(this).OfType<Button>().ToArray();
                string[] nombres = { "btnCancelar", "btnVolver", "btnAtras", "btnCerrar", "btnCerrarSesion", "btnVolverAcceso", "lblvolver" };
                foreach (string nombre in nombres)
                {
                    Button boton = botones.FirstOrDefault(b => string.Equals(b.Name, nombre, StringComparison.OrdinalIgnoreCase) && b.Enabled && b.Visible);
                    if (boton != null) { CancelButton = boton; break; }
                }
                if (CancelButton == null)
                    CancelButton = botones.FirstOrDefault(b =>
                    {
                        if (!b.Enabled || !b.Visible) return false;
                        string texto = (b.Text ?? string.Empty).Trim();
                        return new[] { "Cancelar", "Volver", "Cerrar" }.Contains(texto, StringComparer.OrdinalIgnoreCase) ||
                               texto.StartsWith("Volver ", StringComparison.OrdinalIgnoreCase);
                    });
            }
        }

        private bool EsMenuPrincipal()
        {
            string nombre = GetType().Name;
            return nombre == "frmMenuCliente" || nombre == "frmMenuPropietario" || nombre == "frmMenuAdministrador";
        }

        private static void OrdenarTabulacion(Control contenedor)
        {
            var hijos = contenedor.Controls.Cast<Control>().OrderBy(c => c.Top).ThenBy(c => c.Left).ToArray();
            int indice = 0;
            foreach (Control hijo in hijos.Where(c => !(c is Componentes.BarraSuperior))) hijo.TabIndex = indice++;
            foreach (Control hijo in hijos) OrdenarTabulacion(hijo);
        }

        private static System.Collections.Generic.IEnumerable<Control> DescendientesEnOrden(Control raiz)
        {
            foreach (Control hijo in raiz.Controls.Cast<Control>().OrderBy(c => c.Top).ThenBy(c => c.Left))
            {
                yield return hijo;
                foreach (Control nieto in DescendientesEnOrden(hijo)) yield return nieto;
            }
        }

        private static bool EsCampoInicial(Control control)
        {
            if (!control.TabStop || control is Button || control is LinkLabel) return false;
            var texto = control as TextBoxBase;
            if (texto != null) return !texto.ReadOnly;
            if (control is ComboBox || control is NumericUpDown || control is DateTimePicker || control is DataGridView || control is RadioButton || control is CheckBox || control is ListBox)
                return true;
            return false;
        }

        private void FijarTamanoSiNoEsAdaptable()
        {
            if (FormBorderStyle != System.Windows.Forms.FormBorderStyle.Sizable &&
                FormBorderStyle != System.Windows.Forms.FormBorderStyle.SizableToolWindow)
            {
                MaximizeBox = false;
                return;
            }

            bool adaptable = DescendientesEnOrden(this).Any(c =>
                c.Dock == DockStyle.Fill ||
                (c.Anchor & (AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom)) ==
                (AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom));

            if (!adaptable)
            {
                FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
                MaximizeBox = false;
            }
        }

        public static bool DebeTerminarAplicacion(Form cerrado, CloseReason motivo, IEnumerable<Form> abiertos)
        {
            return motivo == CloseReason.UserClosing &&
                   !abiertos.Any(f => f != cerrado && f.TopLevel && !f.IsDisposed && f.Visible);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Form retorno = Retorno;
            Retorno = null;
            if (retorno != null && !retorno.IsDisposed)
            {
                retorno.Show();
                retorno.Activate();
            }
            // Application.MessageLoop es false en las pruebas: ahí nunca se termina el proceso.
            if (Application.MessageLoop &&
                DebeTerminarAplicacion(this, e.CloseReason, Application.OpenForms.Cast<Form>().ToList()))
            {
                Application.Exit();
            }
        }

        protected void AbrirSecundaria(Form ventana)
        {
            if (ventana == null) throw new ArgumentNullException(nameof(ventana));
            if (ventana is FormularioEventAura eventAura) eventAura.Retorno = this;
            ventana.Show();
            Hide();
        }

        protected bool VolverALaVentanaOrigen()
        {
            if (Retorno == null || Retorno.IsDisposed) return false;
            Form destino = Retorno;
            Retorno = null;
            destino.Show();
            destino.Activate();
            Close();
            return true;
        }
    }
}
