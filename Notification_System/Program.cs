namespace Notification_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            NotificationCenter center = new NotificationCenter();

            Console.Write("Enter your name: ");
            string userName = Console.ReadLine();
            User currentUser = new User(userName);
            center.AddUser(currentUser);

            while (true)
            {
                Console.WriteLine("\n--- MENU ---");
                Console.WriteLine("1. Subscribe to channel");
                Console.WriteLine("2. Unsubscribe from channel");
                Console.WriteLine("3. Unsubscribe from all channels");
                Console.WriteLine("4. Toggle Do Not Disturb");
                Console.WriteLine("5. Show message history");
                Console.WriteLine("6. Send notification (Admin)");
                Console.WriteLine("7. Show active users (Admin)");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter channel name to subscribe (News/Sports/Promotions): ");
                        string subChannel = Console.ReadLine();
                        center.Subscribe(currentUser, subChannel);
                        break;
                    case "2":
                        Console.Write("Enter channel name to unsubscribe: ");
                        string unsubChannel = Console.ReadLine();
                        center.Unsubscribe(currentUser, unsubChannel);
                        break;
                    case "3":
                        center.UnsubscribeAll(currentUser);
                        break;

                    case "4":
                        currentUser.DoNotDisturb = !currentUser.DoNotDisturb;
                        Console.WriteLine($"Do Not Disturb is now {(currentUser.DoNotDisturb ? "ON" : "OFF")}");
                        break;
                    case "5":
                        currentUser.ShowHistory();
                        break;

                    case "6":
                        Console.Write("Enter channel to notify: ");
                        string notifyChannel = Console.ReadLine();
                        Console.Write("Enter message: ");
                        string message = Console.ReadLine();
                        center.SendNotification(notifyChannel, message);
                        
                        Thread.Sleep(500);
                        break;
                    case "7":
                        center.ShowActiveUsers();
                        break;

                    case "0":
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }


            }

        }
    }
}
