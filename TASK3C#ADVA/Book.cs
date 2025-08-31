using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASK3C_ADVA
{
    internal class Book
    {

        public string Title { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }
        public string ISBN { get; set; }
        public DateTime PublicationDate { get; set; }

        public override string ToString()
        {
            return $"{Title} by {Author}, Price: {Price}, ISBN: {ISBN}, Published: {PublicationDate.ToShortDateString()}";
        }
    }
}
