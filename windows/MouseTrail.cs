// MouseTrail - a colorful mouse trail for the Windows desktop.
// The trail (and the optional colored cursor) only appears while the desktop is the active window.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

static class Program
{
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();

    [STAThread]
    static void Main()
    {
        bool isNew;
        using (var m = new Mutex(true, "MouseTrail_SingleInstance", out isNew))
        {
            if (!isNew) return;
            SetProcessDPIAware();
            // Whatever happens: always restore the normal cursor
            AppDomain.CurrentDomain.ProcessExit += (s, e) => Cursors2.RestoreAll();
            AppDomain.CurrentDomain.UnhandledException += (s, e) => Cursors2.RestoreAll();
            Application.EnableVisualStyles();
            Application.Run(new TrailWindow());
            Cursors2.RestoreAll();
        }
    }
}

// ================= Settings (Settings.txt) =================
class Settings
{
    public float Width = 14f;
    public double Duration = 0.6;
    public double Speed = 1.0;
    public bool Glow = true;
    public bool HoldToDraw = true;
    public float SegmentLength = 1f;
    public int SampleInterval = 2;
    public List<Color> Colors = new List<Color>();
    public List<Color> CursorColors = new List<Color>(); // empty = normal Windows cursor, 2+ = color changing (theme)
    public double CursorColorSpeed = 1.0;
    public List<Color> CursorOutlines = new List<Color> { Color.Black }; // 2+ = color changing (theme)
    public int CursorSize = 32;
    public string CursorImage = null;   // picture file next to the program, null = arrow
    public bool CursorCenter = false;   // click point in the middle of the picture
    public int MouseSpeed = 0;          // 0 = don't change, 1-20
    public bool CursorOnlyOnDesktop = true;
    public bool OnlyOnDesktop = true;
    public bool CustomCursor { get { return CursorColors.Count > 0 || CursorImage != null || CursorSize != 32; } }
    public List<string> Errors = new List<string>();

    public const string Template =
@"# ===== MouseTrail settings =====
# Change a value and save (Ctrl+S) - the program applies it immediately.
# Lines starting with # are just comments.
#
# Colors can be written as:
#   - a name: Red, Orange, Yellow, Green, LightGreen, DarkGreen, Turquoise, LightBlue, Blue,
#     DarkBlue, Purple, Pink, Rose, Magenta, Brown, Gold, Silver, Gray, White, Black
#   - or a color code: #FF8800

# How thick the trail is (in pixels, e.g. 5 to 40)
Width = 14

# How long the trail stays visible (in seconds, e.g. 0.3 to 2)
Duration = 0.6

# Ready-made color theme from Themes.txt: Rainbow, Dark, Ocean, Forest, Fire, Purple
# (you can add your own themes there). Custom = use the Colors line below.
Theme = Rainbow

# Your own trail colors (only used when Theme = Custom) - in exactly this order,
# separated by commas. Only one color = single-colored trail.
Colors = Red, Orange, Yellow, Green, Blue, Purple

# How fast the colors change along the trail (0.2 = slow, 1 = normal, 3 = fast)
Speed = 1

# Length of the small pieces the trail is drawn from (in pixels).
# Smaller = smoother trail (e.g. 2), bigger = more 'edgy' (e.g. 15)
SegmentLength = 1

# How often the mouse position is read (in milliseconds).
# Smaller = rounder curves when you move fast (e.g. 1), bigger = more 'edgy' (e.g. 15)
SampleInterval = 2

# Should the trail glow? (yes / no)
Glow = yes

# Draw lines that stay: hold the left mouse button and move = the line stays,
# double-click = all lines disappear. (yes / no)
HoldToDraw = yes

# Show the trail only on the desktop (yes) or everywhere, also over other programs (no)
OnlyOnDesktop = yes
";

    public const string MouseTemplate =
@"# ===== MouseTrail mouse settings =====
# Change a value and save (Ctrl+S) - the program applies it immediately.
# Lines starting with # are just comments.

# Size of the mouse cursor in pixels (32 = normal, e.g. 16 to 128)
CursorSize = 32

# Color of the mouse cursor:
#   - Default = normal Windows cursor
#   - one color: a name like Blue or a code like #FF8800
#   - a theme from Themes.txt: Rainbow, Dark, Ocean, Forest, Fire, Purple
#     = the cursor keeps changing its color
CursorColor = Default

# How fast the cursor changes its colors with a theme (0.2 = slow, 1 = normal, 3 = fast)
CursorColorSpeed = 1

# Color of the outline around the mouse cursor: one color or a theme from Themes.txt
# (e.g. CursorOutline = Rainbow = the outline keeps changing its color)
CursorOutline = Black

# Your own cursor picture: put a picture (png, jpg, gif, bmp, ico) next to MouseTrail.exe
# and write its name here, e.g.  CursorImage = cat.png   (empty = arrow).
# Pictures with a transparent background (PNG) look best.
CursorImage =

# Where the click happens on your picture: TopLeft or Center
CursorClickPoint = TopLeft

# Mouse speed: 1 = very slow, 10 = normal, 20 = very fast. Default = don't change.
MouseSpeed = Default

# Change the cursor only on the desktop (yes) or everywhere (no)
CursorOnlyOnDesktop = yes
";

