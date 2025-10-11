using System;
using System.Collections.Generic;
using RoutingApp.Models;

namespace RoutingApp.Views
{
    public class RouteView
    {
        public void DisplaySummary(Graph g)
        {
            Console.WriteLine($"Graph: {g.NodeCount} airports, {g.EdgeCount} routes\n");
        }

        public void DisplayPath(string title, double distance, List<string> path)
        {
            Console.WriteLine($"\n{title}");
            if (path == null || path.Count == 0 || double.IsInfinity(distance))
            {
                Console.WriteLine("No route found");
                return;
            }

            Console.WriteLine($"Total weight (stops): {distance}");
            Console.WriteLine("Route: " + string.Join(" -> ", path));
        }

        public void DisplayRoutesFrom(Graph g, string airportId)
        {
            Console.WriteLine($"\nRoutes out of {airportId}:");
            foreach (var r in g.GetEdgesFrom(airportId))
                Console.WriteLine($"  {r.SourceAirportId} -> {r.DestinationAirportId} (stops={r.Stops}, airline={r.Airline})");
        }
    }
}
