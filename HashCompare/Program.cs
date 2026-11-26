using System.Text;

namespace HashCompare;

internal static class Program
{
    private const int MeasurementSeconds = 20;
    private static readonly int[] BenchmarkInputLengths = [10, 20, 50, 100];

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var hashService = new HashService();
        var benchmarkService = new BenchmarkService(hashService);

        while (true)
        {
            PrintHeader();
            Console.WriteLine("1 - Spočítat jeden hash");
            Console.WriteLine($"2 - Změřit rychlost (všechny funkce, {MeasurementSeconds} s)");
            Console.WriteLine("0 - Konec");
            Console.Write("Volba: ");

            switch (Console.ReadLine())
            {
                case "1":
                    CalculateOneHash(hashService);
                    break;
                case "2":
                    RunBenchmark(benchmarkService);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Neplatná volba.");
                    WaitForKey();
                    break;
            }
        }
    }

    private static void CalculateOneHash(HashService hashService)
    {
        PrintHeader();
        var algorithm = SelectAlgorithm();
        if (algorithm is null)
        {
            return;
        }

        Console.Write("Vstupní text (bude převeden do UTF-8): ");
        var input = Console.ReadLine() ?? string.Empty;
        var inputBytes = Encoding.UTF8.GetBytes(input);
        var hash = hashService.Compute(algorithm.Value, inputBytes);

        Console.WriteLine();
        Console.WriteLine($"Algoritmus: {algorithm}");
        Console.WriteLine($"Délka vstupu: {inputBytes.Length} B");
        Console.WriteLine($"Hash: {Convert.ToHexString(hash)}");
        WaitForKey();
    }

    private static void RunBenchmark(BenchmarkService benchmarkService)
    {
        PrintHeader();
        Console.WriteLine($"Měření: {Enum.GetValues<HashAlgorithmType>().Length} funkcí × {BenchmarkInputLengths.Length} délky × {MeasurementSeconds} sekund.");
        Console.WriteLine("Probíhá měření...");
        Console.WriteLine();

        var results = benchmarkService.MeasureAll(BenchmarkInputLengths, TimeSpan.FromSeconds(MeasurementSeconds),
            progress => Console.WriteLine($"Hotovo: {progress.Algorithm}, vstup {progress.InputLength} B ({progress.Completed}/{progress.Total})"));

        PrintResultsTable(results);
        WaitForKey();
    }

    private static HashAlgorithmType? SelectAlgorithm()
    {
        Console.WriteLine("Dostupné hashovací funkce:");
        foreach (var algorithm in Enum.GetValues<HashAlgorithmType>())
        {
            Console.WriteLine($"{(int)algorithm} - {algorithm}");
        }

        Console.Write("Volba: ");
        return int.TryParse(Console.ReadLine(), out var selected)
               && Enum.IsDefined((HashAlgorithmType)selected)
            ? (HashAlgorithmType)selected
            : null;
    }

    private static void PrintResultsTable(IReadOnlyList<BenchmarkResult> results)
    {
        Console.WriteLine();
        Console.WriteLine($"Počet vypočítaných hashů za {MeasurementSeconds} sekund:");
        Console.WriteLine();
        Console.WriteLine($"{"Funkce",-10} {"10 B",14} {"20 B",14} {"50 B",14} {"100 B",14}");
        Console.WriteLine(new string('-', 70));

        foreach (var algorithm in Enum.GetValues<HashAlgorithmType>())
        {
            var values = BenchmarkInputLengths
                .Select(length => results.Single(x => x.Algorithm == algorithm && x.InputLength == length).HashCount)
                .ToArray();

            Console.WriteLine($"{algorithm,-10} {values[0],14:N0} {values[1],14:N0} {values[2],14:N0} {values[3],14:N0}");
        }
    }

    private static void PrintHeader()
    {
        Console.Clear();
        Console.WriteLine("==============================================");
        Console.WriteLine(" Porovnání rychlosti hashovacích funkcí");
        Console.WriteLine("==============================================");
        Console.WriteLine();
    }

    private static void WaitForKey()
    {
        Console.WriteLine();
        Console.Write("Stiskněte libovolnou klávesu pro pokračování...");
        Console.ReadKey(true);
    }
}
