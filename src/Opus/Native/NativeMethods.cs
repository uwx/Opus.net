using System.Runtime.InteropServices;

namespace Opus.Native
{
    public partial struct OpusEncoder
    {
    }

    public partial struct OpusDecoder
    {
    }

    public partial struct OpusDREDDecoder
    {
    }

    public partial struct OpusDRED
    {
    }

    public partial struct OpusRepacketizer
    {
    }

    public partial struct OpusMSEncoder
    {
    }

    public partial struct OpusMSDecoder
    {
    }

    public partial struct OpusCustomEncoder
    {
    }

    public partial struct OpusCustomDecoder
    {
    }

    public partial struct OpusCustomMode
    {
    }

    public partial struct OpusProjectionEncoder
    {
    }

    public partial struct OpusProjectionDecoder
    {
    }

    public static unsafe partial class NativeMethods
    {
        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_encoder_get_size(int channels);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern OpusEncoder* opus_encoder_create([NativeTypeName("opus_int32")] int Fs, int channels, int application, int* error);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_encoder_init(OpusEncoder* st, [NativeTypeName("opus_int32")] int Fs, int channels, int application);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("opus_int32")]
        public static extern int opus_encode(OpusEncoder* st, [NativeTypeName("const opus_int16 *")] short* pcm, int frame_size, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int max_data_bytes);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("opus_int32")]
        public static extern int opus_encode24(OpusEncoder* st, [NativeTypeName("const opus_int32 *")] int* pcm, int frame_size, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int max_data_bytes);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("opus_int32")]
        public static extern int opus_encode_float(OpusEncoder* st, [NativeTypeName("const float *")] float* pcm, int frame_size, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int max_data_bytes);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void opus_encoder_destroy(OpusEncoder* st);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_decoder_get_size(int channels);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern OpusDecoder* opus_decoder_create([NativeTypeName("opus_int32")] int Fs, int channels, int* error);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_decoder_init(OpusDecoder* st, [NativeTypeName("opus_int32")] int Fs, int channels);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_decode(OpusDecoder* st, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, [NativeTypeName("opus_int16 *")] short* pcm, int frame_size, int decode_fec);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_decode24(OpusDecoder* st, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, [NativeTypeName("opus_int32 *")] int* pcm, int frame_size, int decode_fec);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_decode_float(OpusDecoder* st, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, float* pcm, int frame_size, int decode_fec);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void opus_decoder_destroy(OpusDecoder* st);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_decoder_dred_decode(OpusDecoder* st, [NativeTypeName("const OpusDRED *")] OpusDRED* dred, [NativeTypeName("opus_int32")] int dred_offset, [NativeTypeName("opus_int16 *")] short* pcm, [NativeTypeName("opus_int32")] int frame_size);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_decoder_dred_decode24(OpusDecoder* st, [NativeTypeName("const OpusDRED *")] OpusDRED* dred, [NativeTypeName("opus_int32")] int dred_offset, [NativeTypeName("opus_int32 *")] int* pcm, [NativeTypeName("opus_int32")] int frame_size);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_decoder_dred_decode_float(OpusDecoder* st, [NativeTypeName("const OpusDRED *")] OpusDRED* dred, [NativeTypeName("opus_int32")] int dred_offset, float* pcm, [NativeTypeName("opus_int32")] int frame_size);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_packet_parse([NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, [NativeTypeName("unsigned char *")] byte* out_toc, [NativeTypeName("const unsigned char *[48]")] byte** frames, [NativeTypeName("opus_int16[48]")] short* size, int* payload_offset);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_packet_get_bandwidth([NativeTypeName("const unsigned char *")] byte* data);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_packet_get_samples_per_frame([NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int Fs);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_packet_get_nb_channels([NativeTypeName("const unsigned char *")] byte* data);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_packet_get_nb_frames([NativeTypeName("const unsigned char[]")] byte* packet, [NativeTypeName("opus_int32")] int len);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_packet_get_nb_samples([NativeTypeName("const unsigned char[]")] byte* packet, [NativeTypeName("opus_int32")] int len, [NativeTypeName("opus_int32")] int Fs);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_packet_has_lbrr([NativeTypeName("const unsigned char[]")] byte* packet, [NativeTypeName("opus_int32")] int len);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_decoder_get_nb_samples([NativeTypeName("const OpusDecoder *")] OpusDecoder* dec, [NativeTypeName("const unsigned char[]")] byte* packet, [NativeTypeName("opus_int32")] int len);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void opus_pcm_soft_clip(float* pcm, int frame_size, int channels, float* softclip_mem);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_repacketizer_get_size();

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern OpusRepacketizer* opus_repacketizer_init(OpusRepacketizer* rp);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern OpusRepacketizer* opus_repacketizer_create();

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void opus_repacketizer_destroy(OpusRepacketizer* rp);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_repacketizer_cat(OpusRepacketizer* rp, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("opus_int32")]
        public static extern int opus_repacketizer_out_range(OpusRepacketizer* rp, int begin, int end, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int maxlen);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_repacketizer_get_nb_frames(OpusRepacketizer* rp);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("opus_int32")]
        public static extern int opus_repacketizer_out(OpusRepacketizer* rp, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int maxlen);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_packet_pad([NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, [NativeTypeName("opus_int32")] int new_len);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("opus_int32")]
        public static extern int opus_packet_unpad([NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_multistream_packet_pad([NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, [NativeTypeName("opus_int32")] int new_len, int nb_streams);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("opus_int32")]
        public static extern int opus_multistream_packet_unpad([NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, int nb_streams);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("opus_int32")]
        public static extern int opus_multistream_encoder_get_size(int streams, int coupled_streams);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("opus_int32")]
        public static extern int opus_multistream_surround_encoder_get_size(int channels, int mapping_family);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern OpusMSEncoder* opus_multistream_encoder_create([NativeTypeName("opus_int32")] int Fs, int channels, int streams, int coupled_streams, [NativeTypeName("const unsigned char *")] byte* mapping, int application, int* error);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern OpusMSEncoder* opus_multistream_surround_encoder_create([NativeTypeName("opus_int32")] int Fs, int channels, int mapping_family, int* streams, int* coupled_streams, [NativeTypeName("unsigned char *")] byte* mapping, int application, int* error);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_multistream_encoder_init(OpusMSEncoder* st, [NativeTypeName("opus_int32")] int Fs, int channels, int streams, int coupled_streams, [NativeTypeName("const unsigned char *")] byte* mapping, int application);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_multistream_surround_encoder_init(OpusMSEncoder* st, [NativeTypeName("opus_int32")] int Fs, int channels, int mapping_family, int* streams, int* coupled_streams, [NativeTypeName("unsigned char *")] byte* mapping, int application);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_multistream_encode(OpusMSEncoder* st, [NativeTypeName("const opus_int16 *")] short* pcm, int frame_size, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int max_data_bytes);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_multistream_encode24(OpusMSEncoder* st, [NativeTypeName("const opus_int32 *")] int* pcm, int frame_size, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int max_data_bytes);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_multistream_encode_float(OpusMSEncoder* st, [NativeTypeName("const float *")] float* pcm, int frame_size, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int max_data_bytes);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void opus_multistream_encoder_destroy(OpusMSEncoder* st);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("opus_int32")]
        public static extern int opus_multistream_decoder_get_size(int streams, int coupled_streams);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern OpusMSDecoder* opus_multistream_decoder_create([NativeTypeName("opus_int32")] int Fs, int channels, int streams, int coupled_streams, [NativeTypeName("const unsigned char *")] byte* mapping, int* error);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_multistream_decoder_init(OpusMSDecoder* st, [NativeTypeName("opus_int32")] int Fs, int channels, int streams, int coupled_streams, [NativeTypeName("const unsigned char *")] byte* mapping);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_multistream_decode(OpusMSDecoder* st, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, [NativeTypeName("opus_int16 *")] short* pcm, int frame_size, int decode_fec);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_multistream_decode24(OpusMSDecoder* st, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, [NativeTypeName("opus_int32 *")] int* pcm, int frame_size, int decode_fec);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_multistream_decode_float(OpusMSDecoder* st, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, float* pcm, int frame_size, int decode_fec);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void opus_multistream_decoder_destroy(OpusMSDecoder* st);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern OpusCustomMode* opus_custom_mode_create([NativeTypeName("opus_int32")] int Fs, int frame_size, int* error);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void opus_custom_mode_destroy(OpusCustomMode* mode);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_custom_encoder_get_size([NativeTypeName("const OpusCustomMode *")] OpusCustomMode* mode, int channels);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern OpusCustomEncoder* opus_custom_encoder_create([NativeTypeName("const OpusCustomMode *")] OpusCustomMode* mode, int channels, int* error);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void opus_custom_encoder_destroy(OpusCustomEncoder* st);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_custom_encode_float(OpusCustomEncoder* st, [NativeTypeName("const float *")] float* pcm, int frame_size, [NativeTypeName("unsigned char *")] byte* compressed, int maxCompressedBytes);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_custom_encode(OpusCustomEncoder* st, [NativeTypeName("const opus_int16 *")] short* pcm, int frame_size, [NativeTypeName("unsigned char *")] byte* compressed, int maxCompressedBytes);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_custom_encode24(OpusCustomEncoder* st, [NativeTypeName("const opus_int32 *")] int* pcm, int frame_size, [NativeTypeName("unsigned char *")] byte* compressed, int maxCompressedBytes);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_custom_decoder_get_size([NativeTypeName("const OpusCustomMode *")] OpusCustomMode* mode, int channels);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_custom_decoder_init(OpusCustomDecoder* st, [NativeTypeName("const OpusCustomMode *")] OpusCustomMode* mode, int channels);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern OpusCustomDecoder* opus_custom_decoder_create([NativeTypeName("const OpusCustomMode *")] OpusCustomMode* mode, int channels, int* error);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void opus_custom_decoder_destroy(OpusCustomDecoder* st);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_custom_decode_float(OpusCustomDecoder* st, [NativeTypeName("const unsigned char *")] byte* data, int len, float* pcm, int frame_size);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_custom_decode(OpusCustomDecoder* st, [NativeTypeName("const unsigned char *")] byte* data, int len, [NativeTypeName("opus_int16 *")] short* pcm, int frame_size);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_custom_decode24(OpusCustomDecoder* st, [NativeTypeName("const unsigned char *")] byte* data, int len, [NativeTypeName("opus_int32 *")] int* pcm, int frame_size);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("opus_int32")]
        public static extern int opus_projection_ambisonics_encoder_get_size(int channels, int mapping_family);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern OpusProjectionEncoder* opus_projection_ambisonics_encoder_create([NativeTypeName("opus_int32")] int Fs, int channels, int mapping_family, int* streams, int* coupled_streams, int application, int* error);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_projection_ambisonics_encoder_init(OpusProjectionEncoder* st, [NativeTypeName("opus_int32")] int Fs, int channels, int mapping_family, int* streams, int* coupled_streams, int application);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_projection_encode(OpusProjectionEncoder* st, [NativeTypeName("const opus_int16 *")] short* pcm, int frame_size, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int max_data_bytes);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_projection_encode24(OpusProjectionEncoder* st, [NativeTypeName("const opus_int32 *")] int* pcm, int frame_size, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int max_data_bytes);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_projection_encode_float(OpusProjectionEncoder* st, [NativeTypeName("const float *")] float* pcm, int frame_size, [NativeTypeName("unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int max_data_bytes);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void opus_projection_encoder_destroy(OpusProjectionEncoder* st);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("opus_int32")]
        public static extern int opus_projection_decoder_get_size(int channels, int streams, int coupled_streams);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern OpusProjectionDecoder* opus_projection_decoder_create([NativeTypeName("opus_int32")] int Fs, int channels, int streams, int coupled_streams, [NativeTypeName("unsigned char *")] byte* demixing_matrix, [NativeTypeName("opus_int32")] int demixing_matrix_size, int* error);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_projection_decoder_init(OpusProjectionDecoder* st, [NativeTypeName("opus_int32")] int Fs, int channels, int streams, int coupled_streams, [NativeTypeName("unsigned char *")] byte* demixing_matrix, [NativeTypeName("opus_int32")] int demixing_matrix_size);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_projection_decode(OpusProjectionDecoder* st, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, [NativeTypeName("opus_int16 *")] short* pcm, int frame_size, int decode_fec);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_projection_decode24(OpusProjectionDecoder* st, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, [NativeTypeName("opus_int32 *")] int* pcm, int frame_size, int decode_fec);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern int opus_projection_decode_float(OpusProjectionDecoder* st, [NativeTypeName("const unsigned char *")] byte* data, [NativeTypeName("opus_int32")] int len, float* pcm, int frame_size, int decode_fec);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        public static extern void opus_projection_decoder_destroy(OpusProjectionDecoder* st);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern sbyte* opus_strerror(int error);

        [DllImport("opus", CallingConvention = CallingConvention.Cdecl, ExactSpelling = true)]
        [return: NativeTypeName("const char *")]
        public static extern sbyte* opus_get_version_string();
    }
}
