"""Build a self-contained Mac playable through a selected campaign chapter."""

import argparse
from concurrent.futures import ThreadPoolExecutor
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


def compile_through(build, through, *settings, packages=None, **options):
    """Build the selected chapters alone in an empty folder."""
    runtime = ROOT / "runtime"
    if not (build / "game").exists():
        stage(ROOT / "game", build / "game", through)
    (build / "runtime").symlink_to(runtime.resolve())
    shutil.copy2(ROOT / "NuGet.Config", build)
    env = dict(os.environ, DOTNET_ROOT=str(runtime / "sdk"), DOTNET_CLI_HOME=str(build),
               NUGET_PACKAGES=str(packages or build / "packages"), DOTNET_NOLOGO="1",
               DOTNET_CLI_TELEMETRY_OPTOUT="1")
    return subprocess.run([runtime / "sdk/dotnet", "build", "game", *settings], cwd=build, env=env, **options)


def check():
    """Compile every chapter cutoff at once. Core code must never need a later chapter."""
    # The compiler prints the same for the same files, so a cutoff that passed stays passed until one of its files changes.
    passed = ROOT / ".local/cutoffs"
    passed.mkdir(parents=True, exist_ok=True)
    tools = [Path(__file__), ROOT / "NuGet.Config", *sorted((ROOT / "runtime/sdk/sdk").glob("*/.version"))]
    made_with = hashlib.sha256(b"".join(file.read_bytes() for file in tools)).hexdigest()
    count = len((ROOT / "game/chapters/order.txt").read_text().splitlines())

    def errors(through):
        with tempfile.TemporaryDirectory() as tmp:
            build = Path(tmp).resolve()
            stage(ROOT / "game", build / "game", through)
            note, state = passed / str(through), made_with + digest(build / "game")
            if note.is_file() and note.read_text() == state:
                return []
            # Only errors count here, so skip what cannot make one: debug files, and the style analyzers except on the whole game.
            settings = ["-p:DebugType=none", "-p:ProduceReferenceAssembly=false"]
            if through < count:
                settings.append("-p:RunAnalyzers=false")
            done = compile_through(build, through, *settings, packages=ROOT / ".local/packages", capture_output=True, text=True)
            found = {line.strip().replace(str(build) + "/", "").split(" [")[0]
                     for line in done.stdout.splitlines() if ": error " in line}
            if not found and not done.returncode:
                note.write_text(state)
            return sorted(found) if found or not done.returncode else ["the build stopped"]
    with ThreadPoolExecutor() as pool:
        results = list(pool.map(errors, range(1, count + 1)))
    for through, found in enumerate(results, 1):
        print(f"{'FAIL' if found else 'PASS'} chapters 1 to {through} compile alone")
        print("".join(f"  {line}\n" for line in found), end="")
    return any(results)


def package(output, through):
    """Compile only included sections and ship the runtime without SDK tools."""
    if output.exists():
        raise FileExistsError(output)
    runtime = ROOT / "runtime"
    with tempfile.TemporaryDirectory() as tmp:
        game = Path(tmp) / "game"
        compile_through(Path(tmp), through).check_returncode()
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
