using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        // Ищем файлы рядом с исполняемым файлом
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;

        for (int i = 1; i <= 3; i++)
        {
            string inFile = Path.Combine(baseDir, $"task{i}.txt");
            string outFile = Path.Combine(baseDir, $"ans{i}.txt");

            if (File.Exists(inFile))
            {
                Console.WriteLine($"Решаю {inFile}...");
                Solve(inFile, outFile);
                Console.WriteLine($"Готово: {outFile}");
            }
            else
            {
                Console.WriteLine($"Файл не найден: {inFile}");
            }
        }
    }

    static void Solve(string inFile, string outFile)
    {
        var data = File.ReadAllText(inFile)
            .Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

        int idx = 0;
        int n = int.Parse(data[idx++]);

        int[] C = new int[n * n];
        for (int i = 0; i < n * n; i++) C[i] = int.Parse(data[idx++]);

        int[] F = new int[n * n];
        for (int i = 0; i < n * n; i++) F[i] = int.Parse(data[idx++]);

        int[] D = new int[n * n];
        for (int i = 0; i < n * n; i++) D[i] = int.Parse(data[idx++]);

        var qap = new QAP(n, C, F, D);
        int[] best = qap.Solve(15000); // 15 секунд на файл

        if (best == null)
            best = Enumerable.Range(0, n).ToArray(); // fallback

        File.WriteAllText(outFile, string.Join(" ", best.Select(x => (x + 1).ToString())));
    }
}

class QAP
{
    int n;
    int[] C, F, D;

    public QAP(int n, int[] C, int[] F, int[] D)
    {
        this.n = n;
        this.C = C;
        this.F = F;
        this.D = D;
    }

    public int[] Solve(int totalTimeMs)
    {
        if (n <= 9) return Exact(); // точное решение для малых n

        int[] bestPerm = null;
        long bestCost = long.MaxValue;
        object lockObj = new object();
        int numThreads = Environment.ProcessorCount;
        var tasks = new Task[numThreads];

        for (int t = 0; t < numThreads; t++)
        {
            int seed = Environment.TickCount + t * 1000;
            tasks[t] = Task.Run(() =>
            {
                var rnd = new Random(seed);
                int[] localBestPerm = null;
                long localBestCost = long.MaxValue;
                var sw = Stopwatch.StartNew();

                while (sw.ElapsedMilliseconds < totalTimeMs)
                {
                    int[] a = Enumerable.Range(0, n).ToArray();
                    Shuffle(a, rnd);
                    long cost = Cost(a);
                    int remaining = totalTimeMs - (int)sw.ElapsedMilliseconds;
                    if (remaining <= 0) break;
                    int saTime = Math.Min(2000, remaining);

                    var (perm, costResult) = SimulatedAnnealing(a, cost, saTime, rnd);
                    if (costResult < localBestCost)
                    {
                        localBestCost = costResult;
                        localBestPerm = perm;
                    }
                }

                lock (lockObj)
                {
                    if (localBestCost < bestCost)
                    {
                        bestCost = localBestCost;
                        bestPerm = localBestPerm;
                    }
                }
            });
        }

        Task.WaitAll(tasks);

        if (bestPerm != null && n <= 300)
            bestPerm = LocalSearch(bestPerm);

        return bestPerm;
    }

    int[] Exact()
    {
        int[] perm = Enumerable.Range(0, n).ToArray();
        int[] best = null;
        long bestCost = long.MaxValue;

        do
        {
            long cost = Cost(perm);
            if (cost < bestCost)
            {
                bestCost = cost;
                best = (int[])perm.Clone();
            }
        } while (NextPermutation(perm));

        return best;
    }

    bool NextPermutation(int[] a)
    {
        int i = a.Length - 2;
        while (i >= 0 && a[i] >= a[i + 1]) i--;
        if (i < 0) return false;

        int j = a.Length - 1;
        while (a[j] <= a[i]) j--;
        (a[i], a[j]) = (a[j], a[i]);
        Array.Reverse(a, i + 1, a.Length - i - 1);
        return true;
    }

