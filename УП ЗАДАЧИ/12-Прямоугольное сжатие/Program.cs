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
        int pos = 0;
        int rows = ReadSize(input, ref pos);
        int columns = ReadSize(input, ref pos);
        char[,] matrix = new char[rows, columns];
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                while (char.IsWhiteSpace(input[pos]))
                    pos++;
                matrix[i, j] = input[pos++];
            }
        }

        List<string> rectangles = new();
        for (int top = 0; top < rows; top++)
        {
            for (int left = 0; left < columns; left++)
            {
                char value = matrix[top, left];
                if (value == 'x')
                    continue;

                int maxWidth = columns - left;
                int bestWidth = 0;
                int bestHeight = 0;
                // идём вниз и уменьшаем ширину если кончились свободные клетки с тем же числом
                for (int bottom = top; bottom < rows && maxWidth > 0; bottom++)
                {
                    int width = 0;
                    while (width < maxWidth && matrix[bottom, left + width] == value)
                        width++;
                    maxWidth = width;
                    int height = bottom - top + 1;
                    if ((long)width * height > (long)bestWidth * bestHeight)
                    {
                        bestWidth = width;
                        bestHeight = height;
                    }
                }
                int lastRow = top + bestHeight - 1;
                int lastColumn = left + bestWidth - 1;
                rectangles.Add($"{top} {left} {lastRow} {lastColumn}");
                for (int i = top; i <= lastRow; i++)
                    for (int j = left; j <= lastColumn; j++)
                        matrix[i, j] = 'x';
            }
        }
        StringBuilder result = new();
        result.AppendLine(rectangles.Count.ToString());
        foreach (string rectangle in rectangles)
            result.AppendLine(rectangle);
        return result.ToString();
    }

    private static int ReadSize(string input, ref int pos)
    {
        while (char.IsWhiteSpace(input[pos]))
            pos++;
        int start = pos;
        while (pos < input.Length && char.IsDigit(input[pos]))
            pos++;
        return int.Parse(input[start..pos]);
    }
}
