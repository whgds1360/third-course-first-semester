namespace Program;

using System.Globalization;
using System.Text;

internal class Task
{
    private static void Main()
    {
        for (int test = 1; test <= 3; test++)
        {
            string input = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), $"task{test}.txt"));
            string answer = Solve(input, test);
            File.WriteAllText(Path.Combine(Directory.GetCurrentDirectory(), $"ans{test}.txt"), answer);
        }
    }

    private static string Solve(string input, int test)
    {
        char[] letters = input.ToCharArray();
        for (int i = 0; i < letters.Length; i++)
        {
            if (char.IsWhiteSpace(letters[i]))
                letters[i] = ' ';
        }
        string text = new string(letters);
        string[] words = text.Split(" ", StringSplitOptions.RemoveEmptyEntries);
        double[] numbers = Array.ConvertAll(words, word => double.Parse(word, CultureInfo.InvariantCulture));
        StringBuilder answer = new();
        for (int pos = 0; pos < numbers.Length; pos += test)
        {
            double n = numbers[pos];
            double estimate;
            if (test == 1)
            {
                estimate = n * Math.Log2(Math.Log2(Math.Max(n, 4)));
            }
            else if (test == 2)
            {
                double m = numbers[pos + 1];
                double heapSort = n * Math.Log2(n);
                double bubbleSort = m * m;
                estimate = m * (heapSort + bubbleSort);
            }
            else
            {
                // в третьей программе второй аргумент проверяется но в циклах не участвует
                double k = numbers[pos + 2];
                estimate = n * Math.Sqrt(n) * k + k * k;
            }
            answer.AppendLine(estimate.ToString("G17", CultureInfo.GetCultureInfo("ru-RU")));
        }
        return answer.ToString();
    }
}
