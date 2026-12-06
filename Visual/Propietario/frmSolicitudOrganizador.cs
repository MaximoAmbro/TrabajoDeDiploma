using System;
using System.Drawing;
using System.IO;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using Entidades;
using Negocio;

namespace Visual
{
    public sealed class frmSolicitudOrganizador : FormularioEventAura
    {
        private const string AvisoCambioPerfil = "Si aprueban la solicitud, tu perfil cambia a Organizador y perdés acceso a tus entradas y a tu suscripción de Cliente. Cada cuenta tiene un solo perfil (RN-05).";
        private const string EtiquetaAceptacion = "Entiendo y quiero continuar";
        private const string ErrorConsentimiento = "Confirmá que entendés el cambio de perfil antes de enviar la solicitud.";
        private readonly CheckBox aceptoPerfil = new CheckBox { Name = "aceptoPerfil", Text = EtiquetaAceptacion };
        private const int EspacioErrorCuit = Tema.Espacio.L;
        private readonly Web.PanelWeb solicitudWeb = new Web.PanelWeb { Name = "solicitudOrganizadorWeb", Visible = false };
        private const int Margen = Tema.Espacio.XXL;
        private const int AnchoColumna = (900 - 2 * Margen - Tema.Espacio.XL) / 2;
        private const int ColumnaDerecha = Margen + AnchoColumna + Tema.Espacio.XL;
        private const int AnchoBotonTelefono = (AnchoColumna - Tema.Espacio.S) / 2;
        private readonly TextBox responsable = Campo();
        private readonly TextBox cuit = Campo();
        private readonly TextBox telefono = Campo();
        private readonly TextBox codigo = Campo();
        private readonly TextBox local = Campo();
        private readonly TextBox direccion = Campo();
        private readonly NumericUpDown capacidad = new NumericUpDown { Minimum = 1, Maximum = GestorLocales.CapacidadMaxima, Value = 500 };
        private readonly TextBox cbu = Campo();
        private readonly Label archivo = new Label { AutoSize = true, Text = "No seleccionaste documentación." };
        private byte[] imagen;
        private string nombreArchivo;
        private readonly Componentes.EtiquetaAyuda estadoEnvioTelefono = new Componentes.EtiquetaAyuda { Name="estadoEnvioTelefono", Location=new Point(ColumnaDerecha, 284 + EspacioErrorCuit), Size=new Size(AnchoColumna,44) };

