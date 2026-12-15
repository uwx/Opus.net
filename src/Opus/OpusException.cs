using System;

namespace Opus;

/// <summary>Thrown when a native libopus call returns a negative error code.</summary>
public sealed class OpusException : Exception
{
    public OpusException(int errorCode) : base(Describe(errorCode))
    {
        ErrorCode = errorCode;
    }

    /// <summary>Native OPUS_*_ERR code (see opus_defines.h).</summary>
    public int ErrorCode { get; }

    internal static void ThrowIfError(int result)
    {
        if (result < 0)
        {
            throw new OpusException(result);
        }
    }

    private static string Describe(int code) => code switch
    {
        -1 => "OPUS_BAD_ARG: invalid argument",
        -2 => "OPUS_BUFFER_TOO_SMALL: output buffer too small",
        -3 => "OPUS_INTERNAL_ERROR: internal error",
        -4 => "OPUS_INVALID_PACKET: invalid packet",
        -5 => "OPUS_UNIMPLEMENTED: request not implemented",
        -6 => "OPUS_INVALID_STATE: encoder/decoder is in an invalid state",
        -7 => "OPUS_ALLOC_FAIL: allocation failed",
        _ => $"libopus error {code}",
    };
}

/// <summary>Opus application hint passed to the encoder (OPUS_APPLICATION_*).</summary>
public enum OpusApplication
{
    Voip = 2048,
    Audio = 2049,
    RestrictedLowDelay = 2051,
    RestrictedSilk = 2052,
    RestrictedCelt = 2053,
}

/// <summary>Opus signal hint (OPUS_SIGNAL_*).</summary>
public enum OpusSignal
{
    Voice = 3001,
    Music = 3002,
}
