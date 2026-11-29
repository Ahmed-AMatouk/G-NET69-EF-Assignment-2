using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ConsoleApp1.Models
{
    [Table("EventOrganizers")]
    public class Organizer
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string OrganizerName { get; set; }

        [Required, MaxLength(150)]
        public string? CompanyName { get; set; }


        public int OrganizerProfileId { get; set; }
        public OrganizerProfile profile { get; set; }

        public ICollection<Event> Events { get; set; }

    }
}
