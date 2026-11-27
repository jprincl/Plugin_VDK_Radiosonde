namespace SDRSharp.Radiosonde
{
    // Reed-Solomon decoder over GF(256), n = 255 symbols, firstRoot = first consecutive root exponent of the
    // generator, root spacing 1. Codeword layout: symbol i is the coefficient of x^i (data first, parity last, as the
    // RS41 frame is read; sondedump decode/ecc/rs.c). Berlekamp-Massey, Chien search by trial of every field element,
    // Forney. No allocation after construction.
    public sealed class ReedSolomon
    {
        public const int N = 255;

        private readonly int _k;
        private readonly int _parity;
        private readonly int _maxErrors;
        private readonly int _firstRoot;
        private readonly byte[] _exp = new byte[2 * N];
        private readonly byte[] _log = new byte[N + 1];
        private readonly byte[] _syndromes;
        private readonly byte[] _lambda;
        private readonly byte[] _previousLambda;
        private readonly byte[] _temp;
        private readonly byte[] _omega;
        private readonly byte[] _lambdaPrime;
        private readonly byte[] _errorRoots;
        private readonly byte[] _errorPositions;

        // k: data symbols; polynomial: field generator (0x11D for the RS41).
        public ReedSolomon(int k, int polynomial, int firstRoot)
        {
            _k = k;
            _parity = N - k;
            _maxErrors = _parity / 2;
            _firstRoot = firstRoot;

            var value = 1;
            for (var i = 0; i < N; i++)
            {
                _exp[i] = (byte)value;
                _exp[i + N] = (byte)value;
                _log[value] = (byte)i;
                value <<= 1;
                if (value > N)
                {
                    value ^= polynomial;
                }
            }

            _syndromes = new byte[_parity];
            _lambda = new byte[_maxErrors + 1];
            _previousLambda = new byte[_maxErrors + 1];
            _temp = new byte[_maxErrors + 1];
            _omega = new byte[_parity];
            _lambdaPrime = new byte[_maxErrors + 1];
            _errorRoots = new byte[_maxErrors];
            _errorPositions = new byte[_maxErrors];
        }

        public int K => _k;

        // Corrects block[0 .. N - 1] in place. Symbols dataLength .. K - 1 are the zero padding of a shortened code:
        // an error located there means the block is uncorrectable. Returns the symbols corrected, or -1.
        public int Decode(byte[] block, int dataLength)
        {
            var hasErrors = 0;
            for (var i = 0; i < _parity; i++)
            {
                _syndromes[i] = Evaluate(block, N, _exp[(i + _firstRoot) % N]);
                hasErrors |= _syndromes[i];
            }
            if (hasErrors == 0)
            {
                return 0;
            }

            // Berlekamp-Massey
            for (var i = 0; i <= _maxErrors; i++)
            {
                _lambda[i] = 0;
                _previousLambda[i] = 0;
            }
            _lambda[0] = 1;
            _previousLambda[0] = 1;
            var degree = 0;
            var previousDelta = 1;
            var shift = 1;

            for (var n = 0; n < _parity; n++)
            {
                var delta = (int)_syndromes[n];
                for (var i = 1; i <= degree && i <= _maxErrors; i++)
                {
                    delta ^= Multiply(_syndromes[n - i], _lambda[i]);
                }

                if (delta == 0)
                {
                    shift++;
                }
                else
                {
                    var factor = Divide(delta, previousDelta);
                    if (2 * degree <= n)
                    {
                        for (var i = 0; i <= _maxErrors; i++)
                        {
                            _temp[i] = _lambda[i];
                        }
                        for (var i = shift; i <= _maxErrors; i++)
                        {
                            _lambda[i] ^= (byte)Multiply(factor, _previousLambda[i - shift]);
                        }
                        for (var i = 0; i <= _maxErrors; i++)
                        {
                            _previousLambda[i] = _temp[i];
                        }
                        previousDelta = delta;
                        degree = n + 1 - degree;
                        shift = 1;
                    }
                    else
                    {
                        for (var i = shift; i <= _maxErrors; i++)
                        {
                            _lambda[i] ^= (byte)Multiply(factor, _previousLambda[i - shift]);
                        }
                        shift++;
                    }
                }
            }

            if (degree > _maxErrors)
            {
                return -1;
            }

            // Roots of the error locator: lambda(r) = 0 with r = 1 / X, X = alpha^position
            var errorCount = 0;
            for (var r = 1; r <= N && errorCount < degree; r++)
            {
                if (Evaluate(_lambda, _maxErrors + 1, (byte)r) == 0)
                {
                    _errorRoots[errorCount] = (byte)r;
                    _errorPositions[errorCount] = _log[Divide(1, r)];
                    errorCount++;
                }
            }
            if (errorCount != degree)
            {
                return -1;
            }
            for (var i = 0; i < errorCount; i++)
            {
                var position = _errorPositions[i];
                if (position >= dataLength && position < _k)
                {
                    return -1;
                }
            }

            // omega = syndromes x lambda mod x^parity; lambdaPrime = formal derivative of lambda
            for (var i = 0; i < _parity; i++)
            {
                _omega[i] = 0;
            }
            for (var j = 0; j <= _maxErrors; j++)
            {
                for (var i = 0; i + j < _parity; i++)
                {
                    _omega[i + j] ^= (byte)Multiply(_syndromes[i], _lambda[j]);
                }
            }
            for (var i = 1; i <= _maxErrors; i++)
            {
                _lambdaPrime[i - 1] = (i & 1) != 0 ? _lambda[i] : (byte)0;
            }
            _lambdaPrime[_maxErrors] = 0;

            // Forney: e = r^(firstRoot - 1) x omega(r) / lambdaPrime(r)
            for (var i = 0; i < errorCount; i++)
            {
                var r = _errorRoots[i];
                var numerator = Evaluate(_omega, _parity, r);
                var denominator = Evaluate(_lambdaPrime, _maxErrors, r);
                if (denominator == 0)
                {
                    return -1;
                }
                var scale = Power(r, (_firstRoot - 1 + N) % N);
                block[_errorPositions[i]] ^= (byte)Divide(Multiply(numerator, scale), denominator);
            }

            return errorCount;
        }

        // sum of poly[i] x^i, i = 0 .. length - 1
        private byte Evaluate(byte[] poly, int length, byte x)
        {
            var result = 0;
            for (var i = length - 1; i >= 0; i--)
            {
                result = Multiply(result, x) ^ poly[i];
            }
            return (byte)result;
        }

        private int Multiply(int a, int b)
        {
            if (a == 0 || b == 0)
            {
                return 0;
            }
            return _exp[_log[a] + _log[b]];
        }

        private int Divide(int a, int b)
        {
            if (a == 0 || b == 0)
            {
                return 0;
            }
            return _exp[_log[a] + N - _log[b]];
        }

        private int Power(int a, int exponent)
        {
            if (a == 0)
            {
                return 0;
            }
            return _exp[(_log[a] * exponent) % N];
        }
    }
}
