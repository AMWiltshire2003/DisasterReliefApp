using System;
using System.ComponentModel.DataAnnotations;

namespace DisasterReliefApp.Models
{
    public class TaskItem
    {
        [Key]
        public int TaskID { get; set; }

        [Required]
        public string TaskDescription { get; set; }

        [Required]
        public string Status { get; set; }  // Pending, In Progress, Completed

        [DataType(DataType.Date)]
        public DateTime AssignedDate { get; set; }

        // Relationship to Volunteer
        public int VolunteerID { get; set; }
        public Volunteer Volunteer { get; set; }
    }
}
