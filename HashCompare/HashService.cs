using System.Security.Cryptography;

namespace HashCompare;

/// <summary>Hashovací služba pro vstupy libovolné délky.</summary>
public sealed class HashService
{
    public byte[] Compute(HashAlgorithmType algorithm, ReadOnlySpan<byte> input)
    {
        var result = new byte[GetHashSize(algorithm)];
        ComputeInto(algorithm, input, result);
        return result;
    }

    /// <summary>Vypočítá hash přímo do dodaného bufferu, bez alokace výsledku.</summary>
    public void ComputeInto(HashAlgorithmType algorithm, ReadOnlySpan<byte> input, Span<byte> destination)
    {
        var requiredLength = GetHashSize(algorithm);
        if (destination.Length < requiredLength)
        {
            throw new ArgumentException($"Cílový buffer musí mít alespoň {requiredLength} B.", nameof(destination));
        }

        switch (algorithm)
        {
            case HashAlgorithmType.MD5:
                MD5.HashData(input, destination);
                break;
            case HashAlgorithmType.SHA1:
                SHA1.HashData(input, destination);
                break;
            case HashAlgorithmType.SHA256:
                SHA256.HashData(input, destination);
                break;
            case HashAlgorithmType.SHA3_256:
                SHA3_256.HashData(input, destination);
                break;
            case HashAlgorithmType.SHA512:
                SHA512.HashData(input, destination);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Nepodporovaná hashovací funkce.");
        }
    }

    public int GetHashSize(HashAlgorithmType algorithm) => algorithm switch
    {
        HashAlgorithmType.MD5 => 16,
        HashAlgorithmType.SHA1 => 20,
        HashAlgorithmType.SHA256 => 32,
        HashAlgorithmType.SHA3_256 => 48,
        HashAlgorithmType.SHA512 => 64,
        _ => throw new ArgumentOutOfRangeException(nameof(algorithm), algorithm, "Nepodporovaná hashovací funkce.")
    };
}

public enum HashAlgorithmType
{
    MD5 = 1,
    SHA1 = 2,
    SHA256 = 3,
    SHA3_256 = 4,
    SHA512 = 5
}
