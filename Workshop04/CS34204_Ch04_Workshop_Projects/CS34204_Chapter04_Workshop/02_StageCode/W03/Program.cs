using System;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] scores = { 75, 82, 68, 90, 79 };

            Console.WriteLine("Student Scores");
            Console.WriteLine($"Count: {scores.Length}");

            for (int i = 0; i < scores.Length; i++)
            {
                Console.WriteLine(
                    $"Index {i}: {scores[i]}");
            }
        }
    }
}
