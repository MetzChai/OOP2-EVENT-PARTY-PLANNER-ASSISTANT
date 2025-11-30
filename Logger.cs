using System;

namespace EventPlannerApp
{
    public static class Logger
    {
        public static void LogEventCreated(string eventName)
        {
            Console.WriteLine($"[EVENT LOG] New event created: {eventName}");
        }
    }
}
