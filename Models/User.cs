// Models/User.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DisasterReliefApp.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // "User" or "Admin"

        // Navigation
        public ICollection<IncidentReport> IncidentReports { get; set; }
        public ICollection<Donation> Donations { get; set; }
        public ICollection<Volunteer> Volunteers { get; set; }
    }
}
