namespace TASK3C_ADVA
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
        {
            new Book { Title = "C# ", Author = "loly", Price = 100, ISBN = "524", PublicationDate = new DateTime(2011,7,1)},
            new Book { Title = "ASP.Net", Author = "mona", Price = 150, ISBN = "123", PublicationDate = new DateTime(2013,1,15)},
            new Book { Title = "Advanced C#", Author = "Sara", Price = 200, ISBN = "777", PublicationDate = new DateTime(2014,2,10)}
        };

            Console.WriteLine(" User Defined Delegate ");
            LibraryEngine.ProcessBooks_UserDefined(books, new LibraryEngine.BookDelegate(BookFunctions.GetAuthor));

            Console.WriteLine(" BCL Delegate");
            LibraryEngine.ProcessBooks_BCL(books, BookFunctions.GetTitle);

            Console.WriteLine(" Anonymous Method (GetISBN)");
            LibraryEngine.ProcessBooks_Anonymous(books);

            Console.WriteLine(" Lambda Expression");
            LibraryEngine.ProcessBooks_Lambda(books);
        }
    }
}
