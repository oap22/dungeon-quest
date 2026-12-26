#!/bin/zsh
# Draw places quickly for art review. See game/core/Looks.cs.
# usage: tools/look.sh SAVE.json OUTDIR place[@x,y][+seconds][=label] ...
set -e
save="${1:A}"; mkdir -p "$2"; out="${2:A}"; shift 2
cd "${0:A:h:h}"; source env.sh
tools/build.sh
QUEST_LOOK="$out $*" QUEST_LOOK_SAVE="$save" ./Play.command --headless --quit-after 3 2>&1 | grep -v "^Godot\|^$"
