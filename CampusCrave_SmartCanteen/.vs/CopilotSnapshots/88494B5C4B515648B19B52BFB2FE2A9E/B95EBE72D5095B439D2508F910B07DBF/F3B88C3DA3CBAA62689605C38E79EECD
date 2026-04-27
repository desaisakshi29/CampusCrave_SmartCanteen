using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusCrave_SmartCanteen.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [NotMapped] // Added NotMapped to ignore it during DB queries instead of crashing since it does not exist in the database table yet.
        public string Phone { get; set; }

        // made nullable to avoid SqlNullValueException when DB has NULL
        public string? OrderNumber { get; set; }


        public int StudentId { get; set; }

        public int StallId { get; set; }

        // made nullable to avoid SqlNullValueException when DB has NULL
        public string? Items { get; set; }

        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        // made nullable to avoid SqlNullValueException when DB has NULL
        public string? Status { get; set; } = "Pending";

        [ForeignKey("StudentId")]
        public Student Student { get; set; }

        [ForeignKey("StallId")]
        public Stall Stall { get; set; }
    }
}