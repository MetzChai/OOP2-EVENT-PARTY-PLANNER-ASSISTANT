using System;

namespace EventPlannerApp
{
    class Program
    {
        static void Main(string[] args)
        {
            EventManager manager = new EventManager();
            SchedulePlanner planner = new SchedulePlanner(manager);

            // Event subscription
            manager.EventCreated += Logger.LogEventCreated;

            int choice = 0;

            while (choice != 5)
            {
                Console.WriteLine("\n===== EVENT / PARTY PLANNER ASSISTANT =====");
                Console.WriteLine("[1] Create Event");
                Console.WriteLine("[2] View All Events");
                Console.WriteLine("[3] Search Event");
                Console.WriteLine("[4] Generate Weekly Event Schedule");
                Console.WriteLine("[5] Exit");
                Console.Write("Enter choice: ");

                string input = Console.ReadLine() ?? string.Empty;
                if (!int.TryParse(input, out choice))
                {
                    Console.WriteLine("Invalid input. Enter 1–5 only.");
                    continue;
                }

                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        manager.CreateEvent();
                        break;
                    case 2:
                        manager.ShowAllEvents();
                        break;
                    case 3:
                        Console.Write("Search by event name: ");
                        string keyword = Console.ReadLine() ?? string.Empty;
                        manager.SearchEvent(keyword);
                        break;
                    case 4:
                        planner.GenerateWeeklySchedule();
                        break;
                    case 5:
                        manager.SaveToFile();
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
