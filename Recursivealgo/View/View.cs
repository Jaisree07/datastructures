using System;
using RecursiveApp.Controller;
using RecursiveApp.Model;

namespace RecursiveApp.View
{
    public class ConsoleView
    {
        private readonly HierarchyController controller;

        public ConsoleView(HierarchyController controller)
        {
            this.controller = controller;
        }

        public void DisplayMenu()
        {
            while (true)
            {
                Console.WriteLine("\nRecursive Algorithms");
                Console.WriteLine("1. Display Company Hierarchy");
                Console.WriteLine("2. Calculate Factorial");
                Console.WriteLine("3. Tower of Hanoi");
                Console.WriteLine("4. Exit");
                Console.Write("Enter choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var root = controller.GetRoot();
                        Console.WriteLine("\nCompany Hierarchy:\n");
                        controller.DisplayHierarchy(root);
                        break;

                    case "2":
                        Console.Write("Enter a number: ");
                        int n = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Factorial({n}) = {controller.Factorial(n)}");
                        break;

                    case "3":
                        Console.Write("Enter number of disks: ");
                        int disks = int.Parse(Console.ReadLine());
                        controller.TowerOfHanoi(disks, 'A', 'C', 'B');
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
    }
}
