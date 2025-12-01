

using Lab_2.Question1;

namespace Lab_2.Question2
{
    internal class PremiumMember : Member
    {
        public DateTime MembershipExpiryDate { get; set; }
        public PremiumMember(string memberID, string name, string email, DateTime membershipExpiry) : base(memberID, name, email)
        {
            MembershipExpiryDate = membershipExpiry;
            MaxBooksAllowed = 10;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("--- Premium Member Info ---");
            Console.WriteLine($"Membership Expiry: {MembershipExpiryDate}");
            Console.WriteLine($"Max Books (Premium): {MaxBooksAllowed}");
        }
        public override void BorrowBook(Book book)
        {
            if (DateTime.Now > MembershipExpiryDate)
            {
                Console.WriteLine($"Membership expired for '{Name}'. Please renew to borrow books.");
                return;
            }
            base.BorrowBook(book);
            Console.WriteLine($"(Premium Member) '{Name}' borrowed '{book.Title}'");
        }
    }
}
