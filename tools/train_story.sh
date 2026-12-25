#!/bin/sh
# Train the nets that the bosses use in the story. A net goes into the game only when it clearly beats the blank net and a careful player can still answer it.
# CPU only. Needs the .NET 8 SDK, not Godot.
# usage: tools/train_story.sh WORKDIR [BOSS...]
#   WORKDIR  a folder outside the repo for the runs. Finished runs are skipped, so the command can be started again
#   BOSS     names from Pupils in checks/BossSchool.cs. Default: all eight
# QUEST_ROUNDS, QUEST_PEOPLE and QUEST_SEEDS change the size of a run. Default: 6 rounds, 2000 opponents, seeds "0 1 2".
# QUEST_SKILL is how good the opponents are, in percent. Default: 0-100, from ordinary to skilled.
# QUEST_MODELS is where the winners go. Default: game/models. Name another folder to look first.
set -e
root="$(cd "$(dirname "$0")/.." && pwd)"
mkdir -p "${1:?usage: tools/train_story.sh WORKDIR [BOSS...]}"; work="$(cd "$1" && pwd)"
shift
[ $# -gt 0 ] || set -- aldren old-hollow varkun nerath azhar ylvara caelan auren
models="${QUEST_MODELS:-$root/game/models}"
mkdir -p "$models"; models="$(cd "$models" && pwd)"
cd "$root"
# The Mac keeps its SDK in the repo. Another machine can have its own.
if [ -d runtime/sdk ]; then . ./env.sh; fi
dotnet build -c Release checks
# The runs are long, so the runtime may study the code while it fights. The results stay the same.
export DOTNET_TieredCompilation="${DOTNET_TieredCompilation:-1}" DOTNET_TieredPGO="${DOTNET_TieredPGO:-1}"
export DOTNET_gcServer=1 QUEST_ROUNDS="${QUEST_ROUNDS:-6}" QUEST_PEOPLE="${QUEST_PEOPLE:-2000}" QUEST_SKILL="${QUEST_SKILL:-0-100}"
school() { dotnet run -c Release --no-build --project checks; }
for boss in "$@"; do
  export QUEST_BOSS="$boss"
  for seed in ${QUEST_SEEDS:-0 1 2}; do
    run="$work/$boss/seed$seed"
    if [ ! -s "$run.json" ]; then QUEST_BLIND=1 QUEST_SEED=$seed QUEST_TRAIN="$run.part" school; mv "$run.part" "$run.json"; fi
  done
  QUEST_STORY="$work" QUEST_OUT="$models" school
done
