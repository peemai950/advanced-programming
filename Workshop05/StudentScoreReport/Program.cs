using System;
using System.Collections.Generic;
using System.Globalization;

namespace StudentScoreReport
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            string studentName = "  Alex Smith  ";
            int[] scores = { 75, 82, 68, 90, 79 };
            ShowTitle();
            if (!ValidateScores(scores))
            {
                Console.WriteLine("Invalid score data.");
                return;
            }
            string formattedName = FormatName(studentName);
            DisplayReport(formattedName, scores);
        }

        static void ShowTitle()
        {
            Console.WriteLine("================================");
            Console.WriteLine("      STUDENT SCORE REPORT");
            Console.WriteLine("================================");
        }

        static bool IsValidScore(int score)
        {
            if (score >= 0 && score <= 100)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        static int CalculateTotal(int[] scores)
        {
            int total = 0;
            foreach (int score in scores)
            {
                total = total + score;
            }
            return total;
        }

        static double CalculateAverage(int[] scores)
        {
            if (scores.Length == 0)
            {
                return 0.0;
            }
            int total = CalculateTotal(scores);
            double average = (double)total / scores.Length;
            return average;
        }

        static int FindHighestScore(int[] scores)
        {
            int highest = scores[0];
            foreach (int score in scores)
            {
                if (score > highest)
                {
                    highest = score;
                }
            }
            return highest;
        }

        static int FindLowestScore(int[] scores)
        {
            int lowest = scores[0];
            foreach (int score in scores)
            {
                if (score < lowest)
                {
                    lowest = score;
                }
            }
            return lowest;
        }

        static int CalculateTotal(List<int> scores)
        {
            int total = 0;
            foreach (int score in scores)
            {
                total = total + score;
            }
            return total;
        }

        static string GetResult(
            double average, int passingScore = 50)
        {
            if (average >= passingScore)
            {
                return "PASS";
            }
            else
            {
                return "FAIL";
            }
        }

        static void AddBonusByValue(int score)
        {
            score = score + 5;
        }

        static void AddBonusByReference(ref int score)
        {
            score = score + 5;
        }

        static void CalculateSummary(
            int[] scores, out int total, out double average)
        {
            total = CalculateTotal(scores);
            average = CalculateAverage(scores);
        }

        static void ShowScore(in int score)
        {
            Console.WriteLine($"Score: {score}");
        }

        static string FormatName(string name)
        {
            string result = name.Trim();
            result = result.ToUpperInvariant();
            return result;
        }

        static bool ValidateScores(int[] scores)
        {
            if (scores.Length == 0)
            {
                return false;
            }
            foreach (int score in scores)
            {
                if (!IsValidScore(score))
                {
                    return false;
                }
            }
            return true;
        }

        static void DisplayReport(
            string studentName, int[] scores,
            int passingScore = 50)
        {
            int total = CalculateTotal(scores);
            double average = CalculateAverage(scores);
            int highest = FindHighestScore(scores);
            int lowest = FindLowestScore(scores);
            string result = GetResult(average, passingScore);
            Console.WriteLine($"Student : {studentName}");
            Console.WriteLine($"Scores  : {string.Join(", ", scores)}");
            Console.WriteLine($"Count   : {scores.Length}");
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Total   : {total}");
            Console.WriteLine($"Average : {average:F2}");
            Console.WriteLine($"Highest : {highest}");
            Console.WriteLine($"Lowest  : {lowest}");
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Passing Score : {passingScore}");
            Console.WriteLine($"Result        : {result}");
            Console.WriteLine("================================");
        }
    }
}
