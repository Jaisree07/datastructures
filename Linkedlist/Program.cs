using System;
using IMDbMoviesApp.View;
using IMDbMoviesApp.Controller;
using IMDbMoviesApp.Model;

namespace IMDbMoviesApp
{
    class Program
    {
        static void Main()
        {
            MovieView view = new MovieView();
            Console.WriteLine("Choose Linked List Type:");
            Console.WriteLine("1. Singly Linked List");
            Console.WriteLine("2. Doubly Linked List");
            Console.WriteLine("3. Circular Linked List");
            Console.Write("Enter choice: ");
            int listChoice;
            int.TryParse(Console.ReadLine(), out listChoice);
            SinglyLinkedList sll = null;
            DoublyLinkedList dll = null;
            CircularLinkedList cll = null;
            string currentListName = "";

            switch (listChoice)
            {
                case 1:
                    sll = new SinglyLinkedList();
                    currentListName = "Singly Linked List";
                    break;
                case 2:
                    dll = new DoublyLinkedList();
                    currentListName = "Doubly Linked List";
                    break;
                case 3:
                    cll = new CircularLinkedList();
                    currentListName = "Circular Linked List";
                    break;
                default:
                    Console.WriteLine("Default Singly Linked List");
                    sll = new SinglyLinkedList();
                    currentListName = "Singly Linked List";
                    break;
            }
            Console.WriteLine($"You are using: {currentListName}");

            MovieController controller = new MovieController(view, sll, dll, cll);
            controller.LoadMoviesFromCSV("movies.csv");

            bool exit = false;
            while (!exit)
            {
                int choice = view.ShowMenu();
                switch (choice)
                {
                    case 1: 
                        view.DisplayMessage("\nAll Movies:");
                        if (sll != null) sll.Display();
                        else if (dll != null) dll.DisplayForward();
                        else if (cll != null) cll.Display();
                        break;

                    case 2: 
                        Movie newMovie = new Movie();
                        Console.Write("Enter Movie Title: ");
                        newMovie.Series_Title = Console.ReadLine();
                        Console.Write("Enter Release Year: ");
                        int.TryParse(Console.ReadLine(), out int year);
                        newMovie.Released_Year = year;
                        Console.Write("Enter Genre: ");
                        newMovie.Genre = Console.ReadLine();
                        Console.Write("Enter Director: ");
                        newMovie.Director = Console.ReadLine();
                        Console.Write("Enter IMDB Rating: ");
                        double.TryParse(Console.ReadLine(), out double rating);
                        newMovie.IMDB_Rating = rating;

                        if (sll != null) sll.Insert(newMovie);
                        else if (dll != null) dll.Insert(newMovie);
                        else if (cll != null) cll.Insert(newMovie);

                        view.DisplayMessage("Movie Added Successfully");
                        break;

                    case 3: 
                        Console.Write("Enter Movie Title to Update: ");
                        string oldTitle = Console.ReadLine();
                        Movie updatedMovie = new Movie();
                        Console.Write("Enter New Title: ");
                        updatedMovie.Series_Title = Console.ReadLine();
                        Console.Write("Enter New Release Year: ");
                        int.TryParse(Console.ReadLine(), out int newYear);
                        updatedMovie.Released_Year = newYear;
                        Console.Write("Enter New Genre: ");
                        updatedMovie.Genre = Console.ReadLine();
                        Console.Write("Enter New Director: ");
                        updatedMovie.Director = Console.ReadLine();
                        Console.Write("Enter New IMDB Rating: ");
                        double.TryParse(Console.ReadLine(), out double newRating);
                        updatedMovie.IMDB_Rating = newRating;

                        if (sll != null) sll.Update(oldTitle, updatedMovie);
                        else view.DisplayMessage("Update not supported for this list type."); 
                        break;

                    case 4: 
                        Console.Write("Enter Movie Title to Delete: ");
                        string delTitle = Console.ReadLine();
                        if (sll != null) sll.Delete(delTitle);
                        else view.DisplayMessage("Delete not supported for this list type."); 
                        view.DisplayMessage("Movie Deleted Successfully!");
                        break;

                    case 5: 
                        if (sll != null) sll.Reverse();
                        else view.DisplayMessage("Reverse not supported for this list type."); 
                        view.DisplayMessage("Movie List Reversed!");
                        break;

                    case 6: 
                        Console.Write("Enter Start Year: ");
                        int.TryParse(Console.ReadLine(), out int startYear);
                        Console.Write("Enter End Year: ");
                        int.TryParse(Console.ReadLine(), out int endYear);
                        if (sll != null) sll.FindTopRated(startYear, endYear);
                        else view.DisplayMessage("Top Rated search not supported for this list type."); // Can implement for DLL & CLL
                        break;

                    case 7: 
                        exit = true;
                        break;

                    default:
                        view.DisplayMessage("Invalid Choice");
                        break;
                }
            }

            view.DisplayMessage("Exit");
        }
    }
}
