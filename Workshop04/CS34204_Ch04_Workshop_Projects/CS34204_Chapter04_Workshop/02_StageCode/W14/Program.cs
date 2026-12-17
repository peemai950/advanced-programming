using System;
using System.Collections.Generic;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            string input = "75,82,68,90,79";
            string[] parts = input.Split(',');
            List<int> scores = new List<int>();

            Console.WriteLine("Separated Data:");
            foreach (string part in parts)
            {
                string item = part.Trim();
                Console.WriteLine(item);
                int score;

                if (int.TryParse(item, out score))
                {
                    scores.Add(score);
                }
                else
                {
                    Console.WriteLine($"Invalid data: {item}");
                }
            }

            Console.WriteLine("Converted Scores:");
            foreach (int score in scores)
            {
                Console.Write($"{score} ");
            }
            Console.WriteLine();
            string result = string.Join(" | ", scores);
            Console.WriteLine($"Joined: {result}");
        }
    }
}
