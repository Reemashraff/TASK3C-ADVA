using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASK3C_ADVA
{
    internal class BookFunctions
    {
        public static string GetAuthor(Book b)
        {
            return b.Author;
        }

        public static string GetTitle(Book b)
        {
            return b.Title;
        }

        public static string GetPrice(Book b)
        {
            return b.Price.ToString();
        }
    }
}
}
