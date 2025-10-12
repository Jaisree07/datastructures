using System;
using SocialGraphApp.Model;
using SocialGraphApp.View;

namespace SocialGraphApp.Controller
{
    public class GraphController
    {
        private UserGraph graph;
        private GraphView view;

        public GraphController(UserGraph graph, GraphView view)
        {
            this.graph = graph;
            this.view = view;
        }

        public void InitializeGraph()
        {
            // Hardcoded user IDs
            for (int i = 1; i <= 6; i++)
                graph.AddUser(i);

            // Hardcoded connections (directed graph)
            graph.AddConnection(1, 2, 2);
            graph.AddConnection(1, 3, 4);
            graph.AddConnection(2, 4, 1);
            graph.AddConnection(3, 4, 3);
            graph.AddConnection(4, 5, 2);
            graph.AddConnection(5, 6, 1);

            graph.BuildAdjacencyMatrix();
        }

        public void Run()
        {
            view.DisplayAdjacencyList(graph.AdjacencyList);
            view.DisplayAdjacencyMatrix(graph.AdjacencyMatrix, graph.Users);

            Console.Write("\nEnter start user ID: ");
            int start = int.Parse(Console.ReadLine());

            Console.Write("\nEnter destination user ID: ");
            int end = int.Parse(Console.ReadLine());

            var bfs = graph.BFS(start);
            view.DisplayTraversal("BFS", bfs);

            var dfs = graph.DFS(start);
            view.DisplayTraversal("DFS", dfs);

            var (path, dist) = graph.Dijkstra(start, end);
            view.DisplayShortestPath(path, dist);
        }
    }
}
