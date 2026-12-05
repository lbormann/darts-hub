"""Verify bridge ZIPs and the public packages they will actually install."""

from concurrent.futures import ThreadPoolExecutor
import hashlib
import json
from pathlib import Path
import re
import tarfile
from tempfile import TemporaryDirectory
from urllib.error import HTTPError
from urllib.request import Request, urlopen
from zipfile import ZipFile


ROOT = Path(__file__).resolve().parents[2]
BRIDGE = (ROOT / "darts-hub/control/UpgradeToV2.cs").read_text(encoding="utf-8-sig")
REPOSITORY = re.search(r'const string Repository = "([^"]+)"', BRIDGE)[1]
TAG = re.search(r'const string TargetRelease = "([^"]+)"', BRIDGE)[1]
PROTOCOL = int(re.search(r"const int Protocol = (\d+);", BRIDGE)[1])
RIDS = ("win-x64", "win-arm64", "linux-x64", "linux-arm64", "osx-x64", "osx-arm64")
V1_ARTIFACTS = {
    *(f"windows-{arch}" for arch in ("x64", "arm64", "x86", "arm")),
    *(f"linux-{arch}" for arch in ("x64", "arm64", "arm")),
    *(f"macOS-{arch}" for arch in ("x64", "arm64")),
}
PROTECTED = {
    "config.json", "profiles.json", "apps-downloadable.json", "apps-installable.json",
    "apps-local.json", "apps-open.json", "logging-config.json", ".dartshub-v2-handoff",
}


def verify_bridge() -> None:
    for platform in sorted(V1_ARTIFACTS):
        name = f"darts-hub-{platform}"
        with ZipFile(ROOT / name / f"{name}.zip") as archive:
            parts = [entry.removeprefix("./").replace("\\", "/").lower()
                     for entry in archive.namelist()]
            if any(part.split("/")[0] in PROTECTED | {"configs"} for part in parts):
                raise ValueError(f"{name} would overwrite existing Hub 1 settings.")
            executable = "darts-hub.exe" if platform.startswith("windows") else "darts-hub"
            if executable not in parts:
                raise ValueError(f"{name} has no Hub 1 executable.")
        print(f"Verified {name}.zip", flush=True)


def get(url: str):
    return urlopen(Request(url, headers={"User-Agent": "DartsHub-Migration-Release"}), timeout=120)


def verify_target(rid: str, assets: dict, directory: Path) -> None:
    name = f"dartshub-{rid}." + ("zip" if rid.startswith("win-") else "tar.gz")
    asset = assets[name]
    url = f"https://github.com/{REPOSITORY}/releases/download/{TAG}/{name}"
    if asset.get("browser_download_url") != url or asset.get("state") != "uploaded":
        raise ValueError(f"{name} is missing or incomplete in {TAG}.")
    path = directory / name
    digest = hashlib.sha256()
    with get(url) as download, path.open("wb") as file:
        while chunk := download.read(1024 * 1024):
            file.write(chunk)
            digest.update(chunk)
    if "sha256:" + digest.hexdigest() != asset.get("digest"):
        raise ValueError(f"{name} lacks a matching SHA-256 digest.")
    marker = "v1-migration-protocol.json"
    if rid.startswith("win-"):
        with ZipFile(path) as archive:
            if "DartsHub.exe" not in archive.namelist():
                raise ValueError(f"{name} has no Hub 2 executable.")
            protocol = json.loads(archive.read(marker))
    else:
        with tarfile.open(path) as archive:
            entries = {entry.name.removeprefix("./"): entry for entry in archive.getmembers()}
            executable = "DartsHub.app/Contents/MacOS/DartsHub" if rid.startswith("osx-") else "DartsHub"
            if not entries[executable].isfile():
                raise ValueError(f"{name} has no regular Hub 2 executable.")
            with archive.extractfile(entries[marker]) as contents:
                protocol = json.load(contents)
    if protocol != {"protocol": PROTOCOL, "command": "--migrate-v1"}:
        raise ValueError(f"{name} does not support bridge protocol {PROTOCOL}.")
    print(f"Verified {TAG}/{name}", flush=True)


if __name__ == "__main__":
    verify_bridge()
    try:
        with get(f"https://api.github.com/repos/{REPOSITORY}/releases/tags/{TAG}") as response:
            release = json.load(response)
    except HTTPError as error:
        if error.code == 404:
            raise SystemExit(f"Publish Hub 2 {TAG} before releasing the bridge.") from error
        raise
    if release["draft"] or release["tag_name"] != TAG:
        raise ValueError(f"Publish Hub 2 {TAG} before releasing the bridge.")
    assets = {asset["name"]: asset for asset in release["assets"]}
    with TemporaryDirectory() as directory, ThreadPoolExecutor(max_workers=3) as executor:
        for check in [executor.submit(verify_target, rid, assets, Path(directory)) for rid in RIDS]:
            check.result()
