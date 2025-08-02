using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification_System
{
    public class User
    {
        public string Name { get; set; }
        public List<string> SubscribedChannels { get; set; } = new List<string>();
        public List<string> MessageHistory { get; set; } = new List<string>();
        public bool DoNotDisturb { get; set; } = false;

        public User(string name)
        {
            Name = name;
        }

        public void ReceiveMessage(string channel,string message)
        {
            if (!DoNotDisturb)
            {
                string fullmessage = $"{DateTime.Now} , {channel}:{message}";
                MessageHistory.Add(fullmessage);
                Console.Beep();
                Console.WriteLine($"{Name} received the message : {message}");
            }
        }

        public void ShowHistory()
        {
            Console.WriteLine($"\nMessage History for {Name}:");
            foreach (var msg in MessageHistory)
            {
                Console.WriteLine(msg);
            }
        }
    }
}
