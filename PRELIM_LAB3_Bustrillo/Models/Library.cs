using System.Collections.Generic;

namespace PRELIM_LAB3_Bustrillo.Models
{
    public class Library
    {
        public int LibraryId { get; set; }
        public string Location { get; set; }

        public List<Book> Books { get; set; } = new List<Book>();
    }
}