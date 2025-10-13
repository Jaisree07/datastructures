namespace CircularLinkedListMovies.Model
{
    public class Node
    {
        public Movie Data;
        public Node Next;

        public Node(Movie movie)
        {
            Data = movie;
            Next = null;
        }
    }
}
