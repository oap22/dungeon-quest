#!/bin/zsh
set -eu
cd "${0:A:h}"
export DOTNET_ROOT="$PWD/runtime/sdk"
export PATH="$DOTNET_ROOT:$PATH"
# Tune the code that runs often at once. By default the runtime waits until no new code has come for a while,
# and in a game that walks from place to place, that takes long.
export DOTNET_TC_CallCountingDelayMs=0
exec "$PWD/runtime/Godot_mono.app/Contents/MacOS/Godot" --path "$PWD/game" "$@"
