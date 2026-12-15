# Vendored libopus sources

This directory is a vendored copy of the C sources from
https://github.com/xiph/opus at commit
8d6e81ca73c0d9258400e13ba508a34f65f6fba6 (master, after 1.6.1).

Included: include/, celt/, silk/, src/, cmake/, CMakeLists.txt,
configure.ac and Makefile.am (both parsed by upstream's CMake build for
version and source lists), the *_sources.mk / *_headers.mk source-list
files, COPYING, README, AUTHORS.

Excluded: .git/, dnn/ (DNN/DRED/OSCE/PFA features are disabled in our
build; the dnn tree is mostly trained-weights data), tests/, training/,
doc/, meson build files, autotools scripts (autogen.sh, m4/).

The build is driven by ../CMakeLists.txt, which wraps upstream's CMake
with OPUS_BUILD_TESTING/PROGRAMS off and DNN features off.

To update to a newer upstream commit: copy the same paths from a fresh
clone at the wanted commit, update the hash above, regenerate bindings
with tools/generate-bindings.ps1 or tools/generate-bindings.sh, rebuild.
