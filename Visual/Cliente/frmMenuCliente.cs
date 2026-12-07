using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Negocio;

namespace Visual
{
    public partial class frmMenuCliente : FormularioEventAura
    {
        public int IDUsuario;
        public string NombreUsuario;

        private readonly Stack<Control> historial = new Stack<Control>();
        private Panel contenido;
        private readonly Panel lateral;
        private Control paginaActual;
        private Button navegacionActiva;
        private Componentes.BotonSecundario btnSolicitudOrganizador;
        private Componentes.BotonSecundario btnCambiarContrasena;
        private Componentes.EtiquetaRotulo seccionExplorar;
        private Componentes.EtiquetaRotulo seccionCompras;
        private Componentes.EtiquetaRotulo seccionCuenta;
        private Panel avisoEnLinea;
        private Componentes.EtiquetaAyuda textoAvisoEnLinea;
        private Componentes.BotonSecundario botonVerificarCorreo;
        private Timer temporizadorAviso;
        private readonly Panel avisoDisponibilidad = new Panel
            { Name = "avisoDisponibilidadCliente", Visible = false, Padding = new Padding(Tema.Espacio.M) };
        private readonly Componentes.EtiquetaAyuda textoDisponibilidad = new Componentes.EtiquetaAyuda
            { AutoSize = false, TextAlign = ContentAlignment.MiddleLeft, AccessibleRole = AccessibleRole.Alert };
        private readonly Componentes.BotonSecundario cerrarDisponibilidad = new Componentes.BotonSecundario
            { Name = "btnCerrarDisponibilidad", Text = "Cerrar aviso", Size = new Size(160, Tema.AltoBoton) };

