using System;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] scores = { 75, 82, 68, 90, 79 };
            int target = 90;
            int foundIndex = -1;

            for (int i = 0; i < scores.Length; i++)
            {
                if (scores[i] == target)
                {
                    foundIndex = i;
                    break;
                }
            }

            if (foundIndex != -1)
            {
                Console.WriteLine($"Found at index {foundIndex}");
            }
            else
            {
                Console.WriteLine("Not found");
            }

            int[] sortedScores = (int[])scores.Clone();
            Array.Sort(sortedScores);

            Console.WriteLine("Original:");
            foreach (int score in scores)
            {
                Console.Write($"{score} ");
            }

            Console.WriteLine();
            Console.WriteLine("Sorted:");
            foreach (int score in sortedScores)
            {
                Console.Write($"{score} ");
            }
            Console.WriteLine();
        }
    }
}
