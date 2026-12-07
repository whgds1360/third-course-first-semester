using System;
using System.IO;
using System.Linq;
using Google.OrTools.Sat;

/* Крч распишу здесь примерно, что тут происходит, чтобы потом вспомнить если что.

Суть: дан граф, у каждой вершины есть ценность, 
и надо выбрать такие вершины, чтобы никакие две 
выбранные вершины не были соединены ребром, 
причём сумма ценностей была максимальной.

Значит смотри каждую вершину нам нужно представить в виде отдельной переменной со значением 0 или 1
1 означает, что мы берем её, 0 что нет. Условие проверки я  предумал очень простое и гениальное
допустим мы выбрали обе вершины, которые находятся рядом то тогда 1+1 = 2, а условие проверяет, чтобы 
их сумма не превышала 1

OR-Tools - Google OR-Tools для .NET (Пакет, который подсказал дипсик) - очень удобная штука позволяет 
решать линейные и не только алгоритмы, ему крч нужно описать переменные, правила и функцию конкретно тут
это Maxsimize (по условию мне надо чтобы ценность была максимально)

*/



class Program
{
    static void Main()
    {
        for (int task = 1; task <= 3; task++)
        {
            string input = $"task{task}.txt";
            string output = $"ans{task}.txt";

            Solve(input, output);
        }
    }

    static void Solve(string input, string output)
    {
        var lines = File.ReadAllLines(input)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToArray();

        int p = 0;

        // Количество вершин (1 строка)
        int n = int.Parse(lines[p++]);

        // Это вторая строка здесь ценность вершин описывается
        int[] w = lines[p++]
            .Split()
            .Select(int.Parse)
            .ToArray();

        // количество ребер
        int m = int.Parse(lines[p++]);

        var model = new CpModel();

        // x[i] = 1, если вершина выбрана
        BoolVar[] x = new BoolVar[n];

        for (int i = 0; i < n; i++)
            x[i] = model.NewBoolVar($"x{i}");

        // Максимизируем сумму ценностей
        model.Maximize(LinearExpr.WeightedSum(x, w));

        // Вершины одного ребра нельзя выбрать одновременно
        for (int i = 0; i < m; i++)
        {
            string[] e = lines[p++].Split();

            int u = int.Parse(e[0]) - 1;
            int v = int.Parse(e[1]) - 1;

            model.Add(x[u] + x[v] <= 1);
        }

        var solver = new CpSolver();
        solver.StringParameters = "max_time_in_seconds:120";

        solver.Solve(model);

        var answer = Enumerable.Range(0, n)
            .Where(i => solver.Value(x[i]) == 1)
            .Select(i => i + 1)
            .ToArray();

        File.WriteAllText(
            output,
            answer.Length + Environment.NewLine +
            string.Join(" ", answer)
        );

        Console.WriteLine($"{input} -> {output}");
    }
}