    public static string MousePath(string settingsPath)
    {
        return Path.Combine(Path.GetDirectoryName(settingsPath), "MouseSettings.txt");
    }

    public const string ThemesTemplate =
@"# ===== MouseTrail color themes =====
# Pick a theme in Settings.txt (Theme = Ocean) or in MouseSettings.txt (CursorColor = Ocean).
# Each line: Name = colors in order (names like Red or codes like #FF8800).
# You can change these themes or add your own lines.

Rainbow = Red, Orange, Yellow, Green, Blue, Purple
Dark    = #101010, #2A2A2A, #464646, #6E6E6E, #A0A0A0, #6E6E6E, #2A2A2A
Ocean   = DarkBlue, Blue, LightBlue, White, LightBlue, Blue
Forest  = DarkGreen, #1E8C3C, Green, #64DC64, LightGreen, #C8FF8C, #64DC64
Fire    = #C81E00, Red, #FF6420, Orange, #FFB400, Yellow, #FFB400
Purple  = #3C1478, #6428B4, Purple, #B464FF, #D2A0FF, #F0D2FF, #B464FF
";

    public static string ThemesPath(string settingsPath)
    {
        return Path.Combine(Path.GetDirectoryName(settingsPath), "Themes.txt");
    }

    static readonly Dictionary<string, Color> Names = new Dictionary<string, Color>(StringComparer.OrdinalIgnoreCase);

    static Settings()
    {
        Add(Color.FromArgb(255, 59, 48), "red", "rot");
        Add(Color.FromArgb(255, 149, 0), "orange");
        Add(Color.FromArgb(255, 214, 0), "yellow", "gelb");
        Add(Color.FromArgb(52, 199, 89), "green", "grün", "gruen");
        Add(Color.FromArgb(150, 240, 80), "lightgreen", "hellgrün", "hellgruen");
        Add(Color.FromArgb(0, 120, 40), "darkgreen", "dunkelgrün", "dunkelgruen");
        Add(Color.FromArgb(0, 210, 200), "turquoise", "türkis", "tuerkis");
        Add(Color.FromArgb(90, 200, 250), "lightblue", "hellblau");
        Add(Color.FromArgb(0, 122, 255), "blue", "blau");
        Add(Color.FromArgb(20, 40, 160), "darkblue", "dunkelblau");
        Add(Color.FromArgb(175, 82, 222), "purple", "violet", "lila", "violett");
        Add(Color.FromArgb(255, 45, 140), "pink");
        Add(Color.FromArgb(255, 160, 200), "rose", "rosa");
        Add(Color.FromArgb(255, 0, 255), "magenta");
        Add(Color.FromArgb(140, 90, 40), "brown", "braun");
        Add(Color.FromArgb(255, 200, 40), "gold");
        Add(Color.FromArgb(200, 200, 210), "silver", "silber");
        Add(Color.FromArgb(140, 140, 140), "gray", "grey", "grau");
        Add(Color.White, "white", "weiß", "weiss");
        Add(Color.Black, "black", "schwarz");
    }

    static void Add(Color c, params string[] names) { foreach (var n in names) Names[n] = c; }

    public static Settings Load(string path)
    {
        var st = new Settings();
        if (!File.Exists(path)) File.WriteAllText(path, Template, new UTF8Encoding(true));
        string mp = MousePath(path);
        if (!File.Exists(mp)) File.WriteAllText(mp, MouseTemplate, new UTF8Encoding(true));
        string theme = null, cursorTheme = null, outlineTheme = null;
        ParseFile(path, st, ref theme, ref cursorTheme, ref outlineTheme);
        ParseFile(mp, st, ref theme, ref cursorTheme, ref outlineTheme);
        if (theme != null && theme.Length > 0 && !theme.Equals("custom", StringComparison.OrdinalIgnoreCase)
            && !theme.Equals("none", StringComparison.OrdinalIgnoreCase))
        {
            var list = new List<Color>();
            if (LookupTheme(path, theme, list, st)) st.Colors = list;
            else st.Errors.Add("Unknown theme: " + theme + " (see Themes.txt)");
        }
        if (cursorTheme != null && !LookupTheme(path, cursorTheme, st.CursorColors, st))
            st.Errors.Add("Unknown cursor color or theme: " + cursorTheme);
        if (outlineTheme != null && !LookupTheme(path, outlineTheme, st.CursorOutlines, st))
            st.Errors.Add("Unknown outline color or theme: " + outlineTheme);
        if (st.Colors.Count == 0)
            foreach (var n in new[] { "red", "orange", "yellow", "green", "blue", "purple" }) st.Colors.Add(Names[n]);
        return st;
    }

