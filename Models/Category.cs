using Microsoft.EntityFrameworkCore.Metadata;
using SportRental.Models.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportRental.Models
{
    public class Category : IEntity
    {
        public int Id { get; set; }
        [Column(TypeName = "nvarchar(50)")]
        public required string Name { get; set; }
        public virtual List<Equipment> Equipments { get; set; } = new List<Equipment>();
    }
}
