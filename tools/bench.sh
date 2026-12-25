#!/bin/zsh
# Time every place in the game, and print a fingerprint of the frames. See game/core/Bench.cs.
# usage: tools/bench.sh SAVE.json [FRAMES [place ...]]
set -e
save="${1:A}"; shift
cd "${0:A:h:h}"; source env.sh
log=$(dotnet build game 2>&1) || { print -r -- "$log" | grep " error " | sort -u | cut -c1-220; exit 1; }
QUEST_BENCH="${*:-120}" QUEST_LOOK_SAVE="$save" ./Play.command --headless --quit-after 3 2>&1 | grep -v "^Godot\|^$"
