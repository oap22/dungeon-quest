#!/bin/sh
set -eu
cd "$(dirname "$0")"
prefix=${1:-}
encode() {
    "${FFMPEG:-ffmpeg}" -nostdin -n -v error -framerate 32 -i "godot/.godot/$1%03d.png" -frames:v 240 -c:v libx264 -preset fast -crf 12 -pix_fmt yuv420p -movflags +faststart "${prefix}$1.mp4"
}
encode motion
"${FFMPEG:-ffmpeg}" -nostdin -n -v error -framerate 32 -i godot/.godot/motion%03d.png -vf 'crop=256:248:448:288,scale=512:496:flags=neighbor,split[a][b];[a]palettegen=stats_mode=diff[p];[b][p]paletteuse=dither=none' -frames:v 240 -loop 0 "${prefix}motion.gif"
encode town
