using System;
using System.Collections.Generic;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] scores = { 75, 82, 68 };
            List<int> scoreList = new List<int>(scores);
            scoreList.Add(90);
            int[] result = scoreList.ToArray();

            Console.WriteLine("Original Array:");
            foreach (int score in scores)
            {
                Console.Write($"{score} ");
            }
            Console.WriteLine();
            Console.WriteLine("Converted Array:");
            foreach (int score in result)
            {
                Console.Write($"{score} ");
            }
            Console.WriteLine();

            Console.WriteLine($"Original Length: {scores.Length}");
            Console.WriteLine($"List Count: {scoreList.Count}");
            Console.WriteLine($"Result Length: {result.Length}");
        }
    }
}
