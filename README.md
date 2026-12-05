# MouseTrail 🖱️🌈

A small program that leaves a colorful, glowing **trail behind your mouse cursor** — by default only while you are on the **desktop**: as soon as you click into another program, the trail disappears so it never gets in your way. With `OnlyOnDesktop = no` it is shown everywhere.

Available for **Windows** and **Linux**.

## Features

- 🌈 Smooth, fading mouse trail in any colors you like
- 🎨 Choose the colors and their order, the width, length and speed of the trail
- ✨ Optional glow effect
- ✏️ Draw lines that stay: hold the left mouse button and move — double-click to erase them
- 🖱️ Mouse settings: cursor size, color (also color-changing like a rainbow), outline, your own picture as cursor, mouse speed
- 🖥️ Works with multiple monitors
- 👆 Click-through: the trail never blocks your clicks
- ⚡ Settings are applied instantly when you save the settings file

## ⬛ Play around on a black screen

Want to just draw and play with the trail? **BlackScreen** is already included — in the [`BlackScreen`](BlackScreen) folder of this project and in the release ZIPs. Start **BlackScreen + MouseTrail** (`BlackScreen+MouseTrail.exe` on Windows, `black_screen+mouse_trail.py` on Linux): all your monitors turn black, the mouse stays visible — and MouseTrail draws its trail on it. The colors look best on black! ✨ Press **Esc** to leave the black screen.

