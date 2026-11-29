using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    public class OrganizerProfile
    {
        public int Id { get; set; }
        public string Short_Biography { get; set; }
        public string Web_Site_Link { get; set; }
        public string? LogoUrl { get; set; }

        public Organizer organizer { get; set; }
    }
}
