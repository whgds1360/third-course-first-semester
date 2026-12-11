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
        int[] opposite = { 2, 3, 0, 1, 5, 4 };
        List<int[]> turns = new();
        for (int front = 0; front < 6; front++)
        {
            for (int left = 0; left < 6; left++)
            {
                if (left == front || left == opposite[front])
                    continue;
                turns.Add(new[] { front, left, opposite[front], opposite[left] });
            }
        }
        char[] letters = input.ToCharArray();
        for (int i = 0; i < letters.Length; i++)
        {
            if (char.IsWhiteSpace(letters[i]))
                letters[i] = ' ';
        }
        string text = new string(letters);
        string[] words = text.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(words[0]);
        int[,] colors = new int[n, 6];
        int[] chosen = new int[n];
        int pos = 1;
        for (int cube = 0; cube < n; cube++)
        {
            chosen[cube] = -1;
            for (int face = 0; face < 6; face++)
                colors[cube, face] = int.Parse(words[pos++]);
        }
        int[,] counts = new int[4, n + 1];
        for (int pass = 0; pass < 4; pass++)
        {
            bool changed = false;
            for (int cube = 0; cube < n; cube++)
            {
                // вначале убираем старый поворот чтобы он не влиял на сравнение
                int old = chosen[cube];
                if (old >= 0)
                    UpdateColors(counts, colors, cube, turns[old], -1);
                int best = Math.Max(old, 0);
                int bestScore = Score(counts, colors, cube, turns[best]);
                for (int turn = 0; turn < turns.Count; turn++)
                {
                    int score = Score(counts, colors, cube, turns[turn]);
                    if (score > bestScore)
                    {
                        best = turn;
                        bestScore = score;
                    }
                }
                chosen[cube] = best;
                UpdateColors(counts, colors, cube, turns[best], 1);
                if (best != old)
                    changed = true;
            }
            if (!changed)
                break;
        }
        StringBuilder answer = new();
        for (int cube = 0; cube < n; cube++)
        {
            int[] faces = turns[chosen[cube]];
            answer.AppendLine($"{faces[0] + 1} {faces[1] + 1} {faces[2] + 1} {faces[3] + 1}");
        }
        return answer.ToString();
    }

    private static int Score(int[,] counts, int[,] colors, int cube, int[] faces)
    {
        int score = 0;
        for (int side = 0; side < 4; side++)
        {
            int face = faces[side];
            if (counts[side, colors[cube, face]] == 0)
                score++;
        }
        return score;
    }

    private static void UpdateColors(int[,] counts, int[,] colors, int cube, int[] faces, int change)
    {
        for (int side = 0; side < 4; side++)
        {
            int face = faces[side];
            counts[side, colors[cube, face]] += change;
        }
    }
}
