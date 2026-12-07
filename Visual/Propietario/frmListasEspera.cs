using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Entidades;
using Negocio;

namespace Visual
{
    // RF-10 + CU-07: consulta de las listas de espera de los locales del Organizador, solo lectura.
    // Se elige un evento agotado y se ve la lista en el orden de RN-35.
    public partial class frmListasEspera : FormularioEventAura
    {
        public int IDUsuario;
        public string NombreUsuario;
        private Componentes.EstadoVacio estadoVacio;


        public frmListasEspera()
        {
            InitializeComponent();
            Shown += (s, e) =>
            {
                ColocarTitulo(label1);
                ColocarRotulo(lblEvento, cmbEventos);
                lblCantidad.Width = btnVolver.Left - lblCantidad.Left - Disposicion.Pixeles(this, Tema.Espacio.S);
            };
            estadoVacio = new Componentes.EstadoVacio { Name = "estadoListaVacia", Visible = false };
            estadoVacio.AjustarA(dgvLista);
            estadoVacio.Accion += () => btnVolver.PerformClick();
            Controls.Add(estadoVacio);
        }

        // Lo que muestra el combo de eventos.
        private sealed class ItemEvento
        {
            public Evento Evento;
            public bool Agotado;

            public override string ToString()
            {
                return $"{Evento.Nombre} · {Evento.Fecha:dd/MM/yyyy HH:mm}" + (Agotado ? " · agotado" : "");
            }
        }

        private void frmListasEspera_Load(object sender, EventArgs e)
        {
            dgvLista.Columns.Clear();
            dgvLista.AllowUserToAddRows = false;
            dgvLista.AllowUserToDeleteRows = false;
            dgvLista.AllowUserToResizeRows = false;
            dgvLista.ReadOnly = true;
            dgvLista.RowHeadersVisible = false;
            dgvLista.MultiSelect = false;
            dgvLista.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLista.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Tema.EstiloGrilla(dgvLista);
            dgvLista.DefaultCellStyle.SelectionBackColor = Tema.Fondo;
            dgvLista.DefaultCellStyle.SelectionForeColor = Tema.Texto;
            cmbEventos.DrawMode = DrawMode.OwnerDrawFixed;
            cmbEventos.DrawItem += DibujarEvento;
            dgvLista.Columns.Add("Posicion", "Posición");
            dgvLista.Columns.Add("Cliente", "Cliente");
            dgvLista.Columns.Add("Mail", "Mail");
            dgvLista.Columns.Add("Suscriptor", "Suscriptor");
            dgvLista.Columns.Add("FechaAlta", "Inscripto el");
            dgvLista.Columns["Posicion"].FillWeight = 50;
            dgvLista.Columns["Suscriptor"].FillWeight = 60;
            dgvLista.Columns["Posicion"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvLista.Columns["Suscriptor"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            foreach (DataGridViewColumn columna in dgvLista.Columns)
            {
                columna.SortMode = DataGridViewColumnSortMode.NotSortable;   // el orden es el de RN-35
            }

            CargarEventos();
        }

        private void DibujarEvento(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool seleccionado = (e.State & DrawItemState.Selected) != 0;
            using (var fondo = new System.Drawing.SolidBrush(seleccionado ? Tema.Fondo : Tema.Superficie))
                e.Graphics.FillRectangle(fondo, e.Bounds);
            string texto = cmbEventos.GetItemText(cmbEventos.Items[e.Index]);
            var area = Rectangle.Inflate(e.Bounds, -Disposicion.Pixeles(cmbEventos, Tema.Espacio.S), 0);
            TextRenderer.DrawText(e.Graphics, texto, Tema.Cuerpo, area, Tema.Texto,
                TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            if ((e.State & DrawItemState.Focus) != 0) e.DrawFocusRectangle();
        }

        // Eventos agotados de los locales del Organizador (RN-10). También los que ya no están
        // agotados pero conservan inscriptos, por ejemplo después de una devolución.
        private void CargarEventos()
        {
            cmbEventos.Items.Clear();
            foreach (Local local in GestorLocales.Instance.PorPropietario(IDUsuario))
            {
                foreach (Evento evento in GestorEventos.Instance.PorLocal(local.Id))
                {
                    bool agotado = GestorEventos.Instance.EstaAgotado(evento.Id);
                    if (agotado || GestorListaEspera.Instance.DeEvento(evento.Id).Count > 0)
                    {
                        cmbEventos.Items.Add(new ItemEvento { Evento = evento, Agotado = agotado });
                    }
                }
            }

            if (cmbEventos.Items.Count == 0)
            {
                cmbEventos.Enabled = false;
                lblCantidad.Text = "No hay eventos agotados ni listas de espera en tus locales.";
                estadoVacio.Cargar("Cuando un evento se agote y haya personas anotadas, vas a encontrar el orden de espera acá.", "Volver al panel");
                dgvLista.Visible = false;
                estadoVacio.Visible = true;
                return;
            }
            cmbEventos.SelectedIndex = 0;
        }

        private void cmbEventos_SelectedIndexChanged(object sender, EventArgs e)
        {
            ItemEvento item = cmbEventos.SelectedItem as ItemEvento;
            if (item != null)
            {
                CargarLista(item.Evento);
            }
        }

        // RN-35: el orden lo da GestorListaEspera; la posición es el número de fila.
        private void CargarLista(Evento evento)
        {
            dgvLista.Rows.Clear();
            List<ListaEspera> lista = GestorListaEspera.Instance.DeEvento(evento.Id);
            int posicion = 0;
            foreach (ListaEspera inscripcion in lista)
            {
                posicion++;
                dgvLista.Rows.Add(posicion,
                    GestorUsuarios.NombreCompleto(inscripcion.Usuario.Nombre, inscripcion.Usuario.Apellido),
                    inscripcion.Usuario.Mail,
                    inscripcion.ConSuscripcion ? "Sí" : "No",
                    inscripcion.FechaAlta.ToString("dd/MM/yyyy HH:mm"));
            }
            dgvLista.ClearSelection();
            dgvLista.Visible = lista.Count > 0;
            estadoVacio.Cargar("Todavía nadie se anotó en la lista de este evento. Cuando alguien se sume, vas a ver su posición acá.", "Volver al panel");
            estadoVacio.Visible = lista.Count == 0;
            int suscriptores = lista.Count(x => x.ConSuscripcion);
            lblCantidad.Text = lista.Count == 0
                ? "Nadie se anotó todavía en la lista de este evento."
                : $"{lista.Count} {(lista.Count == 1 ? "inscripto" : "inscriptos")}, {suscriptores} con suscripción. " +
                  "Los suscriptores van primero; dentro de cada grupo, por orden de inscripción.";
        }

        // --------------------------------------LLAMADO A OTROS FORMULARIOS--------------------------------------
        private void btnVolver_Click(object sender, EventArgs e)
        {
            if (VolverALaVentanaOrigen()) return;
            frmMenuPropietario frm = new frmMenuPropietario();
            frm.IDUsuario = IDUsuario;
            frm.NombreUsuario = NombreUsuario;
            frm.Show(); this.Hide();
        }
    }
}