    static bool LookupTheme(string settingsPath, string theme, List<Color> list, Settings st)
    {
        string tp = ThemesPath(settingsPath);
        if (!File.Exists(tp)) File.WriteAllText(tp, ThemesTemplate, new UTF8Encoding(true));
        foreach (var raw in File.ReadAllLines(tp))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            int eq = line.IndexOf('=');
            if (eq < 0 || !line.Substring(0, eq).Trim().Equals(theme.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
            list.Clear();
            ParseColors(line.Substring(eq + 1), list, st);
            return true;
        }
        return false;
    }

    static void ParseFile(string path, Settings st, ref string theme, ref string cursorTheme, ref string outlineTheme)
    {
        foreach (var raw in File.ReadAllLines(path))
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            int eq = line.IndexOf('=');
            if (eq < 0) continue;
            string key = line.Substring(0, eq).Trim().ToLowerInvariant();
            string val = line.Substring(eq + 1).Trim();
            string low = val.ToLowerInvariant();
            switch (key)
            {
                case "width": st.Width = (float)Number(val, st.Width, 1, 200, st, key); break;
                case "duration": st.Duration = Number(val, st.Duration, 0.05, 10, st, key); break;
                case "speed": st.Speed = Number(val, st.Speed, 0, 20, st, key); break;
                case "sampleinterval": st.SampleInterval = (int)Math.Round(Number(val, st.SampleInterval, 1, 50, st, key)); break;
                case "segmentlength": st.SegmentLength = (float)Number(val, st.SegmentLength, 1, 100, st, key); break;
                case "glow": st.Glow = !(low == "no" || low == "off" || low == "false" || low == "0"); break;
                case "holdtodraw": st.HoldToDraw = !(low == "no" || low == "off" || low == "false" || low == "0"); break;
                case "theme": theme = val; break;
                case "colors": ParseColors(val, st.Colors, st); break;
                case "cursorcolor":
                    st.CursorColors.Clear(); cursorTheme = null;
                    if (!(low == "default" || low == "normal" || low.Length == 0))
                    {
                        var c = ParseColor(val);
                        if (c.HasValue) st.CursorColors.Add(c.Value); else cursorTheme = val;
                    }
                    break;
                case "cursorcolorspeed": st.CursorColorSpeed = Number(val, st.CursorColorSpeed, 0, 20, st, key); break;
                case "cursoroutline":
                    {
                        var c = ParseColor(val);
                        st.CursorOutlines.Clear(); outlineTheme = null;
                        if (c.HasValue) st.CursorOutlines.Add(c.Value); else outlineTheme = val;
                    }
                    break;
                case "cursorsize": st.CursorSize = (int)Math.Round(Number(val, st.CursorSize, 8, 256, st, key)); break;
                case "cursorimage":
                    if (val.Length == 0 || low == "none" || low == "default") st.CursorImage = null;
                    else
                    {
                        string ip = Path.Combine(Path.GetDirectoryName(path), val.Trim('"'));
                        if (File.Exists(ip)) st.CursorImage = ip; else st.Errors.Add("Cursor picture not found: " + val);
                    }
                    break;
                case "cursorclickpoint": st.CursorCenter = low == "center" || low == "middle" || low == "mitte"; break;
                case "mousespeed":
                    if (low == "default" || low == "normal" || low.Length == 0) st.MouseSpeed = 0;
                    else st.MouseSpeed = (int)Math.Round(Number(val, 10, 1, 20, st, key));
                    break;
                case "onlyondesktop": st.OnlyOnDesktop = !(low == "no" || low == "off" || low == "false" || low == "0"); break;
                case "cursoronlyondesktop": st.CursorOnlyOnDesktop = !(low == "no" || low == "off" || low == "false" || low == "0"); break;
                default:
                    st.Errors.Add("Unknown setting in " + Path.GetFileName(path) + ": " + line.Substring(0, eq).Trim());
                    break;
            }
        }
    }

    static void ParseColors(string val, List<Color> list, Settings st)
    {
        foreach (var part in val.Split(','))
        {
            if (part.Trim().Length == 0) continue;
            Color? c = ParseColor(part);
            if (c.HasValue) list.Add(c.Value); else st.Errors.Add("Unknown color: " + part.Trim());
        }
    }

    static double Number(string val, double old, double min, double max, Settings st, string key)
    {
        double d;
        if (double.TryParse(val.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out d))
            return Math.Max(min, Math.Min(max, d));
        st.Errors.Add("Not a number for " + key + ": " + val);
        return old;
    }

    static Color? ParseColor(string s)
    {
        s = s.Trim();
        Color c;
        if (Names.TryGetValue(s, out c)) return c;
        if (s.StartsWith("#") && s.Length == 7)
        {
            int v;
            if (int.TryParse(s.Substring(1), NumberStyles.HexNumber, null, out v))
                return Color.FromArgb((v >> 16) & 255, (v >> 8) & 255, v & 255);
        }
        var known = Color.FromName(s);
        if (known.IsKnownColor) return known;
        return null;
    }
}

