using System.ComponentModel.DataAnnotations;

namespace CampusCrave_SmartCanteen.Models
{
    public class MenuItem
    {
        [Key]
        public int ItemId { get; set; }

        public int StallId { get; set; }

        public string ItemName { get; set; }

        public string Category { get; set; }

        public decimal Price { get; set; }

        public string Image { get; set; }

        public bool IsAvailable { get; set; }

        public Stall Stall { get; set; }
    }
}
