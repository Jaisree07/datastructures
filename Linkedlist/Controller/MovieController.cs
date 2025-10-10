using System;
using System.IO;
using System.Globalization;
using IMDbMoviesApp.Model;
using IMDbMoviesApp.View;

namespace IMDbMoviesApp.Controller
{
    public class MovieController
    {
        private MovieView view;
        private SinglyLinkedList sll;
        private DoublyLinkedList dll;
        private CircularLinkedList cll;

        public MovieController(MovieView view, SinglyLinkedList sll = null, DoublyLinkedList dll = null, CircularLinkedList cll = null)
        {
            this.view = view;
            this.sll = sll;
            this.dll = dll;
            this.cll = cll;
        }

        public void LoadMoviesFromCSV(string filePath)
        {
            if (!File.Exists(filePath))
            {
                view.DisplayMessage("CSV file not found!");
                return;
            }

            var lines = File.ReadAllLines(filePath);
            for (int i = 1; i < lines.Length; i++) 
            {
                var fields = SplitCSVLine(lines[i]);
                if (fields.Length < 16) continue;

                try
                {
                    var movie = new Movie
                    {
                        Poster_Link = fields[0],
                        Series_Title = fields[1],
                        Released_Year = int.Parse(fields[2]),
                        Certificate = fields[3],
                        Runtime = fields[4],
                        Genre = fields[5],
                        IMDB_Rating = double.Parse(fields[6], CultureInfo.InvariantCulture),
                        Overview = fields[7],
                        Director = fields[9],
                        Star1 = fields[10],
                        Star2 = fields[11],
                        Star3 = fields[12],
                        Star4 = fields[13],
                        No_of_Votes = long.Parse(fields[14].Replace(",", "")),
                        Gross = fields[15]
                    };

                    if (sll != null) sll.Insert(movie);
                    else if (dll != null) dll.Insert(movie);
                    else if (cll != null) cll.Insert(movie);
                }
                catch
                {
                    view.DisplayMessage($"Skipping invalid line {i + 1} in CSV.");
                }
            }
        }

        private string[] SplitCSVLine(string line)
        {
            var values = new System.Collections.Generic.List<string>();
            bool inQuotes = false;
            string val = "";

            foreach (char c in line)
            {
                if (c == '"') inQuotes = !inQuotes;
                else if (c == ',' && !inQuotes)
                {
                    values.Add(val);
                    val = "";
                }
                else val += c;
            }
            values.Add(val);
            return values.ToArray();
        }

        public void ShowAllMovies()
        {
            if (sll != null) sll.Display();
            else if (dll != null) dll.DisplayForward();
            else if (cll != null) cll.Display();
            else view.DisplayMessage("No linked list selected.");
        }

       
        public void AddMovie(Movie movie)
        {
            if (sll != null) sll.Insert(movie);
            else if (dll != null) dll.Insert(movie);
            else if (cll != null) cll.Insert(movie);
            else view.DisplayMessage("No linked list selected.");
        }

        public void RemoveMovie(string title)
        {
            if (sll != null) sll.Delete(title);
            else view.DisplayMessage("Delete operation is currently implemented only for Singly Linked List.");
        }

        public void UpdateMovie(string title, Movie updatedMovie)
        {
            if (sll != null) sll.Update(title, updatedMovie);
            else view.DisplayMessage("Update operation is currently implemented only for Singly Linked List.");
        }

     
        public void ReverseMovies()
        {
            if (sll != null) sll.Reverse();
            else view.DisplayMessage("Reverse operation is currently implemented only for Singly Linked List.");
        }

        public void TopRatedMovie(int startYear, int endYear)
        {
            if (sll != null) sll.FindTopRated(startYear, endYear);
            else view.DisplayMessage("Top rated search is currently implemented only for Singly Linked List.");
        }
    }
}
