using SportRental.Models.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportRental.Models
{
    public class User : IEntity
    {
        public int Id { get; set; }
        [Column(TypeName = "nvarchar(50)")]
        public required string FirstName { get; set; } = "default";
        [Column(TypeName = "nvarchar(50)")]
        public string? LastName { get; set; } = "default";
        [Column(TypeName = "varchar(15)")]
        public required string PhoneNumber { get; set; }
        [Column(TypeName = "nvarchar(255)")]
        public required string PasswordHash { get; set; }
        public required int RoleId { get; set; }
        public virtual Role? Role { get; set; }
        public virtual List<Rental> Rentals { get; set; } = new List<Rental>();
    }
}
