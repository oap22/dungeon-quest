#!/bin/sh
# Run after the Godot capture. Use a fresh prefix to keep earlier reviews.
set -eu
cd "$(dirname "$0")"
prefix=${1:-crossing}
"${FFMPEG:-ffmpeg}" -nostdin -n -v error -framerate 32 -i godot/.godot/pass%03d.png -frames:v 120 -c:v libx264 -preset fast -crf 12 -pix_fmt yuv420p -movflags +faststart "$prefix.mp4"
"${FFMPEG:-ffmpeg}" -nostdin -n -v error -framerate 32 -i godot/.godot/pass%03d.png -vf 'crop=340:272:406:294,scale=680:544:flags=neighbor,split[a][b];[a]palettegen=stats_mode=diff[p];[b][p]paletteuse=dither=none' -frames:v 120 -loop 0 "$prefix.gif"
