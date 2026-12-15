#!/usr/bin/env bash
# Builds vendored libopus for one RID into artifacts/native/RID/native/
# Usage: scripts/build-native.sh RID [--cmake-arg ARG]...
# Env: CMAKE_ARGS (extra CMake -D args), OPUS_SHARED (ON/OFF), CONFIGURATION.
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
RID="${1:?usage: build-native.sh RID}"
shift || true
CONFIGURATION="${CONFIGURATION:-Release}"
SHARED="${OPUS_SHARED:-ON}"
case "$RID" in *wasm*) SHARED=OFF ;; esac
BUILD_DIR="$ROOT/artifacts/build/$RID"
OUT_DIR="$ROOT/artifacts/native/$RID/native"
mkdir -p "$OUT_DIR" "$BUILD_DIR"
CMAKE_ARGS_ARR=()
if [ -n "${CMAKE_ARGS:-}" ]; then
  # Intentional word splitting: CMAKE_ARGS is a space-separated flag list.
  # shellcheck disable=SC2086
  CMAKE_ARGS_ARR=($CMAKE_ARGS)
fi
while [ $# -gt 0 ]; do
  case "$1" in
    --cmake-arg) CMAKE_ARGS_ARR+=("$2"); shift 2 ;;
    *) echo "unknown argument: $1" >&2; exit 2 ;;
  esac
done
cmake -S "$ROOT/src/native" -B "$BUILD_DIR" -DCMAKE_BUILD_TYPE="$CONFIGURATION" -DOPUS_SHARED="$SHARED" "${CMAKE_ARGS_ARR[@]+"${CMAKE_ARGS_ARR[@]}"}"
cmake --build "$BUILD_DIR" --config "$CONFIGURATION" -j
# Locate the built library (upstream builds under opus/ and multi-config
# generators additionally nest it under Release/)
LIB="$(find -L "$BUILD_DIR" -type f \( -name 'opus.dll' -o -name 'libopus.dylib' -o -name 'libopus.so' -o -name 'libopus.a' \) | head -n 1)"
if [ -z "$LIB" ]; then echo "built opus library not found under $BUILD_DIR" >&2; exit 1; fi
cp "$LIB" "$OUT_DIR/$(basename "$LIB")"
echo "Built $LIB -> $OUT_DIR/$(basename "$LIB")"