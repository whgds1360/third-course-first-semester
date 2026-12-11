namespace Program;

using System.Text;

internal class Task
{
    private static void Main()
    {
        Random random = new(42);
        for (int test = 1; test <= 3; test++)
        {
            string input = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), $"task{test}.txt"));
            string answer = Solve(input, random);
            File.WriteAllText(Path.Combine(Directory.GetCurrentDirectory(), $"ans{test}.txt"), answer);
        }
    }

    private static string Solve(string input, Random random)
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
        int m = int.Parse(words[1]);
        int[,] clauses = new int[m, 3];
        List<int>[] occurrences = new List<int>[n + 1];
        for (int i = 1; i <= n; i++)
            occurrences[i] = new List<int>();

        int pos = 2;
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                int literal = int.Parse(words[pos++]);
                clauses[i, j] = literal;
                List<int> list = occurrences[Math.Abs(literal)];
                if (list.Count == 0 || list[^1] != i)
                    list.Add(i);
            }
        }
        int[] order = Enumerable.Range(1, n).ToArray();

        bool[] values = new bool[n + 1];
        bool[] best = new bool[n + 1];
        int bestScore = -1;
        int attempts = n <= 100 ? 24 : 4;
        for (int attempt = 0; attempt < attempts && bestScore < m; attempt++)
        {
            for (int i = 1; i <= n; i++)
                values[i] = random.Next(2) == 1;
            for (int i = 0; i < n - 1; i++)
            {
                int j = random.Next(i, n);
                (order[i], order[j]) = (order[j], order[i]);
            }
            int score = 0;
            for (int i = 0; i < m; i++)
                if (ClauseIsTrue(clauses, i, values))
                    score++;

            for (int pass = 0; pass < 15 && score < m; pass++)
            {
                int previous = score;
                foreach (int i in order)
                {
                    // меняем одну переменную и смотрим только выражения где она есть
                    int before = CountTrue(occurrences[i], clauses, values);
                    values[i] = !values[i];
                    int after = CountTrue(occurrences[i], clauses, values);
                    if (after > before)
                        score += after - before;
                    else
                        values[i] = !values[i];
                }
                if (score == previous)
                    break;
            }
            if (score > bestScore)
            {
                bestScore = score;
                values.CopyTo(best, 0);
            }
        }
        string[] answer = new string[n];
        for (int i = 0; i < n; i++)
            answer[i] = best[i + 1] ? "1" : "0";
        StringBuilder result = new();
        result.AppendLine(string.Join(" ", answer));
        return result.ToString();
    }

    private static int CountTrue(List<int> indexes, int[,] clauses, bool[] values)
    {
        int count = 0;
        foreach (int i in indexes)
            if (ClauseIsTrue(clauses, i, values))
                count++;
        return count;
    }

    private static bool ClauseIsTrue(int[,] clauses, int i, bool[] values)
    {
        for (int j = 0; j < 3; j++)
        {
            int literal = clauses[i, j];
            bool value = values[Math.Abs(literal)];
            if (literal < 0)
                value = !value;
            if (value)
                return true;
        }
        return false;
    }
}