        public frmMenuCliente()
        {
            InitializeComponent();
            avisoEnLinea = new Panel { Name = "avisoClienteEnLinea", Visible = false, Padding = new Padding(12) };
            textoAvisoEnLinea = new Componentes.EtiquetaAyuda { Name = "textoAvisoCliente", Dock = DockStyle.Fill, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft };
            botonVerificarCorreo = new Componentes.BotonSecundario { Name = "btnVerificarCorreoSesion", Text = "Verificar correo", Dock = DockStyle.Right, Width = 176, Visible = false };
            avisoEnLinea.Controls.Add(textoAvisoEnLinea);
            avisoEnLinea.Controls.Add(botonVerificarCorreo);
            Controls.Add(avisoEnLinea);
            Tema.EstiloAviso(textoDisponibilidad, error: false);
            avisoDisponibilidad.BackColor = textoDisponibilidad.BackColor;
            avisoDisponibilidad.Controls.Add(textoDisponibilidad);
            avisoDisponibilidad.Controls.Add(cerrarDisponibilidad);
            Controls.Add(avisoDisponibilidad);
            avisoDisponibilidad.ClientSizeChanged += (s, e) => DistribuirAvisoDisponibilidad();
            cerrarDisponibilidad.Click += (s, e) => OcultarDisponibilidad();
            botonVerificarCorreo.Click += (s, e) => IniciarVerificacionCorreo();
            seccionExplorar = Seccion("seccionExplorar", "EXPLORAR", 164);
            seccionCompras = Seccion("seccionTusCompras", "TUS COMPRAS", 292);
            seccionCuenta = Seccion("seccionCuenta", "CUENTA", 484);
            Controls.AddRange(new Control[] { seccionExplorar, seccionCompras, seccionCuenta });
            btnInicio.Location = new Point(24, 188);
            btnEventos.Location = new Point(24, 232);
            btnHistorial.Location = new Point(24, 316);
            btnSuscripcion.Location = new Point(24, 360);
            btnAtras.Hide();
            btnSolicitudOrganizador = new Componentes.BotonSecundario { Name = "btnSolicitudOrganizador", Text = "Solicitar ser Organizador", Location = new Point(24, 512), Size = new Size(240, 40) };
            btnSolicitudOrganizador.Click += (s, e) =>
            {
                using (var solicitud = new frmSolicitudOrganizador())
                    if (solicitud.ShowDialog(this) == DialogResult.OK)
                        Avisos.Informativo(this, "Recibimos tu solicitud. Tu cuenta sigue siendo Cliente mientras esté pendiente.");
            };
            Controls.Add(btnSolicitudOrganizador);
            btnSolicitudOrganizador.BringToFront();
            btnCambiarContrasena = new Componentes.BotonSecundario { Name = "btnCambiarContrasena", Text = "Cambiar contraseña", Location = new Point(24, 560), Size = new Size(240, 40) };
            btnCambiarContrasena.Click += (s, e) =>
            {
                var cambio = new frmCambiarContraseña { CorreoInicial = GestorSesion.Instance.UsuarioActual?.Mail, Retorno = this };
                if (!NavegacionCliente.Navegar(cambio))
                {
                    AbrirSecundaria(cambio);
                }
            };
            Controls.Add(btnCambiarContrasena);
            btnCambiarContrasena.BringToFront();
            lblvolver.Location = new Point(24, 680);
            contenido = new Panel { Name = "contenidoNavegacion", Bounds = inicioCliente.Bounds, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            Controls.Remove(inicioCliente);
            Controls.Add(contenido);
            contenido.Controls.Add(inicioCliente);
            inicioCliente.Dock = DockStyle.Fill;
            paginaActual = inicioCliente;
            inicioCliente.VerEventos += () => btnEventos.PerformClick();
            inicioCliente.VerEntradas += () => btnHistorial.PerformClick();
            inicioCliente.VerEvento += evento => AbrirCatalogo(evento);

            lblNombre.Visible = false;
            lateral = Disposicion.CrearLateral(this, seccionExplorar, btnInicio, btnEventos,
                seccionCompras, btnHistorial, btnSuscripcion, seccionCuenta,
                btnSolicitudOrganizador, btnCambiarContrasena, lblvolver);
            SizeChanged += (s, e) => DistribuirContenido();
            FormClosing += (s, e) => LiberarPagoDe(paginaActual);
            FormClosed += (s, e) => { NavegacionCliente.Desregistrar(this); temporizadorAviso?.Dispose(); };
            NavegacionCliente.Registrar(this);
            MarcarActivo(btnInicio);
        }

        private static Componentes.EtiquetaRotulo Seccion(string nombre, string texto, int arriba)
        {
            return new Componentes.EtiquetaEncabezado { Name = nombre, Text = texto, Location = new Point(24, arriba), Size = new Size(240, 20) };
        }

        private void frmMenuCliente_Load(object sender, EventArgs e)
        {
            lblNombre.Text = NombreUsuario;
            int id = IDUsuario > 0 ? IDUsuario : (GestorSesion.Instance.UsuarioActual?.Id ?? 0);
            IDUsuario = id;
            inicioCliente.Cargar(id);
            barraSuperior.ActualizarSesion();
            DistribuirContenido();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Disposicion.AjustarAreaVisible(this);
            DistribuirContenido();
        }

        private void DistribuirContenido()
        {
            if (lateral == null) return;
            if (avisoDisponibilidad.Visible)
            {
                int ancho = ClientSize.Width - lateral.Width - Disposicion.Pixeles(this, 2 * Tema.Espacio.XXL)
                    - cerrarDisponibilidad.Width - avisoDisponibilidad.Padding.Horizontal - Tema.Espacio.M;
                avisoDisponibilidad.Height = Math.Max(64,
                    textoDisponibilidad.GetPreferredSize(new Size(Math.Max(1, ancho), 0)).Height + avisoDisponibilidad.Padding.Vertical);
            }
            Disposicion.DistribuirMenu(this, lateral, contenido, label1);
            MarcarEstadoAtras();
        }

        private void DistribuirAvisoDisponibilidad()
        {
            var padding = avisoDisponibilidad.Padding;
            cerrarDisponibilidad.Location = new Point(avisoDisponibilidad.ClientSize.Width - padding.Right - cerrarDisponibilidad.Width,
                Math.Max(padding.Top, (avisoDisponibilidad.ClientSize.Height - cerrarDisponibilidad.Height) / 2));
            textoDisponibilidad.SetBounds(padding.Left, padding.Top,
                Math.Max(1, cerrarDisponibilidad.Left - padding.Left - Tema.Espacio.M),
                Math.Max(1, avisoDisponibilidad.ClientSize.Height - padding.Vertical));
        }

        internal void MostrarDisponibilidadEspera(string texto)
        {
            textoDisponibilidad.Text = texto;
            avisoDisponibilidad.Visible = true;
            avisoDisponibilidad.BringToFront();
            DistribuirContenido();
        }

        private void OcultarDisponibilidad()
        {
            if (!avisoDisponibilidad.Visible) return;
            avisoDisponibilidad.Visible = false;
            DistribuirContenido();
        }

        internal bool MostrarAvisoEnLinea(string texto, bool error, int duracionMs)
        {
            if (IsDisposed || !IsHandleCreated) return false;
            textoAvisoEnLinea.Text = texto ?? string.Empty;
            bool permitirVerificacion = string.Equals(texto, "Verificá tu correo antes de iniciar una compra.", StringComparison.Ordinal);
            botonVerificarCorreo.Visible = permitirVerificacion;
            Tema.EstiloAviso(textoAvisoEnLinea, error || permitirVerificacion);
            avisoEnLinea.BackColor = textoAvisoEnLinea.BackColor;
            int alto = Math.Max(64, textoAvisoEnLinea.GetPreferredSize(new Size(Math.Max(1, contenido.Width - 220), 0)).Height + avisoEnLinea.Padding.Vertical);
            avisoEnLinea.Height = alto;
            avisoEnLinea.Visible = true;
            avisoEnLinea.BringToFront();
            DistribuirContenido();
            temporizadorAviso?.Stop();
            temporizadorAviso?.Dispose();
            if (duracionMs > 0)
            {
                temporizadorAviso = new Timer { Interval = duracionMs };
                temporizadorAviso.Tick += (s, e) =>
                {
                    temporizadorAviso.Stop();
                    avisoEnLinea.Visible = false;
                    DistribuirContenido();
                };
                temporizadorAviso.Start();
            }
            return true;
        }

        internal void IniciarVerificacionCorreo()
        {
            try
            {
                var usuario = GestorSesion.Instance.UsuarioActual;
                if (usuario == null) throw new InvalidOperationException("La sesión ya no está disponible. Volvé a iniciar sesión.");
                var verificacion = new frmCrearUsuario();
                verificacion.ConfigurarVerificacionSesion(usuario.Id, usuario.Mail, () =>
                {
                    if (IsHandleCreated && !IsDisposed) BeginInvoke((Action)(() =>
                    {
                        VolverPagina();
                        MostrarAvisoEnLinea("Correo verificado. Ya podés iniciar la compra.", false, 7000);
                    }));
                });
                NavegarDesdePantalla(verificacion);
            }
            catch (Exception ex)
            {
                ManejadorErrores.Registrar(ex);
                Avisos.Error(this, ManejadorErrores.MensajeParaUsuario(ex));
            }
        }

        private void Mostrar(Control pagina, bool guardarActual)
        {
            if (paginaActual != null && paginaActual != pagina)
            {
                OcultarDisponibilidad();
                if (!guardarActual) LiberarPagoDe(paginaActual);
                contenido.Controls.Remove(paginaActual);
                paginaActual.Visible = false;
                if (guardarActual) historial.Push(paginaActual);
                else DiferirDescarte(paginaActual);
            }

            if (pagina.Parent != contenido) contenido.Controls.Add(pagina);
            pagina.Dock = DockStyle.Fill;
            pagina.Visible = true;
            pagina.BringToFront();
            paginaActual = pagina;
            if (pagina is Componentes.HostFormularioCliente host)
            {
                host.Activar();
                ActualizarTitulo(host.Pantalla);
            }
            else Text = label1.Text = "Mi cuenta";
            ActualizarActivo(pagina);
            MarcarEstadoAtras();
        }

        internal void ActualizarTitulo(Form pantalla)
        {
            if (!(paginaActual is Componentes.HostFormularioCliente host) || host.Pantalla != pantalla) return;
            label1.Text = TituloDeNavegacion(pantalla);
            Text = pantalla is frmEventosCliente catalogo ? catalogo.TituloActual
                : pantalla is FrmCompraCliente ? "Armar paquete" : label1.Text;
        }

        private static string TituloDeNavegacion(Form pantalla)
        {
            if (pantalla is frmPago) return "Pago";
            if (pantalla is frmConfirmacion) return "Compra confirmada";
            if (pantalla is frmEventosCliente || pantalla is FrmCompraCliente) return "Eventos disponibles";
            if (pantalla is frmHistorialCliente) return "Mis entradas";
            if (pantalla is frmSuscripcion) return "Mi suscripción";
            if (pantalla is frmCambiarContraseña) return "Cambiar contraseña";
            return pantalla.Text.Replace("EventAura · ", "");
        }

        private Componentes.HostFormularioCliente Envolver(Form pantalla)
        {
            return new Componentes.HostFormularioCliente(pantalla) { Dock = DockStyle.Fill };
        }

        private static void LiberarPagoDe(Control pagina)
        {
            if (pagina is Componentes.HostFormularioCliente host && host.Pantalla is frmPago pago)
                pago.LiberarReservaAlSalir();
        }

        private void DiferirDescarte(Control control)
        {
            if (control == null || control == inicioCliente || control.IsDisposed) return;
            if (IsHandleCreated)
                BeginInvoke((Action)(() => { if (!control.IsDisposed) control.Dispose(); }));
            else control.Dispose();
        }

        internal void AbrirDesdeMenu(Form pantalla)
        {
            while (historial.Count > 0) DiferirDescarte(historial.Pop());
            Control pagina = Envolver(pantalla);
            Mostrar(pagina, false);
        }

        internal void NavegarDesdePantalla(Form pantalla)
        {
            Control pagina = Envolver(pantalla);
            Mostrar(pagina, true);
        }

        internal void VolverPagina()
        {
            if (historial.Count > 0) Mostrar(historial.Pop(), false);
            else MostrarInicio();
        }

        internal void MostrarInicio()
        {
            while (historial.Count > 0) DiferirDescarte(historial.Pop());
            if (paginaActual != inicioCliente)
            {
                inicioCliente.Cargar(IDUsuario);
                Mostrar(inicioCliente, false);
            }
            else { ActualizarActivo(inicioCliente); MarcarEstadoAtras(); }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData != Keys.Escape) return base.ProcessCmdKey(ref msg, keyData);
            if (paginaActual is Componentes.HostFormularioCliente host)
            {
                if (host.Pantalla is frmPago pago) pago.CancelarPago();
                else if (host.Pantalla is FrmCompraCliente armador) armador.VolverDesdeArmador();
                else VolverPagina();
            }
            return true;
        }

