#!/usr/bin/env bash
# GABS only connects to a game on 127.0.0.1, and .mcp.json points the Rider debugger at
# localhost, so relay those ports from the sandbox's loopback to the Windows host:
# 4825-4827 are the GABP game slots, 29202 is Rider's Debugger MCP plugin, 65469 is
# Rider's built-in MCP server.
set -uo pipefail

PORTS=(4825 4826 4827 29202 65469)

for port in "${PORTS[@]}"; do
  setsid -f socat "TCP4-LISTEN:$port,bind=127.0.0.1,reuseaddr,fork" "TCP:host.docker.internal:$port" \
    < /dev/null > /dev/null 2>&1
  setsid -f socat "TCP6-LISTEN:$port,bind=[::1],ipv6only=1,reuseaddr,fork" "TCP:host.docker.internal:$port" \
    < /dev/null > /dev/null 2>&1
done
