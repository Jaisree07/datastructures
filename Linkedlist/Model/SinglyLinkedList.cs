using System;

namespace Linkedlist.Model
{
    public class SinglyLinkedList
    {
        private Node head;

        public void Insert(Movie movie)
        {
            Node newNode = new Node(movie);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node temp = head;
                while (temp.Next != null)
                    temp = temp.Next;
                temp.Next = newNode;
            }
        }

        public void Display()
        {
            Node temp = head;
            while (temp != null)
            {
                Console.WriteLine(temp.Data);
                temp = temp.Next;
            }
        }

        public void Delete(string title)
        {
            if (head == null) return;

            if (head.Data.Series_Title.Equals(title, StringComparison.OrdinalIgnoreCase))
            {
                head = head.Next;
                return;
            }

            Node temp = head;
            while (temp.Next != null && !temp.Next.Data.Series_Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                temp = temp.Next;

            if (temp.Next != null)
                temp.Next = temp.Next.Next;
        }

        public void Update(string title, Movie updatedMovie)
        {
            Node temp = head;
            while (temp != null)
            {
                if (temp.Data.Series_Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    temp.Data = updatedMovie;
                    return;
                }
                temp = temp.Next;
            }
        }

        public void Reverse()
        {
            Node prev = null, current = head, next = null;
            while (current != null)
            {
                next = current.Next;
                current.Next = prev;
                prev = current;
                current = next;
            }
            head = prev;
        }

        public void FindTopRated(int startYear, int endYear)
        {
            Node temp = head;
            double maxRating = double.MinValue;
            Node topMovie = null;

            while (temp != null)
            {
                if (temp.Data.Released_Year >= startYear && temp.Data.Released_Year <= endYear)
                {
                    if (temp.Data.IMDB_Rating > maxRating)
                    {
                        maxRating = temp.Data.IMDB_Rating;
                        topMovie = temp;
                    }
                }
                temp = temp.Next;
            }

            if (topMovie != null)
                Console.WriteLine("Top Rated Movie: " + topMovie.Data);
            else
                Console.WriteLine("No movies found in this period.");
        }
    }
}
