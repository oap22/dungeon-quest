#!/bin/zsh
# Play the last fight and the ending. Your saves are not touched, and nothing is saved.
# usage: ./LastFight.command [PART]
#   0 the puddle (default)   1 the walk in   2 your reflection   3 the seven hearts
set -eu
cd "${0:A:h}"; source env.sh
folder="$PWD/.local/last-fight"; mkdir -p "$folder"
tools/build.sh quiet
QUEST_SAVES="$folder" QUEST_DEPTH="${1:-0}" ./Play.command
