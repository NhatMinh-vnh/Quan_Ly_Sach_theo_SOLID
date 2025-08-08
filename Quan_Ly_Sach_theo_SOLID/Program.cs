using System;

namespace QuanLySach_SOLID
{
    class Program
    {
        static void Main(string[] args)
        {
            // "Nha may lap rap" ung dung
            IBookService bookService = new BookService();
            BookUI bookUI = new BookUI(bookService);
            bookUI.Run();
        }
    }
}