    void Shuffle(int[] a, Random rnd)
    {
        for (int i = a.Length - 1; i > 0; i--)
        {
            int j = rnd.Next(i + 1);
            (a[i], a[j]) = (a[j], a[i]);
        }
    }

    long Cost(int[] a)
    {
        long total = 0;
        for (int i = 0; i < n; i++)
        {
            total += C[a[i] * n + i];
            for (int j = 0; j < n; j++)
            {
                total += (long)F[a[i] * n + a[j]] * D[i * n + j];
            }
        }
        return total;
    }

    long Delta(int[] a, int r, int s)
    {
        if (r > s) (r, s) = (s, r);
        int x = a[r], y = a[s];
        long delta = 0;

        // линейная часть
        delta += C[y * n + r] + C[x * n + s] - C[x * n + r] - C[y * n + s];

        // квадратичная часть
        for (int k = 0; k < n; k++)
        {
            if (k == r || k == s) continue;
            int ak = a[k];
            delta += ((long)F[y * n + ak] - F[x * n + ak]) * D[r * n + k];
            delta += ((long)F[x * n + ak] - F[y * n + ak]) * D[s * n + k];
            delta += ((long)F[ak * n + y] - F[ak * n + x]) * D[k * n + r];
            delta += ((long)F[ak * n + x] - F[ak * n + y]) * D[k * n + s];
        }

        // пары (r,s)
        delta += ((long)F[y * n + y] - F[x * n + x]) * D[r * n + r];
        delta += ((long)F[x * n + x] - F[y * n + y]) * D[s * n + s];
        delta += ((long)F[y * n + x] - F[x * n + y]) * D[r * n + s];
        delta += ((long)F[x * n + y] - F[y * n + x]) * D[s * n + r];

        return delta;
    }

    void ApplySwap(int[] a, int r, int s)
    {
        (a[r], a[s]) = (a[s], a[r]);
    }

    (int[], long) SimulatedAnnealing(int[] initial, long initialCost, int timeMs, Random rnd)
    {
        int[] a = (int[])initial.Clone();
        long currentCost = initialCost;
        int[] best = (int[])a.Clone();
        long bestCost = currentCost;
        var sw = Stopwatch.StartNew();

        // адаптивная начальная температура
        double T = 0;
        int samples = Math.Min(100, n * n);
        int counted = 0;
        for (int i = 0; i < samples; i++)
        {
            int r = rnd.Next(n), s = rnd.Next(n);
            if (r == s) continue;
            long d = Delta(a, r, s);
            T += Math.Abs(d);
            counted++;
        }
        T = counted > 0 ? Math.Max(1.0, T / counted * 2) : 1.0;

        double cooling = 0.9995;
        int iterPerT = Math.Max(100, n * 10);

        while (sw.ElapsedMilliseconds < timeMs)
        {
            for (int it = 0; it < iterPerT; it++)
            {
                int r = rnd.Next(n);
                int s = rnd.Next(n);
                if (r == s) continue;

                long delta = Delta(a, r, s);
                if (delta <= 0 || rnd.NextDouble() < Math.Exp(-delta / T))
                {
                    ApplySwap(a, r, s);
                    currentCost += delta;
                    if (currentCost < bestCost)
                    {
                        bestCost = currentCost;
                        best = (int[])a.Clone();
                    }
                }
            }

            T *= cooling;
            if (T < 1e-6) break;
        }

        return (best, bestCost);
    }

    int[] LocalSearch(int[] perm)
    {
        int[] a = (int[])perm.Clone();
        bool improved = true;

        while (improved)
        {
            improved = false;
            long bestDelta = 0;
            int bestR = -1, bestS = -1;

            for (int r = 0; r < n; r++)
            {
                for (int s = r + 1; s < n; s++)
                {
                    long delta = Delta(a, r, s);
                    if (delta < bestDelta)
                    {
                        bestDelta = delta;
                        bestR = r;
                        bestS = s;
                    }
                }
            }

            if (bestR != -1)
            {
                ApplySwap(a, bestR, bestS);
                improved = true;
            }
        }

        return a;
    }
}