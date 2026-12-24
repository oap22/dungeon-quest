#!/bin/zsh
# The practice room: pick an enemy, its model, its level and the setup, then fight it.
# usage: ./Practice.command
# Your story saves are not touched. Notes and what the enemies learn are in .local/practice.
set -eu
cd "${0:A:h}"; source env.sh
folder="$PWD/.local/practice"
mkdir -p "$folder"
# Stop on a failed build: the old game would start and hide the mistake.
log=$(dotnet build game 2>&1) || { print -r -- "$log" | grep " error " | sort -u | cut -c1-220; echo "BUILD FAILED"; exit 1; }
QUEST_PRACTICE="$folder" ./Play.command
