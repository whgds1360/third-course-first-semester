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
        int[] zeros = new int[columns + 1];
        int[] ones = new int[columns + 1];
        int[] savedColumns = new int[columns + 1];
        string answer = "";
        long bestArea = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                while (char.IsWhiteSpace(input[pos]))
                    pos++;
                char cell = input[pos++];
                zeros[col] = cell == '0' ? zeros[col] + 1 : 0;
                ones[col] = cell == '1' ? ones[col] + 1 : 0;
            }
            CheckRectangles(zeros, row, savedColumns, ref bestArea, ref answer);
            CheckRectangles(ones, row, savedColumns, ref bestArea, ref answer);
        }
        StringBuilder result = new();
        result.AppendLine(answer);
        return result.ToString();
    }

    private static void CheckRectangles(int[] heights, int bottom, int[] savedColumns, ref long bestArea, ref string answer)
    {
        int count = 0;
        for (int col = 0; col < heights.Length; col++)
        {
            // если следующий столбец ниже значит прямоугольник такой высоты дальше не идёт
            while (count > 0 && heights[savedColumns[count - 1]] > heights[col])
            {
                count--;
                int height = heights[savedColumns[count]];
                int left = 0;
                if (count > 0)
                    left = savedColumns[count - 1] + 1;
                long area = (long)height * (col - left);
                if (area > bestArea)
                {
                    bestArea = area;
                    answer = $"{bottom - height + 1} {left} {bottom} {col - 1}";
                }
            }
            savedColumns[count] = col;
            count++;
        }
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
