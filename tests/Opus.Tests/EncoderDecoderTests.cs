using System;
using Opus;
using Xunit;

public sealed class EncoderDecoderTests
{
    private static double Rms(ReadOnlySpan<short> samples)
    {
        double sum = 0;
        foreach (short s in samples)
        {
            sum += (double)s * s;
        }
        return Math.Sqrt(sum / Math.Max(1, samples.Length));
    }

    private static short[] Sine(int sampleRate, int channels, int frameMs, double freqHz = 440.0, double amplitude = 16000.0)
    {
        int perChannel = sampleRate * frameMs / 1000;
        var pcm = new short[perChannel * channels];
        for (int i = 0; i < perChannel; i++)
        {
            double v = Math.Sin(2.0 * Math.PI * freqHz * i / sampleRate) * amplitude;
            for (int ch = 0; ch < channels; ch++)
            {
                pcm[i * channels + ch] = (short)v;
            }
        }
        return pcm;
    }

    [Fact]
    public void Mono_roundtrip_preserves_frame_and_energy()
    {
        using var encoder = new Encoder(48000, 1);
        using var decoder = new Decoder(48000, 1);
        short[] pcm = Sine(48000, 1, 20);
        byte[] packet = new byte[4096];

        int written = encoder.Encode(pcm, packet);

        Assert.True(written > 0);
        var decoded = new short[960];
        int samples = decoder.Decode(packet.AsSpan(0, written), decoded);

        Assert.Equal(960, samples);
        Assert.True(Rms(decoded) > 0.25 * Rms(pcm), $"decoded RMS {Rms(decoded)} vs input {Rms(pcm)}");
    }

    [Fact]
    public void Stereo_roundtrip_preserves_frame_and_energy()
    {
        using var encoder = new Encoder(48000, 2, OpusApplication.Audio);
        using var decoder = new Decoder(48000, 2);
        short[] pcm = Sine(48000, 2, 20);
        byte[] packet = new byte[8192];

        int written = encoder.Encode(pcm, packet);
        var decoded = new short[960 * 2];
        int samples = decoder.Decode(packet.AsSpan(0, written), decoded);

        Assert.True(written > 0);
        Assert.Equal(960, samples);
        Assert.True(Rms(decoded) > 0.25 * Rms(pcm));
    }

    [Fact]
    public void Float_roundtrip_preserves_frame()
    {
        using var encoder = new Encoder(16000, 1);
        using var decoder = new Decoder(16000, 1);
        short[] pcm16 = Sine(16000, 1, 20, amplitude: 12000);
        var pcm = new float[pcm16.Length];
        for (int i = 0; i < pcm16.Length; i++)
        {
            pcm[i] = pcm16[i] / 32768f;
        }
        byte[] packet = new byte[2048];

        int written = encoder.EncodeFloat(pcm, packet);
        var decoded = new float[320];
        int samples = decoder.DecodeFloat(packet.AsSpan(0, written), decoded);

        Assert.True(written > 0);
        Assert.Equal(320, samples);
    }

    [Fact]
    public void Bitrate_ctl_roundtrips()
    {
        using var encoder = new Encoder(48000, 1);
        encoder.SetBitrate(32000);
        Assert.Equal(32000, encoder.GetBitrate());
    }

    [Fact]
    public void Invalid_sample_rate_throws_opus_exception()
    {
        Assert.Throws<OpusException>(() => new Encoder(1234, 1));
        Assert.Throws<OpusException>(() => new Decoder(1234, 1));
    }

    [Fact]
    public void Invalid_channels_throws_opus_exception()
    {
        Assert.Throws<OpusException>(() => new Encoder(48000, 3));
    }

    [Fact]
    public void Use_after_dispose_throws()
    {
        var encoder = new Encoder(48000, 1);
        encoder.Dispose();
        Assert.Throws<ObjectDisposedException>(() => encoder.Encode(new short[960], new byte[64]));
    }

    [Fact]
    public void Invalid_packet_throws_opus_exception()
    {
        using var decoder = new Decoder(48000, 1);
        var decoded = new short[960];
        Assert.Throws<OpusException>(() => decoder.Decode(new byte[] { 0xFF, 0xFF, 0xFF }, decoded));
    }

    [Fact]
    public void Version_string_is_reported()
    {
        Assert.False(string.IsNullOrWhiteSpace(OpusVersion.String));
    }
}
