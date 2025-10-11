using System;
using RoutingApp.Models;
using RoutingApp.Controllers;
using RoutingApp.Views;

namespace RoutingApp
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("RoutingApp — Dijkstra & A* demo\n");

            string csvPath = "routes.csv";

            var graph = Graph.LoadFromCsv(csvPath);
            var controller = new RoutingController(graph);
            var view = new RouteView();

            view.DisplaySummary(graph);

            Console.Write("Enter source airport id: ");
            var source = Console.ReadLine()?.Trim();
            Console.Write("Enter destination airport id: ");
            var dest = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(dest))
            {
                Console.WriteLine("Source/destination required. Exiting.");
                return;
            }
            var (dDist, dPath) = controller.Dijkstra(source, dest);
            view.DisplayPath("Dijkstra (shortest by stops)", dDist, dPath);
            Func<string, string, double> heuristic = (node, target) => 0.0;
            var (aDist, aPath) = controller.AStar(source, dest, heuristic);
            view.DisplayPath("A*:", aDist, aPath);
        }
    }
}
