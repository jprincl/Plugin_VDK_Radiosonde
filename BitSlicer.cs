using SDRSharp.Radio;
using System;

namespace SDRSharp.Radiosonde
{
    // Binary FSK slicer with clock recovery, for the FM discriminator output (Hz). The decision threshold is the
    // midpoint of the signal's upper and lower envelopes (fast attack, slow release), which removes the frequency
    // offset of the transmitter. The bit clock is a phase counter in samples that is pulled toward every zero crossing
    // of the offset-free signal; each bit is sampled at mid-symbol by linear interpolation. Worker thread only.
    public unsafe sealed class BitSlicer
    {
        private const double EnvelopeRelease = 1.0; // s, time constant of the envelope decay toward the signal
        private const double ClockGain = 0.15; // fraction of the measured crossing error corrected per crossing

        private double _samplesPerSymbol;
        private double _halfSymbol;
        private double _release;
        private double _upper;
        private double _lower;
        private double _phase;
        private double _previous;
        private bool _sampled;

        // Hz: the threshold, i.e. the signal centre relative to the tuned frequency.
        public double Offset => 0.5 * (_upper + _lower);

        public void Configure(double sampleRate, double symbolRate)
        {
            _samplesPerSymbol = sampleRate / symbolRate;
            _halfSymbol = 0.5 * _samplesPerSymbol;
            _release = Utils.GetAlphaFactor(sampleRate, EnvelopeRelease);
            Reset();
        }

        public void Reset()
        {
            _upper = 0.0;
            _lower = 0.0;
            _phase = 0.0;
            _previous = 0.0;
            _sampled = false;
        }

        // input: Hz; bits: 0 / 1, at least length bytes (a symbol spans more than 2 samples, and the clock moves by
        // less than 2 samples per input sample, so at most one bit is taken per sample). Returns the bits written.
        public int Process(float* input, int length, byte* bits)
        {
            var samplesPerSymbol = _samplesPerSymbol;
            var halfSymbol = _halfSymbol;
            var release = _release;
            var upper = _upper;
            var lower = _lower;
            var phase = _phase;
            var previous = _previous;
            var sampled = _sampled;
            var count = 0;

            for (var i = 0; i < length; i++)
            {
                double x = input[i];
                if (x > upper)
                {
                    upper = x;
                }
                else
                {
                    upper += release * (x - upper);
                }
                if (x < lower)
                {
                    lower = x;
                }
                else
                {
                    lower += release * (x - lower);
                }
                var v = x - 0.5 * (upper + lower);

                var lastPhase = phase;
                phase += 1.0;

                if ((v >= 0.0) != (previous >= 0.0))
                {
                    // Crossing at fraction t of the step from the previous sample; ideal at phase 0 (a symbol edge).
                    var t = previous / (previous - v);
                    var error = lastPhase + t;
                    if (error >= halfSymbol)
                    {
                        error -= samplesPerSymbol;
                    }
                    phase -= ClockGain * error;
                }

                if (!sampled && phase >= halfSymbol)
                {
                    // Interpolate the value at phase = halfSymbol between the previous sample and this one.
                    var fraction = 1.0 - (phase - halfSymbol);
                    if (fraction < 0.0)
                    {
                        fraction = 0.0;
                    }
                    var value = previous + (v - previous) * fraction;
                    bits[count] = value >= 0.0 ? (byte)1 : (byte)0;
                    count++;
                    sampled = true;
                }

                if (phase >= samplesPerSymbol)
                {
                    phase -= samplesPerSymbol;
                    sampled = false;
                }
                else if (phase < 0.0)
                {
                    phase = 0.0;
                }

                previous = v;
            }

            _upper = upper;
            _lower = lower;
            _phase = phase;
            _previous = previous;
            _sampled = sampled;
            return count;
        }
    }
}
