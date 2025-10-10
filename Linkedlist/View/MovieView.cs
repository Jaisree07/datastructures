using System;

namespace IMDbMoviesApp.View
{
    public class MovieView
    {
        public void DisplayMessage(string message) => Console.WriteLine(message);

        public void DisplayMovie(object movie) => Console.WriteLine(movie);

        public int ShowMenu()
        {
            Console.WriteLine("\nIMDb Movie Linked List Menu");
            Console.WriteLine("1. Show All Movies");
            Console.WriteLine("2. Add Movie");
            Console.WriteLine("3. Update Movie");
            Console.WriteLine("4. Delete Movie");
            Console.WriteLine("5. Reverse List");
            Console.WriteLine("6. Top Rated Movie in Period");
            Console.WriteLine("7. Exit");
            Console.Write("Enter choice: ");
            int choice;
            int.TryParse(Console.ReadLine(), out choice);
            return choice;
        }
    }
}
