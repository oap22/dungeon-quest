"""Build a self-contained Mac playable through a selected campaign chapter."""

import argparse
import os
from pathlib import Path
import shutil
import subprocess
import tempfile

ROOT = Path(__file__).resolve().parent.parent


def stage(game, target, through=None):
    """Copy shared code and the ordered prefix into an isolated Godot project."""
    chapters = game / "chapters"
    order = (chapters / "order.txt").read_text().splitlines()
    if through is None:
        through = len(order)
    if not 1 <= through <= len(order):
        raise ValueError(f"Select a chapter between 1 and {len(order)}")
    selected = order[:through]
    for number, key in enumerate(selected, 1):
        if key != f"{number:02}" or not (chapters / key / "Room.tscn").is_file():
            raise ValueError(f"Missing or out-of-order chapter {number}")
    shutil.copytree(game, target, ignore=shutil.ignore_patterns(".godot", "chapters", "*.import", ".DS_Store"))
    for key in selected:
        shutil.copytree(chapters / key, target / "chapters" / key,
                        ignore=shutil.ignore_patterns(".godot", "*.import", ".DS_Store"))
    (target / "chapters/order.txt").write_text("".join(key + "\n" for key in selected))


def package(output, through):
    """Compile only included sections and ship the runtime without SDK tools."""
    if output.exists():
        raise FileExistsError(output)
    runtime = ROOT / "runtime"
    with tempfile.TemporaryDirectory() as tmp:
        build = Path(tmp)
        game = build / "game"
        stage(ROOT / "game", game, through)
        (build / "runtime").symlink_to(runtime.resolve())
        shutil.copytree(ROOT / "Shared", build / "Shared")
        shutil.copy2(ROOT / "NuGet.Config", build)
        env = dict(os.environ, DOTNET_ROOT=str(runtime / "sdk"), DOTNET_CLI_HOME=tmp,
                   NUGET_PACKAGES=str(build / "packages"), DOTNET_NOLOGO="1",
                   DOTNET_CLI_TELEMETRY_OPTOUT="1")
        subprocess.run([runtime / "sdk/dotnet", "build", "game"], cwd=build, env=env, check=True)
        output.mkdir(parents=True)
        for file in game.rglob("*"):
            relative = file.relative_to(game)
            if ".godot" in relative.parts or not file.is_file():
                continue
            # Godot resolves script paths for base classes too, including SatchelScreen.
            if file.suffix == ".csproj" or "Rules" in relative.parts:
                continue
            dest = output / "game" / relative
            dest.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(file, dest)
        binaries = Path(".godot/mono/temp/bin/Debug")
        shutil.copytree(game / binaries, output / "game" / binaries, ignore=shutil.ignore_patterns("*.pdb"))
    shutil.copy2(ROOT / "Play.command", output)
    (output / "Readme.txt").write_text((ROOT / "docs/guide.md").read_text().split("## Developer checks")[0])
    shutil.copytree(runtime / "Godot_mono.app", output / "runtime/Godot_mono.app", symlinks=True)
    sdk = output / "runtime/sdk"
    sdk.mkdir()
    for name in ("dotnet", "LICENSE.txt", "ThirdPartyNotices.txt"):
        shutil.copy2(runtime / "sdk" / name, sdk)
    for name in ("host", "shared"):
        shutil.copytree(runtime / "sdk" / name, sdk / name)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("output", type=Path)
    parser.add_argument("--through", type=int)
    args = parser.parse_args()
    package(args.output.resolve(), args.through)
