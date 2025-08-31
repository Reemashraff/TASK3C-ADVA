using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASK3C_ADVA
{
    internal class LibraryEngine
    {
        public delegate string BookDelegate(Book b);   

        public static void ProcessBooks_UserDefined(List<Book> books, BookDelegate fPtr)
        {
            foreach (Book b in books)
                Console.WriteLine(fPtr(b));  
        }

        public static void ProcessBooks_BCL(List<Book> books, Func<Book, string> fPtr)
        {
            foreach (Book b in books)
                Console.WriteLine(fPtr(b));  
        }

        public static void ProcessBooks_Anonymous(List<Book> books)
        {
            Func<Book, string> getISBN = delegate (Book b)
            {
                return b.ISBN;   
            };

            foreach (Book b in books)
                Console.WriteLine(getISBN(b));
        }

        public static void ProcessBooks_Lambda(List<Book> books)
        {
            Func<Book, string> getDate = b => b.PublicationDate.ToShortDateString();

            foreach (Book b in books)
                Console.WriteLine(getDate(b));
        }
    }
}
}
