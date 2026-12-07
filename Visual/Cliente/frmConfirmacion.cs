using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;
using Entidades;
using Negocio;

namespace Visual
{
    // RF-07: compra exitosa con la identificación del pedido, lo pagado y dónde quedaron los PDF.
    public partial class frmConfirmacion : FormularioEventAura
    {
        public Compra Compra;
        public List<string> Rutas = new List<string>();
        public string Carpeta;
        public string AvisoTicket;

        private static readonly System.Globalization.CultureInfo Pesos = new System.Globalization.CultureInfo("es-AR");
        private readonly Web.PanelWeb vistaWeb = new Web.PanelWeb { Name = "confirmacionWeb", Dock = DockStyle.Fill, Visible = false };

        public frmConfirmacion()
        {
            InitializeComponent();
            Controls.Add(vistaWeb);
            vistaWeb.VistaLista += ActualizarVistaWeb;
            vistaWeb.VistaNoDisponible += () =>
            {
                ActualizarVistaWeb();
                AvisosEnPantalla.Mostrar(this, "Vista web no disponible.", nombreAviso: "avisoConfirmacionWeb");
            };
            vistaWeb.Mensaje += RecibirMensajeWeb;
            SizeChanged += (s, e) => AjustarVistaWeb();
            Shown += (s, e) => { AjustarVistaWeb(); vistaWeb.Cargar("confirmacion.html"); };
            Shown += (s, e) =>
            {
                lblPedido.Top = lblTitulo.Bottom + Disposicion.Pixeles(this, Tema.Espacio.XS);
                Disposicion.LimitarAncho(lblTickets);
                int espacio = Disposicion.Pixeles(this, Tema.Espacio.XS);
                txtCarpeta.Top = lblTickets.Bottom + espacio;
                lstArchivos.Top = txtCarpeta.Bottom + espacio;
                lstArchivos.Height = Math.Max(1, btnAceptar.Top - espacio - lstArchivos.Top);
            };
            Tema.ComoDocumento(lblDesglose);
            Visual.Componentes.IconosDocumentos.Preparar(lstArchivos);
        }

        // Identificación del pedido que ve el cliente; también va impresa en cada ticket.
        public static string NumeroPedido(Compra compra)
        {
            return $"EA-{compra.Id:D6}";
        }

        private void frmConfirmacion_Load(object sender, EventArgs e)
        {
            lblPedido.Text = "Pedido " + NumeroPedido(Compra);
            lblTotalConfirmado.Text = "TOTAL " + Compra.TotalPagado.ToString("C2", Pesos);

            // Los importes son los congelados en la fila de Compras: lo que efectivamente se cobró.
            decimal subtotalEntradas = Compra.BaseEntradas - Compra.MontoDescuento;
            var texto = new StringBuilder();
            texto.AppendLine(Linea("Base entradas", Compra.BaseEntradas));
            texto.AppendLine(Linea($"Desc. {Compra.NivelAplicado} {Compra.DescuentoAplicado.ToString("P1", Pesos)}", -Compra.MontoDescuento));
            texto.AppendLine(Linea("Subtotal entradas", subtotalEntradas));
            texto.AppendLine(Linea("Servicios", Compra.MontoServicios));
            texto.AppendLine(Linea("Cargo por servicio", Compra.CargoServicio));
            texto.AppendLine(Linea("Seguro", Compra.MontoSeguro));
            texto.AppendLine();
            texto.AppendLine(Linea("TOTAL PAGADO", Compra.TotalPagado));
            texto.AppendLine();

            // RF-06: tokenización simulada. Solo se conservan los últimos 4 dígitos (RN-30).
            Pago pago = GestorCompras.Instance.PagosDe(Compra).LastOrDefault(p => p.Estado == EstadoPago.Aprobado);
            if (pago != null)
            {
                texto.AppendLine($"Tarjeta •••• {pago.Ultimos4}");
            }
            lblDesglose.UseMnemonic = false;
            lblDesglose.Text = texto.ToString();

            lblTickets.Text = AvisoTicket ?? (Rutas.Count == 1
                ? "Tu entrada en PDF con QR:"
                : $"{Rutas.Count} entradas en PDF con QR:");
            txtCarpeta.Text = AvisoTicket == null ? "Guardadas en Documentos." : "Recuperación: Mis entradas · Pedido " + NumeroPedido(Compra);
            lstArchivos.Items.Clear();
            var entradas = GestorCompras.Instance.EntradasDe(Compra).Where(item => item.Estado == EstadoEntrada.Confirmada).ToList();
            var sectores = entradas.Select(item => item.IdEvento).Distinct().SelectMany(GestorEventos.Instance.Sectores)
                .ToDictionary(sector => sector.Id, sector => sector.Nombre);
            int cantidad = AvisoTicket == null ? Rutas.Count : entradas.Count;
            for (int i = 0; i < cantidad; i++)
            {
                var entrada = i < entradas.Count ? entradas[i] : null;
                string etiqueta = "Entrada " + (i + 1);
                if (entrada?.IdSector is int idSector && sectores.TryGetValue(idSector, out string nombreSector))
                    etiqueta += " · " + nombreSector;
                if (AvisoTicket != null)
                    etiqueta += " · Código recuperable: " + entrada.CodigoQR;
                lstArchivos.Items.Add(etiqueta);
            }
            ActiveControl = btnAceptar;
            ActualizarModeloWeb();
        }

