using Lab_2.Question1;
using Lab_2.Question2;
using Lab_2.Question3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Lab_2.Question6
{
    internal class Library
    {
        public string LibraryName { get; set; }
        public List<Book> Books { get; set; }
        public List<Member> Members { get; set; }
        public List<Transaction> TransactionHistories { get; set; }

        public Library()
        {
            LibraryName = "City Library";
            Books = new List<Book>();
            Members = new List<Member>();
            TransactionHistories = new List<Transaction>();
        }

        public Library(string libraryName, List<Book> books)
        {
            if (string.IsNullOrWhiteSpace(libraryName))
            {
                throw new ArgumentException("Library name cannot be null or empty", nameof(libraryName));
            }

            if (books == null)
            {
                throw new ArgumentNullException(nameof(books), "Books list cannot be null");
            }
            LibraryName = libraryName;
            Books = books;
            Members = new List<Member>();
            TransactionHistories = new List<Transaction>();
        }

        public Library(Library existedLibrary)
        {
            if (existedLibrary == null)
            {
                throw new ArgumentNullException(nameof(existedLibrary), "Existed library cannot be null");
            }
            LibraryName = existedLibrary.LibraryName;
            Books = new List<Book>(existedLibrary.Books);
            Members = new List<Member>(existedLibrary.Members);
            TransactionHistories = new List<Transaction>(existedLibrary.TransactionHistories);
        }

        public void DisplayLibraryInfo()
        {
            Console.WriteLine("-- Library Information --");
            Console.WriteLine($"Library Name: {LibraryName}");
            Console.WriteLine($"Total Books: {Books.Count}");
            Console.WriteLine($"Total Members: {Members.Count}");
            Console.WriteLine($"Total Transactions: {TransactionHistories.Count}");
        }
    }
}
