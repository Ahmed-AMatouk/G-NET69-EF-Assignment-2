using ConsoleApp1.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp1.Models
{
    public class Badge
    {
        [Key]
        public int UniqeNumber { get; set; }
        public string IssuedDate { get; set; }
        public AttendeeTierEnum Tier { get; set; }

        public Attendee Attendee { get; set; }
    }
}
