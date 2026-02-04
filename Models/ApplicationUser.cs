using System.ComponentModel.DataAnnotations;

namespace DisasterReliefApp.Models
{
    public class ApplicationUser
    {
        public int UserID { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, DataType(DataType.Password)]
        public string Password { get; set; }   // (basic for now, later use Identity)

        public string Role { get; set; } = "User"; // User, Volunteer, Admin
    }
}

