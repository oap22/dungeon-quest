#!/bin/sh
# Train the net that chooses when an enemy strikes, waits or steps away, in whole fights with an end.
# CPU only. Needs the .NET 8 SDK, not Godot.
# usage: tools/train_timing.sh WORKDIR [KINDS]
#   WORKDIR       a folder outside the repo for the runs. Finished runs are skipped, so the command can be started again
#   KINDS         names from TimingSchool.Kinds with commas between them. Default: all
#   QUEST_REWARD  hit, whole life lost, win, step, second, and the seconds after which a thing counts half. Default: 1,-3,5,-.1,-.02,3
#   QUEST_SEEDS   default: 0 1 2 3 4
# Each run writes seedN.json (score, wins, wins without the net, weights) and lossN.csv (one line for each training step).
set -e
root="$(cd "$(dirname "$0")/.." && pwd)"
mkdir -p "${1:?usage: tools/train_timing.sh WORKDIR [KINDS]}"; work="$(cd "$1" && pwd)"
cd "$root"
if [ -d runtime/sdk ]; then . ./env.sh; fi
if [ "${QUEST_BUILT:-0}" != 1 ]; then dotnet build -c Release checks; fi
export DOTNET_gcServer=1 QUEST_TIMING="${2:-all}" QUEST_OUT="$work"
for seed in ${QUEST_SEEDS:-0 1 2 3 4}; do QUEST_SEED=$seed dotnet run -c Release --no-build --project checks; done
