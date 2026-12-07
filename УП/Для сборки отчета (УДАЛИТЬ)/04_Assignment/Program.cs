using System;
using System.IO;
using System.Numerics;

for (int test = 1; test <= 3; test++)
{
    string text = File.ReadAllText($"task{test}.txt");
    string[] numbers = text.Split((char[]?)null,
        StringSplitOptions.RemoveEmptyEntries);
    int n = int.Parse(numbers[0]);
    int pos = 1;

    BigInteger[,] ReadTable()
    {
        var table = new BigInteger[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                table[i, j] = BigInteger.Parse(numbers[pos++]);
        return table;
    }

    var price = ReadTable();
    var cargo = ReadTable();
    var rate = ReadTable();
    int[] order = new int[n];
    for (int i = 0; i < n; i++)
        order[i] = i;

    BigInteger Cost()
    {
        BigInteger sum = 0;
        for (int i = 0; i < n; i++)
        {
            sum += price[order[i], i];
            for (int j = 0; j < n; j++)
                sum += cargo[order[i], order[j]] * rate[i, j];
        }
        return sum;
    }

    void Swap(int i, int j)
    {
        int saved = order[i];
        order[i] = order[j];
        order[j] = saved;
    }

    BigInteger cost = Cost();
    for (int i = 0; i < n; i++)
    {
        for (int j = i + 1; j < n; j++)
        {
            Swap(i, j);
            BigInteger next = Cost();
            if (next < cost)
                cost = next;
            else
                Swap(i, j);  // Возвращаем прежний порядок.
        }
    }

    for (int i = 0; i < n; i++)
        order[i]++;
    File.WriteAllText($"ans{test}.txt", string.Join(" ", order));
}
