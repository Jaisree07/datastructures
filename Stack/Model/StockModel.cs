using System;
using System.Collections.Generic;
using System.IO;

namespace StockStackApp.Model
{
    public class StockModel
    {
        public Stack<Stock> StockHistory { get; private set; } = new Stack<Stock>();
        public Stack<Stock> RedoStack { get; private set; } = new Stack<Stock>();
        public void LoadFromCSV(string filePath)
        {
            var lines = File.ReadAllLines(filePath);

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                var cols = lines[i].Split(',');
                if (cols.Length < 7) continue;

                try
                {
                    Stock s = new Stock
                    {
                        Date = DateTime.Parse(cols[0].Trim()),
                        Open = double.Parse(cols[1].Trim(), System.Globalization.CultureInfo.InvariantCulture),
                        High = double.Parse(cols[2].Trim(), System.Globalization.CultureInfo.InvariantCulture),
                        Low = double.Parse(cols[3].Trim(), System.Globalization.CultureInfo.InvariantCulture),
                        Close = double.Parse(cols[4].Trim(), System.Globalization.CultureInfo.InvariantCulture),
                        Volume = long.Parse(cols[5].Trim(), System.Globalization.CultureInfo.InvariantCulture),
                        Name = cols[6].Trim()
                    };

                    StockHistory.Push(s);
                }
                catch 
                {
                    //Console.WriteLine($"Skipping line {i + 1}: {ex.Message}");
                    continue;
                }
            }

            Console.WriteLine($"Loaded {StockHistory.Count} records into stack.");
        }
        public Stock Undo()
        {
            if (StockHistory.Count > 0)
            {
                Stock last = StockHistory.Pop();
                RedoStack.Push(last);
                return last;
            }
            return null;
        }
        public Stock Redo()
        {
            if (RedoStack.Count > 0)
            {
                Stock redone = RedoStack.Pop();
                StockHistory.Push(redone);
                return redone;
            }
            return null;
        }
        public (double max, double min) FindMaxMin(DateTime start, DateTime end)
        {
            var tempList = new List<Stock>(StockHistory);
            tempList.Reverse(); 
            Stack<double> monoMax = new Stack<double>();
            Stack<double> monoMin = new Stack<double>();

            double max = double.MinValue;
            double min = double.MaxValue;

            foreach (var s in tempList)
            {
                if (s.Date >= start && s.Date <= end)
                {
                    while (monoMax.Count > 0 && monoMax.Peek() < s.High)
                        monoMax.Pop();
                    monoMax.Push(s.High);
                    while (monoMin.Count > 0 && monoMin.Peek() > s.Low)
                        monoMin.Pop();
                    monoMin.Push(s.Low);

                    max = Math.Max(max, s.High);
                    min = Math.Min(min, s.Low);
                }
            }
            return (max, min);
        }
    }
}
