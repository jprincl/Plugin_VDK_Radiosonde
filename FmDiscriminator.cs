using SDRSharp.Radio;
using System;

namespace SDRSharp.Radiosonde
{
    // Front end shared by every sonde model: channel filter on the IQ, FM discriminator (phase step between samples)
    // and a low-pass filter on its output. Output unit: Hz relative to the tuned frequency. Worker thread only.
    public unsafe sealed class FmDiscriminator : IDisposable
    {
        public const double ChannelBandwidth = 14000.0; // Hz, two-sided: the RS41's +/-2.4 kHz GFSK plus its frequency drift
        public const double PostFilterCutoff = 3600.0; // Hz: 0.75 x the 4800 Bd bit rate, keeps the bit transitions

        private const int ChannelFilterOrder = 63;
        private const int PostFilterOrder = 47;

        private ComplexFilter _channelFilter;
        private ComplexFilter _postFilter;
        private float _scale;
        private Complex _previous;

        // sampleRate: S/s of the IQ given to Process.
        public void Configure(double sampleRate)
        {
            DisposeFilters();

            var channelKernel = FilterBuilder.MakeComplexKernel(sampleRate, ChannelFilterOrder, ChannelBandwidth, 0.0, WindowType.BlackmanHarris4);
            _channelFilter = new ComplexFilter(channelKernel);
            var postKernel = FilterBuilder.MakeLowPassKernel(sampleRate, PostFilterOrder, PostFilterCutoff, WindowType.BlackmanHarris4);
            _postFilter = new ComplexFilter(postKernel);
            _scale = (float)(sampleRate / (2.0 * Math.PI));
            _previous = new Complex(0.0f, 0.0f);
        }

        // iq: filtered in place; frequency: length floats, Hz.
        public void Process(Complex* iq, float* frequency, int length)
        {
            _channelFilter.Process(iq, length);

            var previous = _previous;
            var scale = _scale;
            for (var i = 0; i < length; i++)
            {
                var sample = iq[i];
                frequency[i] = (sample * ~previous).Argument() * scale;
                previous = sample;
            }
            _previous = previous;

            _postFilter.Process(frequency, length);
        }

        private void DisposeFilters()
        {
            if (_channelFilter != null)
            {
                _channelFilter.Dispose();
                _channelFilter = null;
            }
            if (_postFilter != null)
            {
                _postFilter.Dispose();
                _postFilter = null;
            }
        }

        public void Dispose()
        {
            DisposeFilters();
        }
    }
}
