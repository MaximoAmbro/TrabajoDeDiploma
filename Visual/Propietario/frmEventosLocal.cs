using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Visual.Propietario;

namespace Visual.Vendedor
{
    public partial class frmEventosLocal : FormularioEventAura
    {
        public int IDUsuario; public int IDlocal;
        public string NombreLocal { get; set; } public string NombreUsuario { get; set; }
        private Componentes.EstadoVacio estadoSinEventos;
        private const string ConfirmacionBorrador = "Evento guardado como borrador. Agregale un sector para publicarlo.";
        private string avisoBorradorWeb;
        private readonly Componentes.EtiquetaAyuda avisoBorradorNativo = new Componentes.EtiquetaAyuda
            { Name = "avisoBorradorNativo", Visible = false, AccessibleRole = AccessibleRole.Alert, Padding = new Padding(8) };
        private readonly Web.PanelWeb eventosWeb = new Web.PanelWeb { Name = "eventosLocalWeb", Dock = DockStyle.None, Visible = false };
        private readonly Label avisoWeb = new Label { Name = "avisoEventosLocalWeb", AutoSize = true, ForeColor = Tema.TextoSecundario, Text = "Vista web no disponible. Se muestra la lista de Windows Forms.", Visible = false };
        public frmEventosLocal()
        {
            InitializeComponent();
            Shown += (s, e) =>
            {
                DistribuirContenidoEventos();
                estadoSinEventos.AjustarA(dgvEventos);
                dgvEventos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                AjustarWebEventos();
                eventosWeb.Cargar("gestion.html");
            };
            Controls.Add(eventosWeb);
            Controls.Add(avisoWeb);
            Tema.EstiloAviso(avisoBorradorNativo, error: false);
            Controls.Add(avisoBorradorNativo);
            eventosWeb.VistaLista += ActualizarVistaEventos;
            eventosWeb.VistaNoDisponible += ActualizarVistaEventos;
            eventosWeb.Escape += VolverAMisLocales;
            eventosWeb.Mensaje += RecibirMensajeEventos;
            SizeChanged += (s, e) => { DistribuirContenidoEventos(); AjustarWebEventos(); };
            AcceptButton = btnAgregarEvento;
            dgvEventos.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && AcceptButton is Button boton && boton.Enabled)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    boton.PerformClick();
                }
            };
            estadoSinEventos = new Componentes.EstadoVacio { Name = "estadoSinEventos", Visible = false };
            estadoSinEventos.AjustarA(dgvEventos);
            estadoSinEventos.Cargar("Todavía no hay eventos en este local. Creá uno para empezar a ofrecer entradas.", "Agregar evento");
            estadoSinEventos.Accion += () => AgregarEvento();
            Controls.Add(estadoSinEventos);
        }

        private void DistribuirContenidoEventos()
        {
            if (!IsHandleCreated || IsDisposed) return;
            ColocarTitulo(label2);
            int margen = Disposicion.Pixeles(this, Tema.Espacio.XXL);
            Disposicion.AlinearGrupo(btnVolver, btnEliminarEvento, btnAdministrarEvento, btnAgregarEvento);
            ClientSize = new System.Drawing.Size(Math.Max(ClientSize.Width, btnAgregarEvento.Right + margen), ClientSize.Height);
            btnVolver.Top = btnEliminarEvento.Top = btnAdministrarEvento.Top = btnAgregarEvento.Top =
                Math.Max(label2.Bottom + margen, ClientSize.Height - margen - btnVolver.Height);
            int finalEncabezado = label2.Bottom;
            if (!string.IsNullOrWhiteSpace(NombreLocal))
            {
                lblNombre.Font = Tema.Cuerpo;
                lblNombre.Left = label2.Left;
                lblNombre.Top = label2.Bottom + Disposicion.Pixeles(this, Tema.Espacio.S);
                lblNombre.Height = lblNombre.GetPreferredSize(new System.Drawing.Size(lblNombre.Width, 0)).Height;
                finalEncabezado = lblNombre.Bottom;
            }
            int separacion = Disposicion.Pixeles(this, Tema.Espacio.XL);
            if (avisoBorradorNativo.Visible)
            {
                int ancho = Math.Max(1, ClientSize.Width - margen - dgvEventos.Left);
                avisoBorradorNativo.SetBounds(dgvEventos.Left, finalEncabezado + Disposicion.Pixeles(this, Tema.Espacio.S),
                    ancho, avisoBorradorNativo.GetPreferredSize(new Size(ancho, 0)).Height);
                finalEncabezado = avisoBorradorNativo.Bottom;
            }
            dgvEventos.Top = finalEncabezado + separacion;
            Disposicion.ExtenderGrilla(dgvEventos, btnVolver);
            estadoSinEventos?.AjustarA(dgvEventos);
        }

        private void frmEventosLocal_Load(object sender, EventArgs e)
        {
            CargaEventos();
        }

        // RN-11: si el evento tiene entradas vendidas, Eliminar lo rechaza y se ofrece suspenderlo.
        private void btnEliminarEvento_Click(object sender, EventArgs e) => EliminarEvento();

        private void EliminarEvento()
        {
            if (dgvEventos.CurrentRow == null)
            {
                Avisos.Informativo(this, "Elegí un evento para administrarlo.");
                return;
            }

            int idEvento = Convert.ToInt32(dgvEventos.CurrentRow.Cells["ID"].Value);
            string nombre = Convert.ToString(dgvEventos.CurrentRow.Cells["Nombre"].Value);
            if (DialogoEventAura.Confirmar(this, "Eliminar evento",
                $"¿Eliminar el evento «{nombre}»? Esta acción no se puede deshacer.",
                "Eliminar evento", "Volver", true) != DialogResult.Yes)
            {
                return;
            }
            try
            {
                GestorEventos.Instance.Eliminar(idEvento);
            }
            catch (ReglaNegocioException ex)
            {
                DialogResult respuesta = DialogoEventAura.Confirmar(this, "Suspender evento",
                    ex.Message + "\n\n¿Querés suspenderlo?", "Suspender evento", "Volver", true);
                if (respuesta == DialogResult.Yes)
                {
                    GestorEventos.Instance.Suspender(idEvento);
                }
            }
            catch (InvalidOperationException ex)
            {
                Avisos.Informativo(this, ex.Message);
            }
            CargaEventos();
        }

        // --------------------------------------LLAMADO A OTROS FORMULARIOS--------------------------------------
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData != Keys.Escape) return base.ProcessCmdKey(ref msg, keyData);
            VolverAMisLocales();
            return true;
        }

        private void btnVolver_Click(object sender, EventArgs e) => VolverAMisLocales();

        private void VolverAMisLocales()
        {
            if (VolverALaVentanaOrigen()) return;
            frmMisLocales frm = new frmMisLocales();
            frm.NombreUsuario = NombreUsuario;
            frm.IDUsuario = IDUsuario;
            frm.Show(); this.Hide();
        }
        private void btnAgregarEvento_Click(object sender, EventArgs e) => AgregarEvento();

        private void AgregarEvento()
        {
            Propietario.frmAgregarEvento frm = new Propietario.frmAgregarEvento();
            frm.IDlocal = IDlocal;
            frm.NombreUsuario = NombreUsuario;
            frm.IDUsuario = IDUsuario;
            frm.NombreLocal = NombreLocal;
            AbrirSecundaria(frm);
        }
        private void btnAdministrarEvento_Click(object sender, EventArgs e) => AdministrarEvento();

        private void AdministrarEvento()
        {
            if (dgvEventos.CurrentRow == null)
            {
                Avisos.Informativo(this, "Elegí un evento para administrarlo.");
                return;
            }
            frmAdministrarEvento frm = new frmAdministrarEvento();
            int EventoSeleccionado = Convert.ToInt32(dgvEventos.CurrentRow.Cells["ID"].Value);
            frm.IDlocal = IDlocal;
            frm.IDUsuario = IDUsuario;
            frm.NombreUsuario = NombreUsuario;
            frm.NombreLocal = NombreLocal;
            frm.IDEvento = EventoSeleccionado;
            frm.NombreEvento = Convert.ToString(dgvEventos.CurrentRow.Cells["Nombre"].Value);
            AbrirSecundaria(frm);

        }


        // --------------------------------Funciones--------------------------------
        public void CargaEventos()
        {
            lblNombre.Text = NombreLocal;
            var eventos = GestorEventos.Instance.PorLocal(IDlocal);
            dgvEventos.DataSource = eventos
                .Select(ev => new { ID = ev.Id, ev.Nombre, ev.Fecha, ev.Estado, MotivoDelRechazo = ev.MotivoRechazo })
                .ToList();
            dgvEventos.Visible = eventos.Count > 0;
            estadoSinEventos.Visible = eventos.Count == 0;
            if (dgvEventos.Columns.Contains("ID")) dgvEventos.Columns["ID"].Visible = false;
            dgvEventos.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvEventos.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            if (dgvEventos.Columns.Contains("MotivoDelRechazo")) dgvEventos.Columns["MotivoDelRechazo"].HeaderText = "Motivo del rechazo";
            ActualizarModeloEventos(eventos);
        }

        internal void ConfirmarBorrador()
        {
            avisoBorradorNativo.Text = ConfirmacionBorrador;
            avisoBorradorWeb = ConfirmacionBorrador;
            ActualizarVistaEventos();
            ActualizarModeloEventos();
        }

        private void AjustarWebEventos()
        {
            if (eventosWeb == null || IsDisposed) return;
            int arriba = label2.Top;
            int margen = Disposicion.Pixeles(this, Tema.Espacio.XXL);
            eventosWeb.SetBounds(dgvEventos.Left, arriba,
                Math.Max(1, ClientSize.Width - dgvEventos.Left - margen),
                Math.Max(1, ClientSize.Height - arriba - margen));
            avisoWeb.Location = new Point(dgvEventos.Left, Math.Max(0, dgvEventos.Top - avisoWeb.Height));
        }

        private void ActualizarVistaEventos()
        {
            bool web = eventosWeb.Preparado;
            label2.Text = "Eventos del local";
            label2.Visible = !web;
            lblNombre.Visible = !web && !string.IsNullOrWhiteSpace(NombreLocal);
            btnVolver.Visible = btnEliminarEvento.Visible = btnAdministrarEvento.Visible = btnAgregarEvento.Visible = !web;
            eventosWeb.Visible = web;
            avisoWeb.Visible = eventosWeb.InicializacionTerminada && !web;
            avisoBorradorNativo.Visible = !web && avisoBorradorNativo.Text.Length > 0;
            DistribuirContenidoEventos();
            dgvEventos.TabStop = !web;
            dgvEventos.Visible = dgvEventos.Rows.Count > 0;
            estadoSinEventos.Visible = !web && dgvEventos.Rows.Count == 0;
            if (web) eventosWeb.BringToFront(); else avisoWeb.BringToFront();
        }

        private void ActualizarModeloEventos(System.Collections.Generic.IEnumerable<Entidades.Evento> origen = null)
        {
            var eventos = origen?.ToArray() ?? GestorEventos.Instance.PorLocal(IDlocal).ToArray();
            int? seleccionado = dgvEventos.CurrentRow == null || !dgvEventos.Columns.Contains("ID")
                ? (int?)null : Convert.ToInt32(dgvEventos.CurrentRow.Cells["ID"].Value);
            eventosWeb.Actualizar(new { vista = "eventosLocal", local = NombreLocal, seleccionado, aviso = avisoBorradorWeb,
                eventos = eventos.Select(e => new { id = e.Id, nombre = e.Nombre,
                    fecha = e.Fecha.ToString("dd/MM/yyyy HH:mm"), estado = e.Estado,
                    motivo = e.MotivoRechazo }).ToArray() });
            if (eventosWeb.Preparado) avisoBorradorWeb = null;
        }

        private void RecibirMensajeEventos(string texto)
        {
            var tipo = System.Text.RegularExpressions.Regex.Match(texto ?? "", "\\\"tipo\\\"\\s*:\\s*\\\"([^\\\"]*)\\\"");
            if (!tipo.Success) return;
            if (tipo.Groups[1].Value == "accionEventoLocal")
            {
                string accion = System.Text.RegularExpressions.Regex.Match(texto, "\\\"accion\\\"\\s*:\\s*\\\"([^\\\"]*)\\\"").Groups[1].Value;
                if (accion == "volver") { VolverAMisLocales(); return; }
                if (accion == "agregar") { AgregarEvento(); return; }
                var seleccionado = System.Text.RegularExpressions.Regex.Match(texto, "\\\"id\\\"\\s*:\\s*(\\d+)");
                if (!seleccionado.Success || !int.TryParse(seleccionado.Groups[1].Value, out int id)) return;
                var filaElegida = dgvEventos.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => Convert.ToInt32(r.Cells["ID"].Value) == id);
                if (filaElegida == null) return;
                filaElegida.Selected = true; dgvEventos.CurrentCell = filaElegida.Cells["Nombre"];
                if (accion == "administrar") AdministrarEvento();
                else if (accion == "eliminar") EliminarEvento();
                return;
            }
            if (tipo.Groups[1].Value == "agregar") { AgregarEvento(); return; }
            var idEventoMatch = System.Text.RegularExpressions.Regex.Match(texto, "\\\"id\\\"\\s*:\\s*(\\d+)");
            if (tipo.Groups[1].Value != "eventoLocal" || !idEventoMatch.Success || !int.TryParse(idEventoMatch.Groups[1].Value, out int eventoId)) return;
            var fila = dgvEventos.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => Convert.ToInt32(r.Cells["ID"].Value) == eventoId);
            if (fila != null) { fila.Selected = true; dgvEventos.CurrentCell = fila.Cells["Nombre"]; }
            ActualizarModeloEventos();
        }
    }
}
