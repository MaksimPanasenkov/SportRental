using SportRental.Models.Interfaces;
using SportRental.Services;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportRental.Models
{
    public class Rental : IEntity
    {
        private readonly RentalCalculator _rentalCalculator = new RentalCalculator();
        public int Id { get; set; }
        [Column(TypeName = "datetime2(0)")]
        public DateTime StartDate { get; set; }
        [Column(TypeName = "datetime2(0)")]
        public DateTime EndDate { get; set; }
        public bool isPaid { get; set; }
        public bool isIssued { get; set; }
        public int UserId { get; set; }
        public required User User { get; set; }
        public int EquipmentId { get; set; }
        public required Equipment Equipment { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; private set; }
        [NotMapped]
        public double DaysRented
        {
            get
            {
                return _rentalCalculator.DaysRented(StartDate, EndDate);
            }
        }
        public void UpdateTotalPrice()
        {
            if (Equipment == null)
            {
                throw new Exception("Equipment не инициализировано");
            }
            else
            {
                TotalPrice =  _rentalCalculator.CalculateTotalPrice(Equipment.PricePerDay, DaysRented);
            }
        }
    }
}
