using Lab_2.Question1;
using Lab_2.Question3;
using Lab_2.Question5.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2.Question2
{
    public class Member: IPrintable, IMemberAction
    {
        private string memberID;
        private string name;
        private string email;
        public int MaxBooksAllowed { get; protected set; } = 3;
        public List<Book> BorrowedBooks { get; } = new List<Book>();
        public Member(string memberID, string name, string email)
        {
            MemberID = memberID;
            Name = name;
            Email = email;
        }
        public string MemberID
        {
            get => memberID;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("MemberID cannot be null or empty");
                memberID = value;
            }
        }
        public string Name
        {
            get => name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be null or empty");
                name = value;
            }
        }
        public string Email
        {
            get => email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email cannot be null or empty");
                email = value;
            }
        }
        
        public virtual void DisplayInfo()
        {
            Console.WriteLine("Member Information");
            Console.WriteLine($"Member ID: {MemberID}");
            Console.WriteLine($"Name     : {Name}");
            Console.WriteLine($"Email    : {Email}");
            Console.WriteLine($"Max Books: {MaxBooksAllowed}");
            Console.WriteLine($"Borrowed : {BorrowedBooks.Count} book(s)");
        }

        public void PrintDetail()
        {
            Console.WriteLine("Member Information");
            Console.WriteLine($"Member ID: {MemberID}");
            Console.WriteLine($"Name     : {Name}");
            Console.WriteLine($"Email    : {Email}");
            Console.WriteLine($"Max Books: {MaxBooksAllowed}");
            Console.WriteLine($"Borrowed : {BorrowedBooks.Count} book(s)");
        }

        public virtual void BorrowBook(Book book)
        {
            BorrowTransaction borrowTransaction = new BorrowTransaction(Guid.NewGuid().ToString(), DateTime.Now, this, book);
            borrowTransaction.Execute();
        }

        public virtual void ReturnBook(Book book)
        {
            ReturnTransaction returnTransaction = new ReturnTransaction(Guid.NewGuid().ToString(), DateTime.Now, this, book);
            returnTransaction.Execute();
        }
    }
}