        public frmSolicitudOrganizador()
        {
            GestorSesion.Instance.RequerirUsuario(GestorSesion.Instance.UsuarioActual?.Id ?? 0);
            responsable.Name = "responsable"; cuit.Name = "cuit"; codigo.Name = "codigo";
            local.Name = "local"; direccion.Name = "direccion"; cbu.Name = "cbu"; capacidad.Name = "capacidad";
            telefono.Name = "telefono";
            cuit.TextChanged += (s, e) => ValidacionCampo.Limpiar(cuit);
            if (GestorSesion.Instance.UsuarioActual.TipoUsuario != "Cliente")
                throw new ReglaNegocioException("RN-50", "La solicitud de Organizador está disponible para cuentas Cliente.");
            Text = "Solicitar perfil de Organizador"; StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(900, 628 + EspacioErrorCuit); MaximizeBox = false;
            var titulo = new Componentes.EtiquetaTitulo { Text = "Solicitá ser Organizador", Location = new Point(Margen, 64), Size = new Size(500, 40) };
            Controls.Add(titulo);
            Agregar("Responsable · nombre completo", responsable, Margen, 104);
            Agregar("CUIT (11 dígitos)", cuit, ColumnaDerecha, 104);
            Agregar("Teléfono argentino", telefono, Margen, 172 + EspacioErrorCuit);
            Agregar("Código de verificación", codigo, ColumnaDerecha, 172 + EspacioErrorCuit);
            var enviar = new Componentes.BotonSecundario { Name = "btnEnviarCodigoTelefono", Text = "Enviar código", Location = new Point(ColumnaDerecha, 244 + EspacioErrorCuit), Size = new Size(AnchoBotonTelefono, Tema.AltoBoton) };
            var confirmar = new Componentes.BotonSecundario { Text = "Confirmar teléfono", Location = new Point(ColumnaDerecha + AnchoBotonTelefono + Tema.Espacio.S, 244 + EspacioErrorCuit), Size = new Size(AnchoBotonTelefono, Tema.AltoBoton) };
            enviar.Click += (s,e)=>EnviarCodigo(enviar);
            confirmar.Click += (s,e)=>Ejecutar(()=>GestorSolicitudesOrganizador.Instance.ConfirmarCodigoTelefono(telefono.Text,codigo.Text), "Teléfono verificado.", confirmar);
            Controls.AddRange(new Control[] { enviar, confirmar, estadoEnvioTelefono });
            Controls.Add(new Componentes.EtiquetaEncabezado { Text = "DATOS DEL LOCAL", Location = new Point(Margen, 272 + EspacioErrorCuit), Size = new Size(240, 24), AutoSize = false });
            Agregar("Nombre del local", local, Margen, 332 + EspacioErrorCuit);
            Agregar("Dirección", direccion, ColumnaDerecha, 332 + EspacioErrorCuit);
            Agregar("Capacidad", capacidad, Margen, 400 + EspacioErrorCuit);
            Agregar("CBU de 22 dígitos o alias", cbu, ColumnaDerecha, 400 + EspacioErrorCuit);
            var adjuntar = new Componentes.BotonSecundario { Text = "Adjuntar documentación", Location = new Point(Margen, 468 + EspacioErrorCuit), Size = new Size(AnchoColumna, Tema.AltoBoton) };
            archivo.AutoSize = false;
            archivo.TextAlign = ContentAlignment.MiddleLeft;
            archivo.Location = new Point(ColumnaDerecha, adjuntar.Top);
            archivo.Size = new Size(AnchoColumna, Tema.AltoBoton);
            adjuntar.Click += Adjuntar;
            var nota = new Componentes.EtiquetaAyuda { Text = "La identidad externa se simula por formato; la aprobación final la realiza una persona administradora.", Location = new Point(Margen, 516 + EspacioErrorCuit), Size = new Size(820, 50) };
            var enviarSolicitud = new Componentes.BotonPrimario { Text = "Enviar solicitud", Location = new Point(ColumnaDerecha + AnchoBotonTelefono + Tema.Espacio.S, 576 + EspacioErrorCuit), Size = new Size(AnchoBotonTelefono, Tema.AltoBoton) };
            enviarSolicitud.Click += (s, e) => CrearSolicitud(aceptaPerfil: aceptoPerfil.Checked);
            aceptoPerfil.CheckedChanged += (s, e) => ValidacionCampo.Limpiar(aceptoPerfil);
            var avisoPerfil = new Componentes.EtiquetaAyuda { Text = AvisoCambioPerfil, Size = new Size(820, 36) };
            var cancelar = new Componentes.BotonSecundario { Text = "Cerrar", Location = new Point(ColumnaDerecha, 576 + EspacioErrorCuit), Size = new Size(AnchoBotonTelefono, Tema.AltoBoton) };
            cancelar.Click += (s,e)=>Close();
            Controls.AddRange(new Control[] { adjuntar, archivo, nota, avisoPerfil, aceptoPerfil, enviarSolicitud, cancelar });
            AutoScaleDimensions = new SizeF(96, 96);
            AutoScaleMode = AutoScaleMode.Dpi;
            Shown += (s, e) =>
            {
                Tema.AplicarFondoDeFormulario(this);
                archivo.BackColor = Tema.Fondo;
                archivo.ForeColor = Tema.TextoSecundario;
                int espacio = Disposicion.Pixeles(this, Tema.Espacio.S);
                nota.Top = Math.Max(nota.Top, archivo.Bottom + espacio);
                nota.Height = nota.GetPreferredSize(new Size(nota.Width, 0)).Height;
                avisoPerfil.Location = new Point(nota.Left, nota.Bottom + espacio);
                avisoPerfil.Height = avisoPerfil.GetPreferredSize(new Size(avisoPerfil.Width, 0)).Height;
                aceptoPerfil.SetBounds(nota.Left, avisoPerfil.Bottom + espacio, nota.Width, Disposicion.Pixeles(this, Tema.AltoCampo));
                enviarSolicitud.Top = Math.Max(enviarSolicitud.Top,
                    aceptoPerfil.Bottom + Disposicion.Pixeles(this, Tema.Espacio.XL));
                cancelar.Top = enviarSolicitud.Top;
                ClientSize = new Size(ClientSize.Width, Math.Max(ClientSize.Height, enviarSolicitud.Bottom + espacio));
                ReconfigurarTeclado();
                solicitudWeb.Actualizar(new { capacidad = capacidad.Value, maximo = capacidad.Maximum, adjunto = archivo.Text,
                    avisoPerfil = AvisoCambioPerfil, etiquetaAceptacion = EtiquetaAceptacion });
                solicitudWeb.CargarFormulario(this, titulo, "solicitud-organizador.html");
            };
            solicitudWeb.Escape += () => Close();
            solicitudWeb.Mensaje += json => RecibirMensajeWeb(json, enviar, confirmar, adjuntar);
        }

