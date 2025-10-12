using System;
using System.Collections.Generic;

namespace SocialGraphApp.Model
{
    public class UserGraph
    {
        public List<int> Users { get; set; } = new List<int>();
        public Dictionary<int, List<(int, int)>> AdjacencyList { get; set; } = new Dictionary<int, List<(int, int)>>();
        public int[,] AdjacencyMatrix { get; set; }

        public void AddUser(int id)
        {
            if (!Users.Contains(id))
                Users.Add(id);
        }

        public void AddConnection(int from, int to, int weight = 1)
        {
            if (!AdjacencyList.ContainsKey(from))
                AdjacencyList[from] = new List<(int, int)>();

            AdjacencyList[from].Add((to, weight));
        }

        public void BuildAdjacencyMatrix()
        {
            int n = Users.Count;
            AdjacencyMatrix = new int[n, n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    AdjacencyMatrix[i, j] = 0;

            foreach (var from in AdjacencyList)
            {
                foreach (var (to, weight) in from.Value)
                {
                    int i = Users.IndexOf(from.Key);
                    int j = Users.IndexOf(to);
                    AdjacencyMatrix[i, j] = weight;
                }
            }
        }

        // BFS Traversal
        public List<int> BFS(int start)
        {
            var visited = new HashSet<int>();
            var queue = new Queue<int>();
            var result = new List<int>();

            queue.Enqueue(start);
            visited.Add(start);

            while (queue.Count > 0)
            {
                int current = queue.Dequeue();
                result.Add(current);

                if (AdjacencyList.ContainsKey(current))
                {
                    foreach (var (neighbor, _) in AdjacencyList[current])
                    {
                        if (!visited.Contains(neighbor))
                        {
                            visited.Add(neighbor);
                            queue.Enqueue(neighbor);
                        }
                    }
                }
            }
            return result;
        }

        // DFS Traversal
        public List<int> DFS(int start)
        {
            var visited = new HashSet<int>();
            var result = new List<int>();
            DFSUtil(start, visited, result);
            return result;
        }

        private void DFSUtil(int current, HashSet<int> visited, List<int> result)
        {
            visited.Add(current);
            result.Add(current);

            if (AdjacencyList.ContainsKey(current))
            {
                foreach (var (neighbor, _) in AdjacencyList[current])
                {
                    if (!visited.Contains(neighbor))
                        DFSUtil(neighbor, visited, result);
                }
            }
        }

        // Dijkstra Algorithm
        public (List<int> path, int distance) Dijkstra(int source, int destination)
        {
            var dist = new Dictionary<int, int>();
            var prev = new Dictionary<int, int>();
            var pq = new SortedSet<(int distance, int node)>();

            foreach (var user in Users)
            {
                dist[user] = int.MaxValue;
                prev[user] = -1;
            }

            dist[source] = 0;
            pq.Add((0, source));

            while (pq.Count > 0)
            {
                var (currentDist, current) = pq.Min;
                pq.Remove(pq.Min);

                if (current == destination) break;

                if (AdjacencyList.ContainsKey(current))
                {
                    foreach (var (neighbor, weight) in AdjacencyList[current])
                    {
                        int newDist = currentDist + weight;
                        if (newDist < dist[neighbor])
                        {
                            pq.Remove((dist[neighbor], neighbor));
                            dist[neighbor] = newDist;
                            prev[neighbor] = current;
                            pq.Add((newDist, neighbor));
                        }
                    }
                }
            }

            var path = new List<int>();
            for (int at = destination; at != -1; at = prev[at])
                path.Insert(0, at);

            return (path, dist[destination]);
        }
    }
}
