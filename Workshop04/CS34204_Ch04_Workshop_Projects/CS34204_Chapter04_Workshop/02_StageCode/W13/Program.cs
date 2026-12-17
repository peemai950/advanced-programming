using System;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            string input = "  cs-34204  ";
            string courseCode = input.Trim();
            courseCode = courseCode.Replace("-", "");
            courseCode = courseCode.ToUpper();

            Console.WriteLine($"Original: [{input}]");
            Console.WriteLine($"Normalized: {courseCode}");
            Console.WriteLine($"Length: {courseCode.Length}");
            Console.WriteLine($"Contains 342: {courseCode.Contains("342")}");
            Console.WriteLine($"Starts with CS: {courseCode.StartsWith("CS")}");
            Console.WriteLine($"Index of 342: {courseCode.IndexOf("342")}");

            if (courseCode.Length >= 2)
            {
                string prefix = courseCode.Substring(0, 2);
                string number = courseCode.Substring(2);
                Console.WriteLine($"Prefix: {prefix}");
                Console.WriteLine($"Number: {number}");
            }

            bool isMatch = courseCode.Equals(
                "cs34204",
                StringComparison.OrdinalIgnoreCase);
            Console.WriteLine($"Match: {isMatch}");
        }
    }
}
