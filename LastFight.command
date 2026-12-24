#!/bin/zsh
# Play the last fight and the ending. Your saves are not touched, and nothing is saved.
# usage: ./LastFight.command [PART]
#   0 the puddle (default)   1 the walk in   2 your reflection   3 the seven hearts
set -eu
cd "${0:A:h}"; source env.sh
folder="$PWD/.local/last-fight"; mkdir -p "$folder"
# Stop on a failed build: the old game would start and hide the mistake.
log=$(dotnet build game 2>&1) || { print -r -- "$log" | grep " error " | sort -u | cut -c1-220; echo "BUILD FAILED"; exit 1; }
QUEST_SAVES="$folder" QUEST_DEPTH="${1:-0}" ./Play.command
