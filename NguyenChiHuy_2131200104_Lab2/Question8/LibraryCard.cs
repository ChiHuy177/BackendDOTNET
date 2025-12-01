using Lab_2.Question2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2.Question8
{
    internal class LibraryCard
    {
        public string CardNumber { get; init; }
        public Member Owner { get; set; }
        public DateTime? IssueDate { get; private set; }
        public DateTime? ExpiryDate { get; private set; }
        public bool IsActive => DateTime.Now < ExpiryDate;

        public void RenewCard()
        {
            IssueDate = DateTime.Now;
            ExpiryDate = IssueDate?.AddDays(7);
        }

        public void DisplayCardInfo()
        {
            Console.WriteLine($"Card Number: {CardNumber}\n" +
                   $"Owner      : {Owner.Name}\n" +
                   $"Issue Date : {IssueDate?.ToShortDateString()}\n" +
                   $"Expiry Date: {ExpiryDate?.ToShortDateString()}\n" +
                   $"Is Active  : {IsActive}");
        }

        public void DeactivateCard()
        {
            ExpiryDate = DateTime.Now;
        }
    }
}
