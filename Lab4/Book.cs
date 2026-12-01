namespace Lab4
{
    internal class Book
    {
        public int ID { get; }              
        public string Title { get; }        
        public string Author { get; }      
        public bool IsAvailable { get; private set; } 

        public Book(int id, string title, string author)
        {
            ID = id;
            Title = title;
            Author = author;
            IsAvailable = true; 
        }

        public bool Borrow()
        {
            if (!IsAvailable)
            {
                return false;
            }

            IsAvailable = false;

            return true;
        }
        public bool ReturnBook()
        {
            if (IsAvailable)
            {
                return false;
            }

            IsAvailable = true;

            return true;
        }

        public override string ToString()
        {
            string status;

            if (IsAvailable)
            {
                status = "Доступна";
            }
            else
            {
                status = "В оренді";
            }

            return $"ID: {ID}, Назва: {Title}, Автор: {Author}, Статус: {status}";
        }
    }
}
