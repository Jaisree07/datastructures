using System;
using CircularLinkedListMovies.Controller;
using CircularLinkedListMovies.Model;

namespace CircularLinkedListMovies.View
{
    public class MovieView   
    {
        private MovieController ctrl;

        public MovieView(MovieController c) { ctrl = c; }

        public void Menu()
        {
            while (true)
            {
                Console.WriteLine("\nCircular List");
                Console.WriteLine("1. Display");
                Console.WriteLine("2. Insert");
                Console.WriteLine("3. Delete");
                Console.WriteLine("4. Traverse");
                Console.WriteLine("5. Search");
                Console.WriteLine("6. Exit");
                Console.Write("Choice: ");
                string ch = Console.ReadLine();

                switch (ch)
                {
                    case "1": ctrl.list.Display(); break;
                    case "2":
                        Console.Write("Title: "); string t = Console.ReadLine();
                        Console.Write("Year: "); int y = int.Parse(Console.ReadLine());
                        Console.Write("Genre: "); string g = Console.ReadLine();
                        Console.Write("IMDB: "); double i = double.Parse(Console.ReadLine());
                        Movie m = new Movie() { Title = t, Year = y, Genre = g, IMDB = i };
                        Console.Write("Position (1-begin, 2-middle, 3-end): "); int pos = int.Parse(Console.ReadLine());
                        if (pos == 1) ctrl.list.InsertFirst(m);
                        else if (pos == 2) { Console.Write("Enter position number: "); int p = int.Parse(Console.ReadLine()); ctrl.list.InsertAt(m, p); }
                        else ctrl.list.InsertLast(m);
                        ctrl.list.Display();
                        break;
                    case "3":
                        Console.Write("Enter title to delete: "); string d = Console.ReadLine();
                        ctrl.list.Delete(d);
                        ctrl.list.Display();
                        break;
                    case "4":
                        ctrl.list.Traverse();
                        break;
                    case "5":
                        Console.Write("Enter title to search: "); string s = Console.ReadLine();
                        Movie found = ctrl.list.Search(s);
                        if (found != null) Console.WriteLine("Found: " + found);
                        else Console.WriteLine("Movie not found!");
                        break;
                    case "6": return;
                    default: Console.WriteLine("Invalid choice"); break;
                }
            }
        }
    }
}
