#!/bin/zsh
# Play the new opening. Pick New Game.
# Your story saves are not touched. Everything is in .local/opening.
set -eu
cd "${0:A:h}"; source env.sh
folder="$PWD/.local/opening"; mkdir -p "$folder"
tools/build.sh quiet
QUEST_SAVES="$folder" ./Play.command
