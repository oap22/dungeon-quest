#!/bin/zsh
# Play the whole story in code. The six orders of Chapter III run at the same time.
# usage: ./prove.sh OUTDIR     prints failures and the number of passed checks
set -e
mkdir -p "$1"; out="${1:A}"; cd "${0:A:h}"; source env.sh
# Stop on a failed build: the old game would pass and hide the mistake.
log=$(dotnet build game 2>&1) || { print -r -- "$log" | grep " error " | sort -u | cut -c1-220; echo "BUILD FAILED"; exit 1; }
print -r -- "$log" | grep -E "rror\(s\)" | sort -u
rm -f "$out/weald-first.json" "$out/peaks-first.json" "$out/part0.log"
LANTERN_PROOF_ORDER=0 LANTERN_CHAPTER_TEST="$out" ./Play.command --headless --quit-after 3 > "$out/part0.log" 2>&1 &
first=$!
# The other orders start from the two saves that Chapter II writes.
until [[ -f "$out/peaks-first.json" ]] && (( $(grep -c "^PASS early visits" "$out/part0.log") == 2 )); do
  kill -0 $first 2>/dev/null || break
  sleep .3
done
for i in 1 2 3 4 5; do
  mkdir -p "$out/order$i"
  LANTERN_PROOF_ORDER=$i LANTERN_THIRD_PEERS="$out" LANTERN_CHAPTER_TEST="$out/order$i" \
    ./Play.command --headless --quit-after 3 > "$out/part$i.log" 2>&1 &
done
wait
echo "$(cat "$out"/part?.log | grep -c '^PASS') checks passed"
if grep -h -A6 -E "Exception|FAIL" "$out"/part?.log | head -20 | grep .; then echo "STORY FAILED"; exit 1; fi
