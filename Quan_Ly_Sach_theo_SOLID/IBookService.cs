using System.Collections.Generic;

namespace QuanLySach_SOLID
{
    public interface IBookService
    {
        List<Book> GetAllBooks();
        Book GetBookByISBN(string isbn);
        void AddBook(Book book);
        void DeleteBook(Book book);
    }
}