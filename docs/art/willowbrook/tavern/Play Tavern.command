#!/bin/zsh
set -eu
cd "${0:A:h}/../../../../Lantern"
source env.sh
config="$PWD/NuGet.Config"
cd "${0:A:h}"
dotnet build --configfile "$config"
exec "$GODOT" --path "$PWD"
