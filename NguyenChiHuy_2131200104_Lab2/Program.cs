using Lab_2.Question1;
using Lab_2.Question2;
using Lab_2.Question3;
using Lab_2.Question6;
using Lab_2.Question7;
using Lab_2.Question8;
using Lab_2.Question9;

namespace Lab_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 4
            //create book
            List<Book> books = new List<Book>();
            Book book1 = new Book("01", "Tet o lang dia nguc", "Nguyen Nhat Anh", 2000, 5);
            Book book2 = new Book("02", "Cho toi xin mot ve di tuoi tho", "Nguyen Nhat Anh", 2002, 1);
            Book book3 = new Book("03", "Khi con tu te", "Nguyen Nhat Anh", 2005, 20);
            books.Add(book1);
            books.Add(book2);
            books.Add(book3);
            //create member and premium member
            List<Member> members = new List<Member>();
            Member member1 = new Member("001", "Chi Huy", "huy@123");
            PremiumMember premiumMember = new PremiumMember("Premium-001", "Chi Huy Premium", "huy.premium@123", DateTime.Now);
            members.Add(member1);
            members.Add(premiumMember);
            //create transaction
            List<Transaction> transactions = new List<Transaction>();

            BorrowTransaction borrowTransaction = new BorrowTransaction("T001", DateTime.Now, member1, book1);
            BorrowTransaction borrowTransaction1 = new BorrowTransaction("T002", DateTime.Now, member1, book2);
            BorrowTransaction borrowTransaction2 = new BorrowTransaction("T003", DateTime.Now, member1, book2);
            BorrowTransaction borrowTransaction3 = new BorrowTransaction("T004", DateTime.Now, member1, book3);
            BorrowTransaction borrowTransaction4 = new BorrowTransaction("T005", DateTime.Now, member1, book1);
            ReturnTransaction returnTransaction = new ReturnTransaction("T006", DateTime.Now, member1, book1);

            transactions.Add(borrowTransaction);
            transactions.Add(borrowTransaction1);
            transactions.Add(borrowTransaction2);
            transactions.Add(borrowTransaction3);
            transactions.Add(borrowTransaction4);
            transactions.Add(returnTransaction);

            foreach (var transaction in transactions)
            {
                transaction.Execute();
            }
            foreach (var member in members)
            {
                member.DisplayInfo();
            }
            foreach (var book in books)
            {
                book.DisplayInfo();
            }
            #endregion
            #region Question 7
            AdvancedNotificationService notificationService = new AdvancedNotificationService();
            Library library = new Library();
            library.Books = books;
            library.Members = members;
            member1.BorrowBook(book2);
            notificationService.SendNotification("Member 1 borrowed book");
            #endregion
            #region Question 8
            LibraryCard libraryCard = new LibraryCard() { CardNumber = "LC001" };
            libraryCard.Owner = member1;
            libraryCard.DisplayCardInfo();
            #endregion
            #region Question 9
            var c1 = new BookClass { ISBN = "1", Title = "C#", Author = "Huy" };
            var c2 = new BookClass { ISBN = "1", Title = "C#", Author = "Huy" };

            var r1 = new BookRecord("1", "C#", "Huy");
            var r2 = new BookRecord("1", "C#", "Huy");

            Console.WriteLine($"Class == : {c1 == c2} (reference equality)");
            Console.WriteLine($"Record == : {r1 == r2} (value equality)");

            Console.WriteLine("\n Compare by GetHashCode() ");
            Console.WriteLine($"Class: {c1.GetHashCode()} vs {c2.GetHashCode()} (different)");
            Console.WriteLine($"Record: {r1.GetHashCode()} vs {r2.GetHashCode()} (same)");

            Console.WriteLine("\nToString()");
            Console.WriteLine($"Class: {c1}");
            Console.WriteLine($"Record: {r1}");

            Console.WriteLine("\nSummary");
            Console.WriteLine("Class: mutable, reference equality");
            Console.WriteLine("Record: immutable style, value equality");
            Console.WriteLine("Use class for objects with behavior");
            Console.WriteLine("Use record for data models");
            #endregion
        }
    }

}
