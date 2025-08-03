using System.Collections.Generic;

namespace PRELIM_LAB3_Bustrillo.Models
{
    public class Author
    {
        public int AuthorId { get; set; }
        public string Name { get; set; }
        public string Biography { get; set; }

        public List<Book> Books { get; set; } = new List<Book>();
    }
}