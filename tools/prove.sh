#!/bin/zsh
# Play the whole story in code. Several processes share the two first roads of Chapter II and the six orders of Chapter III.
# usage: tools/prove.sh OUTDIR     prints failures and the number of passed checks
set -e
mkdir -p "$1"; out="${1:A}"; cd "${0:A:h:h}"; source env.sh
tools/build.sh
rm -f "$out"/{chapter-two,weald-first,peaks-first,postgame}.json "$out"/part?.log(N)
rm -rf "$out/parts"; mkdir "$out/parts"
# These runs are short, so do not measure code for a second round of tuning, start that round at once, and clean up memory less often.
export DOTNET_TieredPGO=0 DOTNET_TC_CallCountingDelayMs=0 DOTNET_GCgen0size=0x4000000 QUEST_CHAPTER_TEST="$out"
play(){ ./Play.command --headless --quit-after 99 > "$out/part$1.log" 2>&1 || echo "FAIL part $1 stopped early" >> "$out/part$1.log"; }
# The first process plays Chapter I and saves. The others start from its saves. There is work for seven of them.
{ QUEST_PROOF_SHARE=first play 0; touch "$out/parts/over"; } &
helpers=$(( $(getconf _NPROCESSORS_ONLN) - 1 ))
for i in {1..$(( helpers < 1 ? 1 : helpers > 7 ? 7 : helpers ))}; do QUEST_PROOF_SHARE=help play $i & done
wait
# Some pictures have the same name on both roads. The east road is the second one, so its pictures stay.
for road in west east; do
  made=("$out/$road"/*(N)); if (( $#made )); then mv -f $made "$out"; fi
  [[ ! -d "$out/$road" ]] || rmdir "$out/$road"
done
rm -rf "$out/parts"
echo "$(cat "$out"/part?.log | grep -c '^PASS') checks passed"
if grep -h -A6 -E "Exception|FAIL" "$out"/part?.log | head -20 | grep .; then echo "STORY FAILED"; exit 1; fi
