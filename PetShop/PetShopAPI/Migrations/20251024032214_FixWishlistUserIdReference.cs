using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetShopAPI.Migrations
{
    /// <inheritdoc />
    public partial class FixWishlistUserIdReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Check if the constraint exists before dropping it
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Wishlists_AspNetUsers_UserId1')
                BEGIN
                    ALTER TABLE [Wishlists] DROP CONSTRAINT [FK_Wishlists_AspNetUsers_UserId1];
                END
            ");

            // Check if the index exists before dropping it
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Wishlists_UserId1' AND object_id = OBJECT_ID('Wishlists'))
                BEGIN
                    DROP INDEX [IX_Wishlists_UserId1] ON [Wishlists];
                END
            ");

            // Check if the column exists before dropping it
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.columns WHERE name = 'UserId1' AND object_id = OBJECT_ID('Wishlists'))
                BEGIN
                    ALTER TABLE [Wishlists] DROP COLUMN [UserId1];
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId1",
                table: "Wishlists",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Wishlists_UserId1",
                table: "Wishlists",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Wishlists_AspNetUsers_UserId1",
                table: "Wishlists",
                column: "UserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}