        private sealed class MensajeWeb
        {
            public string tipo { get; set; }
            public string responsable { get; set; }
            public string cuit { get; set; }
            public string telefono { get; set; }
            public string codigo { get; set; }
            public string local { get; set; }
            public string direccion { get; set; }
            public string capacidad { get; set; }
            public string cbu { get; set; }
            public bool aceptaPerfil { get; set; }
        }

        private void RecibirMensajeWeb(string json, Button enviar, Button confirmar, Button adjuntar)
        {
            MensajeWeb mensaje = new JavaScriptSerializer().Deserialize<MensajeWeb>(json);
            if (mensaje == null) return;
            responsable.Text = mensaje.responsable ?? "";
            cuit.Text = mensaje.cuit ?? "";
            telefono.Text = mensaje.telefono ?? "";
            codigo.Text = mensaje.codigo ?? "";
            local.Text = mensaje.local ?? "";
            direccion.Text = mensaje.direccion ?? "";
            cbu.Text = mensaje.cbu ?? "";
            switch (mensaje.tipo)
            {
                case "cerrar": Close(); return;
                case "enviar":
                    EnviarCodigo(enviar);
                    solicitudWeb.Actualizar(new { estadoTelefono = estadoEnvioTelefono.Text });
                    break;
                case "confirmar":
                    Ejecutar(() => GestorSolicitudesOrganizador.Instance.ConfirmarCodigoTelefono(telefono.Text, codigo.Text),
                        "Teléfono verificado.", confirmar);
                    solicitudWeb.Actualizar(new { estadoTelefono = estadoEnvioTelefono.Text });
                    break;
                case "adjuntar":
                    Adjuntar(adjuntar, EventArgs.Empty);
                    solicitudWeb.Actualizar(new { adjunto = imagen != null ? archivo.Text : "No seleccionaste documentación." });
                    break;
                case "solicitar": CrearSolicitud(mensaje.capacidad ?? "", mensaje.aceptaPerfil); break;
            }
        }

        private void EnviarCodigo(Button boton)
        {
            try
            {
                using (Avisos.Esperar(this, boton))
                    GestorSolicitudesOrganizador.Instance.EnviarCodigoTelefono(telefono.Text);
                estadoEnvioTelefono.Text = "Si el teléfono es válido, guardamos un SMS simulado fuera de EventAura. Abrí el archivo del mensaje para continuar.";
            }
            catch (ReglaNegocioException ex) { estadoEnvioTelefono.Text = ex.Message; }
            catch (Exception ex) { estadoEnvioTelefono.Text = ManejadorErrores.MensajeParaUsuario(ex); }
        }

