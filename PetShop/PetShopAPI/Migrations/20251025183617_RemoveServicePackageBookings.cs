using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetShopAPI.Migrations
{
    /// <inheritdoc />
    public partial class RemoveServicePackageBookings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Kiểm tra và xóa ràng buộc nếu tồn tại
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_ServiceBookings_ServicePackages_ServicePackageId')
                BEGIN
                    ALTER TABLE [ServiceBookings] DROP CONSTRAINT [FK_ServiceBookings_ServicePackages_ServicePackageId];
                END
            ");

            // Kiểm tra và xóa index nếu tồn tại
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ServiceBookings_ServicePackageId' AND object_id = OBJECT_ID('ServiceBookings'))
                BEGIN
                    DROP INDEX [IX_ServiceBookings_ServicePackageId] ON [ServiceBookings];
                END
            ");

            // Kiểm tra và xóa cột nếu tồn tại
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.columns WHERE name = 'ServicePackageId' AND object_id = OBJECT_ID('ServiceBookings'))
                BEGIN
                    ALTER TABLE [ServiceBookings] DROP COLUMN [ServicePackageId];
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Kiểm tra và thêm cột nếu chưa tồn tại
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE name = 'ServicePackageId' AND object_id = OBJECT_ID('ServiceBookings'))
                BEGIN
                    ALTER TABLE [ServiceBookings] ADD [ServicePackageId] int NULL;
                END
            ");

            // Kiểm tra và tạo index nếu chưa tồn tại
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ServiceBookings_ServicePackageId' AND object_id = OBJECT_ID('ServiceBookings'))
                BEGIN
                    CREATE NONCLUSTERED INDEX [IX_ServiceBookings_ServicePackageId] ON [ServiceBookings] ([ServicePackageId]);
                END
            ");

            // Kiểm tra và tạo ràng buộc nếu chưa tồn tại
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_ServiceBookings_ServicePackages_ServicePackageId')
                BEGIN
                    ALTER TABLE [ServiceBookings] 
                    ADD CONSTRAINT [FK_ServiceBookings_ServicePackages_ServicePackageId] 
                    FOREIGN KEY ([ServicePackageId]) REFERENCES [ServicePackages]([Id]);
                END
            ");
        }
    }
}
