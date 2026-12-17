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

            int maxScore = scores[0];
            int minScore = scores[0];

            foreach (int score in scores)
            {
                if (score > maxScore)
                {
                    maxScore = score;
                }

                if (score < minScore)
                {
                    minScore = score;
                }
            }

            Console.WriteLine($"Max: {maxScore}");
            Console.WriteLine($"Min: {minScore}");
        }
    }
}
