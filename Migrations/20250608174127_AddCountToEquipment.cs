using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportRental.Migrations
{
    /// <inheritdoc />
    public partial class AddCountToEquipment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAvailable",
                table: "Equipments");

            migrationBuilder.AddColumn<int>(
                name: "AvailableCount",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalCount",
                table: "Equipments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvailableCount",
                table: "Equipments");

            migrationBuilder.DropColumn(
                name: "TotalCount",
                table: "Equipments");

            migrationBuilder.AddColumn<bool>(
                name: "IsAvailable",
                table: "Equipments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
