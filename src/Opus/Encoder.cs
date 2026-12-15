using System;
using System.IO;
using System.Runtime.InteropServices;
using Opus.Native;

namespace Opus;

/// <summary>
/// Stateful Opus encoder. Frame sizes must be one of 2.5, 5, 10, 20, 40 or
/// 60 ms worth of samples per channel (e.g. 960 samples at 48 kHz for 20 ms).
/// Not thread-safe: use one instance per thread, or serialize calls.
/// </summary>
public sealed unsafe class Encoder : IDisposable
{
    // The native opus_encoder_ctl is variadic, so the generated __arglist
    // binding is excluded. These fixed-prototype function pointers call the
    // same entry point; every ctl argument libopus accepts is an int or an
    // int*, which is ABI-identical through a fixed prototype on Win64/SysV
    // (no floating-point varargs are ever passed). Request numbers are the
    // OPUS_SET/GET_*_REQUEST constants from opus_defines.h.
    private static readonly delegate* unmanaged[Cdecl]<OpusEncoder*, int, int, int> CtlInt =
        (delegate* unmanaged[Cdecl]<OpusEncoder*, int, int, int>)NativeLibrary.GetExport(LoadNativeLibrary(), "opus_encoder_ctl");
    private static readonly delegate* unmanaged[Cdecl]<OpusEncoder*, int, int*, int> CtlGetInt =
        (delegate* unmanaged[Cdecl]<OpusEncoder*, int, int*, int>)NativeLibrary.GetExport(LoadNativeLibrary(), "opus_encoder_ctl");

    private OpusEncoder* _ptr;

    public Encoder(int sampleRate, int channels, OpusApplication application = OpusApplication.Voip)
    {
        SampleRate = sampleRate;
        Channels = channels;
        int error = 0;
        _ptr = NativeMethods.opus_encoder_create(sampleRate, channels, (int)application, &error);
        if (_ptr == null)
        {
            throw new OpusException(error);
        }
    }

    public int SampleRate { get; }
    public int Channels { get; }

    /// <summary>Encodes one frame of interleaved 16-bit PCM. Returns bytes written.</summary>
    public int Encode(ReadOnlySpan<short> pcm, Span<byte> output)
    {
        ThrowIfDisposed();
        if (pcm.Length % Channels != 0)
        {
            throw new ArgumentException("PCM length must be a whole number of frames (multiple of channels).", nameof(pcm));
        }
        int frameSize = pcm.Length / Channels;
        fixed (short* pcmPtr = pcm)
        fixed (byte* outPtr = output)
        {
            int written = NativeMethods.opus_encode(_ptr, pcmPtr, frameSize, outPtr, output.Length);
            OpusException.ThrowIfError(written);
            return written;
        }
    }

    /// <summary>Encodes one frame of interleaved float PCM. Returns bytes written.</summary>
    public int EncodeFloat(ReadOnlySpan<float> pcm, Span<byte> output)
    {
        ThrowIfDisposed();
        if (pcm.Length % Channels != 0)
        {
            throw new ArgumentException("PCM length must be a whole number of frames (multiple of channels).", nameof(pcm));
        }
        int frameSize = pcm.Length / Channels;
        fixed (float* pcmPtr = pcm)
        fixed (byte* outPtr = output)
        {
            int written = NativeMethods.opus_encode_float(_ptr, pcmPtr, frameSize, outPtr, output.Length);
            OpusException.ThrowIfError(written);
            return written;
        }
    }

    public void SetBitrate(int bitsPerSecond) => CtlSet(4002, bitsPerSecond);
    public int GetBitrate() => CtlGet(4003);
    public void SetVbr(bool enabled) => CtlSet(4006, enabled ? 1 : 0);
    public bool GetVbr() => CtlGet(4007) != 0;
    public void SetComplexity(int complexity) => CtlSet(4010, complexity);
    public int GetComplexity() => CtlGet(4011);
    public void SetPacketLossPercent(int percent) => CtlSet(4014, percent);
    public int GetPacketLossPercent() => CtlGet(4015);
    public void SetSignal(OpusSignal signal) => CtlSet(4024, (int)signal);
    public OpusSignal GetSignal() => (OpusSignal)CtlGet(4025);
    public void SetLsbDepth(int lsbDepth) => CtlSet(4036, lsbDepth);
    public int GetLsbDepth() => CtlGet(4037);
    public void SetApplication(OpusApplication application) => CtlSet(4000, (int)application);

    /// <summary>Current encoder bandwidth (OPUS_BANDWIDTH_* value).</summary>
    public int GetBandwidth() => CtlGet(4009);
    public int GetSampleRate() => CtlGet(4029);
    public int GetLookahead() => CtlGet(4027);
    public int GetFinalRange() => CtlGet(4031);

    public void Dispose()
    {
        if (_ptr != null)
        {
            NativeMethods.opus_encoder_destroy(_ptr);
            _ptr = null;
        }
    }

    private void CtlSet(int request, int value)
    {
        ThrowIfDisposed();
        OpusException.ThrowIfError(CtlInt(_ptr, request, value));
    }

    private int CtlGet(int request)
    {
        ThrowIfDisposed();
        int value = 0;
        OpusException.ThrowIfError(CtlGetInt(_ptr, request, &value));
        return value;
    }

    private void ThrowIfDisposed()
    {
        if (_ptr == null)
        {
            throw new ObjectDisposedException(nameof(Encoder));
        }
    }

    internal static IntPtr LoadNativeLibrary()
    {
        try
        {
            return NativeLibrary.Load("opus");
        }
        catch (Exception)
        {
            // NativeLibrary.Load does not use deps.json probing on every
            // platform, so also try next to this assembly (the usual layout
            // for runtimes/<rid>/native assets flattened into the app output).
        }
        string? dir = Path.GetDirectoryName(typeof(Encoder).Assembly.Location);
        if (!string.IsNullOrEmpty(dir))
        {
            foreach (string name in new[] { "opus.dll", "libopus.so", "libopus.dylib" })
            {
                string path = Path.Combine(dir, name);
                if (File.Exists(path))
                {
                    try
                    {
                        return NativeLibrary.Load(path);
                    }
                    catch (Exception)
                    {
                        // Try the next candidate.
                    }
                }
            }
        }
        // WebAssembly: statically linked as __Internal (see buildTransitive targets).
        return NativeLibrary.Load("__Internal");
    }
}
