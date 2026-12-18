#!/usr/bin/env bash
set -euo pipefail
# Build macOS CLI binary (requires Xcode Command Line Tools / swiftc)
DIR="$(cd "$(dirname "$0")" && pwd)"
OUT="$DIR/dist"
mkdir -p "$OUT"
if command -v swiftc >/dev/null 2>&1; then
  echo "Building with swiftc..."
  swiftc -O -o "$OUT/CuentaDigitalMadrid" "$DIR/main.swift"
  echo "Built: $OUT/CuentaDigitalMadrid"
else
  echo "swiftc not found. On macOS install Xcode Command Line Tools: xcode-select --install"
  echo "You can still run the script logic by porting to a SwiftPM package."
  exit 1
fi
