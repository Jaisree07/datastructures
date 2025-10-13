using System;
using System.IO;
using System.Collections.Generic;
using CircularLinkedListMovies.Model;

namespace CircularLinkedListMovies.Controller
{
    public class MovieController
    {
        public CircularLL list = new CircularLL();
        public static string[] SplitCsvLine(string line)
        {
            List<string> fields = new List<string>();
            bool insideQuotes = false;
            string current = "";

            for (int i=0; i<line.Length;i++)
            {
                char c=line[i];

                if (c=='"')
                {
                    insideQuotes = !insideQuotes; 
                }
                else if (c==',' && !insideQuotes)
                {
                    fields.Add(current.Trim());
                    current = "";
                }
                else
                {
                    current+= c;
                }
            }
            fields.Add(current.Trim());
            return fields.ToArray();
        }

        public void LoadData(string path)
        {
            foreach (var line in File.ReadAllLines(path))
            {
                if (line.StartsWith("Series_Title")) continue;
                var data = SplitCsvLine(line);
                if (data.Length < 6) continue;
                Movie m = new Movie()
                {
                    Title = data[0],
                    Year = int.TryParse(data[1], out int y)?y:0,
                    Genre = data[4],
                    IMDB = double.TryParse(data[5], out double d)?d:0
                };
                list.InsertLast(m);
            }
        }
    }
}
