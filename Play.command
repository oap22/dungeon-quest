#!/bin/zsh
set -eu
cd "${0:A:h}"
export DOTNET_ROOT="$PWD/runtime/sdk"
export PATH="$DOTNET_ROOT:$PATH"
exec "$PWD/runtime/Godot_mono.app/Contents/MacOS/Godot" --path "$PWD/game" "$@"
