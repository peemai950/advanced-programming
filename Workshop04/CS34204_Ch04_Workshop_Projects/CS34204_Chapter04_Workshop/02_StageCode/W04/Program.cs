using System;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] scores = { 75, 82, 68, 90, 79 };

            Console.WriteLine($"Before: {scores[2]}");
            scores[2] = 85;
            Console.WriteLine($"After: {scores[2]}");
            Console.WriteLine("Updated Scores:");

            foreach (int score in scores)
            {
                Console.WriteLine(score);
            }

            Console.WriteLine($"Count: {scores.Length}");
        }
    }
}
