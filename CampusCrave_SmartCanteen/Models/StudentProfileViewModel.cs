using System;

namespace CampusCrave_SmartCanteen.Models
{
    public class StudentProfileViewModel
    {
        public Student Student { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
    }
}
