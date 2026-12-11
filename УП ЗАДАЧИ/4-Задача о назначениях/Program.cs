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
        char[] letters = input.ToCharArray();
        for (int i = 0; i < letters.Length; i++)
        {
            if (char.IsWhiteSpace(letters[i]))
                letters[i] = ' ';
        }
        string text = new string(letters);
        string[] words = text.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(words[0]);
        int pos = 1;
        BigInteger[,] price = ReadTable(words, n, ref pos);
        BigInteger[,] cargo = ReadTable(words, n, ref pos);
        BigInteger[,] rate = ReadTable(words, n, ref pos);
        int[] order = Enumerable.Range(0, n).ToArray();

        BigInteger cost = Cost(order, price, cargo, rate);
        for (int i = 0; i < n; i++)
        {
            for (int j = i + 1; j < n; j++)
            {
                (order[i], order[j]) = (order[j], order[i]);
                BigInteger next = Cost(order, price, cargo, rate);
                if (next < cost)
                    cost = next;
                else
                    (order[i], order[j]) = (order[j], order[i]);
            }
        }
        for (int i = 0; i < n; i++)
            order[i]++;
        StringBuilder result = new();
        result.AppendLine(string.Join(" ", order));
        return result.ToString();
    }

    private static BigInteger[,] ReadTable(string[] words, int n, ref int pos)
    {
        BigInteger[,] table = new BigInteger[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                table[i, j] = BigInteger.Parse(words[pos++]);
        return table;
    }

    private static BigInteger Cost(int[] order, BigInteger[,] price, BigInteger[,] cargo, BigInteger[,] rate)
    {
        BigInteger total = 0;
        for (int i = 0; i < order.Length; i++)
        {
            total += price[order[i], i];
            // считаем доставку туда и обратно потому что цены могут быть разные
            for (int j = 0; j < order.Length; j++)
                total += cargo[order[i], order[j]] * rate[i, j];
        }
        return total;
    }
}
