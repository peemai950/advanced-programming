using System;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] scores = { 75, 82, 68, 90, 79 };

            if (scores.Length == 0)
            {
                Console.WriteLine("No scores.");
                return;
            }

            int sum = 0;
            foreach (int score in scores)
            {
                sum += score;
            }

            double average = (double)sum / scores.Length;
            Console.WriteLine($"Count: {scores.Length}");
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Average: {average:F2}");
        }
    }
}
