#!/usr/bin/env bash
# GABS backs the bannerlord-game-controller MCP server; the SessionStart hook starts it.
# Keep GABS_VERSION in step with the gabs.exe on Windows: attach behaviour for a
# Rider-launched game changes between releases.
set -euo pipefail

GABS_VERSION=1.1.3

if [ -x /usr/local/bin/gabs ] && /usr/local/bin/gabs version 2> /dev/null | grep -q "$GABS_VERSION"; then
  exit 0
fi

tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
curl -fsSL -o "$tmp/gabs.zip" \
  "https://github.com/pardeike/GABS/releases/download/v${GABS_VERSION}/gabs-v${GABS_VERSION}-linux-amd64.zip"
unzip -q -o "$tmp/gabs.zip" -d "$tmp/gabs"
install -m 0755 "$(find "$tmp/gabs" -type f -name gabs | head -n 1)" /usr/local/bin/gabs
