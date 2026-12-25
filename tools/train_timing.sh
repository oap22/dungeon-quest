#!/bin/sh
# Train the net that chooses when an enemy strikes, waits or steps away, in whole fights with an end.
# CPU only. Needs the .NET 8 SDK, not Godot.
# usage: tools/train_timing.sh WORKDIR [KINDS]
#   WORKDIR       a folder outside the repo for the runs. Finished runs are skipped, so the command can be started again
#   KINDS         names from TimingSchool.Kinds with commas between them. Default: all
#   QUEST_REWARD  hit, whole life lost, win, step, second, and the seconds after which a thing counts half. Default: 1,-3,5,-.05,-.01,10
#   QUEST_SEEDS   default: 0 1 2 3 4. For one run: QUEST_SEEDS=2
#   QUEST_SKILL   how good the practice players are, in percent, such as 0-100. Default: ordinary players only.
#                 With it, the exam against ordinary players stays the same, and a second one is against the best
#   QUEST_THREADS most threads for one run. Default: every core that the run may use
#   QUEST_BUILT   1 skips the build, for many runs at once from one copy that is already built
# Each run writes seedN.json (score, wins, wins without the net, weights) and lossN.csv (one line for each training step).
set -e
root="$(cd "$(dirname "$0")/.." && pwd)"
mkdir -p "${1:?usage: tools/train_timing.sh WORKDIR [KINDS]}"; work="$(cd "$1" && pwd)"
cd "$root"
if [ -d runtime/sdk ]; then . ./env.sh; fi
if [ "${QUEST_BUILT:-0}" != 1 ]; then dotnet build -c Release checks; fi
if [ -n "${QUEST_THREADS:-}" ]; then export DOTNET_PROCESSOR_COUNT="$QUEST_THREADS"; fi
# One heap for a small run, so that many runs fit in memory side by side.
export DOTNET_gcServer="${DOTNET_gcServer:-0}" QUEST_TIMING="${2:-all}" QUEST_OUT="$work"
for seed in ${QUEST_SEEDS:-0 1 2 3 4}; do QUEST_SEED=$seed dotnet run -c Release --no-build --project checks; done
