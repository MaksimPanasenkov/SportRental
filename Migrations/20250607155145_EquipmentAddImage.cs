using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportRental.Migrations
{
    /// <inheritdoc />
    public partial class EquipmentAddImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                table: "Equipments",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImagePath",
                table: "Equipments");
        }
    }
}
