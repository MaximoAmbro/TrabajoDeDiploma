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
        }

        public static void MostrarRespaldo(Form formulario, string nombreVista)
        {
            Mostrar(formulario);
            PrepararRespaldo(formulario, nombreVista);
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
