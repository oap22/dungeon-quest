#!/bin/zsh
# Build the game. If the sources and the finished game are the same as after the last good build, there is nothing to do.
# usage: tools/build.sh [quiet]     prints new warnings and "0 Error(s)", or the errors and BUILD FAILED. quiet only prints errors
set -e; setopt extendedglob
cd "${0:A:h:h}"; source env.sh
stamp=game/.godot/built
# One number for the names and the contents of the files.
sum(){ { print -rl -- "$@"; cat -- "$@"; } | shasum; }
sources(){ sum NuGet.Config runtime/sdk/sdk/*/.version(N) game/*.(csproj|props|targets)(.N) game/^.godot/**/*.(cs|json)(.N); }
finished(){ sum game/.godot/mono/temp/bin/Debug/*(.N); }
from=$(sources)
if [[ -f $stamp && "$(<$stamp)" == "$from $(finished)" ]]; then [[ $1 == quiet ]] || echo "    0 Error(s)"; exit; fi
rm -f $stamp
# Stop on a failed build: the old game would start and hide the mistake.
log=$(dotnet build game 2>&1) || { print -r -- "$log" | grep " error " | sort -u | cut -c1-220; echo "BUILD FAILED"; exit 1; }
[[ $1 == quiet ]] || print -r -- "$log" | grep -E "warn|rror\(s\)" | sort -u | cut -c1-220
# A file that changed during the build may be missing from it.
[[ "$(sources)" != "$from" ]] || echo "$from $(finished)" > $stamp