// ================= Colored mouse cursor =================
static class Cursors2
{
    static bool changed = false;
    static Settings cur;     // settings of the cursor that is shown
    static long shown = -1;  // which color step is shown right now
    const int Steps = 8; // in-between colors from one theme color to the next

    static int origSpeed = -1;

    // Mouse speed 1-20 (0 = leave it). Not saved permanently - the old speed comes back when MouseTrail closes.
    public static void SetSpeed(int speed)
    {
        if (origSpeed < 0)
        {
            int cur = 10;
            if (!SystemParametersInfo(0x70, 0, ref cur, 0)) return; // SPI_GETMOUSESPEED
            origSpeed = cur;
        }
        SystemParametersInfo(0x71, 0, (IntPtr)(speed > 0 ? speed : origSpeed), 0); // SPI_SETMOUSESPEED
    }

    public static void RestoreAll()
    {
        Restore();
        if (origSpeed > 0) SystemParametersInfo(0x71, 0, (IntPtr)origSpeed, 0);
    }

    public static void Apply(Settings st)
    {
        cur = st;
        shown = -1;
    }

    // Shows the right colors for the time t (seconds); only changes the cursor when a color changes
    public static void Update(double t, double speed)
    {
        if (cur == null) return;
        long step = (long)(t * speed * 1.5 * Steps);
        bool pic = cur.CursorImage != null;
        int nf = pic || cur.CursorColors.Count <= 1 ? 1 : cur.CursorColors.Count * Steps;
        int no = pic || cur.CursorOutlines.Count <= 1 ? 1 : cur.CursorOutlines.Count * Steps;
        long key = (step % nf) * 100000 + step % no;
        if (key == shown) return;
        IntPtr c = Build(cur, Mix(cur.CursorColors, step % nf, Color.White), Mix(cur.CursorOutlines, step % no, Color.Black));
        if (c != IntPtr.Zero && SetSystemCursor(c, 32512)) changed = true; // OCR_NORMAL - Windows takes over the handle
        shown = key;
    }

    // Color number i of the smooth way round through the colors (Steps in-between colors each)
    static Color Mix(List<Color> cs, long i, Color def)
    {
        if (cs.Count == 0) return def;
        if (cs.Count == 1) return cs[0];
        Color a = cs[(int)(i / Steps) % cs.Count], b = cs[(int)(i / Steps + 1) % cs.Count];
        float k = (i % Steps) / (float)Steps;
        return Color.FromArgb((int)(a.R + (b.R - a.R) * k), (int)(a.G + (b.G - a.G) * k), (int)(a.B + (b.B - a.B) * k));
    }

    static void Free()
    {
        cur = null;
        shown = -1;
    }

    static IntPtr Build(Settings st, Color fill, Color outline)
    {
        int s = st.CursorSize;
        float k = s / 32f;
        float hx = 1.5f * k, hy = 1.5f * k;
        using (var bmp = new Bitmap(s, s, PixelFormat.Format32bppArgb))
        {
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.Clear(Color.Transparent);
                Image pic = null;
                if (st.CursorImage != null)
                {
                    try { pic = Image.FromStream(new MemoryStream(File.ReadAllBytes(st.CursorImage))); }
                    catch (Exception) { pic = null; }
                }
                if (pic != null)
                {
                    // Fit the picture into the cursor square, keeping its shape
                    float f = Math.Min((float)s / pic.Width, (float)s / pic.Height);
                    float w = pic.Width * f, h = pic.Height * f;
                    float x = st.CursorCenter ? (s - w) / 2 : 0, y = st.CursorCenter ? (s - h) / 2 : 0;
                    g.DrawImage(pic, x, y, w, h);
                    pic.Dispose();
                    if (st.CursorCenter) { hx = s / 2f; hy = s / 2f; } else { hx = 0; hy = 0; }
                }
                else
                {
                    var p = new[] { P(1.5f,1.5f,k), P(1.5f,21,k), P(6.5f,16.5f,k), P(9.5f,23.5f,k), P(12.5f,22,k), P(9.5f,15.5f,k), P(15.5f,15.5f,k) };
                    using (var b = new SolidBrush(fill)) g.FillPolygon(b, p);
                    using (var pen = new Pen(outline, 1.4f * k) { LineJoin = LineJoin.Round }) g.DrawPolygon(pen, p);
                }
            }
            IntPtr hIcon = bmp.GetHicon();
            ICONINFO ii;
            GetIconInfo(hIcon, out ii);
            ii.fIcon = false;
            ii.xHotspot = (int)hx;
            ii.yHotspot = (int)hy;
            IntPtr cur = CreateIconIndirect(ref ii);
            DeleteObject(ii.hbmColor); DeleteObject(ii.hbmMask); DestroyIcon(hIcon);
            return cur;
        }
    }

    public static void Restore()
    {
        Free();
        if (!changed) return;
        SystemParametersInfo(0x57, 0, IntPtr.Zero, 0); // SPI_SETCURSORS: reload the Windows cursors
        changed = false;
    }

    static PointF P(float x, float y, float k) { return new PointF(x * k, y * k); }

    [StructLayout(LayoutKind.Sequential)]
    struct ICONINFO { public bool fIcon; public int xHotspot, yHotspot; public IntPtr hbmMask, hbmColor; }
    [DllImport("user32.dll")] static extern int GetSystemMetrics(int i);
    [DllImport("user32.dll")] static extern bool GetIconInfo(IntPtr h, out ICONINFO ii);
    [DllImport("user32.dll")] static extern IntPtr CreateIconIndirect(ref ICONINFO ii);
    [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr CopyIcon(IntPtr h);
    [DllImport("user32.dll")] static extern bool SetSystemCursor(IntPtr h, uint id);
    [DllImport("user32.dll")] static extern bool SystemParametersInfo(uint a, uint b, IntPtr c, uint d);
    [DllImport("user32.dll")] static extern bool SystemParametersInfo(uint a, uint b, ref int c, uint d);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr o);
}

