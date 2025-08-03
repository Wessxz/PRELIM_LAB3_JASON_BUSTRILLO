using System.Collections.Generic;

namespace PRELIM_LAB3_Bustrillo.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }

        public List<Book> BorrowedBooks { get; set; } = new List<Book>();
    }
}