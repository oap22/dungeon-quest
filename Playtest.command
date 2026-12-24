#!/bin/zsh
# Fight one guardian again and again. It keeps what it learns about you between fights.
# usage: ./Playtest.command [aldren [door|hold]] [trunk|copy] [late] [fresh]
#   aldren the man at the door, with "door" from part 2 and "hold" from part 3. Without this word: Old Hollow
#   trunk  start Old Hollow at part 2
#   copy   start Old Hollow at part 3, the last copy
#   late   the harder Old Hollow, after two other guardians have fallen
#   fresh  it forgets everything first (the old notes are kept with a date)
# Your story saves are not touched. Everything is in .local/playtest and .local/playtest-aldren.
set -eu
cd "${0:A:h}"; source env.sh
late=0; fresh=0; boss=hollow; part=1
for word in "$@"; do
  case "$word" in late) late=1;; fresh) fresh=1;; aldren) boss=aldren;; door|trunk) part=2;; hold|copy) part=3;;
    *) echo "usage: ./Playtest.command [aldren [door|hold]] [trunk|copy] [late] [fresh]"; exit 1;; esac
done
folder="$PWD/.local/playtest"; [[ $boss == aldren ]] && folder="$folder-aldren"
if (( fresh )) && [[ -d "$folder" ]]; then mv "$folder" "$folder-$(date +%m%d-%H%M%S)"; fi
mkdir -p "$folder"
# Stop on a failed build: the old game would start and hide the mistake.
log=$(dotnet build game 2>&1) || { print -r -- "$log" | grep " error " | sort -u | cut -c1-220; echo "BUILD FAILED"; exit 1; }
QUEST_BOSS=$boss QUEST_START="$folder/start.json" dotnet run -c Release --project checks
QUEST_PLAYTEST="$folder" QUEST_LATE=$late QUEST_PART=$part ./Play.command
echo; echo "Your fights:"; tail -20 "$folder/fights.txt" 2>/dev/null || echo "none"
