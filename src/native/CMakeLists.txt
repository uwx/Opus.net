# Builds the vendored libopus (./opus) via upstream's own CMake build.
# Desktop/mobile RIDs get a shared library; WebAssembly gets a static archive.
cmake_minimum_required(VERSION 3.20)
project(OpusNative C CXX)

option(OPUS_SHARED "Build a shared library (OFF for WebAssembly static archives)" ON)

# Upstream options, forced before add_subdirectory so option() cannot override.
set(OPUS_BUILD_SHARED_LIBRARY "${OPUS_SHARED}" CACHE BOOL "" FORCE)
set(OPUS_BUILD_TESTING OFF CACHE BOOL "" FORCE)
set(OPUS_BUILD_PROGRAMS OFF CACHE BOOL "" FORCE)
set(OPUS_INSTALL_PKG_CONFIG_MODULE OFF CACHE BOOL "" FORCE)
set(OPUS_INSTALL_CMAKE_CONFIG_MODULE OFF CACHE BOOL "" FORCE)
# DNN-based features (DRED/OSCE/PFA) need generated weights and the dnn/
# tree, which is not vendored; keep them off.
set(OPUS_DRED OFF CACHE BOOL "" FORCE)
set(OPUS_OSCE OFF CACHE BOOL "" FORCE)
set(OPUS_PFA OFF CACHE BOOL "" FORCE)
set(OPUS_CUSTOM_MODES OFF CACHE BOOL "" FORCE)

if(CMAKE_SYSTEM_NAME STREQUAL "Emscripten" OR CMAKE_SYSTEM_PROCESSOR MATCHES "wasm32")
    # No x86/ARM intrinsics on wasm32; hardening flags do not apply either.
    set(OPUS_DISABLE_INTRINSICS ON CACHE BOOL "" FORCE)
    set(OPUS_HARDENING OFF CACHE BOOL "" FORCE)
endif()

add_subdirectory(opus)
