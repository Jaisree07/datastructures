using System;

namespace StockStackApp.Model
{
    public class Stock
    {
        public DateTime Date { get; set; }
        public double Open { get; set; }
        public double High { get; set; }
        public double Low { get; set; }
        public double Close { get; set; }
        public long Volume { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return $"{Date.ToShortDateString()} | Open: {Open} | High: {High} | Low: {Low} | Close: {Close} | Volume: {Volume}";
        }
    }
}
