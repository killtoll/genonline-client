"""Prepare a standalone KT Ultra HD folder from the full source download."""
import hashlib
from pathlib import Path
import shutil
import subprocess
import sys
import tempfile
import zipfile

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[1]
OUTPUT = HERE / "Ready"


def check(file, expected):
    if hashlib.sha256(file.read_bytes()).hexdigest() != expected:
        raise ValueError(f"Checksum mismatch for {file.name}. Extract a fresh source ZIP and try again.")


def assemble():
    if OUTPUT.exists():
        raise FileExistsError("Ready already exists. Keep your saves and use a fresh source folder.")
    if sys.platform != "win32":
        raise RuntimeError("This preview requires 64-bit Windows.")
    with tempfile.TemporaryDirectory(dir=HERE) as work:
        work = Path(work)
        app = work / "Ready"
        for row in (HERE / "SHA256SUMS").read_text().splitlines():
            digest, name = row.split("  ", 1)
            file = HERE / name
            check(file, digest)
            if file.suffix == ".zip":
                with zipfile.ZipFile(file) as archive:
                    archive.extractall(app)
        client = app / "Client"
        source = work / "source"
        if (ROOT / ".git").exists():
            archive = work / "data.zip"
            subprocess.run(["git", "archive", "--format=zip", "-o", str(archive), "HEAD",
                            "GenOnline/data", "GenOnline/tools/pack_genonline_data.py"],
                           cwd=ROOT, check=True)
            with zipfile.ZipFile(archive) as data:
                data.extractall(source)
        else:
            shutil.copytree(ROOT / "GenOnline/data", source / "GenOnline/data")
            (source / "GenOnline/tools").mkdir(parents=True)
            shutil.copyfile(ROOT / "GenOnline/tools/pack_genonline_data.py",
                            source / "GenOnline/tools/pack_genonline_data.py")
        # The tested Windows pack uses CRLF for these three LF files in Git.
        for name in ("Window/Menus/GenOnlineFeedbackDialog.wnd",
                     "Window/Menus/MainMenuVersion.wnd",
                     "Data/INI/MappedImages/TextureSize_512/ZZ_GenOnline_PingWheel.INI"):
            path = source / "GenOnline/data/core" / name
            lines = path.read_bytes().replace(b"\r\n", b"\n")
            path.write_bytes(lines.replace(b"\n", b"\r\n"))
        packer = source / "GenOnline/tools/pack_genonline_data.py"
        subprocess.run([sys.executable, str(packer), "zerohour", "2026.12.5", str(client / "data")],
                       check=True)
        for name in ("KT120Game.exe", "KT120Defcon.exe"):
            shutil.copyfile(client / "genonline_zerohour.exe", client / name)
        for name in ("Logs", "MapPreviews", "Replays", "Save"):
            (client / "Profile" / name).mkdir(exist_ok=True)
        rows = (app / "Client.sha256").read_text().splitlines()
        if len(rows) != 9:
            raise ValueError("The client manifest is incomplete.")
        for row in rows:
            digest, name = row.split("  ", 1)
            check(client / name, digest)
        app.rename(OUTPUT)
    print("Verified all nine client files. Open Ready and run KT Launcher Ultra HD.exe.")


if __name__ == "__main__":
    try:
        assemble()
    except (OSError, RuntimeError, ValueError, zipfile.BadZipFile, subprocess.CalledProcessError) as exc:
        sys.exit(f"Setup stopped. {exc}")
