#!/usr/bin/env bash
# Commits and PRs made in the sandbox are the user's, with Windows-safe line endings.
# The git identity itself comes from the kit's git-identity@1 capability.
set -euo pipefail

# No Claude co-author trailer or PR footer. Managed settings outrank ~/.claude/settings.json,
# which the Claude kit rewrites on every create.
mkdir -p /etc/claude-code
settings=/etc/claude-code/managed-settings.json
[ -s "$settings" ] || echo '{}' > "$settings"
jq '.attribution = {"commit": "", "pr": "", "sessionUrl": false} | .includeCoAuthoredBy = false' \
  "$settings" > "$settings.tmp"
mv "$settings.tmp" "$settings"
chmod 0644 "$settings"

# The mounted repos are Windows checkouts with CRLF working copies: commit them as LF.
git config --system core.autocrlf input

# The Core repo uses Git LFS: its hooks need git-lfs, and its pre-push hook blocks pushes without it.
if ! command -v git-lfs > /dev/null; then
  apt-get update -qq
  apt-get install -y -qq git-lfs
fi