        internal void CerrarSesion()
        {
            LiberarPagoDe(paginaActual);
            while (historial.Count > 0) DiferirDescarte(historial.Pop());
            if (paginaActual != inicioCliente)
            {
                contenido.Controls.Remove(paginaActual);
                DiferirDescarte(paginaActual);
            }
            paginaActual = inicioCliente;
            contenido.Controls.Remove(inicioCliente);
            NavegacionCliente.Desregistrar(this);
            GestorSesion.Instance.Cerrar();
            var acceso = new frmInicio();
            acceso.Show();
            Hide();
        }

        private void ActualizarActivo(Control pagina)
        {
            Button boton = btnInicio;
            Componentes.HostFormularioCliente host = pagina as Componentes.HostFormularioCliente;
            string tipo = host?.Pantalla.GetType().Name;
            if (tipo == "frmEventosCliente" || tipo == "FrmCompraCliente" || tipo == "frmPago" || tipo == "frmConfirmacion") boton = btnEventos;
            else if (tipo == "frmHistorialCliente") boton = btnHistorial;
            else if (tipo == "frmSuscripcion") boton = btnSuscripcion;
            else if (tipo == "frmCrearUsuario") boton = null;
            else if (tipo == "frmCambiarContraseña") boton = btnCambiarContrasena;
            MarcarActivo(boton);
        }

