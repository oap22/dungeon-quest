#!/bin/sh
# Train a small net for each kind of regular enemy, five seeds each. A net goes into the game only when it clearly beats the fixed rule.
# CPU only. Needs the .NET 8 SDK, not Godot.
# usage: tools/train_foes.sh WORKDIR [KINDS]
#   WORKDIR  a folder outside the repo for the runs. Finished runs are skipped, so the command can be started again
#   KINDS    names from FoeSchool.Rooms with commas between them. Default: all
set -e
root="$(cd "$(dirname "$0")/.." && pwd)"
mkdir -p "${1:?usage: tools/train_foes.sh WORKDIR [KINDS]}"; work="$(cd "$1" && pwd)"
cd "$root"
# The Mac keeps its SDK in the repo. Another machine can have its own.
if [ -d runtime/sdk ]; then . ./env.sh; fi
dotnet build -c Release checks
export DOTNET_gcServer=1 QUEST_FOES="${2:-all}" QUEST_OUT="$work"
for seed in ${QUEST_SEEDS:-0 1 2 3 4}; do QUEST_SEED=$seed dotnet run -c Release --no-build --project checks; done
QUEST_PUBLISH="$root/game/models" dotnet run -c Release --no-build --project checks
