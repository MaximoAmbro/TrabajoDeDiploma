using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Negocio;

namespace Visual
{
    public sealed partial class frmAuditoria : FormularioEventAura
    {
        private Componentes.EstadoVacio estadoVacio;
        private readonly Componentes.EtiquetaTitulo titulo = new Componentes.EtiquetaTitulo { Text = "Auditoría", AutoSize = true };
        private readonly Componentes.EtiquetaRotulo etiquetaDesde = new Componentes.EtiquetaRotulo { Text = "Desde", AutoSize = true };
        private readonly Componentes.EtiquetaRotulo etiquetaHasta = new Componentes.EtiquetaRotulo { Text = "Hasta", AutoSize = true };
        private readonly Componentes.EtiquetaRotulo etiquetaAccion = new Componentes.EtiquetaRotulo { Text = "Acción", AutoSize = true };
        // T-218: filtro por usuario (parte del correo o del nombre).
        private readonly Componentes.EtiquetaRotulo etiquetaUsuario = new Componentes.EtiquetaRotulo { Text = "Usuario (correo o nombre)", AutoSize = true };
        private readonly TextBox usuario = new TextBox { Name = "filtroUsuarioAuditoria", MaxLength = 150 };
        private bool vistaLista;
        private bool focoInicializado;
        private readonly Web.PanelWeb auditoriaWeb = new Web.PanelWeb { Name = "auditoriaWeb", EnfocarAlPreparar = false, Dock = DockStyle.None, Visible = false };
        private readonly Label avisoWeb = new Label { Name = "avisoAuditoriaWeb", AutoSize = true, ForeColor = Tema.TextoSecundario, Text = "Vista web no disponible. Se muestra la tabla de Windows Forms.", Visible = false };
        public frmAuditoria()
        {
            InitializeComponent();
            Controls.AddRange(new Control[] { titulo, etiquetaDesde, etiquetaHasta, etiquetaUsuario, etiquetaAccion, usuario });
            desde.TabIndex = 0; hasta.TabIndex = 1; usuario.TabIndex = 2; accion.TabIndex = 3; buscar.TabIndex = 4; tabla.TabIndex = 5;
            usuario.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Cargar(); } };
            Controls.Add(auditoriaWeb);
            Controls.Add(avisoWeb);
            auditoriaWeb.VistaLista += ActualizarVistaAuditoria;
            auditoriaWeb.VistaLista += () =>
            {
                if (focoInicializado) return;
                focoInicializado = true;
                desde.Focus();
            };
            auditoriaWeb.VistaNoDisponible += ActualizarVistaAuditoria;
            auditoriaWeb.Escape += () => { Message m = default(Message); ProcessCmdKey(ref m, Keys.Escape); };
            desde.Value = DateTime.Today.AddDays(-30);
            hasta.Value = DateTime.Today;
            accion.Items.AddRange(new object[] { "Todas", "Inicio de sesión", "Cambio de contraseña", "Compra iniciada", "Compra confirmada", "Devolución", "Control de ingreso", "Gestión de eventos: crear", "Gestión de eventos: publicar", "Gestión de eventos: eliminar", "Gestión de eventos: suspender", "Gestión de eventos: preventa", "Gestión de eventos: sector",
                "Cierre de sesión", "Envío de correo", "Gestión de eventos: categoría", "Gestión de eventos: enviar a revisión",
                "Gestión de eventos: aprobar primer evento", "Gestión de eventos: rechazar primer evento", "Gestión de eventos: eliminar sector",
                "Gestión de eventos: portada", "Resguardo de la base", "Verificación de resguardo" });
            accion.SelectedIndex = 0;
            buscar.Click += (s, e) => Cargar();
            Shown += (s, e) =>
            {
                Tema.EstiloSelector(desde);
                Tema.EstiloSelector(hasta);
                Tema.EstiloSelector(accion, seleccionNeutra: true);
                Tema.EstiloSelector(usuario);
                vistaLista = true;
                AjustarGeometria();
                Cargar();
                auditoriaWeb.Cargar("gestion.html");
            };
            Resize += (s, e) => AjustarGeometria();
            tabla.SizeChanged += (s, e) => AjustarAnchosColumnas();
            estadoVacio = new Componentes.EstadoVacio { Name = "estadoSinAuditoria", Visible = false };
            estadoVacio.AjustarA(tabla);
            estadoVacio.Cargar("No encontramos movimientos con estos filtros. Probá ampliar el período.", "Ampliar período");
            estadoVacio.Accion += () => { desde.Value = DateTime.Today.AddYears(-1); accion.SelectedIndex = 0; Cargar(); };
            Controls.Add(estadoVacio);
        }

        private void Cargar()
        {
            // Período invertido: aviso claro en castellano, sin llegar al error de Negocio.
            if (hasta.Value.Date < desde.Value.Date)
            {
                Avisos.Informativo(this, "«Hasta» no puede ser anterior a «Desde». Elegí otro período.");
                return;
            }
            var filas = GestorAuditoria.Instance.Consultar(desde.Value.Date, hasta.Value.Date.AddDays(1),
                accion.SelectedIndex <= 0 ? null : Convert.ToString(accion.SelectedItem), usuario.Text);
            foreach (var fila in filas)
                fila.Fecha = DateTime.SpecifyKind(fila.Fecha, DateTimeKind.Utc).ToLocalTime();
            // T-218: la grilla conserva sus ocho columnas; el valor anterior y el nuevo se consultan por Negocio.
            tabla.DataSource = filas.Select(f => new { f.Id, f.UsuarioId, f.UsuarioMail, f.Accion, f.Entidad, f.EntidadId, f.Fecha, f.Resultado }).ToList();
            Tema.EstiloTablaDeConsulta(tabla);
            FormatearColumnas();
            tabla.Visible = filas.Count > 0;
            estadoVacio.Visible = filas.Count == 0;
            auditoriaWeb.Actualizar(new { vista = "auditoria", tituloNativo = true, filas = filas.Select(f => new
                { fecha = f.Fecha.ToString("dd/MM/yyyy HH:mm"), correo = f.UsuarioMail, nombre = f.UsuarioNombre, accion = f.Accion,
                  entidad = f.EntidadNombre != null ? f.Entidad + ": " + f.EntidadNombre : f.Entidad,
                  cambio = f.ValorAnterior == null && f.ValorNuevo == null ? null
                      : (f.ValorAnterior ?? "—") + " → " + (f.ValorNuevo ?? "—"),
                  resultado = f.Resultado }).ToArray() });
            ActualizarVistaAuditoria();
        }

        private void FormatearColumnas()
        {
            var nombres = new System.Collections.Generic.Dictionary<string, string>
            {
                { "UsuarioMail", "Correo" }, { "Accion", "Acción" }, { "Entidad", "Qué se modificó" },
                { "Fecha", "Fecha y hora" }, { "Resultado", "Resultado" }
            };
            var minimos = new System.Collections.Generic.Dictionary<string, int>
            {
                { "UsuarioMail", 126 }, { "Accion", 118 }, { "Entidad", 120 }, { "Fecha", 108 }, { "Resultado", 112 }
            };
            foreach (DataGridViewColumn columna in tabla.Columns)
            {
                if (nombres.ContainsKey(columna.DataPropertyName)) columna.HeaderText = nombres[columna.DataPropertyName];
                if (minimos.ContainsKey(columna.DataPropertyName)) columna.MinimumWidth = minimos[columna.DataPropertyName];
                if (columna.DataPropertyName == "Id" || columna.DataPropertyName == "UsuarioId" || columna.DataPropertyName == "EntidadId")
                    columna.Visible = false;
                columna.SortMode = DataGridViewColumnSortMode.NotSortable;
                columna.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            tabla.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            tabla.ScrollBars = ScrollBars.Vertical;
            tabla.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            if (tabla.Columns.Contains("Fecha")) tabla.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            AjustarAnchosColumnas();
        }

        private void AjustarAnchosColumnas()
        {
            if (tabla.Columns.Count == 0) return;
            int anchoDisponible = tabla.ClientSize.Width - tabla.RowHeadersWidth - SystemInformation.VerticalScrollBarWidth - 4;
            if (anchoDisponible <= 0) return;
            var visibles = tabla.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).ToArray();
            int[] pesos = { 28, 24, 12, 20, 16 };
            int sumaPesos = 100;
            int asignado = 0;
            for (int i = 0; i < visibles.Length; i++)
            {
                int ancho = i == visibles.Length - 1
                    ? anchoDisponible - asignado
                    : (int)Math.Floor(anchoDisponible * (double)pesos[Math.Min(i, pesos.Length - 1)] / sumaPesos);
                visibles[i].Width = Math.Max(visibles[i].MinimumWidth, ancho);
                asignado += visibles[i].Width;
            }
        }

        private void AjustarGeometria()
        {
            if (!vistaLista) return;
            int Px(int medida) => Disposicion.Pixeles(this, medida);
            int margen = Px(Tema.Espacio.XXL);
            int separacion = Px(Tema.Espacio.L);
            int anchoFecha = Px(160);
            ColocarTitulo(titulo);
            int arriba = titulo.Bottom + separacion + etiquetaDesde.Height + Px(Tema.Espacio.XS);
            if (avisoWeb.Visible) arriba += avisoWeb.Height + Px(Tema.Espacio.S);
            desde.SetBounds(margen, arriba, anchoFecha, Px(Tema.AltoCampo));
            hasta.SetBounds(desde.Right + separacion, arriba, anchoFecha, Px(Tema.AltoCampo));
            buscar.Location = new Point(ClientSize.Width - buscar.Width - margen, arriba);
            int izquierda = hasta.Right + separacion;
            int libre = Math.Max(2, buscar.Left - izquierda - 2 * separacion);
            usuario.SetBounds(izquierda, arriba, libre / 2, Px(Tema.AltoCampo));
            accion.SetBounds(usuario.Right + separacion, arriba, Math.Max(1, buscar.Left - usuario.Right - 2 * separacion), Px(Tema.AltoCampo));
            ColocarRotulo(etiquetaDesde, desde);
            ColocarRotulo(etiquetaHasta, hasta);
            ColocarRotulo(etiquetaAccion, accion);
            ColocarRotulo(etiquetaUsuario, usuario);
            int inicio = buscar.Bottom + Px(Tema.Espacio.XL);
            tabla.SetBounds(margen, inicio, Math.Max(1, ClientSize.Width - 2 * margen),
                Math.Max(1, ClientSize.Height - inicio - margen));
            auditoriaWeb.Bounds = tabla.Bounds;
            avisoWeb.Location = new Point(margen, titulo.Bottom + Px(Tema.Espacio.S));
            estadoVacio?.AjustarA(tabla);
            AjustarAnchosColumnas();
        }

        private void ActualizarVistaAuditoria()
        {
            bool web = auditoriaWeb.Preparado;
            auditoriaWeb.Visible = web;
            bool mostrarAviso = auditoriaWeb.InicializacionTerminada && !web;
            if (avisoWeb.Visible != mostrarAviso)
            {
                avisoWeb.Visible = mostrarAviso;
                AjustarGeometria();
            }
            tabla.Visible = !web && tabla.Rows.Count > 0;
            if (estadoVacio != null) estadoVacio.Visible = !web && tabla.Rows.Count == 0;
            if (web) auditoriaWeb.BringToFront(); else avisoWeb.BringToFront();
        }
    }
}
