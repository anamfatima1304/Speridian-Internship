using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQQueries
{
    public class Book
    {
        public int BookId { get; set; }

        private string _title = "";
        public string Title
        {
            get
            {
                Console.WriteLine($"[Getter] Accessing Title: {_title}");
                return _title;
            }
            set => _title = value;
        }

        private string _genre = "";
        public string Genre
        {
            get
            {
                Console.WriteLine($"[Getter] Accessing Genre: {_genre} for Title: {_title}");
                return _genre;
            }
            set => _genre = value;
        }

        public decimal Price { get; set; }
        public int AuthorId { get; set; }
        public Author? Author { get; set; }
        public ICollection<Order>? Orders { get; set; }

        public override string ToString()
        {
            return $"From Query: {Title} - {Genre}";
        }
    }

}
