using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Entidades;
using Negocio;

namespace Visual
{
    public sealed class frmSolicitudOrganizador : FormularioEventAura
    {
        private const int EspacioErrorCuit = Tema.Espacio.L;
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
            enviarSolicitud.Click += (s,e)=>CrearSolicitud();
            var cancelar = new Componentes.BotonSecundario { Text = "Cerrar", Location = new Point(ColumnaDerecha, 576 + EspacioErrorCuit), Size = new Size(AnchoBotonTelefono, Tema.AltoBoton) };
            cancelar.Click += (s,e)=>Close();
            Controls.AddRange(new Control[] { adjuntar, archivo, nota, enviarSolicitud, cancelar });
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
                enviarSolicitud.Top = Math.Max(enviarSolicitud.Top, nota.Bottom + espacio);
                cancelar.Top = enviarSolicitud.Top;
                ClientSize = new Size(ClientSize.Width, Math.Max(ClientSize.Height, enviarSolicitud.Bottom + espacio));
                ReconfigurarTeclado();
            };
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
        private void CrearSolicitud()
        {
            string numero = cuit.Text.Trim();
            if (!System.Text.RegularExpressions.Regex.IsMatch(numero, @"\A(?:[0-9]{11}|[0-9]{2}-[0-9]{8}-[0-9])\z") ||
                !GestorSolicitudesOrganizador.CuitValido(numero))
            {
                int ancho = ClientSize.Width - cuit.Left - Disposicion.Pixeles(this, Tema.Espacio.XXL);
                ValidacionCampo.Mostrar(cuit, GestorSolicitudesOrganizador.MensajeCuitInvalido, ancho);
                cuit.Focus();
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
            try { using (Avisos.Esperar(this, boton)) accion(); Avisos.Informativo(this, correcto); }
            catch (Exception ex) { Avisos.Error(this, ManejadorErrores.MensajeParaUsuario(ex)); }
        }
    }
}
