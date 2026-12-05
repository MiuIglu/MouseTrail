# BlackScreen ⬛

Turns **all your monitors black** — press **Esc** to get back. There are two versions:

| Program | What you see | Good for |
|---|---|---|
| **BlackScreen** | Nothing — completely black, even the **mouse cursor is hidden** | A dark room, a break, hiding your screen quickly |
| **BlackScreen + MouseTrail** | Black, but the **mouse stays visible** | Playing around with [**MouseTrail**](https://github.com/MiuIglu/MouseTrail) 🌈 |

Available for **Windows** and **Linux**.

## 🌈 Combo with MouseTrail

[**MouseTrail**](https://github.com/MiuIglu/MouseTrail) is my other program: it draws a colorful, glowing trail behind your mouse while you are on the desktop. On a black screen the trail looks best:

1. Download and start [**MouseTrail**](https://github.com/MiuIglu/MouseTrail/releases).
2. Start **BlackScreen + MouseTrail**.
3. Move the mouse and draw with the trail. ✨ **Hold the left mouse button** to draw lines that stay — **double-click** erases them.
4. Press **Esc** to leave the black screen.

MouseTrail automatically shows the trail on *BlackScreen + MouseTrail*. You can choose the trail colors in MouseTrail's settings (for example `Theme = Fire` or `Theme = Ocean`).

> The normal **BlackScreen** hides everything — no mouse, no trail.

---

## 🪟 Windows

1. Go to [**Releases**](../../releases) and download `BlackScreen-Windows.zip`.
2. Unzip it (right-click → **Extract All**). You get `BlackScreen.exe` and `BlackScreen+MouseTrail.exe`.
3. Double-click the one you want — the screen goes black.
4. Press **Esc** to close it.

> **Windows warning:** Because the programs are not signed, Windows may show *"Windows protected your PC"*. Click **More info** → **Run anyway**.

### Build it yourself

No extra tools needed — the C# compiler is part of Windows (.NET Framework 4). In the `windows` folder:

```powershell
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:winexe /optimize /win32icon:BlackScreen.ico /out:BlackScreen.exe BlackScreen.cs
& $csc /nologo /target:winexe /optimize /win32icon:BlackScreen.ico /out:BlackScreen+MouseTrail.exe BlackScreen+MouseTrail.cs
```

To redraw the icon: `powershell -ExecutionPolicy Bypass -File .\CreateIcon.ps1`

---

## 🐧 Linux

1. Go to [**Releases**](../../releases), download `BlackScreen-Linux.zip` and unzip it.
2. Install what it needs — open a terminal and type the line for your Linux:

| Linux | Command |
|---|---|
| Ubuntu, Debian, Linux Mint | `sudo apt install python3-gi gir1.2-gtk-3.0` |
| Fedora | `sudo dnf install python3-gobject gtk3` |
| Arch, Manjaro | `sudo pacman -S python-gobject gtk3` |

3. Start it:

   ```bash
   cd ~/Downloads/BlackScreen
   python3 black_screen.py                    # completely black
   python3 black_screen+mouse_trail.py        # black, mouse visible (for MouseTrail)
   ```

   Press **Esc** to close it.

4. **Optional – icons on the desktop and in the app menu:** run `sh install.sh` in the folder. On Ubuntu, right-click each desktop icon once and choose **Allow Launching**. Keep the folder where it is afterwards — the icons point to it.

---

## 📁 Files

| File | Content |
|---|---|
| `windows/BlackScreen.cs` | BlackScreen for Windows (C#, Windows Forms) |
| `windows/BlackScreen+MouseTrail.cs` | BlackScreen + MouseTrail for Windows |
| `windows/BlackScreen.ico` | The program icon |
| `windows/CreateIcon.ps1` | Script that draws the icon |
| `linux/black_screen.py` | BlackScreen for Linux (Python 3 + GTK 3) |
| `linux/black_screen+mouse_trail.py` | BlackScreen + MouseTrail for Linux |
| `linux/black_screen.png` | The icon for Linux |
| `linux/install.sh` | Adds both programs with their icon to the desktop and app menu |
