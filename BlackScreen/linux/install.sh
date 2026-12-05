#!/bin/sh
# Adds BlackScreen and BlackScreen + MouseTrail with their icon to the app menu and the desktop.
DIR="$(cd "$(dirname "$0")" && pwd)"
APPS="$HOME/.local/share/applications"
DESKTOP="$(xdg-user-dir DESKTOP 2>/dev/null || echo "$HOME/Desktop")"
mkdir -p "$APPS"

add() {  # add <file name> <display name> <comment> <script>
    FILE="$APPS/$1.desktop"
    cat > "$FILE" <<EOF
[Desktop Entry]
Type=Application
Name=$2
Comment=$3
Exec=python3 "$DIR/$4"
Icon=$DIR/black_screen.png
Terminal=false
Categories=Utility;
EOF
    chmod +x "$FILE" "$DIR/$4"
    if [ -d "$DESKTOP" ]; then
        cp "$FILE" "$DESKTOP/"
        chmod +x "$DESKTOP/$1.desktop"
        gio set "$DESKTOP/$1.desktop" metadata::trusted true 2>/dev/null
    fi
}

add black-screen "BlackScreen" "Completely black screen, mouse hidden - press Esc to close" black_screen.py
add black-screen-mouse-trail "BlackScreen + MouseTrail" "Black screen with visible mouse, for MouseTrail - press Esc to close" black_screen+mouse_trail.py
echo "BlackScreen installed. Start it from the app menu or the desktop icons."