        private void ActualizarModeloWeb()
        {
            if (Compra == null) return;
            Pago pago = GestorCompras.Instance.PagosDe(Compra).LastOrDefault(p => p.Estado == EstadoPago.Aprobado);
            string PesosTexto(decimal monto) => monto.ToString("C2", Pesos);
            vistaWeb.Actualizar(new
            {
                pedido = lblPedido.Text,
                total = lblTotalConfirmado.Text.Replace("TOTAL ", string.Empty),
                carpeta = txtCarpeta.Text,
                aviso = AvisoTicket,
                abrirCarpeta = AvisoTicket == null && !string.IsNullOrWhiteSpace(Carpeta) && System.IO.Directory.Exists(Carpeta),
                tarjeta = pago == null ? null : "Tarjeta terminada en " + pago.Ultimos4,
                tickets = lstArchivos.Items.Cast<object>().Select(x => Convert.ToString(x)).ToArray(),
                detalle = new[]
                {
                    new { grupo = "Entradas", concepto = "Base entradas", importe = PesosTexto(Compra.BaseEntradas) },
                    new { grupo = "Entradas", concepto = "Descuento " + Compra.NivelAplicado + " (" + Compra.DescuentoAplicado.ToString("P1", Pesos) + ")", importe = "−" + PesosTexto(Compra.MontoDescuento) },
                    new { grupo = "Entradas", concepto = "Subtotal entradas", importe = PesosTexto(Compra.BaseEntradas - Compra.MontoDescuento) },
                    new { grupo = "Servicios", concepto = "Servicios", importe = PesosTexto(Compra.MontoServicios) },
                    new { grupo = "Servicios", concepto = "Cargo por servicio", importe = PesosTexto(Compra.CargoServicio) },
                    new { grupo = "Servicios", concepto = "Seguro", importe = PesosTexto(Compra.MontoSeguro) }
                }
            });
        }

        private void AjustarVistaWeb()
        {
            if (vistaWeb == null || barraSuperior == null || IsDisposed) return;
            int arriba = barraSuperior.Visible ? barraSuperior.Bottom : 0;
            vistaWeb.SetBounds(0, arriba, ClientSize.Width, Math.Max(1, ClientSize.Height - arriba));
        }

        private void ActualizarVistaWeb()
        {
            if (vistaWeb == null || IsDisposed) return;
            bool disponible = vistaWeb.Preparado;
            foreach (Control control in Controls)
                if (!ReferenceEquals(control, vistaWeb) && !ReferenceEquals(control, barraSuperior)) control.Visible = !disponible;
            vistaWeb.Visible = disponible;
            if (disponible)
            {
                vistaWeb.BringToFront();
                if (barraSuperior.Visible) barraSuperior.BringToFront();
            }
        }

        private void RecibirMensajeWeb(string json)
        {
            JObject mensaje;
            try { mensaje = JObject.Parse(json ?? "{}"); }
            catch (Newtonsoft.Json.JsonException) { return; }
            if (mensaje["tipo"]?.ToString() == "abrirCarpeta") btnAbrirCarpeta_Click(this, EventArgs.Empty);
            else if (mensaje["tipo"]?.ToString() == "aceptar") btnAceptar_Click(this, EventArgs.Empty);
        }

        private const int AnchoLinea = 36;

        private static string Linea(string concepto, decimal monto)
        {
            string importe = monto.ToString("C2", Pesos);
            int ancho = AnchoLinea - importe.Length - 1;
            if (concepto.Length > ancho)
            {
                concepto = concepto.Substring(0, ancho - 1) + "…";
            }
            return concepto.PadRight(ancho) + " " + importe;
        }

        private void btnAbrirCarpeta_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Carpeta) && System.IO.Directory.Exists(Carpeta))
            {
                Process.Start("explorer.exe", "\"" + Carpeta + "\"");
            }
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            var usuario = Negocio.GestorSesion.Instance.UsuarioActual;
            if (NavegacionCliente.AbrirDesdeMenu(new frmEventosCliente
            {
                IDUsuario = usuario?.Id ?? 0,
                NombreUsuario = GestorUsuarios.NormalizarNombre(usuario?.Nombre)
            })) return;
            DialogResult = DialogResult.OK;
        }
    }
}
