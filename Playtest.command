#!/bin/zsh
# Fight one guardian again and again. It keeps what it learns about you between fights.
# usage: ./Playtest.command [aldren|varkun|nerath|azhar|ylvara|caelan|auren] [part2|part3] [late] [fresh]
#   aldren the man at the door
#   varkun the wyrm in the dark
#   nerath the face over the grey chest
#   azhar  the king who is too tall for his tomb
#   ylvara the shape under the ice
#   caelan the knight at the set tables
#   auren  the king who pays with his memories. Without a name: Old Hollow
#   part2, part3  start at that part of the fight
#   late   the harder fight, after more of the other guardians have fallen (not for Aldren, who is always the first)
#   fresh  it forgets everything first (the old notes are kept with a date)
# Your story saves are not touched. Everything is in .local/playtest, with one more folder for each other name.
set -eu
cd "${0:A:h}"; source env.sh
late=0; fresh=0; boss=hollow; part=1
for word in "$@"; do
  case "$word" in late) late=1;; fresh) fresh=1;; aldren|varkun|nerath|azhar|ylvara|caelan|auren) boss=$word;; part2|door|trunk) part=2;; part3|hold|copy) part=3;;
    *) echo "usage: ./Playtest.command [aldren|varkun|nerath|azhar|ylvara|caelan|auren] [part2|part3] [late] [fresh]"; exit 1;; esac
done
folder="$PWD/.local/playtest"; [[ $boss != hollow ]] && folder="$folder-$boss"
if (( fresh )) && [[ -d "$folder" ]]; then mv "$folder" "$folder-$(date +%m%d-%H%M%S)"; fi
mkdir -p "$folder"
# Stop on a failed build: the old game would start and hide the mistake.
log=$(dotnet build game 2>&1) || { print -r -- "$log" | grep " error " | sort -u | cut -c1-220; echo "BUILD FAILED"; exit 1; }
QUEST_BOSS=$boss QUEST_START="$folder/start.json" dotnet run -c Release --project checks
QUEST_PLAYTEST="$folder" QUEST_LATE=$late QUEST_PART=$part ./Play.command
echo; echo "Your fights:"; tail -20 "$folder/fights.txt" 2>/dev/null || echo "none"
