#!/usr/bin/env bash
# Regenerates src/Rnnoise/Native/NativeMethods.cs from the vendored the libopus headers
# using ClangSharpPInvokeGenerator (pinned in .config/dotnet-tools.json).
# Requires a Clang/libclang matched to the tool version on PATH or bundled
# with it; see tools/opus.rsp for the generation options.
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT"
dotnet tool restore
dotnet tool run ClangSharpPInvokeGenerator @tools/opus.rsp
