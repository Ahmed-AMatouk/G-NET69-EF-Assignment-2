using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string description { get; set; }
        public string StartDate { get; set; }
        public string? EndDate { get; set; }
        public int AttendeeMax { get; set; }

        public Organizer organizer { get; set; }
        public int OrganizerId { get; set; }

    }
}
