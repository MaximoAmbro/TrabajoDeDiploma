param([string]$Log = "$PSScriptRoot\ladron.log", [int]$Segundos = 600)
Add-Type -ReferencedAssemblies System.Windows.Forms,System.Drawing -TypeDefinition @"
using System; using System.Windows.Forms; using System.Runtime.InteropServices; using System.IO;
public class Ladron : Form {
  [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
  [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] static extern bool BringWindowToTop(IntPtr h);
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, IntPtr p);
  [DllImport("user32.dll")] static extern bool AttachThreadInput(uint a, uint b, bool u);
  [DllImport("kernel32.dll")] static extern uint GetCurrentThreadId();
  string log; Timer t = new Timer(); int robos = 0; TextBox caja = new TextBox();
  public Ladron(string log, int seg) { this.log = log; Text = "LADRON DE FOCO (verificacion)"; TopMost = true; Width = 420; Height = 160;
    StartPosition = FormStartPosition.Manual; Left = 0; Top = 0;
    caja.Multiline = true; caja.Dock = DockStyle.Fill; Controls.Add(caja); KeyPreview = true;
    KeyPress += (s,e) => File.AppendAllText(log, DateTime.Now.ToString("HH:mm:ss.fff") + " TECLA " + ((int)e.KeyChar) + Environment.NewLine);
    caja.MouseDown += (s,e) => File.AppendAllText(log, DateTime.Now.ToString("HH:mm:ss.fff") + " CLIC" + Environment.NewLine);
    t.Interval = 10; t.Tick += (s,e) => { IntPtr f = GetForegroundWindow(); if (f != Handle) { robos++;
        uint o = GetWindowThreadProcessId(f, IntPtr.Zero), p = GetCurrentThreadId();
        if (o != 0 && o != p) AttachThreadInput(p, o, true); BringWindowToTop(Handle); SetForegroundWindow(Handle); Activate(); caja.Focus();
        if (o != 0 && o != p) AttachThreadInput(p, o, false); } };
    var fin = new Timer(); fin.Interval = seg*1000; fin.Tick += (s,e) => { File.AppendAllText(log, "robos=" + robos + Environment.NewLine); Close(); }; fin.Start();
    FormClosing += (s,e) => File.AppendAllText(log, "fin robos=" + robos + Environment.NewLine);
    Shown += (s,e) => t.Start(); }
}
"@
"inicio $(Get-Date -f HH:mm:ss.fff)" | Out-File $Log -Encoding ascii
[System.Windows.Forms.Application]::Run((New-Object Ladron $Log, $Segundos))
