using Lab_2.Question1;
using Lab_2.Question2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2.Question3
{
    public class ReturnTransaction : Transaction
    {
        public Book BookReturned { get; set; }
        public ReturnTransaction(string transactionID, DateTime transactionDate, Member member, Book bookReturned) : base(transactionID, transactionDate, member)
        {
            BookReturned = bookReturned;
        }

        public override void Execute()
        {
            var borrowedBook = Member.BorrowedBooks.FirstOrDefault(book => book.ISBN == BookReturned.ISBN);
            if (borrowedBook == null)
            {
                Console.WriteLine($"Transaction Failed: '{Member.Name}' did not borrow '{BookReturned.Title}'");
                return;
            }

            BookReturned.CopiesAvailable++;
            Member.BorrowedBooks.Remove(borrowedBook);

            Console.WriteLine($"Transaction Successful: '{Member.Name}' returned '{BookReturned.Title}'");
        }
    }
}
