using System;
using System.Collections.Generic;
using System.Globalization;

namespace Assignment04_StudentID
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Console.WriteLine("====================================");
            Console.WriteLine("        SALES SUMMARY PROGRAM");
            Console.WriteLine("====================================");

            Console.Write("Enter sales: ");
            string? input = Console.ReadLine();

            List<decimal> validSales = new List<decimal>();
            int invalidCount = 0;

            if (!string.IsNullOrEmpty(input))
            {
                string[] parts = input.Split(',');

                foreach (string part in parts)
                {
                    string trimmed = part.Trim();

                    if (decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) && amount > 0)
                    {
                        validSales.Add(amount);
                    }
                    else
                    {
                        Console.WriteLine($"Invalid data: {trimmed}");
                        invalidCount++;
                    }
                }
            }

            if (validSales.Count == 0)
            {
                Console.WriteLine("No valid sales records.");
                Console.WriteLine("====================================");
                return;
            }

            decimal total = 0m;
            decimal max = validSales[0];
            decimal min = validSales[0];

            foreach (decimal sale in validSales)
            {
                total += sale;
                if (sale > max)
                {
                    max = sale;
                }
                if (sale < min)
                {
                    min = sale;
                }
            }

            decimal average = total / validSales.Count;

            Console.WriteLine("------------ SALES SUMMARY ---------");
            Console.WriteLine($"Valid records   : {validSales.Count}");
            Console.WriteLine($"Invalid records : {invalidCount}");
            Console.WriteLine($"Total sales     : {total:F2}");
            Console.WriteLine($"Average sales   : {average:F2}");
            Console.WriteLine($"Maximum sales   : {max:F2}");
            Console.WriteLine($"Minimum sales   : {min:F2}");

            Console.WriteLine("Original sales:");
            PrintSales(validSales.ToArray());

            decimal[] sortedSales = validSales.ToArray();
            Array.Sort(sortedSales);
            Array.Reverse(sortedSales);

            Console.WriteLine("Sorted sales (Descending):");
            PrintSales(sortedSales);

            Console.Write("Enter amount to search: ");
            string? searchInput = Console.ReadLine();
            string trimmedSearch = searchInput == null ? string.Empty : searchInput.Trim();

            if (decimal.TryParse(trimmedSearch, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal searchAmount))
            {
                int foundCount = 0;
                foreach (decimal sale in validSales)
                {
                    if (sale == searchAmount)
                    {
                        foundCount++;
                    }
                }
                Console.WriteLine($"Found: {foundCount} record(s)");
            }
            else
            {
                Console.WriteLine($"Invalid search amount: {trimmedSearch}");
            }

            Console.WriteLine("====================================");
        }

        static void PrintSales(decimal[] sales)
        {
            for (int i = 0; i < sales.Length; i++)
            {
                if (i > 0)
                {
                    Console.Write(", ");
                }
                Console.Write($"{sales[i]:F2}");
            }
            Console.WriteLine();
        }
    }
}
