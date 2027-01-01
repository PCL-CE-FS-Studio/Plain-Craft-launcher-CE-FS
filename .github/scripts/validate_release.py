#!/usr/bin/env python3
"""Validate a PCL CE FS release tag against metadata.json and the release channel.

Environment variables:
  RELEASE_TAG  tag of the published GitHub Release, e.g. FS-1.2.0-Beta
  EXPECT_BETA  "true" for the Beta publish workflow, "false" for the Release workflow
"""

import json
import os
import re
import sys
from pathlib import Path

METADATA_PATH = Path("Plain Craft Launcher 2") / "metadata.json"
VERSION_PATTERN = re.compile(
    r"^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)"
    r"(?:-SP([1-9]\d*))?"
    r"(?:-(Beta(?:-hotfix|-emergency)?|hotfix|emergency))?$"
)


def fail(message: str) -> None:
    print(f"::error::{message}")
    sys.exit(1)


def main() -> None:
    tag = os.environ.get("RELEASE_TAG", "").strip()
    expect_beta_raw = os.environ.get("EXPECT_BETA", "").strip().lower()
    if expect_beta_raw not in {"true", "false"}:
        fail("EXPECT_BETA must be 'true' or 'false'")
    expect_beta = expect_beta_raw == "true"

    if not tag:
        fail("RELEASE_TAG is not set")
    if not tag.startswith("FS-"):
        fail(f"Release tag must start with 'FS-': {tag}")

    version = tag[len("FS-"):]
    if not VERSION_PATTERN.match(version):
        fail(f"Release tag has an invalid version format: {tag}")

    if not METADATA_PATH.is_file():
        fail(f"metadata.json was not found: {METADATA_PATH}")
    try:
        metadata = json.loads(METADATA_PATH.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as ex:
        fail(f"Failed to read metadata.json: {ex}")

    version_meta = metadata.get("version") or {}
    base = str(version_meta.get("base") or "").strip()
    suffix = str(version_meta.get("suffix") or "").strip()
    if not base:
        fail("metadata.json is missing version.base")

    expected = base + (f"-{suffix}" if suffix else "")
    if expect_beta and "beta" not in suffix.lower():
        expected += "-Beta"

    contains_beta = "beta" in version.lower()
    if contains_beta != expect_beta:
        tag_channel = "Beta" if contains_beta else "Release"
        workflow_channel = "Beta (prerelease)" if expect_beta else "Release (non-prerelease)"
        fail(
            f"Tag {tag} is a {tag_channel} version, but it is being published through the "
            f"{workflow_channel} workflow."
        )

    if version != expected:
        fail(
            f"Tag version '{version}' does not match metadata version '{expected}' "
            f"(base='{base}', suffix='{suffix}')."
        )

    print(f"OK: {tag} -> metadata version {expected} ({'Beta' if expect_beta else 'Release'} channel)")


if __name__ == "__main__":
    main()
