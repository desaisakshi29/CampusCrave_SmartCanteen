using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace CampusCrave_SmartCanteen.Models
{
    public class Stall
    {
        [Key]
        public int StallId { get; set; }

        public string StallName { get; set; }

        public string Cuisine { get; set; }

        public string Contact { get; set; }

        public string StallImage { get; set; }

        public bool Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public int OwnerId { get; set; }

        public int TotalOrders { get; set; }

        public decimal TotalRevenue { get; set; }

        [NotMapped]
        public List<string> Specialities { get; set; } = new List<string>();

        [ForeignKey("OwnerId")]
        public StallOwner StallOwner { get; set; }
    }
}