using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    const int TrialLimit = 10_000_000;
    const int MaxDivisors = 10_000;
    const int PollardRhoIter = 1_000_000;

    static int[] _primes;   // общий массив простых

    static void Main()
    {
        Console.WriteLine("Генерация решета...");
        _primes = Sieve(TrialLimit).ToArray();
        Console.WriteLine($"Простых до {TrialLimit}: {_primes.Length}");



            string inPath  = $"input/task3.txt";
            string outPath = $"output/ans3.txt";
            if (!File.Exists(inPath)) continue;

            string raw = File.ReadAllText(inPath).Trim();
            BigInteger n = BigInteger.Parse(raw);

            Console.WriteLine($"\n=== task{i}.txt === ({raw.Length} цифр)");

            var sw = System.Diagnostics.Stopwatch.StartNew();
            var factors = Factorize(n);
            var divisors = BuildDivisors(factors);
            divisors.Sort();
            if (divisors.Count > MaxDivisors)
                divisors = divisors.Take(MaxDivisors).ToList();
            sw.Stop();

            Console.WriteLine($"Делителей: {divisors.Count}, время: {sw.Elapsed}");

            Directory.CreateDirectory("output");
            using var w = new StreamWriter(outPath);
            w.WriteLine(divisors.Count);
            foreach (var d in divisors) w.WriteLine(d);
            Console.WriteLine($"→ {outPath}");
    }

    // ============================================================
    //  ФАКТОРИЗАЦИЯ с параллельным trial division
    // ============================================================

    static Dictionary<BigInteger, int> Factorize(BigInteger n)
    {
        var result = new Dictionary<BigInteger, int>();
        if (n <= 1) return result;

        // --- 1. Параллельный trial division ---
        n = ParallelTrialDivision(n, result);

        // --- 2. Остаток ---
        if (n > 1)
        {
            if (IsPrime(n))
            {
                AddFactor(result, n);
            }
            else
            {
                foreach (var f in FactorBig(n))
                    AddFactor(result, f);
            }
        }
        return result;
    }

    /// <summary>
    /// Делит n на простые из _primes параллельно.
    /// Каждый поток берёт свой кусок массива и ищет делитель.
    /// Как только найден делитель — остальные останавливаются,
    /// найденный делитель вычищается полностью (пока делится),
    /// и процесс повторяется с новым n.
    /// </summary>
    static BigInteger ParallelTrialDivision(BigInteger n, Dictionary<BigInteger, int> result)
    {
        int threads = Environment.ProcessorCount;
        Console.WriteLine($"Потоков: {threads}");

        while (true)
        {
            BigInteger foundDivisor = 0;
            int foundPrime = 0;

            // ищем любой простой делитель n параллельно
            using var cts = new CancellationTokenSource();
            var token = cts.Token;
            object locker = new object();

            int chunk = (_primes.Length + threads - 1) / threads;

            Parallel.For(0, threads, new ParallelOptions
            {
                MaxDegreeOfParallelism = threads
            }, t =>
            {
                if (token.IsCancellationRequested) return;

                int start = t * chunk;
                int end = Math.Min(start + chunk, _primes.Length);

                for (int i = start; i < end; i++)
                {
                    if (token.IsCancellationRequested) return;

                    int p = _primes[i];
                    if (n % p == 0)
                    {
                        lock (locker)
                        {
                            if (foundDivisor == 0)
                            {
                                foundDivisor = p;
                                foundPrime = p;
                                cts.Cancel();
                            }
                        }
                        return;
                    }
                }
            });

            if (foundDivisor == 0) break; // больше нет маленьких делителей

            // вычищаем найденный простой полностью
            var bp = new BigInteger(foundPrime);
            while (n % bp == 0)
            {
                AddFactor(result, bp);
                n /= bp;
            }

            if (n == 1) break;
            if (IsPrime(n)) { AddFactor(result, n); return 1; }
        }

        return n;
    }

    static void AddFactor(Dictionary<BigInteger, int> d, BigInteger p)
        => d[p] = d.TryGetValue(p, out var c) ? c + 1 : 1;

    // ============================================================
    //  РЕШЕТО
    // ============================================================

    static List<int> Sieve(int limit)
    {
        var isComp = new bool[limit + 1];
        var primes = new List<int>();
        for (int i = 2; i <= limit; i++)
        {
            if (!isComp[i])
            {
                primes.Add(i);
                if ((long)i * i <= limit)
                    for (long j = (long)i * i; j <= limit; j += i)
                        isComp[j] = true;
            }
        }
        return primes;
    }

    // ============================================================
    //  MILLER-RABIN
    // ============================================================

    static readonly Random Rng = new Random(12345);

    static bool IsPrime(BigInteger n)
    {
        if (n < 2) return false;
        if (n < 4) return true;
        if (n % 2 == 0) return false;

        int[] small = { 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37 };
        foreach (var p in small)
        {
            if (n == p) return true;
            if (n % p == 0) return false;
        }

        BigInteger d = n - 1;
        int s = 0;
        while (d % 2 == 0) { d /= 2; s++; }

        for (int i = 0; i < 20; i++)
        {
            BigInteger a = RandomRange(2, n - 2);
            BigInteger x = BigInteger.ModPow(a, d, n);
            if (x == 1 || x == n - 1) continue;
            bool ok = false;
            for (int r = 1; r < s; r++)
            {
                x = BigInteger.ModPow(x, 2, n);
                if (x == n - 1) { ok = true; break; }
            }
            if (!ok) return false;
        }
        return true;
    }

    static BigInteger RandomRange(BigInteger min, BigInteger max)
    {
        var range = max - min;
        int bytes = range.ToByteArray().Length;
        BigInteger r;
        do
        {
            var buf = new byte[bytes + 1];
            Rng.NextBytes(buf);
            r = new BigInteger(buf);
        } while (r < 0 || r > range);
        return min + r;
    }

    // ============================================================
    //  POLLARD / FERMAT (без изменений)
    // ============================================================

    static List<BigInteger> FactorBig(BigInteger n)
    {
        var result = new List<BigInteger>();
        if (n == 1) return result;
        if (IsPrime(n)) { result.Add(n); return result; }

        BigInteger d = PollardRho(n);
        if (d == n) d = PollardPm1(n);
        if (d == n) d = FermatFactor(n);

        if (d == n) { result.Add(n); return result; }

        result.AddRange(FactorBig(d));
        result.AddRange(FactorBig(n / d));
        return result;
    }

    static BigInteger PollardRho(BigInteger n)
    {
        if (n % 2 == 0) return 2;
        if (n % 3 == 0) return 3;
        for (int attempt = 0; attempt < 10; attempt++)
        {
            BigInteger c = RandomRange(1, n - 1);
            BigInteger x = RandomRange(0, n - 1);
            BigInteger y = x, d = 1, q = 1;
            int step = 0, goal = 1;
            BigInteger savedX = x;
            while (d == 1 && step < PollardRhoIter)
            {
                x = F(x, c, n);
                d = BigInteger.GreatestCommonDivisor(q * BigInteger.Abs(x - y), n);
                step++;
                if (step == goal) { y = x; goal *= 2; savedX = x; q = 1; }
                else q = q * BigInteger.Abs(x - y) % n;
            }
            if (d > 1 && d < n) return d;

            x = y = savedX; d = 1;
            for (int i = 0; i < PollardRhoIter && d == 1; i++)
            {
                x = F(x, c, n);
                y = F(F(y, c, n), c, n);
                d = BigInteger.GreatestCommonDivisor(BigInteger.Abs(x - y), n);
            }
            if (d > 1 && d < n) return d;
        }
        return n;
    }

    static BigInteger F(BigInteger x, BigInteger c, BigInteger n) => (x * x + c) % n;

    static BigInteger PollardPm1(BigInteger n)
    {
        BigInteger a = 2;
        for (int j = 2; j < 100_000; j++)
        {
            a = BigInteger.ModPow(a, j, n);
            var d = BigInteger.GreatestCommonDivisor(a - 1, n);
            if (d > 1 && d < n) return d;
            if (d == n) break;
        }
        return n;
    }

    static BigInteger FermatFactor(BigInteger n)
    {
        if (n % 2 == 0) return 2;
        BigInteger a = SqrtCeil(n);
        BigInteger b2 = a * a - n;
        for (int i = 0; i < 1_000_000; i++)
        {
            if (IsSquare(b2, out var b))
            {
                var d = a - b;
                if (d > 1 && d < n) return d;
            }
            a++; b2 = a * a - n;
        }
        return n;
    }

    static BigInteger SqrtCeil(BigInteger n)
    {
        if (n < 0) throw new ArgumentException();
        if (n == 0) return 0;
        var x = new BigInteger(Math.Sqrt((double)n));
        if (x < 0) x = 0;
        while (x * x < n) x++;
        while (x * x > n) x--;
        return x * x == n ? x : x + 1;
    }

    static bool IsSquare(BigInteger n, out BigInteger root)
    {
        if (n < 0) { root = 0; return false; }
        var r = SqrtCeil(n);
        if (r * r == n) { root = r; return true; }
        root = 0; return false;
    }

    // ============================================================
    //  ДЕЛИТЕЛИ
    // ============================================================

    static List<BigInteger> BuildDivisors(Dictionary<BigInteger, int> factors)
    {
        var divisors = new List<BigInteger> { 1 };
        foreach (var kv in factors)
        {
            var p = kv.Key; int a = kv.Value;
            var powers = new List<BigInteger>();
            BigInteger cur = 1;
            for (int e = 0; e <= a; e++) { powers.Add(cur); cur *= p; }

            var next = new List<BigInteger>(divisors.Count * powers.Count);
            foreach (var d in divisors)
                foreach (var pw in powers)
                    next.Add(d * pw);

            if (next.Count > MaxDivisors * 4)
            {
                next.Sort();
                next = next.Take(MaxDivisors * 4).ToList();
            }
            divisors = next;
        }
        return divisors;
    }
}