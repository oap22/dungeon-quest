#!/bin/zsh
# Try lock-on. Hold guard (LT, Shift or right click) near a foe.
# Continue: the mill road with a sword and a shield, just before the first strawman.
# Load, Slot I: a hall of the mines with the hammer, which needs both hands.
# Each run starts both again. Your story saves are not touched. Everything is in .local/lockon.
set -eu
cd "${0:A:h}"; source env.sh
folder="$PWD/.local/lockon"; mkdir -p "$folder"
tools/build.sh quiet
QUEST_BOSS=road QUEST_START="$folder" dotnet run -c Release --project checks
QUEST_SAVES="$folder" ./Play.command
