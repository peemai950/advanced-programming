using System;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            int[][] scores =
            {
                new int[] { 80, 75, 90 },
                new int[] { 70, 85 },
                new int[] { 88, 92, 78, 84 }
            };

            for (int row = 0; row < scores.Length; row++)
            {
                int sum = 0;
                int count = scores[row].Length;
                Console.Write($"Student {row + 1}: ");

                for (int col = 0; col < count; col++)
                {
                    int score = scores[row][col];
                    Console.Write($"{score} ");
                    sum += score;
                }

                if (count == 0)
                {
                    Console.WriteLine("| No scores");
                }
                else
                {
                    double average = (double)sum / count;
                    Console.WriteLine($"| Average: {average:F2}");
                }
            }
        }
    }
}
