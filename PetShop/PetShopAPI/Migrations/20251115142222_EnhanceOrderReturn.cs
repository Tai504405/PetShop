using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetShopAPI.Migrations
{
    /// <inheritdoc />
    public partial class EnhanceOrderReturn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Condition",
                table: "OrderReturns",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestedBy",
                table: "OrderReturns",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReturnLocation",
                table: "OrderReturns",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ReturnToSupplier",
                table: "OrderReturns",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "OrderReturns",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Condition",
                table: "OrderReturnItems",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Condition",
                table: "OrderReturns");

            migrationBuilder.DropColumn(
                name: "RequestedBy",
                table: "OrderReturns");

            migrationBuilder.DropColumn(
                name: "ReturnLocation",
                table: "OrderReturns");

            migrationBuilder.DropColumn(
                name: "ReturnToSupplier",
                table: "OrderReturns");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "OrderReturns");

            migrationBuilder.DropColumn(
                name: "Condition",
                table: "OrderReturnItems");
        }
    }
}