BlackScreen is also available on its own: [**github.com/MiuIglu/BlackScreen**](https://github.com/MiuIglu/BlackScreen).

Works on Windows and Linux.

---

## 🪟 Windows

### Download & start

1. Go to [**Releases**](../../releases) and download `MouseTrail-Windows.zip`.
2. Unzip it (right-click → **Extract All**). You get a folder with `MouseTrail.exe` and `Settings.txt`.
3. Double-click `MouseTrail.exe`.
4. Click on an empty spot on your desktop and move the mouse.

> **Windows warning:** Because the program is not signed, Windows may show *"Windows protected your PC"*. Click **More info** → **Run anyway**.

The program runs in the background. You can find its icon in the system tray (bottom right of the taskbar):

| Action | What it does |
|---|---|
| Double-click the icon | Open the settings |
| Right-click → **Open settings** | Open the settings |
| Right-click → **Trail enabled** | Turn the trail on/off |
| Right-click → **Exit** | Close the program |

### Build it yourself

No extra tools needed — the C# compiler is already part of Windows (.NET Framework 4). In the `windows` folder:

```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /optimize /win32icon:MouseTrail.ico /out:MouseTrail.exe MouseTrail.cs
```

To redraw the icon: `powershell -ExecutionPolicy Bypass -File .\CreateIcon.ps1`

---

## 🐧 Linux

### Install

1. Go to [**Releases**](../../releases), download `MouseTrail-Linux.zip` and unzip it. You get a folder `MouseTrail` with `mouse_trail.py` (the program), `settings.txt` (the settings), `mouse_trail.png` (the icon) and `install.sh`.
2. Install what it needs — open a terminal and type the line for your Linux:

| Linux | Command |
|---|---|
| Ubuntu, Debian, Linux Mint | `sudo apt install python3-gi python3-gi-cairo gir1.2-gtk-3.0 x11-utils xinput` |
| Fedora | `sudo dnf install python3-gobject gtk3 xprop xinput` |
| Arch, Manjaro | `sudo pacman -S python-gobject gtk3 xorg-xprop xorg-xinput` |

3. **Optional – icon on the desktop and in the app menu:** in the terminal, go to the folder and run

   ```bash
   sh install.sh
   ```

   Now MouseTrail has its own icon on the desktop and in the app menu and starts with a double-click. On Ubuntu, right-click the desktop icon once and choose **Allow Launching**.

   > Keep the `MouseTrail` folder where it is after running `install.sh` — the icon points to it.

### Start & stop

Double-click the MouseTrail icon — or, in the terminal, go to the unzipped folder and start it:

```bash
cd ~/Downloads/MouseTrail
python3 mouse_trail.py
```

To change the settings, open `settings.txt` in that folder with any text editor and save.

- **Stop:** press **Ctrl+C** in the terminal, or run `pkill -f mouse_trail.py`
- **Run in the background:** `python3 mouse_trail.py &`

### Good to know

- Works best on **X11**. On **Wayland**, the program runs through XWayland; depending on your desktop, the trail may only follow the mouse partly or not at all — then choose an "X11" / "Xorg" session on the login screen.
- Your desktop needs a **compositor** (normal on GNOME, KDE, Cinnamon, Xfce with compositing turned on).
- The mouse settings (own cursor color, size, picture) work on **X11**.

---

## ⚙️ Settings

On the first start, the program creates a settings file next to the program — `Settings.txt` on Windows, `settings.txt` on Linux. Open it with any text editor (on Windows: double-click the tray icon), change a value and save — the change is applied immediately.

| Setting | Meaning | Example |
|---|---|---|
| `Width` | Thickness of the trail in pixels | `Width = 14` |
| `Duration` | How long the trail stays visible (seconds) | `Duration = 0.6` |
| `Theme` | Ready-made color theme from the themes file: `Rainbow`, `Dark`, `Ocean`, `Forest`, `Fire`, `Purple` — or `Custom` to use `Colors` | `Theme = Ocean` |
| `Colors` | Your own trail colors (when `Theme = Custom`), in this order, separated by commas | `Colors = Red, Orange, Yellow, Green, Blue, Purple` |
| `Speed` | How fast the colors change along the trail | `Speed = 1` |
| `SegmentLength` | Length of the small pieces the trail is drawn from — smaller = smoother | `SegmentLength = 3` |
| `SampleInterval` | How often the mouse position is read, in milliseconds — smaller = rounder curves when you move fast | `SampleInterval = 2` |
| `Glow` | Glow effect around the trail (`yes` / `no`) | `Glow = yes` |
| `HoldToDraw` | Drawing mode: hold the left mouse button and move — the line stays; double-click removes all lines (`yes` / `no`) | `HoldToDraw = yes` |
| `OnlyOnDesktop` | Show the trail only on the desktop (`yes`) or everywhere, also over other programs (`no`) | `OnlyOnDesktop = no` |

### 🖱️ Mouse settings

Everything about the mouse cursor itself lives in its own file — `MouseSettings.txt` on Windows (tray menu → **Open mouse settings**), `mouse_settings.txt` on Linux:

| Setting | Meaning | Example |
|---|---|---|
| `CursorSize` | Size of the mouse cursor in pixels (32 = normal) | `CursorSize = 64` |
| `CursorColor` | Color of the cursor: `Default` (normal cursor), one color — or a **theme** (`Rainbow`, `Ocean`, `Fire`, …): then the cursor keeps changing its color | `CursorColor = Rainbow` |
| `CursorColorSpeed` | How fast the cursor changes its colors with a theme | `CursorColorSpeed = 1` |
| `CursorOutline` | Color of the outline around the cursor — one color or a **theme** (then the outline keeps changing its color) | `CursorOutline = Fire` |
| `CursorImage` | Your own picture as cursor — put it next to the program and write its name (empty = arrow) | `CursorImage = cat.png` |
| `CursorClickPoint` | Where you click on your picture: `TopLeft` or `Center` | `CursorClickPoint = Center` |
| `MouseSpeed` | Mouse speed from 1 (slow) to 20 (fast), 10 = normal, `Default` = don't change. Back to normal when MouseTrail closes | `MouseSpeed = 14` |
| `CursorOnlyOnDesktop` | Change the cursor only on the desktop (`yes`) or everywhere (`no`) | `CursorOnlyOnDesktop = no` |

> On Linux, MouseTrail hides the real cursor and draws its own one — this works on **X11**. `MouseSpeed` needs the tool `xinput`.

**Colors** can be written as a name — Red, Orange, Yellow, Green, LightGreen, DarkGreen, Turquoise, LightBlue, Blue, DarkBlue, Purple, Pink, Rose, Magenta, Brown, Gold, Silver, Gray, White, Black — or as a color code like `#FF8800`.

### Themes

The themes live in their own file next to the settings — `Themes.txt` on Windows (tray menu → **Open themes**), `themes.txt` on Linux. Each line is a theme name followed by its colors:

| Theme | Colors |
|---|---|
| `Rainbow` | red, orange, yellow, green, blue, purple |
| `Dark` | black and shades of gray |
| `Ocean` | dark blue, blue, light blue, white |
| `Forest` | many shades of green |
| `Fire` | red, orange, yellow |
| `Purple` | many shades of purple |

You can change a theme or add your own line, e.g. `Candy = Pink, Rose, White`, and then use it with `Theme = Candy`.

If something in the file is wrong (for example a misspelled color), a small message tells you what is wrong.

### Example: an "ocean" trail

```
Width = 20
Duration = 1
Theme = Custom
Colors = DarkBlue, Blue, Turquoise, White
Speed = 0.5
Glow = yes
```

## 📁 Files

| File | Content |
|---|---|
| `windows/MouseTrail.cs` | The Windows program (C#, Windows Forms) |
| `windows/MouseTrail.ico` | The program icon |
| `windows/CreateIcon.ps1` | Script that draws the icon |
| `windows/Settings.txt` | Example settings for Windows |
| `windows/MouseSettings.txt` | Mouse settings for Windows |
| `windows/Themes.txt` | Color themes for Windows |
| `linux/mouse_settings.txt` | Mouse settings for Linux |
| `linux/themes.txt` | Color themes for Linux |
| `linux/mouse_trail.py` | The Linux program (Python 3 + GTK 3) |
| `linux/settings.txt` | Default settings for Linux |
| `linux/mouse_trail.png` | The icon for Linux |
| `linux/install.sh` | Adds MouseTrail with its icon to the desktop and app menu |
| `BlackScreen/` | BlackScreen and BlackScreen + MouseTrail (Windows and Linux) — see its [README](BlackScreen/README.md) |
