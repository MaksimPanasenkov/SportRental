namespace SportRental.Models
{
    public class CartItem
    {
        public int EquipmentId { get; set; }
        public string Name { get; set; }
        public string ImagePath { get; set; }
        public DateTime RentalDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public int DurationHours { get; set; }
        public decimal Price { get; set; }
    }
}
