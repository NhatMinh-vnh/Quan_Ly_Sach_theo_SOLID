namespace QuanLySach_SOLID
{
    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public int Year { get; set; }
        public string Status { get; set; }

        public Book(string title, string author, string isbn, int year)
        {
            this.Title = title;
            this.Author = author;
            this.ISBN = isbn;
            this.Year = year;
            this.Status = "Chua muon";
        }
    }
}