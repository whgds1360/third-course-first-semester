internal static class Program
{
    private const int ExtraRestarts = 0;

    private static void Main()
    {
        SolveFile("task1.txt", "ans1.txt");
        SolveFile("task2.txt", "ans2.txt");
        SolveFile("task3.txt", "ans3.txt");
    }

    private static void SolveFile(string input, string output)
    {
        Graph g = Graph.Load(input);
        int[] best = Solve(g);
        int colors = CountColors(best);

        using var writer = new StreamWriter(output, false);
        writer.WriteLine(colors);
        for (int i = 0; i < best.Length; i++)
        {
            if (i != 0) writer.Write(' ');
            writer.Write(best[i] + 1);
        }
        writer.WriteLine();
    }

    private static int[] Solve(Graph g)
    {
        int[] best = Dsatur(g, null);
        ReduceColors(g, best);

        if (ExtraRestarts == 0)
            return best;

        var random = new Random(123456789);
        for (int i = 0; i < ExtraRestarts; i++)
        {
            int[] candidate = Dsatur(g, random);
            ReduceColors(g, candidate);

            if (CountColors(candidate) < CountColors(best))
                best = candidate;
        }

        return best;
    }

    private static int[] Dsatur(Graph g, Random? random)
    {
        int n = g.N;
        var color = new int[n];
        Array.Fill(color, -1);

        var saturation = new int[n];
        var forbidden = new HashSet<int>[n];
        var heap = new VertexHeap(n, saturation, g.Degree, random);

        for (int v = 0; v < n; v++)
            heap.Push(v);

        var marks = new int[n + 1];
        int stamp = 0;

        for (int step = 0; step < n; step++)
        {
            int v = heap.Pop();
            int c = SmallestAvailableColor(g, v, color, marks, ref stamp, n);
            color[v] = c;

            for (int i = g.Offset[v]; i < g.Offset[v + 1]; i++)
            {
                int u = g.Adj[i];
                if (color[u] != -1)
                    continue;

                HashSet<int>? set = forbidden[u];
                if (set == null)
                {
                    set = new HashSet<int>(4);
                    forbidden[u] = set;
                }

                if (set.Add(c))
                {
                    saturation[u]++;
                    heap.IncreaseKey(u);
                }
            }
        }

        return color;
    }

    private static int SmallestAvailableColor(
        Graph g,
        int v,
        int[] color,
        int[] marks,
        ref int stamp,
        int n)
    {
        ++stamp;
        if (stamp == int.MaxValue)
        {
            Array.Clear(marks, 0, marks.Length);
            stamp = 1;
        }

        for (int i = g.Offset[v]; i < g.Offset[v + 1]; i++)
        {
            int c = color[g.Adj[i]];
            if (c >= 0)
                marks[c] = stamp;
        }

        int c0 = 0;
        while (c0 < n && marks[c0] == stamp)
            ++c0;

        return c0;
    }

    private static void ReduceColors(Graph g, int[] color)
    {
        int colorCount = CountColors(color);
        if (colorCount <= 1)
            return;

        var vertices = new List<int>();

        while (colorCount > 1)
        {
            int target = colorCount - 1;
            vertices.Clear();

            for (int v = 0; v < g.N; v++)
            {
                if (color[v] == target)
                    vertices.Add(v);
            }

            vertices.Sort((a, b) =>
            {
                int cmp = g.Degree[b].CompareTo(g.Degree[a]);
                return cmp != 0 ? cmp : a.CompareTo(b);
            });

            foreach (int v in vertices)
                color[v] = -1;

            bool success = true;
            var marks = new int[g.N + 1];
            int stamp = 0;

            foreach (int v in vertices)
            {
                int c = SmallestAvailableColorBelow(
                    g, v, color, marks, ref stamp, target);

                if (c < 0)
                {
                    success = false;
                    break;
                }

                color[v] = c;
            }

            if (!success)
            {
                foreach (int v in vertices)
                    color[v] = target;
                break;
            }

            --colorCount;
        }
    }

    private static int SmallestAvailableColorBelow(
        Graph g,
        int v,
        int[] color,
        int[] marks,
        ref int stamp,
        int limit)
    {
        ++stamp;
        if (stamp == int.MaxValue)
        {
            Array.Clear(marks, 0, marks.Length);
            stamp = 1;
        }

        for (int i = g.Offset[v]; i < g.Offset[v + 1]; i++)
        {
            int c = color[g.Adj[i]];
            if (c >= 0 && c < limit)
                marks[c] = stamp;
        }

        for (int c = 0; c < limit; c++)
        {
            if (marks[c] != stamp)
                return c;
        }

        return -1;
    }

    private static int CountColors(int[] color)
    {
        int max = -1;
        for (int i = 0; i < color.Length; i++)
        {
            if (color[i] > max)
                max = color[i];
        }
        return max + 1;
    }

    private sealed class VertexHeap
    {
        private readonly int[] heap;
        private readonly int[] position;
        private readonly int[] saturation;
        private readonly int[] degree;
        private readonly Random? random;
        private readonly int[] tie;
        private int count;

        public VertexHeap(int n, int[] saturation, int[] degree, Random? random)
        {
            heap = new int[n];
            position = new int[n];
            Array.Fill(position, -1);

            this.saturation = saturation;
            this.degree = degree;
            this.random = random;
            tie = new int[n];

            if (random != null)
            {
                for (int i = 0; i < n; i++)
                    tie[i] = random.Next();
            }
        }

        public void Push(int v)
        {
            int i = count++;
            heap[i] = v;
            position[v] = i;
            SiftUp(i);
        }

        public int Pop()
        {
            int result = heap[0];
            position[result] = -1;

            int last = --count;
            if (last > 0)
            {
                int v = heap[last];
                heap[0] = v;
                position[v] = 0;
                SiftDown(0);
            }

            return result;
        }

        public void IncreaseKey(int v)
        {
            int i = position[v];
            if (i >= 0)
                SiftUp(i);
        }

        private bool Better(int a, int b)
        {
            int cmp = saturation[a].CompareTo(saturation[b]);
            if (cmp != 0)
                return cmp > 0;

            cmp = degree[a].CompareTo(degree[b]);
            if (cmp != 0)
                return cmp > 0;

            if (random != null)
                return tie[a] > tie[b];

            return a < b;
        }

        private void SiftUp(int i)
        {
            while (i > 0)
            {
                int parent = (i - 1) >> 1;
                if (!Better(heap[i], heap[parent]))
                    break;

                Swap(i, parent);
                i = parent;
            }
        }

        private void SiftDown(int i)
        {
            while (true)
            {
                int left = (i << 1) + 1;
                if (left >= count)
                    return;

                int right = left + 1;
                int best = left;

                if (right < count && Better(heap[right], heap[left]))
                    best = right;

                if (!Better(heap[best], heap[i]))
                    return;

                Swap(i, best);
                i = best;
            }
        }

        private void Swap(int a, int b)
        {
            int va = heap[a];
            int vb = heap[b];

            heap[a] = vb;
            heap[b] = va;
            position[va] = b;
            position[vb] = a;
        }
    }
    private sealed class Graph
    {
        public int N { get; private set; }
        public int[] Degree { get; private set; } = Array.Empty<int>();
        public int[] Offset { get; private set; } = Array.Empty<int>();
        public int[] Adj { get; private set; } = Array.Empty<int>();

        public static Graph Load(string path)
        {
            byte[] data = File.ReadAllBytes(path);
            int p = 0;

            int NextInt()
            {
                while (p < data.Length && data[p] <= (byte)' ')
                    ++p;

                int sign = 1;
                if (p < data.Length && data[p] == '-')
                {
                    sign = -1;
                    ++p;
                }

                int value = 0;
                while (p < data.Length)
                {
                    byte ch = data[p];
                    if (ch < (byte)'0' || ch > (byte)'9')
                        break;

                    value = value * 10 + ch - (byte)'0';
                    ++p;
                }

                return value * sign;
            }

            int n = NextInt();
            int m = NextInt();

            var degree = new int[n];
            var u = new int[m];
            var v = new int[m];

            for (int i = 0; i < m; i++)
            {
                int a = NextInt() - 1;
                int b = NextInt() - 1;

                u[i] = a;
                v[i] = b;
                ++degree[a];
                ++degree[b];
            }

            var offset = new int[n + 1];
            for (int i = 0; i < n; i++)
                offset[i + 1] = offset[i] + degree[i];

            var adj = new int[2 * m];
            var cursor = (int[])offset.Clone();

            for (int i = 0; i < m; i++)
            {
                adj[cursor[u[i]]++] = v[i];
                adj[cursor[v[i]]++] = u[i];
            }

            return new Graph
            {
                N = n,
                Degree = degree,
                Offset = offset,
                Adj = adj
            };
        }
    }
}

