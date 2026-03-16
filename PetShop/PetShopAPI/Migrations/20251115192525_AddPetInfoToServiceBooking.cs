using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetShopAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddPetInfoToServiceBooking : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PetAge",
                table: "ServiceBookings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PetBreed",
                table: "ServiceBookings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PetName",
                table: "ServiceBookings",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PetType",
                table: "ServiceBookings",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PetWeight",
                table: "ServiceBookings",
                type: "decimal(18,2)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PetAge",
                table: "ServiceBookings");

            migrationBuilder.DropColumn(
                name: "PetBreed",
                table: "ServiceBookings");

            migrationBuilder.DropColumn(
                name: "PetName",
                table: "ServiceBookings");

            migrationBuilder.DropColumn(
                name: "PetType",
                table: "ServiceBookings");

            migrationBuilder.DropColumn(
                name: "PetWeight",
                table: "ServiceBookings");
        }
    }
}
