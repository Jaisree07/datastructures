using System;
using StockStackApp.Model;
using StockStackApp.View;

namespace StockStackApp.Controller
{
    public class StockController
    {
        private StockModel model;
        private StockView view;

        public StockController(StockModel model, StockView view)
        {
            this.model = model;
            this.view = view;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("Stock Stack Menu");
                Console.WriteLine("1. View All Records");
                Console.WriteLine("2. Undo Last Entry");
                Console.WriteLine("3. Redo Last Undo");
                Console.WriteLine("4. Find Max/Min");
                Console.WriteLine("5. Exit");
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        view.DisplayAll(model.StockHistory);
                        break;
                    case "2":
                        var undone = model.Undo();
                        view.ShowMessage(undone != null ? $"Undo: Removed {undone.Date.ToShortDateString()}" : "Nothing to undo!");
                        break;
                    case "3":
                        var redone = model.Redo();
                        view.ShowMessage(redone != null ? $"Redo: Restored {redone.Date.ToShortDateString()}" : "Nothing to redo!");
                        break;
                    case "4":
                        var (start, end) = view.GetDateRange();
                        var (max, min) = model.FindMaxMin(start, end);
                        view.ShowMessage($"Between {start:yyyy-MM-dd} and {end:yyyy-MM-dd}, Max: {max}, Min: {min}");
                        break;
                    case "5":
                        return;
                    default:
                        view.ShowMessage("Invalid choice");
                        break;
                }
            }
        }
    }
}
