using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetShopAPI.Migrations
{
    /// <inheritdoc />
    public partial class FixServiceBookingRelationshipsV3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Kiểm tra và xóa ràng buộc nếu tồn tại trước khi tạo lại
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_ServiceBookings_AspNetUsers_CustomerId1')
                BEGIN
                    ALTER TABLE [ServiceBookings] DROP CONSTRAINT [FK_ServiceBookings_AspNetUsers_CustomerId1];
                END
            ");

            // Kiểm tra và xóa index nếu tồn tại
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ServiceBookings_CustomerId1' AND object_id = OBJECT_ID('ServiceBookings'))
                BEGIN
                    DROP INDEX [IX_ServiceBookings_CustomerId1] ON [ServiceBookings];
                END
            ");

            // Kiểm tra và xóa cột nếu tồn tại
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.columns WHERE name = 'CustomerId1' AND object_id = OBJECT_ID('ServiceBookings'))
                BEGIN
                    ALTER TABLE [ServiceBookings] DROP COLUMN [CustomerId1];
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Kiểm tra và thêm cột nếu chưa tồn tại
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'CustomerId1' AND object_id = OBJECT_ID('ServiceBookings'))
                BEGIN
                    ALTER TABLE [ServiceBookings] ADD [CustomerId1] nvarchar(450) NOT NULL DEFAULT '';
                END
            ");

            // Kiểm tra và tạo index nếu chưa tồn tại
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ServiceBookings_CustomerId1' AND object_id = OBJECT_ID('ServiceBookings'))
                BEGIN
                    CREATE NONCLUSTERED INDEX [IX_ServiceBookings_CustomerId1] ON [ServiceBookings] ([CustomerId1]);
                END
            ");

            // Kiểm tra và tạo ràng buộc nếu chưa tồn tại
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_ServiceBookings_AspNetUsers_CustomerId1')
                BEGIN
                    ALTER TABLE [ServiceBookings] 
                    ADD CONSTRAINT [FK_ServiceBookings_AspNetUsers_CustomerId1] 
                    FOREIGN KEY ([CustomerId1]) REFERENCES [AspNetUsers]([Id]) ON DELETE CASCADE;
                END
            ");
        }
    }
}
