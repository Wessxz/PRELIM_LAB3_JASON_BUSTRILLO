namespace PRELIM_LAB3_Bustrillo.Models.ViewModels
{
    public class BookViewModel
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public PRELIM_LAB3_Bustrillo.Models.Genre Genre { get; set; }
        public string ISBN { get; set; }
        public string Availability { get; set; }
        public string BorrowerName { get; set; }
    }
}