namespace IMDbMoviesApp.Model
{
    public class Node
    {
        public Movie Data { get; set; }
        public Node Next { get; set; }

        public Node(Movie data)
        {
            Data = data;
            Next = null;
        }
    }

    public class DoublyNode : Node
    {
        public DoublyNode Prev { get; set; }

        public DoublyNode(Movie data) : base(data)
        {
            Prev = null;
        }
    }
}
