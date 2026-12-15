using System;
using System.Runtime.InteropServices;
using Opus.Native;

namespace Opus;

/// <summary>Version information for the native libopus this assembly is running against.</summary>
public static unsafe class OpusVersion
{
    /// <summary>Version string of the loaded native library, e.g. "1.6.1".</summary>
    public static string String => Marshal.PtrToStringUTF8((IntPtr)NativeMethods.opus_get_version_string()) ?? "";
}
