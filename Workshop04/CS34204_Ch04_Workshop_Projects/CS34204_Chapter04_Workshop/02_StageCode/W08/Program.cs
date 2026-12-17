using System;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] scores =
            {
                { 80, 75, 90 },
                { 70, 85, 88 }
            };

            int rows = scores.GetLength(0);
            int cols = scores.GetLength(1);

            Console.WriteLine($"Rows: {rows}");
            Console.WriteLine($"Columns: {cols}");

            for (int row = 0; row < rows; row++)
            {
                int sum = 0;
                Console.Write($"Student {row + 1}: ");

                for (int col = 0; col < cols; col++)
                {
                    int score = scores[row, col];
                    Console.Write($"{score} ");
                    sum += score;
                }

                double average = (double)sum / cols;
                Console.WriteLine($"| Average: {average:F2}");
            }
        }
    }
}
