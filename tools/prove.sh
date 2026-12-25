#!/bin/zsh
# Play the whole story in code. The two first roads of Chapter II and the six orders of Chapter III run at the same time.
# usage: tools/prove.sh OUTDIR     prints failures and the number of passed checks
set -e
mkdir -p "$1"; out="${1:A}"; cd "${0:A:h:h}"; source env.sh
tools/build.sh
rm -f "$out"/{chapter-two,weald-first,peaks-first,postgame}.json "$out/peers.done" "$out"/part?.log(N)
# These runs are short, so do not measure code for a second round of tuning, and clean up memory less often.
export DOTNET_TieredPGO=0 DOTNET_GCgen0size=0x4000000 QUEST_CHAPTER_TEST="$out"
play(){ ./Play.command --headless --quit-after 3 > "$out/part$1.log" 2>&1; }
ready(){ until [[ -f "$out/$1" ]] || ! kill -0 $first 2>/dev/null; do sleep .1; done; }
QUEST_PROOF_ORDER=0 QUEST_PROOF_ROAD=west play 0 &
first=$!
ready chapter-two.json
mkdir -p "$out/east"
{ QUEST_PROOF_ROAD=east QUEST_PEERS_FROM="$out/chapter-two.json" play 6 || true; touch "$out/peers.done"; } &
# The other orders start from the first of the two saves and wait for the second.
ready weald-first.json
for i in 1 2 3 4 5; do
  mkdir -p "$out/order$i"
  QUEST_PROOF_ORDER=$i QUEST_THIRD_PEERS="$out" QUEST_CHAPTER_TEST="$out/order$i" play $i &
done
wait
# Some pictures have the same name on both roads. The east road is the second one, so its pictures stay.
later=("$out/east"/*(N)); if (( $#later )); then mv -f $later "$out"; fi
rmdir "$out/east"; rm -f "$out/peers.done"
echo "$(cat "$out"/part?.log | grep -c '^PASS') checks passed"
if grep -h -A6 -E "Exception|FAIL" "$out"/part?.log | head -20 | grep .; then echo "STORY FAILED"; exit 1; fi
