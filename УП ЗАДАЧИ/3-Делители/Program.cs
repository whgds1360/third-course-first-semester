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
        BigInteger x = BigInteger.Parse(input.Trim());
        const int limit = 9999;
        List<BigInteger> divisors = new();
        for (long d = 1; d <= 1_000_000 && d * d <= x; d++)
        {
            if (x % d != 0)
                continue;

            // если делится без остатка сразу получаем второй делитель
            divisors.Add(d);
            BigInteger other = x / d;
            if (other != d && divisors.Count < limit)
                divisors.Add(other);
            if (divisors.Count == limit)
                break;
        }
        divisors.Sort();
        StringBuilder result = new();
        result.AppendLine(divisors.Count.ToString());
        foreach (BigInteger divisor in divisors)
            result.AppendLine(divisor.ToString());
        return result.ToString();
    }
}
