#!/bin/zsh
# Fight with one weapon in hand. Your saves are not touched, and nothing is saved.
# usage: ./TryWeapon.command [WEAPON] [FIGHT]
#   WEAPON  winter (default), starfall, dawnbringer, needle, sword, rapier,
#           or any other weapon's name in game/core/Rules/WeaponCombat.cs
#   FIGHT   the one to start with: wolves, troll, hall, ylvara, supper, hound, rats, watchmen, ballroom, guards or binder
#   Each weapon has a row of four fights. A fall starts the same fight again.
set -eu
cd "${0:A:h}"; source env.sh
folder="$PWD/.local/try-weapon"; mkdir -p "$folder"
fights="wolves troll hall ylvara supper hound rats watchmen ballroom guards binder"
[[ -z "${2:-}" || " $fights " == *" $2 "* ]] || { echo "usage: ./TryWeapon.command [WEAPON] [FIGHT]"; echo "The fights are: $fights"; exit 1; }
grep -q "new(\"${1:-winter}\"," game/core/Rules/WeaponCombat.cs || { echo "No weapon is called $1"; exit 1; }
# Stop on a failed build: the old game would start and hide the mistake.
log=$(dotnet build game 2>&1) || { print -r -- "$log" | grep " error " | sort -u | cut -c1-220; echo "BUILD FAILED"; exit 1; }
QUEST_SAVES="$folder" QUEST_WEAPON="${1:-winter}" QUEST_FIGHT="${2:-}" ./Play.command
