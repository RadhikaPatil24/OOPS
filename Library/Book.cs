using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Librar
{
    internal class Book
    {
        
        private int bookId { get; }

        public string Title { get; }
        private string Author { get; }
        public Boolean isAvailable { get; set; } 

        public Book(int id,string title,string author)
        {
            this.bookId = id;
            this.Title = title; 
            this.Author = author;
            isAvailable = true;
        }



    }
}
