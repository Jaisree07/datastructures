using System;
using System.Collections.Generic;

namespace SocialGraphApp.View
{
    public class GraphView
    {
        public void DisplayAdjacencyList(Dictionary<int, List<(int, int)>> adj)
        {
            Console.WriteLine("\n--- Adjacency List ---");
            foreach (var kvp in adj)
            {
                Console.Write($"User {kvp.Key}: ");
                foreach (var (neighbor, weight) in kvp.Value)
                    Console.Write($"{neighbor}({weight}) ");
                Console.WriteLine();
            }
        }

        public void DisplayAdjacencyMatrix(int[,] matrix, List<int> users)
        {
            Console.WriteLine("\n--- Adjacency Matrix ---");
            Console.Write("     ");
            foreach (var u in users) Console.Write($"{u,3}");
            Console.WriteLine();

            for (int i = 0; i < users.Count; i++)
            {
                Console.Write($"{users[i],3}: ");
                for (int j = 0; j < users.Count; j++)
                    Console.Write($"{matrix[i, j],3}");
                Console.WriteLine();
            }
        }

        public void DisplayTraversal(string type, List<int> result)
        {
            Console.WriteLine($"\n{type} Traversal: {string.Join(" -> ", result)}");
        }

        public void DisplayShortestPath(List<int> path, int distance)
        {
            Console.WriteLine($"\n--- Dijkstra Shortest Path ---");
            Console.WriteLine($"Path: {string.Join(" -> ", path)}");
            Console.WriteLine($"Total Distance: {distance}");
        }
    }
}
