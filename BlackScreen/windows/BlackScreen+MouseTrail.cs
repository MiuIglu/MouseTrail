// BlackScreen + MouseTrail - fills all monitors with black, but the mouse cursor stays visible.
// Together with MouseTrail (https://github.com/MiuIglu/MouseTrail) the colorful trail is shown on it.
// Press Esc to close it.
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

static class BlackScreenPlusMouseTrail
{
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

    [STAThread]
    static void Main()
    {
        SetProcessDPIAware();
        Application.EnableVisualStyles();
        var f = new Form
        {
            Text = "MouseTrail BlackScreen",   // MouseTrail recognizes this title and shows the trail here
            BackColor = Color.Black,
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            Bounds = SystemInformation.VirtualScreen,   // all monitors
            KeyPreview = true,
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath),
        };
        f.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) f.Close(); };
        Application.Run(f);
    }
}