// ================= Trail window =================
class TrailWindow : Form
{
    struct TrailPoint { public float X, Y; public double T; public double D; public bool Hold; } // D = distance along the trail, Hold = left button down

    // Lines drawn while holding the left mouse button - they stay until double-click
    readonly List<List<TrailPoint>> strokes = new List<List<TrailPoint>>();
    List<TrailPoint> curStroke;
    Bitmap strokeLayer;
    Graphics sg;
    bool leftWasDown;
    double lastPress = -10;
    POINT lastPressPos;

    readonly List<TrailPoint> points = new List<TrailPoint>();
    // The mouse is read on its own thread every few ms (SampleInterval) - much more often than the screen is redrawn,
    // so fast circles stay round instead of turning into polygons.
    readonly List<TrailPoint> pending = new List<TrailPoint>();
    readonly object sampleLock = new object();
    volatile bool sampling, running = true;
    volatile int vsLeft, vsTop;
    Thread sampler;
    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    readonly NotifyIcon tray = new NotifyIcon();
    readonly string settingsPath = Path.Combine(Application.StartupPath, "Settings.txt");
    Settings settings;
    DateTime settingsTime, themesTime, mouseTime;
    string MouseFile { get { return Settings.MousePath(settingsPath); } }
    string ThemesFile { get { return Settings.ThemesPath(settingsPath); } }
    double lastCheck, lastRaise;
    bool enabled = true;
    bool wasEmpty = false;
    bool cursorColored = false;
    Rectangle vs;

    IntPtr screenDC, memDC, dib, oldBmp;
    Bitmap image;
    Graphics g;

    public TrailWindow()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        vs = SystemInformation.VirtualScreen;
        Bounds = vs;

        LoadSettings(false);

        var menu = new ContextMenuStrip();
        menu.Items.Add("Open settings", null, (s, e) => OpenSettings());
        menu.Items.Add("Open mouse settings", null, (s, e) => Process.Start("notepad.exe", "\"" + MouseFile + "\""));
        menu.Items.Add("Open themes", null, (s, e) => Process.Start("notepad.exe", "\"" + ThemesFile + "\""));
        var on = new ToolStripMenuItem("Trail enabled") { Checked = true, CheckOnClick = true };
        on.CheckedChanged += (s, e) => enabled = on.Checked;
        menu.Items.Add(on);
        menu.Items.Add("Exit", null, (s, e) => Close());
        tray.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        tray.Text = "MouseTrail";
        tray.ContextMenuStrip = menu;
        tray.DoubleClick += (s, e) => OpenSettings();
        tray.Visible = true;

        Microsoft.Win32.SystemEvents.DisplaySettingsChanged += (s, e) => CreateBuffer();

