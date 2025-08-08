using System.Collections.Generic;
using System.Linq;

namespace QuanLySach_SOLID
{
    public class BookService : IBookService
    {
        private readonly List<Book> _books = new List<Book>();

        public BookService()
        {
            _books.Add(new Book("Lap Trinh C# Co Ban", "John Doe", "978-1484227756", 2017));
            _books.Add(new Book("Dac Nhan Tam", "Dale Carnegie", "978-0671723651", 1936));
        }

        public List<Book> GetAllBooks()
        {
            return _books;
        }

        public Book GetBookByISBN(string isbn)
        {
            return _books.FirstOrDefault(b => b.ISBN.Equals(isbn, System.StringComparison.OrdinalIgnoreCase));
        }

        public void AddBook(Book book)
        {
            _books.Add(book);
        }

        public void DeleteBook(Book book)
        {
            _books.Remove(book);
        }
    }
}