        private void MarcarActivo(Button boton)
        {
            foreach (var par in new[] {
                new { Boton = (Button)btnInicio, Texto = "Inicio" },
                new { Boton = (Button)btnEventos, Texto = "Eventos disponibles" },
                new { Boton = (Button)btnHistorial, Texto = "Mis entradas" },
                new { Boton = (Button)btnSuscripcion, Texto = "Mi suscripción" },
                new { Boton = (Button)btnCambiarContrasena, Texto = "Cambiar contraseña" } })
            {
                par.Boton.Text = par.Texto;
                ((Componentes.BotonTematico)par.Boton).MarcarOpcionActual(par.Boton == boton);
            }
            navegacionActiva = boton;
        }

        private void MarcarEstadoAtras()
        {
            if (btnAtras != null) btnAtras.Enabled = historial.Count > 0 || paginaActual != inicioCliente;
        }

        private void btnInicio_Click(object sender, EventArgs e) { MostrarInicio(); }

        private void btnEventos_Click(object sender, EventArgs e) => AbrirCatalogo();

        private void AbrirCatalogo(Entidades.Evento evento = null)
        {
            var pantalla = new frmEventosCliente { IDUsuario = IDUsuario, NombreUsuario = NombreUsuario };
            if (NavegacionCliente.Activa) AbrirDesdeMenu(pantalla);
            else AbrirSecundaria(pantalla);
            if (evento != null) pantalla.ElegirEvento(evento);
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            var pantalla = new frmHistorialCliente { NombreUsuario = NombreUsuario, IDUsuario = IDUsuario };
            if (NavegacionCliente.Activa) AbrirDesdeMenu(pantalla);
            else AbrirSecundaria(pantalla);
        }

        private void btnSuscripcion_Click(object sender, EventArgs e)
        {
            var pantalla = new frmSuscripcion { NombreUsuario = NombreUsuario, IDUsuario = IDUsuario };
            if (NavegacionCliente.Activa) AbrirDesdeMenu(pantalla);
            else AbrirSecundaria(pantalla);
        }

        private void btnAtras_Click(object sender, EventArgs e) { VolverPagina(); }

        private void lblvolver_Click(object sender, EventArgs e)
        {
            if (NavegacionCliente.Activa) CerrarSesion();
            else
            {
                GestorSesion.Instance.Cerrar();
                var acceso = new frmInicio();
                acceso.Show();
                Hide();
            }
        }
    }
}
