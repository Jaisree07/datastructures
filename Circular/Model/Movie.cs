namespace CircularLinkedListMovies.Model
{
    public class Movie
    {
        public string Title { get; set; }
        public int Year { get; set; }
        public string Genre { get; set; }
        public double IMDB { get; set; }

        public override string ToString()
        {
            return $"{Title} | {Year} | {Genre} | IMDB: {IMDB}";
        }
    }
}
