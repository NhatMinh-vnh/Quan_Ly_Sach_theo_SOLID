using System;
using System.Collections.Generic;

namespace QuanLySach_SOLID
{
    public class BookUI
    {
        private readonly IBookService _bookService;

        public BookUI(IBookService bookService)
        {
            _bookService = bookService;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n--- CHUONG TRINH QUAN LY SACH (SOLID) ---");
                Console.WriteLine("1. Hien thi tat ca sach");
                Console.WriteLine("2. Them sach moi");
                Console.WriteLine("3. Cap nhat thong tin sach");
                Console.WriteLine("4. Xoa sach");
                Console.WriteLine("5. Xuat danh sach ra file CSV");
                Console.WriteLine("6. Thoat");
                Console.Write("Moi ban chon chuc nang: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": DisplayAllBooks(); break;
                    case "2": DisplayAddBookScreen(); break;
                    case "3": DisplayUpdateBookScreen(); break;
                    case "4": DisplayDeleteBookScreen(); break;
                    case "5": DisplayExportScreen(); break;
                    case "6": return;
                    default: Console.WriteLine("Lua chon khong hop le. Vui long chon lai."); break;
                }
                Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        private void DisplayAllBooks()
        {
            Console.WriteLine("\n--- DANH SACH TAT CA SACH ---");
            var books = _bookService.GetAllBooks();
            HienThiBang(books);
        }

        private void DisplayAddBookScreen()
        {
            Console.WriteLine("\n--- THEM SACH MOI ---");
            Console.Write("Nhap ten sach: ");
            string title = Console.ReadLine();
            Console.Write("Nhap ten tac gia: ");
            string author = Console.ReadLine();
            Console.Write("Nhap ma ISBN: ");
            string isbn = Console.ReadLine();
            Console.Write("Nhap nam xuat ban: ");
            int.TryParse(Console.ReadLine(), out int year);
            var newBook = new Book(title, author, isbn, year);
            _bookService.AddBook(newBook);
            Console.WriteLine("=> Them sach thanh cong!");
        }

        private void DisplayUpdateBookScreen()
        {
            Console.WriteLine("\n--- CAP NHAT THONG TIN SACH ---");
            Console.Write("Nhap ISBN cua sach can cap nhat: ");
            string isbn = Console.ReadLine();

            // 1. Yêu cầu service tìm sách
            var bookToUpdate = _bookService.GetBookByISBN(isbn);

            // Kiểm tra nếu không tìm thấy sách
            if (bookToUpdate == null)
            {
                Console.WriteLine("=> Khong tim thay sach voi ISBN nay.");
                return; // Kết thúc chức năng
            }

            // 2. Hiển thị thông tin sách hiện tại dưới dạng bảng
            Console.WriteLine("\nThong tin hien tai cua sach:");
            HienThiBang(new List<Book> { bookToUpdate });

            // 3. Yêu cầu người dùng nhập thông tin mới
            Console.WriteLine("\nMoi nhap thong tin moi (an Enter de bo qua khong cap nhat):");

            // Cập nhật Tên sách
            Console.Write("Nhap ten sach moi: ");
            string newTitle = Console.ReadLine();
            if (!string.IsNullOrEmpty(newTitle))
            {
                bookToUpdate.Title = newTitle;
            }

            // Cập nhật Tác giả
            Console.Write("Nhap ten tac gia moi: ");
            string newAuthor = Console.ReadLine();
            if (!string.IsNullOrEmpty(newAuthor))
            {
                bookToUpdate.Author = newAuthor;
            }

            // Cập nhật Năm xuất bản
            Console.Write("Nhap nam xuat ban moi: ");
            string newYearStr = Console.ReadLine();
            if (!string.IsNullOrEmpty(newYearStr))
            {
                if (int.TryParse(newYearStr, out int newYear))
                {
                    bookToUpdate.Year = newYear;
                }
                else
                {
                    Console.WriteLine("=> Nam nhap vao khong hop le. Thuoc tinh nay se khong duoc cap nhat.");
                }
            }

            // Cập nhật Trạng thái với lựa chọn
            Console.WriteLine("Chon trang thai moi:");
            Console.WriteLine(" 1. Da muon");
            Console.WriteLine(" 2. Chua muon");
            Console.Write("Lua chon cua ban (an Enter hoac so khac de bo qua): ");
            string statusChoice = Console.ReadLine();

            if (statusChoice == "1")
            {
                bookToUpdate.Status = "Da muon";
            }
            else if (statusChoice == "2")
            {
                bookToUpdate.Status = "Chua muon";
            }

            Console.WriteLine("\n=> Cap nhat thong tin sach thanh cong!");
        }

        private void DisplayDeleteBookScreen()
        {
            Console.WriteLine("\n--- XOA SACH ---");
            Console.Write("Nhap ISBN cua sach can xoa: ");
            string isbn = Console.ReadLine();
            var bookToDelete = _bookService.GetBookByISBN(isbn);
            if (bookToDelete == null)
            {
                Console.WriteLine("=> Khong tim thay sach voi ISBN nay.");
                return;
            }
            Console.WriteLine("Ban co chac chan muon xoa sach nay? (Y/N)");
            HienThiBang(new List<Book> { bookToDelete });
            string confirmation = Console.ReadLine();
            if (confirmation.ToUpper() == "Y")
            {
                _bookService.DeleteBook(bookToDelete);
                Console.WriteLine("=> Xoa sach thanh cong!");
            }
            else
            {
                Console.WriteLine("=> Da huy hanh dong xoa.");
            }
        }

        private void DisplayExportScreen()
        {
            Console.WriteLine("\n--- XUAT DANH SACH SACH ---");
            IBookExporter exporter = new CsvBookExporter();
            var books = _bookService.GetAllBooks();
            exporter.Export(books);
        }

        private void HienThiBang(List<Book> books)
        {
            if (books == null || books.Count == 0)
            {
                Console.WriteLine("Khong co sach nao de hien thi.");
                return;
            }
            Console.WriteLine("{0, -40} | {1, -25} | {2, -15} | {3, -7} | {4, -15}", "Tieu De", "Tac Gia", "ISBN", "Nam XB", "Trang Thai");
            Console.WriteLine(new string('-', 110));
            foreach (var book in books)
            {
                Console.WriteLine("{0, -40} | {1, -25} | {2, -15} | {3, -7} | {4, -15}", book.Title, book.Author, book.ISBN, book.Year, book.Status);
            }
        }
    }
}