        private static TextBox Campo() => new TextBox { AutoSize = false };
        private void Agregar(string etiqueta, Control control, int x, int y)
        {
            var rotulo = new Componentes.EtiquetaRotulo { Text = etiqueta, AutoSize = true, Location = new Point(x, y) };
            control.Location = new Point(x, y + Tema.Espacio.XXL);
            control.Size = new Size(AnchoColumna, Tema.AltoCampo);
            Controls.AddRange(new[] { rotulo, control });
            Shown += (s, e) => ColocarRotulo(rotulo, control);
        }
        private void Adjuntar(object sender, EventArgs e)
        {
            using (var dialogo = new OpenFileDialog { Filter = "Imágenes PNG o JPEG|*.png;*.jpg;*.jpeg", Title = "Elegí la documentación" })
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                try { using (var stream = File.OpenRead(dialogo.FileName)) imagen = ImagenEventoCodec.Preparar(stream); nombreArchivo = Path.GetFileName(dialogo.FileName); archivo.Text = "Documentación adjunta y validada."; }
            catch (Exception ex) { imagen = null; Avisos.Error(this, ManejadorErrores.MensajeParaUsuario(ex)); }
            }
        }
        private void CrearSolicitud(string capacidadWeb = null, bool aceptaPerfil = false)
        {
            string numero = cuit.Text.Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(numero, @"\A(?:[0-9]{11}|[0-9]{2}-[0-9]{8}-[0-9])\z") ||
                !GestorSolicitudesOrganizador.CuitValido(numero))
            {
                if (solicitudWeb.Preparado)
                    solicitudWeb.Actualizar(new { campo = "cuit", error = GestorSolicitudesOrganizador.MensajeCuitInvalido });
                else
                {
                    int ancho = ClientSize.Width - cuit.Left - Disposicion.Pixeles(this, Tema.Espacio.XXL);
                    ValidacionCampo.Mostrar(cuit, GestorSolicitudesOrganizador.MensajeCuitInvalido, ancho);
                    cuit.Focus();
                }
                return;
            }
            if (capacidadWeb != null)
            {
                int cantidad;
                if (!int.TryParse(capacidadWeb, out cantidad) || cantidad < capacidad.Minimum || cantidad > capacidad.Maximum)
                {
                    solicitudWeb.Actualizar(new { campo = "capacidad", error = cantidad > capacidad.Maximum
                        ? GestorLocales.MensajeCapacidadMaxima : "Ingresá una capacidad entera mayor que cero." });
                    return;
                }
                capacidad.Value = cantidad;
            }
            if (!aceptaPerfil)
            {
                if (solicitudWeb.Preparado)
                    solicitudWeb.Actualizar(new { campo = "acepto-perfil", error = ErrorConsentimiento });
                else
                {
                    ValidacionCampo.Mostrar(aceptoPerfil, ErrorConsentimiento);
                    aceptoPerfil.Focus();
                }
                return;
            }
            try
            {
                GestorSolicitudesOrganizador.Instance.Solicitar(new SolicitudOrganizador { Responsable=responsable.Text, Cuit=cuit.Text, Telefono=telefono.Text,
                    NombreLocal=local.Text, Direccion=direccion.Text, Capacidad=(int)capacidad.Value, CbuAlias=cbu.Text, Documentacion=imagen, NombreArchivo=nombreArchivo });
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { Avisos.Error(this, ManejadorErrores.MensajeParaUsuario(ex)); }
        }
        private void Ejecutar(Action accion, string correcto, Control boton)
        {
            try
            {
                using (Avisos.Esperar(this, boton)) accion();
                if (solicitudWeb.Preparado) estadoEnvioTelefono.Text = correcto;
                else Avisos.Informativo(this, correcto);
            }
            catch (Exception ex)
            {
                string error = ManejadorErrores.MensajeParaUsuario(ex);
                if (solicitudWeb.Preparado) estadoEnvioTelefono.Text = error;
                else Avisos.Error(this, error);
            }
        }
    }
}
