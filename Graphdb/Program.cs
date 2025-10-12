using SocialGraphApp.Model;
using SocialGraphApp.Controller;
using SocialGraphApp.View;

namespace SocialGraphApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var graph = new UserGraph();
            var view = new GraphView();
            var controller = new GraphController(graph, view);

            controller.InitializeGraph();
            controller.Run();
        }
    }
}
