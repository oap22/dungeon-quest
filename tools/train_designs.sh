#!/bin/sh
# Train several designs of net for one boss, then measure them all on the same new opponents. CPU only. Needs the .NET 8 SDK, not Godot.
# usage: tools/train_designs.sh BOSS WORKDIR [DESIGN...]
#   BOSS     a name from Pupils in checks/BossSchool.cs, such as old-hollow
#   WORKDIR  a folder outside the repo for the practice fights (100 MB for each seed), the runs and the finished models
#   DESIGN   names from Plans in checks/NetSchool.cs. Default: all of them
# QUEST_SKILL is how good the opponents are, a range in percent such as 0-100. Default: the ordinary ones.
# QUEST_MOVING=1 leaves out the opponents who stand still for long. The measurements keep them, and count them apart.
# QUEST_ROUNDS is how many rounds of its own fights a net gets after the random ones, and QUEST_PEOPLE how many opponents each round has. Default: 2 and 1000.
# Each run writes loss.csv (every step) and hits.csv (after every level, against ordinary and skilled opponents).
# QUEST_SEEDS is the list of seeds. Default: "0 1 2 3 4". Finished runs are skipped, so the command can be started again.
set -e
root="$(cd "$(dirname "$0")/.." && pwd)"
export QUEST_BOSS="${1:?usage: tools/train_designs.sh BOSS WORKDIR [DESIGN...]}"
mkdir -p "${2:?a folder for the results}/pools"; work="$(cd "$2" && pwd)"
shift 2
[ $# -gt 0 ] || set -- linear dense-8 dense-24 dense-96 deep split experts recurrent attention ensemble council
cd "$root"
# The Mac keeps its SDK in the repo. Another machine can have its own.
if [ -d runtime/sdk ]; then . ./env.sh; fi
dotnet build -c Release checks
export DOTNET_gcServer=1
school() { dotnet run -c Release --no-build --project checks; }
for seed in ${QUEST_SEEDS:-0 1 2 3 4}; do
  pool="$work/pools/$seed"
  if [ ! -s "$pool" ]; then QUEST_PEOPLE=${QUEST_POOL_PEOPLE:-6000} QUEST_SEED=$seed QUEST_GATHER="$pool.part" school; mv "$pool.part" "$pool"; fi
  for design in "$@"; do
    out="$work/runs/$design/seed$seed"
    if [ ! -e "$out/round$((3+${QUEST_ROUNDS:-2})).json" ]; then QUEST_SEED=$seed QUEST_POOL="$pool" QUEST_DESIGN=$design QUEST_OUT="$out" school; fi
  done
done
QUEST_PUBLISH="$work/runs" QUEST_OUT="$work/models" school
