using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;

namespace Visual.Web
{
    public sealed class PanelWeb : UserControl
    {
        private object motor;
        private object datos;
        private bool fallida;
        private bool cargando;
        private readonly Label estadoCarga = new Label
        {
            Name = "estadoCargaVistaWeb",
            Dock = DockStyle.Fill,
            Text = "Cargando vista…",
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Tema.TextoSecundario,
            BackColor = Tema.Fondo
        };

        internal bool EnfocarAlPreparar { get; set; } = true;

        public bool Preparado { get; private set; }
        internal bool Cargando => cargando;
        public bool InicializacionTerminada => Preparado || fallida;

        public Task CapturarAsync(Stream imagen)
        {
            try { return (Task)motor?.GetType().GetMethod("CapturarAsync").Invoke(motor, new object[] { imagen }); }
            catch (Exception error) { Desactivar(error); return Task.CompletedTask; }
        }

        internal void EnfocarVista(bool? adelante = null)
        {
            try { motor?.GetType().GetMethod("EnfocarVista")?.Invoke(motor, new object[] { adelante }); }
            catch (Exception error) { System.Diagnostics.Trace.WriteLine(error); }
        }

        internal Task<string> EjecutarScriptAsync(string script)
        {
            try
            {
                var tarea = motor?.GetType().GetMethod("EjecutarScriptAsync")?.Invoke(motor, new object[] { script });
                return tarea as Task<string> ?? Task.FromResult<string>(null);
            }
            catch (Exception error)
            {
                System.Diagnostics.Trace.WriteLine(error);
                return Task.FromResult<string>(null);
            }
        }
        public event Action VistaLista;
        public event Action VistaNoDisponible;
        public event Action<string> Mensaje;
        public event Action Escape;

        public PanelWeb()
        {
            Dock = DockStyle.Fill;
            BackColor = Tema.Fondo;
            estadoCarga.BackColor = BackColor;
            TabStop = false;
            Controls.Add(estadoCarga);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            if (Preparado && IsHandleCreated)
                BeginInvoke((Action)(() => { if (!IsDisposed && Focused) EnfocarVista(); }));
        }

        internal void CargarFormulario(Form formulario, Control titulo, string pagina)
        {
            var respaldo = new System.Collections.Generic.List<Control>();
            foreach (Control control in formulario.Controls)
                if (control != titulo && control != this && control.Visible && !(control is Componentes.BarraSuperior))
                    respaldo.Add(control);
            var aviso = new Componentes.EtiquetaAyuda
            {
                Name = "aviso" + Name,
                AutoSize = true,
                Text = "Vista web no disponible. Se muestra el formulario de Windows Forms.",
                Visible = false
            };
            Dock = DockStyle.None;
            formulario.Controls.Add(this);
            formulario.Controls.Add(aviso);
            void Ajustar()
            {
                int arriba = titulo.Bottom;
                Bounds = new Rectangle(0, arriba, formulario.ClientSize.Width, Math.Max(0, formulario.ClientSize.Height - arriba));
                aviso.Location = new Point(titulo.Left, formulario.ClientSize.Height - aviso.Height);
            }
            formulario.SizeChanged += (s, e) => Ajustar();
            VistaLista += () => respaldo.ForEach(control => control.Hide());
            VistaNoDisponible += () =>
            {
                respaldo.ForEach(control => control.Show());
                aviso.Show();
                aviso.BringToFront();
            };
            Ajustar();
            Cargar(pagina);
        }

        public void Cargar(string archivo)
        {
            if (motor != null || fallida) return;
            cargando = true;
            Visible = true;
            BringToFront();
            estadoCarga.Visible = true;
            estadoCarga.BringToFront();
            try
            {
                string ensamblado = typeof(PanelWeb).Assembly.GetName().Name;
                var tipo = Type.GetType("Visual.Web.PanelWebMotor, " + ensamblado, true);
                motor = tipo.GetMethod("CrearOReutilizar", BindingFlags.Public | BindingFlags.Static)?.Invoke(null, null)
                    ?? Activator.CreateInstance(tipo);
                var control = (Control)motor;
                control.BackColor = BackColor;
                control.Dock = DockStyle.Fill;
                Controls.Add(control);
                control.BringToFront();
                estadoCarga.BringToFront();
                Vincular("VistaLista", _ =>
                {
                    cargando = false;
                    Preparado = true;
                    TabStop = true;
                    estadoCarga.Dispose();
                    VistaLista?.Invoke();
                    if (EnfocarAlPreparar && !IsDisposed && IsHandleCreated)
                        BeginInvoke((Action)(() =>
                        {
                            if (!IsDisposed && Visible && TopLevelControl is Form ventana &&
                                (ventana.ContainsFocus || Form.ActiveForm == ventana)) EnfocarVista();
                        }));
                });
                Vincular("VistaNoDisponible", _ => Desactivar(null));
                Vincular("Mensaje", valor => Mensaje?.Invoke((string)valor));
                Vincular("Escape", _ => { if (Visible && Preparado) Escape?.Invoke(); });
                if (datos != null) tipo.GetMethod("Actualizar").Invoke(motor, new[] { datos });
                tipo.GetMethod("Cargar").Invoke(motor, new object[] { archivo });
            }
            catch (Exception error)
            {
                Desactivar(error);
            }
        }

        protected override void SetVisibleCore(bool value)
        {
            // El marco de carga debe seguir cubriendo el respaldo mientras Chromium pinta.
            base.SetVisibleCore(value || (cargando && !Disposing));
        }

        public void Actualizar(object modelo)
        {
            datos = modelo;
            if (motor == null || fallida) return;
            try { motor.GetType().GetMethod("Actualizar").Invoke(motor, new[] { modelo }); }
            catch (Exception error) { Desactivar(error); }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && motor is Control control)
            {
                Controls.Remove(control);
                bool reciclado = false;
                try
                {
                    var reciclar = control.GetType().GetMethod("IntentarReciclar", BindingFlags.Instance | BindingFlags.Public);
                    if (reciclar != null) reciclado = (bool)reciclar.Invoke(control, null);
                }
                catch (Exception error) { ManejadorErrores.Registrar(error); }
                if (!reciclado) control.Dispose();
                motor = null;
            }
            base.Dispose(disposing);
        }

        internal void SimularFallaPosteriorALaCarga()
        {
            if (!Preparado || motor == null) return;
            try { motor.GetType().GetMethod("Desactivar", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(motor, new object[] { null }); }
            catch (Exception error) { Desactivar(error); }
        }

        private void Vincular(string nombre, Action<object> accion)
        {
            motor.GetType().GetEvent(nombre).AddEventHandler(motor, accion);
        }

        private void Desactivar(Exception error)
        {
            if (IsDisposed || fallida) return;
            if (error != null) ManejadorErrores.Registrar(error);
            cargando = false;
            fallida = true;
            Preparado = false;
            TabStop = false;
            Hide();
            VistaNoDisponible?.Invoke();
        }
    }
}
