using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SportRental.Migrations
{
    /// <inheritdoc />
    public partial class AddisIssuedToRental : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "isIssued",
                table: "Rentals",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "isIssued",
                table: "Rentals");
        }
    }
}
