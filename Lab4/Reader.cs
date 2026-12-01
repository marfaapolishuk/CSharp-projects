namespace Lab4
{
    internal class Reader
    {
        public int ID { get; }     
        public string Name { get; } 

        private List<Book> borrowedBooks = new List<Book>();

        public Reader(int id, string name)
        {
            ID = id;
            Name = name;
        }

        public void AddBorrowedBook(Book book)
        {
            borrowedBooks.Add(book);
        }

        public bool HasBorrowedBook(int bookId)
        {
            foreach (Book book in borrowedBooks)
            {
                if (book.ID == bookId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool RemoveBorrowedBook(int bookId)
        {
            Book bookToRemove = null;

            foreach (Book book in borrowedBooks)
            {
                if (book.ID == bookId)
                {
                    bookToRemove = book;
                    break;
                }
            }

            if (bookToRemove == null)
            {
                return false;
            }

            borrowedBooks.Remove(bookToRemove);

            return true;
        }

        public void ShowBorrowedBooks()
        {
            if (borrowedBooks.Count == 0)
            {
                Console.WriteLine("  Орендованих книг немає.");
                return;
            }

            foreach (Book book in borrowedBooks)
            {
                Console.WriteLine($"  {book}");
            }
        }

        public override string ToString()
        {
            return $"ID: {ID}, Ім'я: {Name}";
        }
    }
}
