#!/bin/zsh
# Play the new opening. Pick New Game.
# Your story saves are not touched. Everything is in .local/opening.
set -eu
cd "${0:A:h}"; source env.sh
folder="$PWD/.local/opening"; mkdir -p "$folder"
# Stop on a failed build: the old game would start and hide the mistake.
log=$(dotnet build game 2>&1) || { print -r -- "$log" | grep " error " | sort -u | cut -c1-220; echo "BUILD FAILED"; exit 1; }
QUEST_SAVES="$folder" ./Play.command
