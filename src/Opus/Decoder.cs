using System;
using System.Runtime.InteropServices;
using Opus.Native;

namespace Opus;

/// <summary>
/// Stateful Opus decoder. The output span must hold at least
/// <see cref="MaxFrameSize"/> samples per channel (2880 at 48 kHz, 60 ms).
/// Not thread-safe: use one instance per thread, or serialize calls.
/// </summary>
public sealed unsafe class Decoder : IDisposable
{
    // See Encoder for why fixed-prototype function pointers are used to call
    // the variadic opus_decoder_ctl. Request numbers from opus_defines.h.
    private static readonly delegate* unmanaged[Cdecl]<OpusDecoder*, int, int, int> CtlInt =
        (delegate* unmanaged[Cdecl]<OpusDecoder*, int, int, int>)NativeLibrary.GetExport(Encoder.LoadNativeLibrary(), "opus_decoder_ctl");
    private static readonly delegate* unmanaged[Cdecl]<OpusDecoder*, int, int*, int> CtlGetInt =
        (delegate* unmanaged[Cdecl]<OpusDecoder*, int, int*, int>)NativeLibrary.GetExport(Encoder.LoadNativeLibrary(), "opus_decoder_ctl");

    private OpusDecoder* _ptr;

    public Decoder(int sampleRate, int channels)
    {
        SampleRate = sampleRate;
        Channels = channels;
        int error = 0;
        _ptr = NativeMethods.opus_decoder_create(sampleRate, channels, &error);
        if (_ptr == null)
        {
            throw new OpusException(error);
        }
    }

    public int SampleRate { get; }
    public int Channels { get; }

    /// <summary>Maximum frame size in samples per channel (for 60 ms at 48 kHz: 2880).</summary>
    public static int MaxFrameSize => 2880;

    /// <summary>
    /// Decodes one packet into interleaved 16-bit PCM. Returns samples per
    /// channel written to <paramref name="pcm"/>.
    /// </summary>
    public int Decode(ReadOnlySpan<byte> packet, Span<short> pcm, bool fec = false)
    {
        ThrowIfDisposed();
        fixed (byte* pktPtr = packet)
        fixed (short* pcmPtr = pcm)
        {
            int samples = NativeMethods.opus_decode(_ptr, pktPtr, packet.Length, pcmPtr, pcm.Length / Channels, fec ? 1 : 0);
            OpusException.ThrowIfError(samples);
            return samples;
        }
    }

    /// <summary>Decodes one packet into interleaved float PCM. Returns samples per channel written.</summary>
    public int DecodeFloat(ReadOnlySpan<byte> packet, Span<float> pcm, bool fec = false)
    {
        ThrowIfDisposed();
        fixed (byte* pktPtr = packet)
        fixed (float* pcmPtr = pcm)
        {
            int samples = NativeMethods.opus_decode_float(_ptr, pktPtr, packet.Length, pcmPtr, pcm.Length / Channels, fec ? 1 : 0);
            OpusException.ThrowIfError(samples);
            return samples;
        }
    }

    public void SetGain(int gain) => CtlSet(4034, gain);
    public int GetGain() => CtlGet(4045);
    public int GetBandwidth() => CtlGet(4009);
    public int GetFinalRange() => CtlGet(4031);
    public int GetLastPacketDuration() => CtlGet(4039);

    public void Dispose()
    {
        if (_ptr != null)
        {
            NativeMethods.opus_decoder_destroy(_ptr);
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
            throw new ObjectDisposedException(nameof(Decoder));
        }
    }
}
