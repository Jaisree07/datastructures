using System;
using System.Collections.Generic;
using Sorting.Model;

namespace Sorting.View
{
    public class TransactionView
    {
        public void ShowSortedResults(string title, List<Transaction> list, long timeTaken)
        {
            Console.WriteLine($"\n{title} Sort Time: {timeTaken} ms\n");
            Console.WriteLine($"Sorted Transactions);
            for (int i = 0; i < Math.Min(10, list.Count); i++)
            {
                var t = list[i];
                Console.WriteLine($"{t.OrderId} | {t.CustomerId} | ₹{t.TotalAmount:F2} | {t.OrderDate:MM/dd/yyyy}");
            }
        }
    }
}
