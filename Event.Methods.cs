using System;

namespace EventPlannerApp
{
    public partial class Event
    {
        public void AddGuest(Guest g)
        {
            Guests.Add(g);
        }

        public void Display()
        {
            Console.WriteLine($"=== EVENT: {Title} ===");
            Console.WriteLine($"Venue: {Venue}");
            Console.WriteLine($"Date: {Date}");
            Console.WriteLine("\nGuest List:");

            foreach (var g in Guests)
                Console.WriteLine(" - " + g.GetInfo());

            Console.WriteLine();
        }
    }
}
