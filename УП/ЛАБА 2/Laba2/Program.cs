using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Google.OrTools.Sat;

class Program
{
    static void Main()
    {
        string inputFile = "task3.txt";
        string outputFile = "ans1.txt";

        // ---------- Чтение файла ----------
        var lines = File.ReadAllLines(inputFile)
                        .Where(l => !string.IsNullOrWhiteSpace(l))
                        .ToArray();

        int idx = 0;
        int n = int.Parse(lines[idx++]);

        int[] weights = lines[idx++]
            .Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();

        int m = int.Parse(lines[idx++]);

        var edges = new List<(int u, int v)>();
        for (int i = 0; i < m; i++)
        {
            var p = lines[idx++]
                .Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            int u = int.Parse(p[0]) - 1; // в 0-индексацию
            int v = int.Parse(p[1]) - 1;
            edges.Add((u, v));
        }

        Console.WriteLine($"Вершин: {n}, рёбер: {m}");

        // ---------- Модель CP-SAT ----------
        var model = new CpModel();
        var x = new BoolVar[n];

        for (int i = 0; i < n; i++)
            x[i] = model.NewBoolVar($"x{i}");

        // Цель: максимизировать сумму ценностей выбранных вершин
        model.Maximize(LinearExpr.WeightedSum(x, weights));

        // Ограничения: для каждого ребра нельзя взять обе вершины
        foreach (var (u, v) in edges)
            model.Add(x[u] + x[v] <= 1);

        // ---------- Решение ----------
        var solver = new CpSolver();
        solver.StringParameters = "max_time_in_seconds:120";

        var status = solver.Solve(model);
        Console.WriteLine("Статус: " + status);

        if (status == CpSolverStatus.Optimal || status == CpSolverStatus.Feasible)
        {
            var chosen = new List<int>();
            long total = 0;
            for (int i = 0; i < n; i++)
            {
                if (solver.Value(x[i]) == 1)
                {
                    chosen.Add(i + 1); // обратно в 1-индексацию
                    total += weights[i];
                }
            }

            Console.WriteLine("Сумма ценностей: " + total);

            // ---------- Запись ответа ----------
            File.WriteAllLines(outputFile, new[]
            {
                chosen.Count.ToString(),
                string.Join(" ", chosen)
            });

            Console.WriteLine("Ответ записан в " + outputFile);
        }
        else
        {
            Console.WriteLine("Решение не найдено.");
        }
    }
}
