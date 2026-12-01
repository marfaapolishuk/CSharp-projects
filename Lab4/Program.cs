using Lab4;
using System;

namespace LibrarySystem
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Library library = new Library();

            library.AddBook(new Book(1, "Кобзар", "Тарас Шевченко"));
            library.AddBook(new Book(2, "Лісова пісня", "Леся Українка"));
            library.AddBook(new Book(3, "Тигролови", "Іван Багряний"));
            library.AddBook(new Book(4, "Захар Беркут", "Іван Франко"));

            library.AddReader(new Reader(1, "Олена"));
            library.AddReader(new Reader(2, "Андрій"));
            library.AddReader(new Reader(3, "Марія"));

            library.ShowAllBooks();
            library.ShowAllReaders();

            library.ShowAvailableBooks();

            library.BorrowBook(1, 1);

            library.ShowAvailableBooks();

            library.BorrowBook(2, 1);

            library.ShowBorrowedBooks();

            library.ReturnBook(2, 1);

            library.ReturnBook(1, 1);

            library.ShowAvailableBooks();

            library.ShowAllReaders();
        }
    }
}
