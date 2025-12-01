using Lab_2.Question1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2.Question5.interfaces
{
    internal interface IMemberAction
    {
        void BorrowBook(Book book);
        void ReturnBook(Book book);
    }
}
