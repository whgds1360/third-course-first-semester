namespace Program;

using System.Numerics;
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
        const int CandidateLimit = 128;
        char[] letters = input.ToCharArray();
        for (int i = 0; i < letters.Length; i++)
        {
            if (char.IsWhiteSpace(letters[i]))
                letters[i] = ' ';
        }
        string text = new string(letters);
        string[] words = text.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(words[0]);
        BigInteger[] values = new BigInteger[n];
        for (int i = 0; i < n; i++)
            values[i] = BigInteger.Parse(words[i + 1]);
        Array.Sort(values);
        bool[] used = new bool[n];
        List<string> pairs = new();

        void TakePair(int first, int second)
        {
            used[first] = true;
            used[second] = true;
            pairs.Add($"{values[first]} {values[second]}");
        }

        if (n <= CandidateLimit)
        {
            List<(int first, int second, BigInteger gcd)> candidates = new();
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    BigInteger gcd = BigInteger.GreatestCommonDivisor(values[i], values[j]);
                    if (gcd > 1)
                        candidates.Add((i, j, gcd));
                }
            }

            // берём пары по убыванию нода пока оба числа свободны
            foreach (var pair in candidates.OrderByDescending(pair => pair.gcd))
                if (!used[pair.first] && !used[pair.second])
                    TakePair(pair.first, pair.second);
        }
        else
        {
            for (int i = 0; i < n; i++)
            {
                if (used[i])
                    continue;
                // на большом файлике смотрим до 128 следующих свободных чисел
                BigInteger best = 1;
                int partner = -1;
                int checkedCount = 0;
                for (int j = i + 1; j < n && checkedCount < CandidateLimit; j++)
                {
                    if (used[j])
                        continue;
                    checkedCount++;
                    BigInteger gcd = BigInteger.GreatestCommonDivisor(values[i], values[j]);
                    if (gcd > best)
                    {
                        best = gcd;
                        partner = j;
                    }
                }
                if (partner >= 0)
                    TakePair(i, partner);
            }
        }
        StringBuilder result = new();
        result.AppendLine(pairs.Count.ToString());
        foreach (string pair in pairs)
            result.AppendLine(pair);
        return result.ToString();
    }
}
