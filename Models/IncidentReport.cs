using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DisasterReliefApp.Models
{
    public class IncidentReport
    {
        [Key]
        public int IncidentID { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public string Location { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateReported { get; set; }

        [Required]
        public string Status { get; set; }   // e.g. Open, In Progress, Resolved

        // Foreign Key (who reported it)
        [ForeignKey("User")]
        public int UserID { get; set; }
        public User User { get; set; }
    }
}
