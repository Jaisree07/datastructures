using System;
using DynamicProgrammingApp.Controller;

namespace DynamicProgrammingApp.View
{
    public class ConsoleView
    {
        private readonly DPController controller;

        public ConsoleView(DPController controller)
        {
            this.controller = controller;
        }

        public void DisplayMenu()
        {
            while (true)
            {
                Console.WriteLine("1. Knapsack (Resource Allocation)");
                Console.WriteLine("2. Longest Common Subsequence (Text Similarity)");
                Console.WriteLine("3. Exit");
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter max resources available: ");
                        int capacity = int.Parse(Console.ReadLine());
                        int maxVotes = controller.Knapsack(capacity);
                        Console.WriteLine($"\nMaximum Votes Achievable = {maxVotes}");
                        break;

                    case "2":
                        Console.Write("Enter first text: ");
                        string s1 = Console.ReadLine();
                        Console.Write("Enter second text: ");
                        string s2 = Console.ReadLine();
                        int lcs = controller.LCS(s1, s2);
                        Console.WriteLine($"\nLongest Common Subsequence Length = {lcs}");
                        break;

                    case "3":
                        return;

                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }
            }
        }
    }
}
