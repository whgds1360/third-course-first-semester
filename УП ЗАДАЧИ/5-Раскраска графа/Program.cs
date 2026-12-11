namespace Program;

using System.Text;

internal class Task
{
    private static void Main()
    {
        for (int test = 1; test <= 3; test++)
        {
            string input = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), $"task{test}.txt"));
            string answer = Solve(input);
            File.WriteAllText(Path.Combine(Directory.GetCurrentDirectory(), $"ans{test}.txt"), answer);
        }
    }

    private static string Solve(string input)
    {
        char[] letters = input.ToCharArray();
        for (int i = 0; i < letters.Length; i++)
        {
            if (char.IsWhiteSpace(letters[i]))
                letters[i] = ' ';
        }
        string text = new string(letters);
        string[] words = text.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(words[0]);
        bool[,] edges = new bool[n, n];
        int[] degrees = new int[n];
        for (int p = 2; p < words.Length; p += 2)
        {
            int u = int.Parse(words[p]) - 1;
            int v = int.Parse(words[p + 1]) - 1;
            edges[u, v] = edges[v, u] = true;
            degrees[u]++;
            degrees[v]++;
        }
        bool[,] usedColor = new bool[n, n + 1];
        int[] colorCount = new int[n];
        int[] colors = new int[n];
        int totalColors = 0;
        for (int step = 0; step < n; step++)
        {
            // вначале красим вершину у которой соседи заняли больше всего цветов
            int best = -1;
            for (int i = 0; i < n; i++)
            {
                if (colors[i] != 0)
                    continue;
                if (best < 0 || colorCount[i] > colorCount[best] ||
                    (colorCount[i] == colorCount[best] && degrees[i] > degrees[best]))
                    best = i;
            }
            int color = 1;
            while (usedColor[best, color])
                color++;
            colors[best] = color;
            if (color > totalColors)
                totalColors = color;
            for (int i = 0; i < n; i++)
            {
                if (edges[best, i] && !usedColor[i, color])
                {
                    usedColor[i, color] = true;
                    colorCount[i]++;
                }
            }
        }
        StringBuilder result = new();
        result.AppendLine(totalColors.ToString());
        result.AppendLine(string.Join(" ", colors));
        return result.ToString();
    }
}
