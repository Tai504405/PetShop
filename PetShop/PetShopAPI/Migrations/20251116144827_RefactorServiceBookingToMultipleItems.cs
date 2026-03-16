using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetShopAPI.Migrations
{
    /// <inheritdoc />
    public partial class RefactorServiceBookingToMultipleItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceBookings_ServicePackages_ServicePackageId",
                table: "ServiceBookings");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceBookings_Services_ServiceId",
                table: "ServiceBookings");

            migrationBuilder.DropIndex(
                name: "IX_ServiceBookings_ServiceId",
                table: "ServiceBookings");

            migrationBuilder.DropIndex(
                name: "IX_ServiceBookings_ServicePackageId",
                table: "ServiceBookings");

            migrationBuilder.DropColumn(
                name: "AssignedStaffId",
                table: "ServiceBookings");

            migrationBuilder.DropColumn(
                name: "AssignedStaffName",
                table: "ServiceBookings");

            migrationBuilder.DropColumn(
                name: "DurationDays",
                table: "ServiceBookings");

            migrationBuilder.DropColumn(
                name: "PackagePrice",
                table: "ServiceBookings");

            migrationBuilder.DropColumn(
                name: "ServicePackageId",
                table: "ServiceBookings");

            migrationBuilder.RenameColumn(
                name: "ServiceId",
                table: "ServiceBookings",
                newName: "TotalDurationMinutes");

            migrationBuilder.RenameColumn(
                name: "PriceAtBooking",
                table: "ServiceBookings",
                newName: "TotalPrice");

            migrationBuilder.RenameColumn(
                name: "BookingDateTime",
                table: "ServiceBookings",
                newName: "StartTime");

            migrationBuilder.AddColumn<DateTime>(
                name: "EndTime",
                table: "ServiceBookings",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "BookingItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceBookingId = table.Column<int>(type: "int", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    ServicePackageId = table.Column<int>(type: "int", nullable: true),
                    PriceAtBooking = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PackagePrice = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    AssignedStaffId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    AssignedStaffName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternalNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingItems_AspNetUsers_AssignedStaffId",
                        column: x => x.AssignedStaffId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BookingItems_ServiceBookings_ServiceBookingId",
                        column: x => x.ServiceBookingId,
                        principalTable: "ServiceBookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookingItems_ServicePackages_ServicePackageId",
                        column: x => x.ServicePackageId,
                        principalTable: "ServicePackages",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BookingItems_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookingItems_AssignedStaffId",
                table: "BookingItems",
                column: "AssignedStaffId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingItems_ServiceBookingId",
                table: "BookingItems",
                column: "ServiceBookingId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingItems_ServiceId",
                table: "BookingItems",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingItems_ServicePackageId",
                table: "BookingItems",
                column: "ServicePackageId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookingItems");

            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "ServiceBookings");

            migrationBuilder.RenameColumn(
                name: "TotalPrice",
                table: "ServiceBookings",
                newName: "PriceAtBooking");

            migrationBuilder.RenameColumn(
                name: "TotalDurationMinutes",
                table: "ServiceBookings",
                newName: "ServiceId");

            migrationBuilder.RenameColumn(
                name: "StartTime",
                table: "ServiceBookings",
                newName: "BookingDateTime");

            migrationBuilder.AddColumn<string>(
                name: "AssignedStaffId",
                table: "ServiceBookings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AssignedStaffName",
                table: "ServiceBookings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DurationDays",
                table: "ServiceBookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "PackagePrice",
                table: "ServiceBookings",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServicePackageId",
                table: "ServiceBookings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceBookings_ServiceId",
                table: "ServiceBookings",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_ServiceBookings_ServicePackageId",
                table: "ServiceBookings",
                column: "ServicePackageId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceBookings_ServicePackages_ServicePackageId",
                table: "ServiceBookings",
                column: "ServicePackageId",
                principalTable: "ServicePackages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceBookings_Services_ServiceId",
                table: "ServiceBookings",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id");
        }
    }
}
