using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EventPlannerApp
{
    public class EventManager
    {
        public List<Event> Events { get; set; }

        public delegate void EventCreatedHandler(string eventName);
        public event EventCreatedHandler? EventCreated;

        private string filePath = "events.txt";

        public EventManager()
        {
            Events = new List<Event>();
            LoadFromFile();
        }

        public void CreateEvent()
        {
            Console.Write("Enter event name: ");
            string name = Console.ReadLine() ?? string.Empty;

            Event ev = new Event(name);

            Console.Write("Venue: ");
            ev.Venue = Console.ReadLine() ?? string.Empty;

            Console.Write("Date (e.g. Dec 12, 2025): ");
            ev.Date = Console.ReadLine() ?? string.Empty;

            Console.Write("Number of guests: ");
            string cntStr = Console.ReadLine() ?? string.Empty;
            int count = int.TryParse(cntStr, out var parsedCount) ? parsedCount : 0;

            for (int i = 0; i < count; i++)
            {
                Console.Write("Guest name: ");
                string gName = Console.ReadLine() ?? string.Empty;

                Console.Write("Age: ");
                string ageStr = Console.ReadLine() ?? string.Empty;
                int age = int.TryParse(ageStr, out var parsedAge) ? parsedAge : 0;

                Console.Write("Type [VIP/REG]: ");
                string type = (Console.ReadLine() ?? string.Empty).ToUpper();

                Guest guest;

                if (type == "VIP")
                {
                    Console.Write("Privilege (Backstage, Priority Seating, etc.): ");
                    string privilege = Console.ReadLine() ?? string.Empty;
                    guest = new VIPGuest(gName, age, privilege);
                }
                else
                {
                    guest = new RegularGuest(gName, age);
                }

                ev.AddGuest(guest);
            }

            Events.Add(ev);

            // event trigger
            EventCreated?.Invoke(ev.Title);

            Console.WriteLine("Event successfully created!\n");
        }

        public void ShowAllEvents()
        {
            if (Events.Count == 0)
            {
                Console.WriteLine("No events found.\n");
                return;
            }

            foreach (var e in Events)
            {
                e.Display();
                Console.WriteLine("-----------------------");
            }
        }

        public void SearchEvent(string keyword)
        {
            var results = Events.Where(e => e.Title.ToLower()
                                          .Contains(keyword.ToLower()));

            if (!results.Any())
            {
                Console.WriteLine("No matching event found.\n");
                return;
            }

            foreach (var e in results)
                e.Display();
        }

        public void SaveToFile()
        {
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                foreach (var e in Events)
                    sw.WriteLine(e.Title + "|" + e.Date + "|" + e.Venue);
            }
        }

        public void LoadFromFile()
        {
            if (!File.Exists(filePath)) return;

            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                var parts = line.Split('|');
                Event ev = new Event(parts[0]);
                ev.Date = parts[1];
                ev.Venue = parts[2];

                Events.Add(ev);
            }
        }
    }
}
