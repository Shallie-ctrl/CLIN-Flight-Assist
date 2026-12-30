#!/bin/sh
set -eu
cd "$(dirname "$0")"
case "$(uname -m)" in
  x86_64|amd64) target=linux-x64 ;;
  aarch64|arm64) target=linux-arm64 ;;
  *) echo "Unterstützt werden x64 und ARM64."; exit 1 ;;
esac
exec "./$target/FlightAssist-CrewServer" "$@"
