using System.Collections.Generic;
using System.IO;
using System.Numerics;

for (int test = 1; test <= 3; test++)
{
    string text = File.ReadAllText($"task{test}.txt");
    BigInteger x = BigInteger.Parse(text.Trim());
    var divisors = new List<BigInteger>();

    // Делители идут парами. Для 20 это, например, 2 и 10.
    for (long d = 1; d <= 1_000_000 && d * d <= x; d++)
    {
        if (x % d != 0)
            continue;

        divisors.Add(d);
        BigInteger other = x / d;
        if (other != d && divisors.Count < 9999)
            divisors.Add(other);

        // Первая строка файла нужна для количества.
        if (divisors.Count == 9999)
            break;
    }

    divisors.Sort();
    using var output = File.CreateText($"ans{test}.txt");
    output.WriteLine(divisors.Count);
    foreach (BigInteger divisor in divisors)
        output.WriteLine(divisor);
}
