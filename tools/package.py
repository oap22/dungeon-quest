"""Build a self-contained Mac playable through a selected campaign chapter."""

import argparse
import hashlib
import os
from pathlib import Path
import shutil
import subprocess
import sys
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


def digest(folder):
    """One number for the names and the contents of all files in a folder."""
    total = hashlib.sha256()
    for file in sorted(folder.rglob("*")):
        if file.is_file():
            data = file.read_bytes()
            total.update(f"{file.relative_to(folder)}\0{len(data)}\0".encode() + data)
    return total.hexdigest()


def surround(build, packages):
    """Give a build folder the runtime and settings of this repository. Return the environment for its builds."""
    runtime = ROOT / "runtime"
    (build / "runtime").symlink_to(runtime.resolve())
    shutil.copy2(ROOT / "NuGet.Config", build)
    return dict(os.environ, DOTNET_ROOT=str(runtime / "sdk"), DOTNET_CLI_HOME=str(build),
                NUGET_PACKAGES=str(packages), DOTNET_NOLOGO="1", DOTNET_CLI_TELEMETRY_OPTOUT="1")


def compile_through(build, through):
    """Build the selected chapters alone in an empty folder."""
    stage(ROOT / "game", build / "game", through)
    env = surround(build, build / "packages")
    subprocess.run([ROOT / "runtime/sdk/dotnet", "build", "game"], cwd=build, env=env, check=True)


# One build tool restores and compiles all cutoffs side by side. Only errors count here, so skip what cannot make one:
# debug files, and the style analyzers except on the whole game.
TOGETHER = """<Project>
  <ItemGroup>{games}
  </ItemGroup>
  <Target Name="Build">
    <MSBuild Projects="@(Game)" Targets="Restore" Properties="{settings};Step=Restore" />
    <MSBuild Projects="@(Game)" Targets="Build" Properties="{settings}" BuildInParallel="true" ContinueOnError="true" />
  </Target>
</Project>
"""
SETTINGS = "DebugType=none;ProduceReferenceAssembly=false"


def compile_together(build, cutoffs, last):
    """Build several cutoffs, each staged in its own folder. Return the errors of each one."""
    env = surround(build, ROOT / ".local/packages")
    games = "".join(f'\n    <Game Include="{n}/game/DungeonQuest.csproj" AdditionalProperties="RunAnalyzers={str(n == last).lower()}" />'
                    for n in cutoffs)
    (build / "all.proj").write_text(TOGETHER.format(games=games, settings=SETTINGS))
    done = subprocess.run([ROOT / "runtime/sdk/dotnet", "build", "all.proj", "-m", "-nodeReuse:false"],
                          cwd=build, env=env, capture_output=True, text=True)
    lines = [line.strip() for line in done.stdout.splitlines() if ": error " in line]
    result = {}
    for n in cutoffs:
        folder = f"{build / str(n)}/"
        result[n] = sorted({line.replace(folder, "").split(" [")[0] for line in lines if folder in line})
        # A cutoff without its own error and without a finished game has not passed.
        if not result[n] and not (build / str(n) / "game/.godot/mono/temp/bin/Debug/DungeonQuest.dll").is_file():
            result[n] = sorted({line.split(" [")[0] for line in lines}) or ["the build stopped"]
    return result


def check():
    """Compile every chapter cutoff at once. Core code must never need a later chapter."""
    # The compiler prints the same for the same files, so a cutoff that passed stays passed until one of its files changes.
    passed = ROOT / ".local/cutoffs"
    passed.mkdir(parents=True, exist_ok=True)
    tools = [Path(__file__), ROOT / "NuGet.Config", *sorted((ROOT / "runtime/sdk/sdk").glob("*/.version"))]
    made_with = hashlib.sha256(b"".join(file.read_bytes() for file in tools)).hexdigest()
    count = len((ROOT / "game/chapters/order.txt").read_text().splitlines())
    with tempfile.TemporaryDirectory() as tmp:
        build = Path(tmp).resolve()
        states = {}
        for through in range(1, count + 1):
            stage(ROOT / "game", build / str(through) / "game", through)
            states[through] = made_with + digest(build / str(through) / "game")
        def known(through):
            note = passed / str(through)
            return note.is_file() and note.read_text() == states[through]
        changed = [through for through in states if not known(through)]
        errors = compile_together(build, changed, count) if changed else {}
        for through in changed:
            if not errors[through]:
                (passed / str(through)).write_text(states[through])
    for through in states:
        found = errors.get(through, [])
        print(f"{'FAIL' if found else 'PASS'} chapters 1 to {through} compile alone")
        print("".join(f"  {line}\n" for line in found), end="")
    return any(errors.values())


def package(output, through):
    """Compile only included sections and ship the runtime without SDK tools."""
    if output.exists():
        raise FileExistsError(output)
    runtime = ROOT / "runtime"
    with tempfile.TemporaryDirectory() as tmp:
        game = Path(tmp) / "game"
        compile_through(Path(tmp), through)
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
    parser.add_argument("output", type=Path, nargs="?")
    parser.add_argument("--through", type=int)
    parser.add_argument("--check", action="store_true", help="only compile every chapter cutoff")
    args = parser.parse_args()
    if args.check:
        sys.exit(check())
    if args.output is None:
        parser.error("give an output folder, or --check")
    package(args.output.resolve(), args.through)
