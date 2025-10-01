using SportRental.Models.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportRental.Models
{
    public class Equipment : IEntity
    {
        public int Id { get; set; }
        [Column(TypeName = "nvarchar(50)")]
        public required string Name { get; set; }
        public string? Description { get; set; }
        public required int CategoryId { get; set; }
        public string? ImagePath { get; set; } = "/img/equipment/default/default.png";
        public Category? Category { get; set; }
        public virtual List<Rental> Rentals { get; set; } = new List<Rental>();
        private decimal _pricePerDay;
        private int _totalCount;
        private int _availableCount;
        public int TotalCount
        {
            get
            {
                return _totalCount;
            }
            set
            {
                if (value >= 0)
                {
                    _totalCount = value;
                }
            }
        }
        public int AvailableCount
        {
            get
            {
                return _availableCount;
            }
            set
            {
                if (value >= 0 || _totalCount >= value )
                {
                    _availableCount = value;
                }
            }
        }
        [Column(TypeName = "decimal(10,2)")]
        public decimal PricePerDay
        {
            get
            {
                return _pricePerDay;
            }
            set
            {
                if (value >= 0)
                {
                    _pricePerDay = value;
                }
            }
        }
    }
}
