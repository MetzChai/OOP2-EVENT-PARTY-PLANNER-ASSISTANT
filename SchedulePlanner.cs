using System;
using System.Linq;

namespace EventPlannerApp
{
    public class SchedulePlanner
    {
        private EventManager _manager;

        public SchedulePlanner(EventManager manager)
        {
            _manager = manager;
        }

        public void GenerateWeeklySchedule()
        {
            if (_manager.Events.Count < 7)
            {
                Console.WriteLine("You need at least 7 events to generate a weekly schedule.\n");
                return;
            }

            Console.WriteLine("=== WEEKLY EVENT SCHEDULE ===");

            var shuffled = _manager.Events
                                   .OrderBy(e => Guid.NewGuid()) // lambda-based shuffle
                                   .Take(7)
                                   .ToList();

            string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

            for (int i = 0; i < 7; i++)
                Console.WriteLine($"{days[i]}: {shuffled[i].Title}");
        }
    }
}
