using System;

namespace IMDbMoviesApp.Model
{
	public class Movie
	{
		public string Poster_Link { get; set; }
		public string Series_Title { get; set; }
		public int Released_Year { get; set; }
		public string Certificate { get; set; }
		public string Runtime { get; set; }
		public string Genre { get; set; }
		public double IMDB_Rating { get; set; }
		public string Overview { get; set; }
		public string Director { get; set; }
		public string Star1 { get; set; }
		public string Star2 { get; set; }
		public string Star3 { get; set; }
		public string Star4 { get; set; }
		public long No_of_Votes { get; set; }
		public string Gross { get; set; }

		public override string ToString()
		{
			return $"{Series_Title} ({Released_Year}) | Rating: {IMDB_Rating} | Genre: {Genre} | Director: {Director}";
		}
	}
}
