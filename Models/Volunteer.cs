using System;
using System.ComponentModel.DataAnnotations;

namespace DisasterReliefApp.Models
{
    public class Volunteer
    {
        public int VolunteerID { get; set; }

        [Required]
        public string Name { get; set; }

        public string Skills { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Availability { get; set; }
    }
}
