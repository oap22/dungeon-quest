#!/bin/sh
# Train the net of one boss against practice opponents, then measure it. CPU only. Needs the .NET 8 SDK, not Godot.
# usage: tools/train_boss.sh BOSS [MODEL]
#   BOSS   a name from Pupils in checks/BossSchool.cs, such as old-hollow
#   MODEL  the file name without .json. Default: standard, the one the story uses
# QUEST_ROUNDS, QUEST_PEOPLE, QUEST_PASSES, QUEST_HIDDEN and QUEST_KEEP change the size of the run. QUEST_SEED gives another run of the same size.
set -e
root="$(cd "$(dirname "$0")/.." && pwd)"
boss="${1:?usage: tools/train_boss.sh BOSS [MODEL]}"
cd "$root"
# The Mac keeps its SDK in the repo. Another machine can have its own.
if [ -d runtime/sdk ]; then . ./env.sh; fi
mkdir -p "game/models/$boss"
QUEST_BOSS="$boss" QUEST_TRAIN="$root/game/models/$boss/${2:-standard}.json" dotnet run -c Release --project checks
