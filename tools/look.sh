#!/bin/zsh
# Draw places quickly for art review. See game/chapters/01/Looks.cs.
# usage: tools/look.sh SAVE.json OUTDIR place[@x,y][+seconds][=label] ...
set -e
save="${1:A}"; mkdir -p "$2"; out="${2:A}"; shift 2
cd "${0:A:h:h}"; source env.sh
# Stop on a failed build: the old game would draw and hide the mistake.
log=$(dotnet build game 2>&1) || { print -r -- "$log" | grep " error " | sort -u | cut -c1-220; exit 1; }
print -r -- "$log" | grep -E "warn|rror\(s\)" | sort -u | cut -c1-220
QUEST_LOOK="$out $*" QUEST_LOOK_SAVE="$save" ./Play.command --headless --quit-after 3 2>&1 | grep -v "^Godot\|^$"
