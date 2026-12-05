#!/usr/bin/env python3
# BlackScreen + MouseTrail for Linux - fills all monitors with black, but the mouse cursor stays visible.
# Together with MouseTrail (https://github.com/MiuIglu/MouseTrail) the colorful trail is shown on it.
# Press Esc to close it.
# Needs Python 3 + GTK 3 (PyGObject).
import os
import sys

os.environ.setdefault("GDK_BACKEND", "x11")  # X11, so MouseTrail can find this window

try:
    import gi
    gi.require_version("Gtk", "3.0")
    gi.require_version("Gdk", "3.0")
    from gi.repository import Gtk, Gdk
except (ImportError, ValueError):
    sys.exit("BlackScreen needs GTK 3 for Python. See README: install python3-gi / python3-gobject.")

HERE = os.path.dirname(os.path.abspath(__file__))
ICON_PATH = os.path.join(HERE, "black_screen.png")


def main():
    if os.path.exists(ICON_PATH):
        Gtk.Window.set_default_icon_from_file(ICON_PATH)

    css = Gtk.CssProvider()
    css.load_from_data(b"window { background-color: #000000; }")
    Gtk.StyleContext.add_provider_for_screen(
        Gdk.Screen.get_default(), css, Gtk.STYLE_PROVIDER_PRIORITY_APPLICATION)

    def on_key(win, event):
        if event.keyval == Gdk.KEY_Escape:
            Gtk.main_quit()
        return True

    # One black fullscreen window per monitor.
    # The title "MouseTrail BlackScreen" tells MouseTrail to show the trail here.
    display = Gdk.Display.get_default()
    for i in range(display.get_n_monitors()):
        win = Gtk.Window(title="MouseTrail BlackScreen")
        win.set_decorated(False)
        win.connect("key-press-event", on_key)
        win.connect("destroy", Gtk.main_quit)
        geo = display.get_monitor(i).get_geometry()
        win.move(geo.x, geo.y)
        win.resize(geo.width, geo.height)
        win.show_all()
        win.fullscreen_on_monitor(Gdk.Screen.get_default(), i)
        win.present()

    Gtk.main()


if __name__ == "__main__":
    main()
