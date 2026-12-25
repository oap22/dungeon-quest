#!/bin/zsh
# The practice room: pick an enemy, its model, its level and the setup, then fight it.
# usage: ./Practice.command
# Your story saves are not touched. Notes and what the enemies learn are in .local/practice.
set -eu
cd "${0:A:h}"; source env.sh
folder="$PWD/.local/practice"
mkdir -p "$folder"
tools/build.sh quiet
QUEST_PRACTICE="$folder" ./Play.command