        timer.Interval = 15;
        timer.Tick += (s, e) => Tick();
    }

    void OpenSettings() { Process.Start("notepad.exe", "\"" + settingsPath + "\""); }

    void LoadSettings(bool notify)
    {
        try
        {
            if (!File.Exists(ThemesFile)) File.WriteAllText(ThemesFile, Settings.ThemesTemplate, new UTF8Encoding(true));
            settings = Settings.Load(settingsPath);
            settingsTime = File.GetLastWriteTime(settingsPath);
            themesTime = File.GetLastWriteTime(ThemesFile);
            mouseTime = File.GetLastWriteTime(MouseFile);
            cursorColored = false; // redraw the cursor with the new colors
            if (!settings.HoldToDraw) ClearStrokes();
            RedrawStrokes();       // kept lines in the new colors/width
            Cursors2.Restore();
            Cursors2.SetSpeed(settings.MouseSpeed);
            if (notify)
            {
                if (settings.Errors.Count > 0) tray.ShowBalloonTip(4000, "MouseTrail - problem in settings", string.Join("\n", settings.Errors), ToolTipIcon.Warning);
                else tray.ShowBalloonTip(1500, "MouseTrail", "Settings applied", ToolTipIcon.Info);
            }
        }
        catch (IOException) { /* file is being saved right now - try again later */ }
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            // LAYERED | TRANSPARENT (click-through) | TOOLWINDOW | NOACTIVATE | TOPMOST
            cp.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x8000000 | 0x8;
            return cp;
        }
    }

    protected override bool ShowWithoutActivation { get { return true; } }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        CreateBuffer();
        timer.Start();
        sampler = new Thread(SampleLoop) { IsBackground = true };
        sampler.Start();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        timer.Stop();
        running = false;
        Cursors2.RestoreAll();
        tray.Visible = false;
        tray.Dispose();
        FreeBuffer();
        base.OnFormClosed(e);
    }

    // ---------- Drawing buffer (DIB with alpha channel) ----------
    void CreateBuffer()
    {
        FreeBuffer();
        vs = SystemInformation.VirtualScreen;
        vsLeft = vs.Left; vsTop = vs.Top;
        Bounds = vs;
        screenDC = GetDC(IntPtr.Zero);
        memDC = CreateCompatibleDC(screenDC);
        var bi = new BITMAPINFO();
        bi.biSize = Marshal.SizeOf(typeof(BITMAPINFO));
        bi.biWidth = vs.Width;
        bi.biHeight = -vs.Height; // top-down
        bi.biPlanes = 1;
        bi.biBitCount = 32;
        IntPtr bits;
        dib = CreateDIBSection(screenDC, ref bi, 0, out bits, IntPtr.Zero, 0);
        oldBmp = SelectObject(memDC, dib);
        image = new Bitmap(vs.Width, vs.Height, vs.Width * 4, PixelFormat.Format32bppPArgb, bits);
        g = Graphics.FromImage(image);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        strokeLayer = new Bitmap(vs.Width, vs.Height, PixelFormat.Format32bppPArgb);
        sg = Graphics.FromImage(strokeLayer);
        sg.SmoothingMode = SmoothingMode.AntiAlias;
        RedrawStrokes();
        wasEmpty = false;
    }

    // Draws all kept lines again (after a display change or new settings)
    void RedrawStrokes()
    {
        if (sg == null) return;
        sg.Clear(Color.Transparent);
        foreach (var s in strokes)
            for (int i = 1; i < s.Count; i++)
                if (s != curStroke || i < s.Count - 1) DrawSegment(sg, s, i, 0, true);
    }

    void ClearStrokes()
    {
        strokes.Clear();
        curStroke = null;
        if (sg != null) sg.Clear(Color.Transparent);
    }

    void EndStroke()
    {
        if (curStroke != null && curStroke.Count >= 2) DrawSegment(sg, curStroke, curStroke.Count - 1, 0, true);
        else if (curStroke != null) strokes.Remove(curStroke); // just a click, no line
        curStroke = null;
    }

    void FreeBuffer()
    {
        if (g != null) { g.Dispose(); g = null; }
        if (image != null) { image.Dispose(); image = null; }
        if (sg != null) { sg.Dispose(); sg = null; }
        if (strokeLayer != null) { strokeLayer.Dispose(); strokeLayer = null; }
        if (memDC != IntPtr.Zero) { SelectObject(memDC, oldBmp); DeleteDC(memDC); memDC = IntPtr.Zero; }
        if (dib != IntPtr.Zero) { DeleteObject(dib); dib = IntPtr.Zero; }
        if (screenDC != IntPtr.Zero) { ReleaseDC(IntPtr.Zero, screenDC); screenDC = IntPtr.Zero; }
    }

    // ---------- Main loop ----------
    void SampleLoop()
    {
        timeBeginPeriod(1); // makes Thread.Sleep(2) really ~2 ms
        float lx = float.NaN, ly = 0;
        bool wasDown = false;
        while (running)
        {
            if (sampling)
            {
                POINT p; GetCursorPos(out p);
                float x = p.X - vsLeft, y = p.Y - vsTop;
                var st0 = settings;
                bool down = st0 != null && st0.HoldToDraw && (GetAsyncKeyState(0x01) & 0x8000) != 0;
                // a new point when the mouse moved - or when the button was just pressed (start of a line)
                if (float.IsNaN(lx) || Math.Abs(lx - x) + Math.Abs(ly - y) > 0.5f || (down && !wasDown))
                {
                    lock (sampleLock) pending.Add(new TrailPoint { X = x, Y = y, T = clock.Elapsed.TotalSeconds, Hold = down });
                    lx = x; ly = y;
                }
                wasDown = down;
            }
            else { lx = float.NaN; wasDown = false; }
            var st = settings;
            Thread.Sleep(st != null ? st.SampleInterval : 2);
        }
        timeEndPeriod(1);
    }

    static float Spline(float p0, float p1, float p2, float p3, float u)
    {
        return 0.5f * (2 * p1 + (p2 - p0) * u + (2 * p0 - 5 * p1 + 4 * p2 - p3) * u * u + (3 * p1 - p0 - 3 * p2 + p3) * u * u * u);
    }

    void Tick()
    {
        double now = clock.Elapsed.TotalSeconds;

        // Settings file changed? (checked twice per second)
        if (now - lastCheck > 0.5)
        {
            lastCheck = now;
            try
            {
                if (!File.Exists(settingsPath) || File.GetLastWriteTime(settingsPath) != settingsTime
                    || File.GetLastWriteTime(ThemesFile) != themesTime
                    || File.GetLastWriteTime(MouseFile) != mouseTime) LoadSettings(true);
            }
            catch (IOException) { }
        }

        bool onDesktop = enabled && DesktopIsActive();
        bool desktop = settings.OnlyOnDesktop ? onDesktop : enabled; // "desktop" = the trail is shown now

        // Color the cursor while the desktop is active (or everywhere)
        bool wantColor = (settings.CursorOnlyOnDesktop ? onDesktop : enabled) && settings.CustomCursor;
        if (wantColor && !cursorColored) { Cursors2.Apply(settings); cursorColored = true; }
        else if (!wantColor && cursorColored) { Cursors2.Restore(); cursorColored = false; }
        if (cursorColored) Cursors2.Update(clock.Elapsed.TotalSeconds, settings.CursorColorSpeed);

        sampling = desktop;

        // Keep the trail above full-screen windows like BlackScreen
        if (desktop && now - lastRaise > 0.5)
        {
            lastRaise = now;
            SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010); // HWND_TOPMOST, NOSIZE|NOMOVE|NOACTIVATE
        }
        lock (sampleLock)
        {
            if (desktop)
                foreach (var q in pending)
                {
                    var r = q;
                    if (points.Count > 0)
                    {
                        var last = points[points.Count - 1];
                        r.D = last.D + Math.Sqrt((r.X - last.X) * (r.X - last.X) + (r.Y - last.Y) * (r.Y - last.Y));
                    }
                    points.Add(r);
                    AddToStroke(r);
                }
            pending.Clear();
        }
        if (!desktop) { points.Clear(); EndStroke(); }

        // Left button released -> the line is finished (but stays)
        if (curStroke != null && (GetAsyncKeyState(0x01) & 0x8000) == 0) EndStroke();

        // Double-click with the left button on the desktop removes all kept lines
        bool leftDown = (GetAsyncKeyState(0x01) & 0x8000) != 0;
        if (desktop && leftDown && !leftWasDown)
        {
            POINT c; GetCursorPos(out c);
            if (now - lastPress < GetDoubleClickTime() / 1000.0
                && Math.Abs(c.X - lastPressPos.X) <= 8 && Math.Abs(c.Y - lastPressPos.Y) <= 8)
            {
                ClearStrokes();
                lastPress = -10;
            }
            else { lastPress = now; lastPressPos = c; }
        }
        leftWasDown = leftDown;

        points.RemoveAll(q => now - q.T > settings.Duration);

        bool showStrokes = desktop && strokes.Count > 0;
        if (points.Count < 2 && !showStrokes)
        {
            if (!wasEmpty) { g.Clear(Color.Transparent); Present(); wasEmpty = true; }
            return;
        }
        wasEmpty = false;

        if (showStrokes)
        {
            g.CompositingMode = CompositingMode.SourceCopy;
            g.DrawImageUnscaled(strokeLayer, 0, 0);
            g.CompositingMode = CompositingMode.SourceOver;
        }
        else g.Clear(Color.Transparent);
        for (int i = 1; i < points.Count; i++) DrawSegment(g, points, i, now, false);
        Present();
    }

    void AddToStroke(TrailPoint r)
    {
        if (!r.Hold) { EndStroke(); return; }
        if (curStroke == null) { curStroke = new List<TrailPoint>(); strokes.Add(curStroke); }
        curStroke.Add(r);
        // a piece can be drawn once the point after it is known (for the smooth curve)
        if (curStroke.Count >= 3) DrawSegment(sg, curStroke, curStroke.Count - 2, 0, true);
    }

    Pen pen = new Pen(Color.White, 1f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
    Pen glow = new Pen(Color.White, 1f) { StartCap = LineCap.Round, EndCap = LineCap.Round };

    // Draws the piece from pts[i-1] to pts[i] as a smooth curve (Catmull-Rom spline) in small pieces.
    // keep = a kept line (full color, no fading)
    void DrawSegment(Graphics gr, List<TrailPoint> pts, int i, double now, bool keep)
    {
        if (gr == null) return;
        int n = pts.Count;
        var p0 = pts[Math.Max(i - 2, 0)]; var p1 = pts[i - 1];
        var p2 = pts[i]; var p3 = pts[Math.Min(i + 1, n - 1)];
        double dist = p2.D - p1.D;
        int steps = Math.Max(1, Math.Min(300, (int)Math.Ceiling(dist / settings.SegmentLength)));
        float pieceLen = (float)(dist / steps);
        float px = p1.X, py = p1.Y;
        // The glow is soft, so it is drawn from longer pieces (much faster with a small SegmentLength)
        int glowEvery = Math.Max(1, (int)(settings.Width * 0.5f / Math.Max(0.1f, pieceLen)));
        float gx = px, gy = py;
        for (int s = 1; s <= steps; s++)
        {
            float u = (float)s / steps;
            float x = Spline(p0.X, p1.X, p2.X, p3.X, u);
            float y = Spline(p0.Y, p1.Y, p2.Y, p3.Y, u);
            double t = p1.T + (p2.T - p1.T) * u;
            double d = p1.D + (p2.D - p1.D) * u;
            float f = keep ? 1f : (float)(1 - (now - t) / settings.Duration); // 1 = new, 0 = old
            if (f > 0)
            {
                Color color = ColorAt(d / 50.0 * settings.Speed);
                float width = Math.Max(1f, settings.Width * (0.15f + 0.85f * f));
                if (settings.Glow && (s % glowEvery == 0 || s == steps))
                {
                    // less glow per piece when pieces are short, so overlapping caps don't get too bright
                    float glowLen = (float)Math.Sqrt((x - gx) * (x - gx) + (y - gy) * (y - gy));
                    float glowAlpha = 70 * f * Math.Min(1f, 0.25f + glowLen / (width * 2.2f));
                    glow.Color = Color.FromArgb((int)glowAlpha, color);
                    glow.Width = width * 2.2f;
                    gr.DrawLine(glow, gx, gy, x, y);
                    gx = x; gy = y;
                }
                pen.Color = Color.FromArgb((int)(230 * f), color);
                pen.Width = width;
                gr.DrawLine(pen, px, py, x, y);
            }
            px = x; py = y;
        }
    }

    // Color from the color list - smoothly blended, in the configured order
    Color ColorAt(double t)
    {
        var l = settings.Colors;
        if (l.Count == 1) return l[0];
        int n = l.Count;
        double pos = t % n;
        int i = (int)pos;
        double f = pos - i;
        Color c1 = l[i % n], c2 = l[(i + 1) % n];
        return Color.FromArgb(
            (int)(c1.R + (c2.R - c1.R) * f),
            (int)(c1.G + (c2.G - c1.G) * f),
            (int)(c1.B + (c2.B - c1.B) * f));
    }

    void Present()
    {
        var dst = new POINT { X = vs.Left, Y = vs.Top };
        var size = new SIZE { cx = vs.Width, cy = vs.Height };
        var src = new POINT();
        var blend = new BLENDFUNCTION { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = 255, AlphaFormat = 1 };
        UpdateLayeredWindow(Handle, screenDC, ref dst, ref size, memDC, ref src, 0, ref blend, 2);
    }

    static bool DesktopIsActive()
    {
        IntPtr h = GetForegroundWindow();
        if (h == IntPtr.Zero) return true;
        var sb = new StringBuilder(64);
        GetClassName(h, sb, sb.Capacity);
        string k = sb.ToString();
        if (k == "Progman" || k == "WorkerW") return true;
        // The BlackScreen program counts as desktop too
        var title = new StringBuilder(64);
        GetWindowText(h, title, title.Capacity);
        return title.ToString() == "MouseTrail BlackScreen";
    }

    // ---------- Windows API ----------
    [StructLayout(LayoutKind.Sequential)] struct POINT { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)] struct SIZE { public int cx, cy; }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct BLENDFUNCTION { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }
    [StructLayout(LayoutKind.Sequential)]
    struct BITMAPINFO
    {
        public int biSize, biWidth, biHeight;
        public short biPlanes, biBitCount;
        public int biCompression, biSizeImage, biXPelsPerMeter, biYPelsPerMeter, biClrUsed, biClrImportant;
        public int bmiColors;
    }

    [DllImport("winmm.dll")] static extern uint timeBeginPeriod(uint ms);
    [DllImport("winmm.dll")] static extern uint timeEndPeriod(uint ms);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll")] static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] static extern uint GetDoubleClickTime();
    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h, IntPtr dc);
    [DllImport("user32.dll")]
    static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref POINT pDst, ref SIZE sz, IntPtr src, ref POINT pSrc, int key, ref BLENDFUNCTION bf, int flags);
    [DllImport("gdi32.dll")] static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr o);
    [DllImport("gdi32.dll")]
    static extern IntPtr CreateDIBSection(IntPtr dc, ref BITMAPINFO bi, uint usage, out IntPtr bits, IntPtr sec, uint off);
}
