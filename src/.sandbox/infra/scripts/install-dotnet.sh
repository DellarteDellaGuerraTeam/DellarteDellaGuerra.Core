#!/usr/bin/env bash
# The bannerlord-search servers and the pause monitor are .NET global tools; the
# SessionStart hook installs them and needs the SDK. The DHI .NET packages replace each
# other, so only .NET 10 is installed: the hook rolls the .NET 8 pause monitor forward.
set -euo pipefail

if ! command -v dotnet > /dev/null; then
  apt-get update -qq
  apt-get install -y -qq dotnet-sdk-10
fi

# Tool launchers (apphosts) look for the runtime in /usr/share/dotnet, not the apt
# package's /usr/lib/dotnet: point them at it.
mkdir -p /etc/dotnet
dirname "$(readlink -f "$(command -v dotnet)")" > /etc/dotnet/install_location
