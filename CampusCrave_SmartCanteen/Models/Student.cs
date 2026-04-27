using System;
using System.ComponentModel.DataAnnotations;

namespace CampusCrave_SmartCanteen.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string Department { get; set; }

        public int Year { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        public string ProfileImage { get; set; }

        public bool AccountStatus { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
