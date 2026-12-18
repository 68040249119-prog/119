using System;
using System.Collections.Generic;
using System.Globalization;

namespace Assignment04_SalesSummary
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("SALES SUMMARY PROGRAM");
            Console.WriteLine("====================================");

            Console.Write("Enter sales: ");
            string input = Console.ReadLine() ?? string.Empty;

            string[] rawItems = input.Split(',');
            List<decimal> validSales = new List<decimal>();
            int invalidCount = 0;

            for (int i = 0; i < rawItems.Length; i++)
            {
                string item = rawItems[i].Trim();

                if (decimal.TryParse(item, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) && amount > 0)
                {
                    validSales.Add(amount);
                }
                else
                {
                    string displayItem = string.IsNullOrEmpty(item) ? "(empty)" : item;
                    Console.WriteLine($"Invalid data: {displayItem}");
                    invalidCount++;
                }
            }

            if (validSales.Count == 0)
            {
                Console.WriteLine("No valid sales records.");
                Console.WriteLine("====================================");
                return;
            }

            decimal totalSales = 0m;
            decimal maxSales = validSales[0];
            decimal minSales = validSales[0];

            foreach (decimal sale in validSales)
            {
                totalSales += sale;
                if (sale > maxSales)
                {
                    maxSales = sale;
                }
                if (sale < minSales)
                {
                    minSales = sale;
                }
            }

            decimal averageSales = totalSales / validSales.Count;

            decimal[] originalSales = validSales.ToArray();
            decimal[] sortedSales = (decimal[])originalSales.Clone();
            Array.Sort(sortedSales);
            Array.Reverse(sortedSales);

            Console.WriteLine("------------ SALES SUMMARY ---------");
            Console.WriteLine($"Valid records : {validSales.Count}");
            Console.WriteLine($"Invalid records : {invalidCount}");
            Console.WriteLine($"Total sales : {totalSales:F2}");
            Console.WriteLine($"Average sales : {averageSales:F2}");
            Console.WriteLine($"Maximum sales : {maxSales:F2}");
            Console.WriteLine($"Minimum sales : {minSales:F2}");

            Console.WriteLine("Original sales:");
            PrintDecimalArray(originalSales);

            Console.WriteLine("Sorted sales (Descending):");
            PrintDecimalArray(sortedSales);

            Console.Write("Enter amount to search: ");
            string searchInput = (Console.ReadLine() ?? string.Empty).Trim();

            int matchCount = 0;
            if (decimal.TryParse(searchInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal target))
            {
                for (int i = 0; i < originalSales.Length; i++)
                {
                    if (originalSales[i] == target)
                    {
                        matchCount++;
                    }
                }
            }

            Console.WriteLine($"Found: {matchCount} record(s)");
            Console.WriteLine("====================================");
        }

        static void PrintDecimalArray(decimal[] values)
        {
            for (int i = 0; i < values.Length; i++)
            {
                if (i > 0)
                {
                    Console.Write(", ");
                }
                Console.Write($"{values[i]:F2}");
            }
            Console.WriteLine();
        }
    }
}
