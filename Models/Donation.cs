using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations;

namespace DisasterReliefApp.Models
{
    public class Donation
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string DonorName { get; set; }

        [Required]
        [StringLength(50)]
        public string Item { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [StringLength(200)]
        public string Notes { get; set; }
    }
}
