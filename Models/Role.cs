using SportRental.Models.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportRental.Models
{
    public class Role : IEntity
    {
        public int Id { get; set; }
        [Column(TypeName = "nvarchar(50)")]
        public required string Name { get; set; }
        public virtual List<User> Users { get; set; } = new List<User>();
    }
}
