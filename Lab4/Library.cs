namespace Lab4
{
    internal class Library
    {
        private List<Book> books = new List<Book>();

        private List<Reader> readers = new List<Reader>();

        public void AddBook(Book book)
        {
            if (book == null)
            {
                Console.WriteLine("Помилка: книга не може бути порожньою.");
                return;
            }

            foreach (Book b in books)
            {
                if (b.ID == book.ID)
                {
                    Console.WriteLine("Книга з таким ID вже існує.");
                    return;
                }
            }
            books.Add(book);

            Console.WriteLine("Книгу успішно додано.");
        }

        public void AddReader(Reader reader)
        {
            if (reader == null)
            {
                Console.WriteLine("Помилка: читач не може бути порожнім.");
                return;
            }

            foreach (Reader r in readers)
            {
                if (r.ID == reader.ID)
                {
                    Console.WriteLine("Читач з таким ID вже існує.");
                    return;
                }
            }

            readers.Add(reader);

            Console.WriteLine("Читача успішно додано.");
        }

        private Book FindBookById(int id)
        {
            foreach (Book book in books)
            {
                if (book.ID == id)
                {
                    return book;
                }
            }

            return null;
        }

        private Reader FindReaderById(int id)
        {
            foreach (Reader reader in readers)
            {
                if (reader.ID == id)
                {
                    return reader;
                }
            }

            return null;
        }

        public void BorrowBook(int readerId, int bookId)
        {
            Reader reader = FindReaderById(readerId);

            if (reader == null)
            {
                Console.WriteLine("Помилка: читача не знайдено.");
                return;
            }

            Book book = FindBookById(bookId);

            if (book == null)
            {
                Console.WriteLine("Помилка: книгу не знайдено.");
                return;
            }

            if (!book.IsAvailable)
            {
                Console.WriteLine("Помилка: книга вже перебуває в оренді.");
                return;
            }

            bool success = book.Borrow();

            if (!success)
            {
                Console.WriteLine("Не вдалося видати книгу.");
                return;
            }

            reader.AddBorrowedBook(book);

            Console.WriteLine($"Книгу \"{book.Title}\" успішно видано читачеві {reader.Name}.");
        }

        public void ReturnBook(int readerId, int bookId)
        {
            Reader reader = FindReaderById(readerId);

            if (reader == null)
            {
                Console.WriteLine("Помилка: читача не знайдено.");
                return;
            }

            Book book = FindBookById(bookId);

            if (book == null)
            {
                Console.WriteLine("Помилка: книгу не знайдено.");
                return;
            }

            if (!reader.HasBorrowedBook(bookId))
            {
                Console.WriteLine("Помилка: цей читач не орендував таку книгу.");
                return;
            }

            bool success = book.ReturnBook();

            if (!success)
            {
                Console.WriteLine("Не вдалося повернути книгу.");
                return;
            }

            reader.RemoveBorrowedBook(bookId);

            Console.WriteLine($"Книгу \"{book.Title}\" успішно повернуто до бібліотеки.");
        }

        public void ShowAllBooks()
        {
            Console.WriteLine("\n--- Усі книги бібліотеки ---");

            if (books.Count == 0)
            {
                Console.WriteLine("Книг немає.");
                return;
            }

            foreach (Book book in books)
            {
                Console.WriteLine(book);
            }
        }

        public void ShowAllReaders()
        {
            Console.WriteLine("\n--- Усі читачі бібліотеки ---");

            if (readers.Count == 0)
            {
                Console.WriteLine("Читачів немає.");
                return;
            }

            foreach (Reader reader in readers)
            {
                Console.WriteLine(reader);
                reader.ShowBorrowedBooks();
            }
        }

        public void ShowAvailableBooks()
        {
            Console.WriteLine("\n--- Доступні книги ---");

            bool found = false;

            foreach (Book book in books)
            {
                if (book.IsAvailable)
                {
                    Console.WriteLine(book);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Немає доступних книг.");
            }
        }
        public void ShowBorrowedBooks()
        {
            Console.WriteLine("\n--- Книги в оренді ---");

            bool found = false;

            foreach (Book book in books)
            {
                if (!book.IsAvailable)
                {
                    Console.WriteLine(book);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Немає книг в оренді.");
            }
        }
    }
}
