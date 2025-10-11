using System;
using Controllers;
using Views;

class Program
{
    static void Main(string[] args)
    {
        var controller = new BSTController();
        controller.LoadFromCSV("sample.csv");
        var view = new EmployeeView(controller);
        view.DisplayMenu();
    }
}
