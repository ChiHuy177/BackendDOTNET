using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2.Question7
{
    internal class NotificationService
    {
        public virtual void SendNotification(string message)
        {
            Console.WriteLine($"[Notification] {message}");
        }
        void SendNotification(string message, string recipient)
        {
            Console.WriteLine($"[To {recipient}] {message}");
        }
        void SendNotification(string message, List<string> recipients)
        {
            Console.WriteLine($"[Broadcast to {recipients.Count} recipients] {message}");
        }
    }
}
