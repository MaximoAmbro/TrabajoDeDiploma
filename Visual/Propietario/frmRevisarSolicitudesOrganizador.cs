using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Entidades;
using Negocio;

namespace Visual
{
    public sealed class frmRevisarSolicitudesOrganizador : FormularioEventAura
    {
        private readonly Componentes.EtiquetaAyuda ayuda = new Componentes.EtiquetaAyuda
        {
            Text = "Escribí un motivo antes de aprobar o rechazar.",
            Location = new Point(340, 380),
            Size = new Size(600, 28)
        };
        private readonly ListBox pendientes = new ListBox { Location=new Point(20,70), Size=new Size(300,500) };
        private readonly Label detalle = new Label { Location=new Point(340,70), Size=new Size(430,288) };
        private readonly PictureBox documento = new PictureBox { Location=new Point(790,70), Size=new Size(360,260), SizeMode=PictureBoxSizeMode.Zoom, BorderStyle=BorderStyle.FixedSingle };
        private readonly TextBox motivo = new TextBox { Location=new Point(340,410), Size=new Size(810,80), Multiline=true, MaxLength=200 };
        private readonly Button aprobar = new Componentes.BotonPrimario { Text="Aprobar y crear local", Location=new Point(340,520), Size=new Size(230,44) };
        private readonly Button rechazar = new Componentes.BotonPeligro { Text="Rechazar", Location=new Point(585,520), Size=new Size(150,44) };
        private readonly Componentes.EtiquetaAyuda estadoRevision = new Componentes.EtiquetaAyuda { Name="estadoRevisionSolicitud", Location=new Point(340,572), Size=new Size(810,32) };
        private readonly Componentes.EstadoVacio estadoSinSolicitudes = new Componentes.EstadoVacio { Name="estadoSinSolicitudes", Visible=false };
        public frmRevisarSolicitudesOrganizador()
        {
            GestorSesion.Instance.RequerirAdministrador();
            Text="Solicitudes de Organizador"; StartPosition=FormStartPosition.CenterParent; ClientSize=new Size(1180,620); MinimumSize=new Size(1180,620);
            Controls.Add(new Componentes.EtiquetaTitulo { Text="Revisión de solicitudes", Location=new Point(20,18), Size=new Size(500,48) });
            Controls.AddRange(new Control[]{pendientes,detalle,documento,motivo,aprobar,rechazar,estadoRevision});
            Controls.Add(ayuda);
            pendientes.AccessibleName = "Solicitudes pendientes";
            motivo.AccessibleName = "Motivo de la revisión";
            pendientes.Font = Tema.Cuerpo;
            pendientes.BackColor = Tema.Superficie;
            pendientes.ForeColor = Tema.Texto;
            pendientes.BorderStyle = BorderStyle.FixedSingle;
            pendientes.IntegralHeight = false;
            pendientes.DrawMode = DrawMode.OwnerDrawFixed;
            pendientes.DrawItem += DibujarSolicitud;
            Shown += (s, e) => pendientes.ItemHeight = Disposicion.Pixeles(pendientes, Tema.AltoCampo);
            estadoSinSolicitudes.AjustarA(pendientes);
            estadoSinSolicitudes.Cargar("Todavía no hay solicitudes pendientes. Cuando una persona pida ser Organizador, vas a poder revisarla acá.", "Actualizar");
            estadoSinSolicitudes.Accion += Cargar;
            Controls.Add(estadoSinSolicitudes);
            pendientes.SelectedIndexChanged+=(s,e)=>MostrarSeleccion();
            aprobar.Click+=(s,e)=>Revisar(true); rechazar.Click+=(s,e)=>Revisar(false);
            Load+=(s,e)=>Cargar();
        }
        private void DibujarSolicitud(object sender, DrawItemEventArgs e)
        {
            bool seleccionada = (e.State & DrawItemState.Selected) != 0;
            using (var fondo = new SolidBrush(seleccionada ? Tema.Texto : Tema.Superficie))
                e.Graphics.FillRectangle(fondo, e.Bounds);
            if (e.Index < 0) return;
            var area = e.Bounds;
            area.Inflate(-Disposicion.Pixeles(pendientes, Tema.Espacio.S), 0);
            TextRenderer.DrawText(e.Graphics, pendientes.GetItemText(pendientes.Items[e.Index]), pendientes.Font,
                area, seleccionada ? Tema.Superficie : Tema.Texto, TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            e.DrawFocusRectangle();
        }

        private void Cargar()
        {
            pendientes.DataSource=null; pendientes.DataSource=GestorSolicitudesOrganizador.Instance.Pendientes();
            pendientes.DisplayMember="NombreLocal"; MostrarSeleccion();
            bool hayPendientes = pendientes.Items.Count > 0;
            pendientes.Visible = hayPendientes;
            estadoSinSolicitudes.Visible = !hayPendientes;
            if (!hayPendientes)
            {
                var area = estadoSinSolicitudes.Bounds;
                area.Width = ClientSize.Width - 2 * area.Left;
                estadoSinSolicitudes.Bounds = area;
            }
        }
        private SolicitudOrganizador Actual => pendientes.SelectedItem as SolicitudOrganizador;
        private void MostrarSeleccion()
        {
            var s = Actual;
            var imagenAnterior = documento.Image;
            documento.Image = null;
            imagenAnterior?.Dispose();
            motivo.Clear();
            estadoRevision.Text = string.Empty;
            bool seleccionada = s != null;
            aprobar.Visible = rechazar.Visible = motivo.Visible = detalle.Visible = documento.Visible =
                ayuda.Visible = seleccionada;
            if (!seleccionada) return;
            detalle.Text="Responsable: "+s.Responsable+Environment.NewLine+"CUIT: "+s.Cuit+Environment.NewLine+"Teléfono: "+s.Telefono+Environment.NewLine+
                "Local: "+s.NombreLocal+Environment.NewLine+"Dirección: "+s.Direccion+Environment.NewLine+"Capacidad: "+s.Capacidad+Environment.NewLine+"CBU / alias: "+s.CbuAlias;
            bool abierta = AbrirAdjunto(s.Documentacion);
            aprobar.Enabled = abierta;
            detalle.Text += Environment.NewLine + (abierta
                ? "Documentación adjunta: imagen disponible."
                : "No se pudo abrir la imagen adjunta. Podés rechazar la solicitud indicando el motivo.");
        }
        private bool AbrirAdjunto(byte[] datos)
        {
            if (datos == null || datos.Length == 0) return false;
            try
            {
                using (var stream = new MemoryStream(datos))
                using (var imagen = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true))
                    documento.Image = new Bitmap(imagen);
                return true;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is OutOfMemoryException ||
                ex is System.Runtime.InteropServices.ExternalException)
            {
                return false;
            }
        }

        private void Revisar(bool aprobarSolicitud)
        {
            var s=Actual; if(s==null)return;
            try
            {
                if(aprobarSolicitud)GestorSolicitudesOrganizador.Instance.Aprobar(s.Id,motivo.Text);
                else GestorSolicitudesOrganizador.Instance.Rechazar(s.Id,motivo.Text);
                Cargar();
                estadoRevision.Text = aprobarSolicitud ? "Solicitud aprobada y local creado." : "Solicitud rechazada con el motivo registrado.";
            }
            catch(ReglaNegocioException ex){estadoRevision.Text=ex.Message;}
            catch(Exception ex){estadoRevision.Text=ManejadorErrores.MensajeParaUsuario(ex);}
        }
    }
}
