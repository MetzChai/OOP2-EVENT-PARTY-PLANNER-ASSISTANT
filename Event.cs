using System.Collections.Generic;

namespace EventPlannerApp
{
    public partial class Event
    {
        public string Title { get; set; }
        public string Venue { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;

        public List<Guest> Guests { get; set; } = new List<Guest>();

        public Event(string title)
        {
            Title = title ?? string.Empty;
        }
    }
}
