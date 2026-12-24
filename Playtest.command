#!/bin/zsh
# Fight the Everroot again and again. It keeps what it learns about you between fights.
# usage: ./Playtest.command [late] [fresh]
#   late   the harder fight, after two other guardians have fallen
#   fresh  the tree forgets everything first (the old notes are kept with a date)
# Your story saves are not touched. Everything is in .local/playtest.
set -eu
cd "${0:A:h}"; source env.sh
late=0; fresh=0
for word in "$@"; do
  case "$word" in late) late=1;; fresh) fresh=1;; *) echo "usage: ./Playtest.command [late] [fresh]"; exit 1;; esac
done
folder="$PWD/.local/playtest"
if (( fresh )) && [[ -d "$folder" ]]; then mv "$folder" "$folder-$(date +%m%d-%H%M%S)"; fi
mkdir -p "$folder"
# Stop on a failed build: the old game would start and hide the mistake.
log=$(dotnet build game 2>&1) || { print -r -- "$log" | grep " error " | sort -u | cut -c1-220; echo "BUILD FAILED"; exit 1; }
QUEST_START="$folder/start.json" dotnet run -c Release --project checks
QUEST_PLAYTEST="$folder" QUEST_LATE=$late ./Play.command
echo; echo "Your fights:"; tail -20 "$folder/fights.txt" 2>/dev/null || echo "none"
