using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Negocio;

namespace Visual
{
    internal sealed class ControlSesionInactiva
    {
        private static ControlSesionInactiva instancia;
        private readonly Timer reloj = new Timer { Interval = 1000 };
        private bool avisoMostrado;
        private DateTime? actividadObservada;
        private uint ultimaEntrada;
        private readonly uint idProceso;

        private const string AvisoPrevio = "avisoVencimientoSesion";
        internal const string AvisoVencida = "avisoSesionVencida";
        internal static bool CerrandoPorInactividad { get; private set; }

        [StructLayout(LayoutKind.Sequential)]
        private struct UltimoInput { public uint Tamano; public uint Instante; }

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref UltimoInput entrada);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr ventana, out uint proceso);

        private ControlSesionInactiva()
        {
            using (var proceso = System.Diagnostics.Process.GetCurrentProcess())
                idProceso = (uint)proceso.Id;
            LeerInput();
            reloj.Tick += (s, e) => Revisar();
            reloj.Start();
        }

        // T-182: una vista web que aparece sola bajo el puntero quieto recibe un movimiento que Windows genera y Chromium
        // entrega como confiable. Ese movimiento no es entrada: GetLastInputInfo solo cambia con mouse o teclado reales.
        internal static bool HuboEntradaRealReciente(int milisegundos = 1500)
        {
            var entrada = new UltimoInput { Tamano = (uint)Marshal.SizeOf(typeof(UltimoInput)) };
            if (!GetLastInputInfo(ref entrada)) return true;
            return unchecked((uint)Environment.TickCount - entrada.Instante) <= (uint)milisegundos;
        }

        public static void Instalar()
        {
            if (instancia == null) instancia = new ControlSesionInactiva();
        }

        private bool LeerInput()
        {
            var entrada = new UltimoInput { Tamano = (uint)Marshal.SizeOf(typeof(UltimoInput)) };
            if (!GetLastInputInfo(ref entrada) || entrada.Instante == ultimaEntrada) return false;
            ultimaEntrada = entrada.Instante;
            return true;
        }

        private void Revisar()
        {
            if (CerrandoPorInactividad) return;
            var sesion = GestorSesion.Instance;
            IntPtr activa = GetForegroundWindow();
            var ventanas = Application.OpenForms.Cast<Form>().Where(f => !f.IsDisposed && f.Visible).ToArray();
            var ventana = ventanas.FirstOrDefault(f => f.IsHandleCreated && f.Handle == activa)
                ?? ventanas.FirstOrDefault();
            if (LeerInput() && GetWindowThreadProcessId(activa, out uint proceso) != 0 && proceso == idProceso)
                sesion.RegistrarActividad();
            if (actividadObservada != sesion.UltimaActividadEl)
            {
                actividadObservada = sesion.UltimaActividadEl;
                if (avisoMostrado)
                    foreach (var abierta in ventanas)
                        abierta.Controls[AvisoPrevio]?.Dispose();
                avisoMostrado = false;
            }
            if (sesion.UsuarioActual == null || ventana == null) { avisoMostrado = false; return; }
            DateTime ahora = DateTime.Now;
            if (sesion.DebeCerrarPorInactividad(ahora))
            {
                VolverAlAcceso(sesion);
                return;
            }
            if (!avisoMostrado && sesion.DebeAvisarInactividad(ahora))
            {
                avisoMostrado = true;
                int segundos = GestorParametros.Instance.ObtenerEntero("SESION_AVISO_SEG");
                AvisosEnPantalla.Mostrar(ventana, "Tu sesión se cerrará por inactividad dentro de " + segundos +
                    " segundos. Usá la pantalla para continuar.", duracionMs: segundos * 1000, nombreAviso: AvisoPrevio);
            }
        }

        private void VolverAlAcceso(GestorSesion sesion)
        {
            var abiertas = Application.OpenForms.Cast<Form>().ToArray();
            var bienvenida = abiertas.OfType<frmBienvenida>().FirstOrDefault();
            var acceso = new frmInicio { Retorno = bienvenida };
            CerrandoPorInactividad = true;
            try
            {
                acceso.Show();
                if (bienvenida != null) bienvenida.Hide();
                foreach (var formulario in abiertas.OfType<FormularioEventAura>())
                    formulario.Retorno = null;
                foreach (var formulario in abiertas.Reverse())
                    if (formulario != bienvenida && !formulario.IsDisposed) formulario.Close();
            }
            finally
            {
                sesion.Cerrar();
                avisoMostrado = false;
                CerrandoPorInactividad = false;
            }
            AvisosEnPantalla.Mostrar(acceso, "Cerramos tu sesión por inactividad. Volvé a ingresar para seguir.",
                error: true, duracionMs: 10000, nombreAviso: AvisoVencida);
        }
    }
}
