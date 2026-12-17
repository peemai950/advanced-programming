using System;
using System.Collections.Generic;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> scores = new List<int>()
            {
                75, 82, 68, 90, 79
            };

            bool removed = scores.Remove(68);
            Console.WriteLine($"Remove 68: {removed}");

            if (scores.Count > 0)
            {
                scores.RemoveAt(0);
            }

            Console.WriteLine($"Contains 90: {scores.Contains(90)}");
            Console.WriteLine($"Index of 90: {scores.IndexOf(90)}");
            Console.WriteLine($"Count: {scores.Count}");

            scores.Sort();
            Console.WriteLine("Sorted Scores:");
            foreach (int score in scores)
            {
                Console.Write($"{score} ");
            }
            Console.WriteLine();
        }
    }
}
