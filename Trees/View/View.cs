using System;
using Controllers;

namespace Views
{
    public class EmployeeView
    {
        private readonly BSTController controller;

        public EmployeeView(BSTController controller)
        {
            this.controller = controller;
        }

        public void DisplayMenu()
        {
            while (true)
            {
                Console.WriteLine("\nBST ");
                Console.WriteLine("1. In-Order Traversal");
                Console.WriteLine("2. Pre-Order Traversal");
                Console.WriteLine("3. Post-Order Traversal");
                Console.WriteLine("4. Search by EmployeeID");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        controller.InOrder();
                        break;
                    case "2":
                        controller.PreOrder();
                        break;
                    case "3":
                        controller.PostOrder();
                        break;
                    case "4":
                        Console.Write("Enter Employee ID to search: ");
                        int id = int.Parse(Console.ReadLine());
                        var emp = controller.Search(id);
                        Console.WriteLine(emp != null ? emp.ToString() : "Employee not found");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
    }
}
