using Lab_2.Question1;
using Lab_2.Question2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2.Question3
{
    public class BorrowTransaction : Transaction
    {
        public Book BookBorrowed { get; set; }
        public BorrowTransaction(string transactionID, DateTime transactionDate, Member member, Book bookBorrowed) : base(transactionID, transactionDate, member)
        {
            BookBorrowed = bookBorrowed;
        }

        public override void Execute()
        {
            if (BookBorrowed.CopiesAvailable <= 0)
            {
                Console.WriteLine($"Transaction Failed: No copies available for '{BookBorrowed.Title}'");
                return;
            }

            if (Member.BorrowedBooks.Count >= Member.MaxBooksAllowed)
            {
                Console.WriteLine($"Transaction Failed: Member '{Member.Name}' has reached the maximum borrow limit of {Member.MaxBooksAllowed} books.");
                return;
            }

            BookBorrowed.CopiesAvailable--;
            Member.BorrowedBooks.Add(BookBorrowed);

            Console.WriteLine($"Transaction Successful: '{Member.Name}' borrowed '{BookBorrowed.Title}'");
        }
    }
}
