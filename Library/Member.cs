using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Librar;

namespace Librar
{
    internal class Member
    {
        public int memberId { get; }
        private string memberName { get; }
        private List<Book> borrowBooks { get;  }

        public Member(int memberId, string memberName)
        {
            this.memberId = memberId;
            this.memberName = memberName;
            borrowBooks = new List<Book>();
        }
        public string BorrowBook(Book book)
        {
            if (book.isAvailable)
            {
                book.isAvailable = false;
                borrowBooks.Add(book);
                return $"{book.Title} borrowed successfully.";
            }
            else
            {
                return $"{book.Title} is not available.";
            }
        }

        public string ReturnBook(Book book)
        {
            if (borrowBooks.Contains(book))
            {
                book.isAvailable = true;
                borrowBooks.Remove(book);
                return $"{book.Title} returned successfully.";
            }
            else
            {
                return "This book was not borrowed by the member.";
            }
        }
    }
}
