using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notification_System
{
    

    public class NotificationCenter
    {
        public delegate Task NotificationHandler(string channel, string message);
        public event NotificationHandler OnNotification;

        private List<User> users = new List<User>();

        public void AddUser(User user)
        {
            users.Add(user);
            OnNotification += async (channel, message) =>
            {
                if (user.SubscribedChannels.Contains(channel))
                {
                    await Task.Run(() => user.ReceiveMessage(channel, message));
                }
            };
        }

        public void SendNotification(string channel, string message)
        {
            Console.WriteLine($"\n[Sending notification to channel: {channel}]");
            OnNotification?.Invoke(channel, message);
        }

        public void Subscribe(User user, string channel)
        {
            if (!user.SubscribedChannels.Contains(channel))
            {
                user.SubscribedChannels.Add(channel);
                Console.WriteLine($"{user.Name} subscribed to {channel}");
            }
        }

        public void Unsubscribe(User user, string channel)
        {
            if (user.SubscribedChannels.Contains(channel))
            {
                user.SubscribedChannels.Remove(channel);
                Console.WriteLine($"{user.Name} unsubscribed from {channel}");
            }
        }

        public void UnsubscribeAll(User user)
        {
            user.SubscribedChannels.Clear();
            Console.WriteLine($"{user.Name} unsubscribed from all channels");
        }

        public void ShowActiveUsers()
        {
            var activeUsers = users
                .Where(u => u.SubscribedChannels.Any())
                .Select(u => u.Name);

            Console.WriteLine("\nActive users (subscribed to any channel):");
            foreach (var name in activeUsers)
            {
                Console.WriteLine(name);
            }
        }
    }

}
