#!/usr/bin/env bash
# PowerShell runs the project's Claude hooks (.claude/settings.json). It is not in the
# Debian or DHI apt repos, so it comes from the GitHub release tarball.
set -euo pipefail

PWSH_VERSION=7.7.1

[ -x /usr/local/bin/pwsh ] && exit 0

apt-get update -qq
apt-get install -y -qq libicu76

tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
curl -fsSL -o "$tmp/pwsh.tar.gz" \
  "https://github.com/PowerShell/PowerShell/releases/download/v${PWSH_VERSION}/powershell-${PWSH_VERSION}-linux-x64.tar.gz"
mkdir -p /opt/microsoft/powershell/7
tar -xzf "$tmp/pwsh.tar.gz" -C /opt/microsoft/powershell/7
chmod +x /opt/microsoft/powershell/7/pwsh
ln -sf /opt/microsoft/powershell/7/pwsh /usr/local/bin/pwsh
