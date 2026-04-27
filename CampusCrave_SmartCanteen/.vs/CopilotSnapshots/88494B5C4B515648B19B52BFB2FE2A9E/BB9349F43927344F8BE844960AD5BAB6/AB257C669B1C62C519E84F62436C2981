using System;
using System.ComponentModel.DataAnnotations;

namespace CampusCrave_SmartCanteen.Models
{
    public class StallOwner
    {
        [Key]
        public int OwnerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string StallName { get; set; } // newly added for Stall Name

        [Required]
        public string PasswordHash { get; set; }

        public string ProfileImage { get; set; }

        public bool AccountStatus { get; set; } = true;


        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
