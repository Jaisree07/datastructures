using System;
using System.Collections.Generic;
using System.Linq;
using RoutingApp.Models;

namespace RoutingApp.Controllers
{
    public class RoutingController
    {
        private Graph graph;

        public RoutingController(Graph g)
        {
            graph = g ?? throw new ArgumentNullException(nameof(g));
        }

        public (double distance, List<string> path) Dijkstra(string sourceId, string targetId)
        {
            if (string.IsNullOrWhiteSpace(sourceId) || string.IsNullOrWhiteSpace(targetId))
                return (double.PositiveInfinity, new List<string>());

            var dist = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            var prev = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var node in graph.Nodes)
                dist[node] = double.PositiveInfinity;
            if (!dist.ContainsKey(sourceId) || !dist.ContainsKey(targetId))
                return (double.PositiveInfinity, new List<string>());

            dist[sourceId] = 0;

            var pq = new MinPriorityQueue();
            pq.Enqueue(sourceId, 0);

            while (pq.Count > 0)
            {
                var (u, d) = pq.Dequeue();
                if (visited.Contains(u)) continue;
                visited.Add(u);

                if (u.Equals(targetId, StringComparison.OrdinalIgnoreCase))
                    break;

                foreach (var edge in graph.GetEdgesFrom(u))
                {
                    var v = edge.DestinationAirportId;
                    double alt = dist[u] + edge.Weight;
                    if (alt < (dist.ContainsKey(v) ? dist[v] : double.PositiveInfinity))
                    {
                        dist[v] = alt;
                        prev[v] = u;
                        pq.Enqueue(v, alt);
                    }
                }
            }

            if (!dist.ContainsKey(targetId) || double.IsInfinity(dist[targetId]))
                return (double.PositiveInfinity, new List<string>());

            var path = ReconstructPath(prev, sourceId, targetId);
            return (dist[targetId], path);
        }
        public (double distance, List<string> path) AStar(string sourceId, string targetId, Func<string, string, double> heuristic)
        {
            if (heuristic == null) heuristic = (a, b) => 0.0;

            var gScore = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase); 
            var fScore = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase); 
            var prev = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var closed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var node in graph.Nodes)
            {
                gScore[node] = double.PositiveInfinity;
                fScore[node] = double.PositiveInfinity;
            }

            if (!gScore.ContainsKey(sourceId) || !gScore.ContainsKey(targetId))
                return (double.PositiveInfinity, new List<string>());

            gScore[sourceId] = 0;
            fScore[sourceId] = heuristic(sourceId, targetId);

            var open = new MinPriorityQueue();
            open.Enqueue(sourceId, fScore[sourceId]);

            while (open.Count > 0)
            {
                var (current, _) = open.Dequeue();
                if (current.Equals(targetId, StringComparison.OrdinalIgnoreCase))
                {
                    var path = ReconstructPath(prev, sourceId, targetId);
                    return (gScore[targetId], path);
                }

                closed.Add(current);

                foreach (var edge in graph.GetEdgesFrom(current))
                {
                    var neighbor = edge.DestinationAirportId;
                    if (closed.Contains(neighbor)) continue;

                    double tentativeG = gScore[current] + edge.Weight;
                    if (tentativeG < gScore[neighbor])
                    {
                        prev[neighbor] = current;
                        gScore[neighbor] = tentativeG;
                        fScore[neighbor] = tentativeG + heuristic(neighbor, targetId);
                        open.Enqueue(neighbor, fScore[neighbor]);
                    }
                }
            }

            return (double.PositiveInfinity, new List<string>());
        }

        private static List<string> ReconstructPath(Dictionary<string, string> prev, string start, string target)
        {
            var path = new List<string>();
            string u = target;
            while (!string.IsNullOrEmpty(u) && !u.Equals(start, StringComparison.OrdinalIgnoreCase))
            {
                path.Add(u);
                if (!prev.TryGetValue(u, out u)) { path.Clear(); return path; } // no path
            }
            if (!string.IsNullOrEmpty(u)) path.Add(start);
            path.Reverse();
            return path;
        }
        private class MinPriorityQueue
        {
            private readonly List<(string key, double priority)> heap = new List<(string, double)>();

            public int Count => heap.Count;

            public void Enqueue(string key, double priority)
            {
                heap.Add((key, priority));
                SiftUp(heap.Count - 1);
            }

            public (string key, double priority) Dequeue()
            {
                if (heap.Count == 0) return (null, double.PositiveInfinity);
                var root = heap[0];
                var last = heap[heap.Count - 1];
                heap.RemoveAt(heap.Count - 1);
                if (heap.Count > 0)
                {
                    heap[0] = last;
                    SiftDown(0);
                }
                return root;
            }

            private void SiftUp(int i)
            {
                while (i > 0)
                {
                    int parent = (i - 1) >> 1;
                    if (heap[parent].priority <= heap[i].priority) break;
                    var tmp = heap[parent];
                    heap[parent] = heap[i];
                    heap[i] = tmp;
                    i = parent;
                }
            }

            private void SiftDown(int i)
            {
                int n = heap.Count;
                while (true)
                {
                    int left = 2 * i + 1;
                    int right = left + 1;
                    int smallest = i;

                    if (left < n && heap[left].priority < heap[smallest].priority) smallest = left;
                    if (right < n && heap[right].priority < heap[smallest].priority) smallest = right;
                    if (smallest == i) break;

                    var tmp = heap[i];
                    heap[i] = heap[smallest];
                    heap[smallest] = tmp;
                    i = smallest;
                }
            }
        }
    }
}
