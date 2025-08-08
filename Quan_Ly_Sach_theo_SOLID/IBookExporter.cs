using System.Collections.Generic;

namespace QuanLySach_SOLID
{
    public interface IBookExporter
    {
        void Export(List<Book> books);
    }
}