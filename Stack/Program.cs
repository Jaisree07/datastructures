using System;
using StockStackApp.Model;
using StockStackApp.View;
using StockStackApp.Controller;

namespace StockStackApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string path = "dataset.csv"; 
            StockModel model = new StockModel();
            StockView view = new StockView();
            model.LoadFromCSV(path);
            StockController controller = new StockController(model, view);
            controller.Run();
        }
    }
}
