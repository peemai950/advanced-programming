using System;
using System.Collections.Generic;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> scores = new List<int>();
            Console.WriteLine($"Initial Count: {scores.Count}");

            scores.Add(75);
            scores.Add(82);
            scores.Add(68);
            scores.AddRange(new int[] { 90, 79 });
            scores.Insert(1, 85);

            Console.WriteLine("Scores:");
            for (int i = 0; i < scores.Count; i++)
            {
                Console.WriteLine($"Index {i}: {scores[i]}");
            }
            Console.WriteLine($"Current Count: {scores.Count}");
        }
    }
}
