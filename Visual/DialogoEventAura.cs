using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Visual
{
    /// <summary>Diálogo modal propio con el tema de EventAura y navegación de teclado.</summary>
    public sealed class DialogoEventAura : Form
    {
        private const uint SPI_GETCLIENTAREAANIMATION = 0x1042;
        private Timer animacion;
        public string TituloDialogo { get; }
        public string MensajeDialogo { get; }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SystemParametersInfo(uint action, uint param, ref bool valor, uint flags);

        private DialogoEventAura(string titulo, string mensaje, string confirmar, string volver,
            bool peligro, DialogResult predeterminado)
        {
            TituloDialogo = titulo ?? "EventAura";
            MensajeDialogo = mensaje ?? string.Empty;
            Name = "dialogoEventAura";
            Text = FormularioEventAura.AgregarEtiquetaDeBase(TituloDialogo);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ShowInTaskbar = false;
            MinimizeBox = false;
            MaximizeBox = false;
            Size medidaMensaje = TextRenderer.MeasureText(MensajeDialogo, Tema.Cuerpo,
                new Size(424, 480), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            int altoMensaje = Math.Max(56, medidaMensaje.Height + 4);
            int arribaAcciones = 76 + altoMensaje + 24;
            ClientSize = new Size(480, arribaAcciones + 54);
            BackColor = Tema.Superficie;
            ForeColor = Tema.Texto;
            Font = Tema.Cuerpo;
            KeyPreview = true;

            var tituloLabel = new Label { Name = "dialogoTitulo", Text = TituloDialogo,
                Font = Tema.Titulo, ForeColor = Tema.Texto, AutoSize = false,
                Location = new Point(28, 24), Size = new Size(424, 42) };
            var mensajeLabel = new Label { Name = "dialogoMensaje", Text = MensajeDialogo,
                Font = Tema.Cuerpo, ForeColor = Tema.Texto, AutoSize = false,
                Location = new Point(28, 76), Size = new Size(424, altoMensaje) };
            var acciones = new FlowLayoutPanel { Name = "dialogoAcciones", FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false, Location = new Point(28, arribaAcciones), Size = new Size(424, 40), BackColor = Tema.Superficie };
            var aceptar = new Button { Name = "dialogoConfirmar", Text = confirmar ?? "Confirmar", Size = new Size(190, 40),
                DialogResult = DialogResult.Yes, Font = Tema.Boton, BackColor = peligro ? Tema.Error : Tema.Primario,
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false };
            aceptar.FlatAppearance.BorderColor = peligro ? Tema.Error : Tema.Primario;
            var cancelar = new Button { Name = "dialogoVolver", Text = volver ?? "Volver", Size = new Size(150, 40),
                DialogResult = DialogResult.No, Font = Tema.Boton, BackColor = Tema.Superficie,
                ForeColor = Tema.Texto, FlatStyle = FlatStyle.Flat, UseVisualStyleBackColor = false };
            cancelar.FlatAppearance.BorderColor = Tema.BordeControl;
            acciones.Controls.Add(aceptar);
            acciones.Controls.Add(cancelar);
            Controls.AddRange(new Control[] { tituloLabel, mensajeLabel, acciones });
            AcceptButton = predeterminado == DialogResult.No ? cancelar : aceptar;
            CancelButton = cancelar;
            ActiveControl = AcceptButton as Control;
            Shown += AnimarApertura;
            FormClosed += (s, e) => { if (animacion != null) { animacion.Stop(); animacion.Dispose(); animacion = null; } };
        }

        private void AnimarApertura(object sender, EventArgs e)
        {
            bool habilitadas = true;
            if (!SystemParametersInfo(SPI_GETCLIENTAREAANIMATION, 0, ref habilitadas, 0) || !habilitadas) return;
            Rectangle final = Bounds;
            int anchoInicial = Math.Max(1, (int)Math.Round(final.Width * .97));
            int altoInicial = Math.Max(1, (int)Math.Round(final.Height * .97));
            SetBounds(final.Left + (final.Width - anchoInicial) / 2, final.Top + (final.Height - altoInicial) / 2,
                anchoInicial, altoInicial, BoundsSpecified.All);
            Opacity = .96;
            var reloj = Stopwatch.StartNew();
            animacion = new Timer { Interval = 15 };
            animacion.Tick += (s, args) =>
            {
                double progreso = Math.Min(1, reloj.Elapsed.TotalMilliseconds / 180d);
                double ease = 1 - Math.Pow(1 - progreso, 3);
                int ancho = (int)Math.Round(anchoInicial + (final.Width - anchoInicial) * ease);
                int alto = (int)Math.Round(altoInicial + (final.Height - altoInicial) * ease);
                SetBounds(final.Left + (final.Width - ancho) / 2, final.Top + (final.Height - alto) / 2,
                    ancho, alto, BoundsSpecified.All);
                Opacity = .96 + .04 * ease;
                if (progreso < 1) return;
                animacion.Stop(); animacion.Dispose(); animacion = null;
                Bounds = final; Opacity = 1;
            };
            animacion.Start();
        }

        public static DialogResult Confirmar(IWin32Window propietario, string titulo, string mensaje,
            string confirmar = "Confirmar", string volver = "Volver", bool peligro = false,
            DialogResult predeterminado = DialogResult.No)
        {
            using (var dialogo = new DialogoEventAura(titulo, mensaje, confirmar, volver, peligro, predeterminado))
                return propietario == null ? dialogo.ShowDialog() : dialogo.ShowDialog(propietario);
        }

        public static void Informar(IWin32Window propietario, string titulo, string mensaje)
        {
            using (var dialogo = new DialogoEventAura(titulo, mensaje, "Aceptar", null, false, DialogResult.OK))
                if (propietario == null) dialogo.ShowDialog(); else dialogo.ShowDialog(propietario);
        }
    }
}
