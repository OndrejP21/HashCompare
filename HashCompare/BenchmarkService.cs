using System.Diagnostics;
using System.Security.Cryptography;

namespace HashCompare;

public sealed class BenchmarkService(HashService hashService)
{
    public IReadOnlyList<BenchmarkResult> MeasureAll(
        IEnumerable<int> inputLengths,
        TimeSpan duration,
        Action<BenchmarkProgress>? progress = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(duration, TimeSpan.Zero);
        var lengths = inputLengths.ToArray();
        if (lengths.Any(length => length < 0))
        {
            throw new ArgumentOutOfRangeException(nameof(inputLengths), "Délka vstupu nesmí být záporná.");
        }

        var algorithms = Enum.GetValues<HashAlgorithmType>();
        List<BenchmarkResult> results = new List<BenchmarkResult>();
        int total = algorithms.Length * lengths.Length;

        foreach (var algorithm in algorithms)
        {
            foreach (var length in lengths)
            {
                // Stejná náhodná data se používají během celé jedné zkoušky.
                var input = RandomNumberGenerator.GetBytes(length);
                var count = Measure(algorithm, input, duration);
                results.Add(new BenchmarkResult(algorithm, length, count));
                progress?.Invoke(new BenchmarkProgress(algorithm, length, results.Count, total));
            }
        }

        return results;
    }

    public ulong Measure(HashAlgorithmType algorithm, ReadOnlySpan<byte> input, TimeSpan duration)
    {
        Span<byte> result = stackalloc byte[64]; // SHA-512 má z vybraných funkcí nejdelší výstup.
        var stopAt = Stopwatch.GetTimestamp() + (long)(duration.TotalSeconds * Stopwatch.Frequency);
        ulong count = 0;

        do
        {
            hashService.ComputeInto(algorithm, input, result);
            count++;
        } while (Stopwatch.GetTimestamp() < stopAt);

        return count;
    }
}

public sealed record BenchmarkResult(HashAlgorithmType Algorithm, int InputLength, ulong HashCount);

public sealed record BenchmarkProgress(HashAlgorithmType Algorithm, int InputLength, int Completed, int Total);
