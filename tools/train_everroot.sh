#!/bin/sh
# Train the Everroot's net against practice opponents, then measure it. CPU only. Needs the .NET 8 SDK, not Godot.
# usage: tools/train_everroot.sh [WEIGHTS.cs]
# QUEST_ROUNDS, QUEST_PEOPLE, QUEST_PASSES and QUEST_KEEP change the size of the run. QUEST_SEED (0 to 799) gives another run of the same size. QUEST_SWEEP=1 also compares lesson sizes.
set -e
root="$(cd "$(dirname "$0")/.." && pwd)"
out="${1:-$root/game/chapters/02/Rules/EverrootWeights.cs}"
case "$out" in /*) ;; *) out="$PWD/$out" ;; esac
cd "$root"
# The Mac keeps its SDK in the repo. Another machine can have its own.
if [ -d runtime/sdk ]; then . ./env.sh; fi
QUEST_TRAIN="$out" dotnet run -c Release --project checks
