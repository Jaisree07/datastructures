using CircularLinkedListMovies.Controller;
using CircularLinkedListMovies.View; 

namespace CircularLinkedListMovies
{
    class Program
    {
        static void Main()
        {
            MovieController ctrl = new MovieController();
            ctrl.LoadData("movies.csv"); 
            MovieView view = new MovieView(ctrl);
            view.Menu();
        }
    }
}
