namespace SDRSharp.Radiosonde
{
    // A decoder of one sonde model. It receives the FM discriminator output (Hz, at the rate given to Configure) and
    // reports through the ISondeFrameSink given at construction: FrameAttempted after every frame it tried to
    // decode, FrameDecoded (before it) for every frame whose status block passed its CRC. Worker thread only.
    public unsafe interface ISondeDecoder
    {
        string Model { get; }

        // Sets the input rate (S/s) and drops the sync; called before the first Process and after every gap.
        void Configure(double sampleRate);

        // Drops the sync and the frame being read (a gap in the input); keeps what it learned about the sonde.
        void Restart();

        // Forgets the sonde: calibration, last values, counts.
        void Clear();

        // frequency: Hz relative to the tuned frequency, length samples.
        void Process(float* frequency, int length);
    }

    public interface ISondeFrameSink
    {
        void FrameDecoded(SondeFrame frame);

        void FrameAttempted(DecoderStatus status);
    }
}
