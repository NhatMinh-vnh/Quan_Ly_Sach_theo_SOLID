using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QuanLySach_SOLID
{
    public class CsvBookExporter : IBookExporter
    {
        public void Export(List<Book> books)
        {
            string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "danh_sach_sach.csv");
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Tieu De,Tac Gia,ISBN,Nam Xuat Ban,Trang Thai");
            foreach (var book in books)
            {
                sb.AppendLine($"{book.Title},{book.Author},{book.ISBN},{book.Year},{book.Status}");
            }
            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
            Console.WriteLine($"=> Da xuat file CSV thanh cong tai duong dan: {filePath}");
        }
    }
}