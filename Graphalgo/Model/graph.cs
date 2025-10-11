using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace RoutingApp.Models
{
    public class Graph
    {
        private readonly Dictionary<string, List<Route>> adj = new Dictionary<string, List<Route>>(StringComparer.OrdinalIgnoreCase);

        public void AddEdge(Route r)
        {
            if (r == null || string.IsNullOrWhiteSpace(r.SourceAirportId) || string.IsNullOrWhiteSpace(r.DestinationAirportId))
                return;

            if (!adj.TryGetValue(r.SourceAirportId, out var list))
            {
                list = new List<Route>();
                adj[r.SourceAirportId] = list;
            }
            list.Add(r);

            if (!adj.ContainsKey(r.DestinationAirportId))
                adj[r.DestinationAirportId] = new List<Route>();
        }

        public IEnumerable<string> Nodes => adj.Keys;
        public IEnumerable<Route> GetEdgesFrom(string airportId)
        {
            if (adj.TryGetValue(airportId, out var list)) return list;
            return Enumerable.Empty<Route>();
        }

        public int NodeCount => adj.Count;
        public int EdgeCount => adj.Values.Sum(l => l.Count);

        public static Graph LoadFromCsv(string path, int limit = int.MaxValue)
        {
            var g = new Graph();
            using var reader = new StreamReader(path);
            string header = reader.ReadLine();
            if (header == null) return g;

            int count = 0;
            string line;
            while ((line = reader.ReadLine()) != null && count < limit)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var cols = SplitCsvLine(line);
                if (cols.Length < 9) continue;

                var route = new Route
                {
                    Airline = cols[0].Trim(),
                    AirlineId = cols[1].Trim(),
                    SourceAirport = cols[2].Trim(),
                    SourceAirportId = cols[3].Trim(),
                    DestinationAirport = cols[4].Trim(),
                    DestinationAirportId = cols[5].Trim(),
                    Codeshare = cols[6].Trim(),
                    Equipment = cols[8].Trim()
                };


                if (!int.TryParse(cols[7].Trim(), out int stops))
                    stops = 0;
                route.Stops = Math.Max(0, stops);

                g.AddEdge(route);
                count++;
            }
            return g;
        }
        private static string[] SplitCsvLine(string line)
        {
            var values = new List<string>();
            bool inQuotes = false;
            var current = new System.Text.StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    values.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }
            values.Add(current.ToString());
            return values.ToArray();
        }
    }
}
