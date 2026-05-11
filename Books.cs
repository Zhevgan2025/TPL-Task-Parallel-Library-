using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parallel_Library
{
    public class Book
    {
        public string Name { get; set; } = "";

        public string Author { get; set; } = "";

        public int Year { get; set; } 

        public string Genre { get; set; } = "";

        public string Publisher { get; set; } = "";


        public Book()
        {
        }

        public Book(string name, string author, int year, string genre, string publisher)
        {
            Name = name;
            Author = author;
            Year = year;
            Genre = genre;
            Publisher = publisher;
        }

        public override string ToString()
        {
            return $"{Name}, {Author}, {Year}, {Genre}, {Publisher}";
        }

    }


}
