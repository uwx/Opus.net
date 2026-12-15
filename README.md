# Opus for .NET

.NET bindings for [libopus](https://github.com/xiph/opus), the reference
implementation of the Opus interactive audio codec. The P/Invoke bindings
are generated with [ClangSharpPInvokeGenerator](https://github.com/dotnet/ClangSharp);
the native libraries are built from the vendored C sources in CI for every
supported RID and shipped inside the NuGet package.

## Usage

```bash
dotnet add package OpusCodec
```

```csharp
using Opus;

using var encoder = new Encoder(48000, 1, OpusApplication.Voip);
using var decoder = new Decoder(48000, 1);

short[] pcm = new short[960]; // 20 ms at 48 kHz, mono
byte[] packet = new byte[4096];
int written = encoder.Encode(pcm, packet);

short[] decoded = new short[960];
int samples = decoder.Decode(packet.AsSpan(0, written), decoded); // 960
```

`Encoder`/`Decoder` are thin safe wrappers over the generated
`Opus.Native.NativeMethods` bindings. One instance per thread (native
state is not thread-safe). Multistream, custom-mode and projection APIs
are available through the generated bindings directly.

## Package contents

| RID | Native asset | Built on |
| --- | --- | --- |
| win-x64 | runtimes/win-x64/native/opus.dll | windows-latest |
| win-arm64 | runtimes/win-arm64/native/opus.dll | windows-11-arm |
| osx-x64 | runtimes/osx-x64/native/libopus.dylib | macos-latest (cross-compiled, intrinsics off) |
| osx-arm64 | runtimes/osx-arm64/native/libopus.dylib | macos-latest |
| linux-x64 | runtimes/linux-x64/native/libopus.so | ubuntu-latest |
| linux-arm64 | runtimes/linux-arm64/native/libopus.so | ubuntu-24.04-arm |
| browser-wasm | runtimes/browser-wasm/nativeassets/libopus.a | Emscripten 3.1.64 container |
| wasi-wasm | runtimes/wasi-wasm/nativeassets/libopus.a | wasi-sdk 22 + pinned CMake 3.31.6 |

The managed assembly is `Opus.Net` (targeting net8.0), shipped as
`ref/net8.0/` + `runtimes/any/lib/net8.0/`. It is deliberately not named
`Opus.dll`: on Windows and default macOS filesystems that would collide
with the native `opus.dll` when assets are flattened into an app output
directory.

WebAssembly works by static linking: `buildTransitive/net8.0/Opus.targets`
adds a `NativeFileReference` for the `.a` archive when the consuming app
targets browser-wasm or wasi-wasm, and a DllImport resolver maps the
`opus` import to `__Internal`.

Notes and limitations:

- The variadic `opus_*_ctl` functions are excluded from the generated
  bindings (C# `__arglist` P/Invoke is unreliable on .NET Core).
  `Encoder`/`Decoder` expose typed wrappers for the common requests
  (bitrate, VBR, complexity, packet loss, signal, LSB depth, gain,
  bandwidth, final range, ...) implemented by calling the native entry
  point through fixed-prototype function pointers.
- DNN-based features (DRED, OSCE, PFA, projection ambisonics data) are
  disabled in the vendored build: they need generated model weights and
  the `dnn/` tree, which is not vendored. The `opus_dred_*` bindings are
  excluded accordingly. Multistream and custom modes are included.
- osx-x64 is built with intrinsics disabled (scalar path) because it is
  cross-compiled from an ARM64 runner. win-arm64/linux-arm64 also use the
  scalar path: with intrinsics enabled, upstream's CMake pulls in
  `dnn/arm/arm_dnn_map.c` RTCD sources, and the dnn/ tree is not vendored
  (DNN features are disabled). Other desktop RIDs use upstream's default
  runtime CPU dispatch.

## Building locally

Prerequisites: .NET 8+ SDK, CMake 3.20+, and a C compiler
(MSVC via Visual Studio, or gcc/clang). No model download is needed:
libopus sources and headers are self-contained in `src/native/opus/`.

```bash
bash scripts/build-native.sh win-x64   # or linux-x64 / osx-arm64 ...
# Windows (PowerShell): scripts/build-native.ps1 -Rid win-x64
dotnet test tests/Opus.Tests -c Release
```

### Regenerating the bindings

```bash
dotnet tool restore
dotnet tool run ClangSharpPInvokeGenerator @tools/opus.rsp
# or: tools/generate-bindings.ps1 / tools/generate-bindings.sh
```

Generator version is pinned in `.config/dotnet-tools.json`
(ClangSharpPInvokeGenerator 23.1.5); options live in `tools/opus.rsp`.

### Updating the vendored libopus

See `src/native/opus/VENDORED.md` (pinned commit and update procedure).

## CI, publishing, and Trusted Publishing

`.github/workflows/build.yml` mirrors the Rnnoise.net pipeline: eight
native jobs, an assembly + contents-verified `pack` job, consumer smoke
tests on Linux/Windows/macOS, and a `publish` job using
[Trusted Publishing](https://aka.ms/nuget/trusted-publishing) on `v*` tags.

One-time setup on nuget.org before the first tagged release:

1. Create a Trusted Publishing policy: owner = your nuget.org username,
   repository = this repo's name, workflow file = `build.yml`.
2. Set the repository variable `NUGET_ORG_USER` to that username.
3. Push a tag such as `v0.1.0`; package version is the tag without `v`.

## Validating CI locally with act

```bash
wsl -d Ubuntu -- bash -lc 'cd /mnt/w/projects/opus && act -j native-linux-x64 --artifact-server-path .act-artifacts'
```

(The explicit `--artifact-server-path` is required for
`actions/upload-artifact@v4` under act.) Windows/macOS/ARM/wasm jobs need
real GitHub-hosted runners.

## License

BSD-3-Clause. The vendored libopus C sources are copyright their
respective authors (Xiph.Org Foundation, Skype Limited, Octasic,
Jean-Marc Valin, Timothy B. Terriberry, CSIRO, Gregory Maxwell, Mark
Borgerding, Erik de Castro Lopo, Mozilla, Amazon; see `LICENSE`).
