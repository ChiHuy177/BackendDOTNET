using Lab_2.Question5.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2.Question1
{
    public class Book : IPrintable
    {
        private string isbn;
        private string title;
        private string author;
        private int year;
        private int copiesAvailable;

        public string ISBN
        {
            get => isbn;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ISBN cannot be null or empty");
                isbn = value;
            }
        }

        public string Title
        {
            get => title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be null or empty");
                title = value;
            }
        }

        public string Author
        {
            get => author;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Author cannot be null or empty");
                author = value;
            }
        }

        public int Year
        {
            get => year;
            set
            {
                if (value < 1000 || value > DateTime.Now.Year)
                    throw new ArgumentException("Year must be between 1000 and current year");
                year = value;
            }
        }

        public int CopiesAvailable
        {
            get => copiesAvailable;
            set
            {
                if (value < 0)
                    throw new ArgumentException("CopiesAvailable cannot be less than 0");
                copiesAvailable = value;
            }
        }

        public Book(string isbn, string title, string author, int year, int copiesAvailable)
        {
            ISBN = isbn;
            Title = title;
            Author = author;
            Year = year;
            CopiesAvailable = copiesAvailable;
        }

        public void DisplayInfo()
        {
            Console.WriteLine("Book Information:");
            Console.WriteLine($"ISBN: {ISBN}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Year: {Year}");
            Console.WriteLine($"Copies Available: {CopiesAvailable}");
        }

        public void PrintDetail()
        {
            Console.WriteLine("Book Information:");
            Console.WriteLine($"ISBN: {ISBN}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {Author}");
            Console.WriteLine($"Year: {Year}");
            Console.WriteLine($"Copies Available: {CopiesAvailable}");
        }
    }
}
