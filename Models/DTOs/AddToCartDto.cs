namespace SportRental.Models.DTOs
{
    public class AddToCartDto
    {
        public int EquipmentId { get; set; }
        public DateTime RentalDate { get; set; }
        public string StartTime { get; set; } = "";
        public int DurationHours { get; set; }
    }
}
