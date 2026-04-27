namespace CampusCrave_SmartCanteen.Models
{
    public class CartItem
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public string StallName { get; set; }
        public int StallId { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Image { get; set; }
    }
}
