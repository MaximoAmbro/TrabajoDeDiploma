using System;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Negocio;

namespace Pruebas
{
    internal static class InterfazGrupoA
    {
        public static T ControlDe<T>(Control padre, string nombre) where T : Control
        {
            return (T)padre.Controls.Find(nombre, true).Single();
        }

        public static void Mostrar(Form formulario)
        {
            formulario.Show();
            Application.DoEvents();
            TraerAlFrente(formulario);
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool SetForegroundWindow(IntPtr h);
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool BringWindowToTop(IntPtr h);
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr h, out uint proceso);
        [System.Runtime.InteropServices.DllImport("user32.dll")] private static extern bool AttachThreadInput(uint desde, uint hacia, bool unir);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")] private static extern uint GetCurrentThreadId();

        // Si otra aplicación retiene el primer plano (por ejemplo, la que lanzó la batería), Windows no se lo da a la
        // ventana recién mostrada. Minimizar y restaurar sí lo consigue. Las pruebas que exigen el primer plano lo siguen
        // exigiendo: esto solo cambia cómo se pide.
        internal static void TraerAlFrente(Form formulario)
        {
            if (!formulario.TopLevel || !formulario.Visible || GetForegroundWindow() == formulario.Handle) return;
            SetForegroundWindow(formulario.Handle);
            Application.DoEvents();
            if (GetForegroundWindow() == formulario.Handle) return;
            // Unir un instante la entrada con la del hilo que tiene el frente: Windows acepta entonces el pedido.
            uint propio = GetCurrentThreadId(), ajeno = GetWindowThreadProcessId(GetForegroundWindow(), out _);
            if (ajeno != 0 && ajeno != propio && AttachThreadInput(propio, ajeno, true))
            {
                try { BringWindowToTop(formulario.Handle); SetForegroundWindow(formulario.Handle); }
                finally { AttachThreadInput(propio, ajeno, false); }
                Application.DoEvents();
                if (GetForegroundWindow() == formulario.Handle) return;
            }
            var estado = formulario.WindowState;
            formulario.WindowState = FormWindowState.Minimized; Application.DoEvents();
            formulario.WindowState = estado == FormWindowState.Minimized ? FormWindowState.Normal : estado;
            SetForegroundWindow(formulario.Handle); Application.DoEvents();
        }

        public static void MostrarRespaldo(Form formulario, string nombreVista)
        {
            Mostrar(formulario);
            PrepararRespaldo(formulario, nombreVista);
        }

        internal static void VerificarConfirmacionBorradorNativa(Form listado)
        {
            PrepararRespaldo(listado, "eventosLocalWeb");
            var aviso = ControlDe<Label>(listado, "avisoBorradorNativo");
            var grilla = ControlDe<DataGridView>(listado, "dgvEventos");
            Assert.IsTrue(aviso.Visible && aviso.Height > 0, "Debe verse la confirmación al volver al listado.");
            StringAssert.Contains(aviso.Text, "Evento guardado como borrador.");
            var respaldo = ControlDe<Label>(listado, "avisoEventosLocalWeb");
            Assert.IsTrue(respaldo.Visible && !respaldo.Bounds.IntersectsWith(aviso.Bounds),
                "El aviso del respaldo debe tener su propia fila y no tapar la confirmación.");
            var local = ControlDe<Label>(listado, "lblNombre");
            Assert.IsFalse(local.Visible && local.Bounds.IntersectsWith(aviso.Bounds),
                "Un rótulo de local vacío no puede tapar la confirmación.");
            Assert.IsTrue(aviso.Bottom <= grilla.Top && listado.ClientRectangle.Contains(aviso.Bounds),
                "La confirmación debe quedar dentro de la ventana y sin tapar el listado.");
        }

        public static void PrepararRespaldo(Form formulario, string nombreVista)
        {
            var panel = ControlDe<Visual.Web.PanelWeb>(formulario, nombreVista);
            var espera = System.Diagnostics.Stopwatch.StartNew();
            while (!panel.InicializacionTerminada && espera.ElapsedMilliseconds < 10000)
            {
                Application.DoEvents();
                Thread.Sleep(15);
            }
            Assert.IsTrue(panel.InicializacionTerminada, "Debe terminar la carga antes de verificar el respaldo.");
            if (panel.Preparado) panel.SimularFallaPosteriorALaCarga();
            Application.DoEvents();
            Assert.IsFalse(panel.Visible, "El formulario nativo debe quedar al frente.");
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr contexto);

        public static void EnSta(Action accion)
        {
            Fake.Limpiar();
            GestorSesion.Instance.Cerrar();
            Exception error = null;
            var hilo = new Thread(() =>
            {
                try
                {
                    if (Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_DPI") == "144")
                        SetThreadDpiAwarenessContext(new IntPtr(-4));
                    Application.EnableVisualStyles();
                    accion();
                }
                catch (Exception ex) { error = ex; }
                finally
                {
                    foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
                        if (!form.InvokeRequired) form.Dispose();
                    var motor = typeof(Visual.Web.PanelWeb).Assembly.GetType("Visual.Web.PanelWebMotor", false);
                    motor?.GetMethod("LiberarMotoresEnEspera")?.Invoke(null, null);
                    GestorSesion.Instance.Cerrar();
                }
            }) { IsBackground = true };
            hilo.SetApartmentState(ApartmentState.STA);
            hilo.Start();
            int segundosMaximos = string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("EVENTAURA_CAPTURAS_UI")) ? 120 : 180;
            Assert.IsTrue(hilo.Join(TimeSpan.FromSeconds(segundosMaximos)), "La interfaz no terminó en " + segundosMaximos + " segundos.");
            Fake.Limpiar();
            if (error != null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error).Throw();
        }
    }
}
