using System;
using System.Collections.Generic;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("STUDENT SCORE PROCESSING");
            Console.WriteLine("Enter scores separated by commas.");
            Console.Write("Scores: ");

            string input = Console.ReadLine() ?? string.Empty;
            string[] parts = input.Split(',');
            List<int> scores = new List<int>();
            int invalidCount = 0;

            foreach (string part in parts)
            {
                string item = part.Trim();
                int score;

                if (int.TryParse(item, out score)
                    && score >= 0 && score <= 100)
                {
                    scores.Add(score);
                }
                else
                {
                    invalidCount++;
                    Console.WriteLine($"Invalid score: [{item}]");
                }
            }

            if (scores.Count == 0)
            {
                Console.WriteLine("No valid scores.");
                return;
            }

            int sum = 0;
            int maxScore = scores[0];
            int minScore = scores[0];

            foreach (int score in scores)
            {
                sum += score;
                if (score > maxScore)
                {
                    maxScore = score;
                }
                if (score < minScore)
                {
                    minScore = score;
                }
            }

            double average = (double)sum / scores.Count;
            int[] sortedScores = scores.ToArray();
            Array.Sort(sortedScores);

            Console.WriteLine();
            Console.WriteLine("SCORE SUMMARY");
            Console.WriteLine($"Valid Count: {scores.Count}");
            Console.WriteLine($"Invalid Count: {invalidCount}");
            Console.WriteLine($"Sum: {sum}");
            Console.WriteLine($"Average: {average:F2}");
            Console.WriteLine($"Max: {maxScore}");
            Console.WriteLine($"Min: {minScore}");
            Console.WriteLine($"Original: {string.Join(", ", scores)}");
            Console.WriteLine($"Sorted: {string.Join(", ", sortedScores)}");
        }
    }
}
