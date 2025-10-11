using System;
using RecursiveApp.Controller;
using RecursiveApp.View;

namespace RecursiveApp
{
    class Program
    {
        static void Main(string[] args)
        {
            HierarchyController controller = new HierarchyController();
            controller.LoadData("sample.csv");
            ConsoleView view = new ConsoleView(controller);
            view.DisplayMenu();
        }
    }
}
