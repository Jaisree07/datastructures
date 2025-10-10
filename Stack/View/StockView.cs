using System;
using System.Collections.Generic;
using StockStackApp.Model;

namespace StockStackApp.View
{
    public class StockView
    {
        public void DisplayStock(Stock s)
        {
            Console.WriteLine(s.ToString());
        }

        public void DisplayAll(IEnumerable<Stock> stocks)
        {
            foreach (var s in stocks)
                Console.WriteLine(s);
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }

        public (DateTime, DateTime) GetDateRange()
        {
            Console.Write("Start Date (yyyy-mm-dd): ");
            DateTime start = DateTime.Parse(Console.ReadLine());
            Console.Write("End Date (yyyy-mm-dd): ");
            DateTime end = DateTime.Parse(Console.ReadLine());
            return (start, end);
        }
    }
}
