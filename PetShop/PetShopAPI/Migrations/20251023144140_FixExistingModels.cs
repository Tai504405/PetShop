using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetShopAPI.Migrations
{
    /// <inheritdoc />
    public partial class FixExistingModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttributeValues_AttributeDefinitions_AttributeDefinitionId",
                table: "AttributeValues");

            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Categories_ParentId",
                table: "Categories");

            migrationBuilder.DropForeignKey(
                name: "FK_CategoryAttributes_AttributeDefinitions_AttributeDefinitionId",
                table: "CategoryAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_CategoryAttributes_Categories_CategoryId",
                table: "CategoryAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Products_ProductId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_AspNetUsers_CustomerId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductAttributes_AttributeValues_AttributeValueId",
                table: "ProductAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Brands_BrandId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewMedia_Reviews_ReviewId",
                table: "ReviewMedia");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_AspNetUsers_UserId",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceBookings_AspNetUsers_CustomerId",
                table: "ServiceBookings");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceBookings_ServicePackages_ServicePackageId",
                table: "ServiceBookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Wishlists_AspNetUsers_UserId",
                table: "Wishlists");

            migrationBuilder.DropForeignKey(
                name: "FK_Wishlists_Products_ProductId",
                table: "Wishlists");

            migrationBuilder.DropIndex(
                name: "IX_Products_Slug",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Pages_Slug",
                table: "Pages");

            migrationBuilder.DropIndex(
                name: "IX_NewsletterSubscribers_Email",
                table: "NewsletterSubscribers");

            migrationBuilder.DropIndex(
                name: "IX_Categories_Slug",
                table: "Categories");

            migrationBuilder.DropIndex(
                name: "IX_Brands_Slug",
                table: "Brands");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReviewMedia",
                table: "ReviewMedia");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CategoryAttributes",
                table: "CategoryAttributes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttributeValues",
                table: "AttributeValues");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttributeDefinitions",
                table: "AttributeDefinitions");

            migrationBuilder.DropIndex(
                name: "IX_AttributeDefinitions_Code",
                table: "AttributeDefinitions");

            migrationBuilder.RenameTable(
                name: "ReviewMedia",
                newName: "ReviewMedias");

            migrationBuilder.RenameTable(
                name: "CategoryAttributes",
                newName: "CategoryAttribute");

            migrationBuilder.RenameTable(
                name: "AttributeValues",
                newName: "AttributeValue");

            migrationBuilder.RenameTable(
                name: "AttributeDefinitions",
                newName: "AttributeDefinition");

            migrationBuilder.RenameIndex(
                name: "IX_ReviewMedia_ReviewId",
                table: "ReviewMedias",
                newName: "IX_ReviewMedias_ReviewId");

            migrationBuilder.RenameIndex(
                name: "IX_CategoryAttributes_AttributeDefinitionId",
                table: "CategoryAttribute",
                newName: "IX_CategoryAttribute_AttributeDefinitionId");

            migrationBuilder.RenameIndex(
                name: "IX_AttributeValues_AttributeDefinitionId",
                table: "AttributeValue",
                newName: "IX_AttributeValue_AttributeDefinitionId");

            migrationBuilder.AlterColumn<int>(
                name: "ProductId",
                table: "Wishlists",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Wishlists",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)")
                .Annotation("Relational:ColumnOrder", 0);

            migrationBuilder.AddColumn<string>(
                name: "UserId1",
                table: "Wishlists",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CustomerId1",
                table: "ServiceBookings",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "ServicePackageId1",
                table: "ServiceBookings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UserId1",
                table: "Reviews",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Products",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETUTCDATE()");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "CategoryAttribute",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReviewMedias",
                table: "ReviewMedias",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CategoryAttribute",
                table: "CategoryAttribute",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttributeValue",
                table: "AttributeValue",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttributeDefinition",
                table: "AttributeDefinition",
                column: "Id");

            // Check if ConversationSessions table exists before creating it
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ConversationSessions' AND xtype='U')
                BEGIN
                    CREATE TABLE [ConversationSessions] (
                        [Id] uniqueidentifier NOT NULL,
                        [UserId] nvarchar(max) NULL,
                        [CreatedAt] datetime2 NOT NULL,
                        CONSTRAINT [PK_ConversationSessions] PRIMARY KEY ([Id])
                    );
                END
            ");

            // Check if ChatMessages table exists before creating it
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ChatMessages' AND xtype='U')
                BEGIN
                    CREATE TABLE [ChatMessages] (
                        [Id] int NOT NULL IDENTITY,
                        [ConversationSessionId] uniqueidentifier NOT NULL,
                        [Role] nvarchar(max) NOT NULL,
                        [Content] nvarchar(max) NOT NULL,
                        [Timestamp] datetime2 NOT NULL,
                        CONSTRAINT [PK_ChatMessages] PRIMARY KEY ([Id]),
                        CONSTRAINT [FK_ChatMessages_ConversationSessions_ConversationSessionId] FOREIGN KEY ([ConversationSessionId]) REFERENCES [ConversationSessions] ([Id]) ON DELETE CASCADE
                    );
                END
            ");

            // Check if index exists before creating it
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Wishlists_UserId1' AND object_id = OBJECT_ID('Wishlists'))
                BEGIN
                    CREATE INDEX [IX_Wishlists_UserId1] ON [Wishlists] ([UserId1]);
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_ServiceBookings_CustomerId1' AND object_id = OBJECT_ID('ServiceBookings'))
                BEGIN
                    CREATE INDEX [IX_ServiceBookings_CustomerId1] ON [ServiceBookings] ([CustomerId1]);
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_ServiceBookings_ServicePackageId1' AND object_id = OBJECT_ID('ServiceBookings'))
                BEGIN
                    CREATE INDEX [IX_ServiceBookings_ServicePackageId1] ON [ServiceBookings] ([ServicePackageId1]);
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Reviews_UserId1' AND object_id = OBJECT_ID('Reviews'))
                BEGIN
                    CREATE INDEX [IX_Reviews_UserId1] ON [Reviews] ([UserId1]);
                END
            ");

            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_CategoryAttribute_CategoryId' AND object_id = OBJECT_ID('CategoryAttribute'))
                BEGIN
                    CREATE INDEX [IX_CategoryAttribute_CategoryId] ON [CategoryAttribute] ([CategoryId]);
                END
            ");

            // Check if index exists before creating it
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_ChatMessages_ConversationSessionId' AND object_id = OBJECT_ID('ChatMessages'))
                BEGIN
                    CREATE INDEX [IX_ChatMessages_ConversationSessionId] ON [ChatMessages] ([ConversationSessionId]);
                END
            ");

            migrationBuilder.AddForeignKey(
                name: "FK_AttributeValue_AttributeDefinition_AttributeDefinitionId",
                table: "AttributeValue",
                column: "AttributeDefinitionId",
                principalTable: "AttributeDefinition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Categories_ParentId",
                table: "Categories",
                column: "ParentId",
                principalTable: "Categories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryAttribute_AttributeDefinition_AttributeDefinitionId",
                table: "CategoryAttribute",
                column: "AttributeDefinitionId",
                principalTable: "AttributeDefinition",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryAttribute_Categories_CategoryId",
                table: "CategoryAttribute",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Products_ProductId",
                table: "OrderItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_AspNetUsers_CustomerId",
                table: "Orders",
                column: "CustomerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductAttributes_AttributeValue_AttributeValueId",
                table: "ProductAttributes",
                column: "AttributeValueId",
                principalTable: "AttributeValue",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Brands_BrandId",
                table: "Products",
                column: "BrandId",
                principalTable: "Brands",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewMedias_Reviews_ReviewId",
                table: "ReviewMedias",
                column: "ReviewId",
                principalTable: "Reviews",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_AspNetUsers_UserId",
                table: "Reviews",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_AspNetUsers_UserId1",
                table: "Reviews",
                column: "UserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceBookings_AspNetUsers_CustomerId",
                table: "ServiceBookings",
                column: "CustomerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceBookings_AspNetUsers_CustomerId1",
                table: "ServiceBookings",
                column: "CustomerId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceBookings_ServicePackages_ServicePackageId",
                table: "ServiceBookings",
                column: "ServicePackageId",
                principalTable: "ServicePackages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceBookings_ServicePackages_ServicePackageId1",
                table: "ServiceBookings",
                column: "ServicePackageId1",
                principalTable: "ServicePackages",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Wishlists_AspNetUsers_UserId",
                table: "Wishlists",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Wishlists_AspNetUsers_UserId1",
                table: "Wishlists",
                column: "UserId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Wishlists_Products_ProductId",
                table: "Wishlists",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttributeValue_AttributeDefinition_AttributeDefinitionId",
                table: "AttributeValue");

            migrationBuilder.DropForeignKey(
                name: "FK_Categories_Categories_ParentId",
                table: "Categories");

            migrationBuilder.DropForeignKey(
                name: "FK_CategoryAttribute_AttributeDefinition_AttributeDefinitionId",
                table: "CategoryAttribute");

            migrationBuilder.DropForeignKey(
                name: "FK_CategoryAttribute_Categories_CategoryId",
                table: "CategoryAttribute");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Products_ProductId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_AspNetUsers_CustomerId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductAttributes_AttributeValue_AttributeValueId",
                table: "ProductAttributes");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Brands_BrandId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewMedias_Reviews_ReviewId",
                table: "ReviewMedias");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_AspNetUsers_UserId",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_Reviews_AspNetUsers_UserId1",
                table: "Reviews");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceBookings_AspNetUsers_CustomerId",
                table: "ServiceBookings");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceBookings_AspNetUsers_CustomerId1",
                table: "ServiceBookings");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceBookings_ServicePackages_ServicePackageId",
                table: "ServiceBookings");

            migrationBuilder.DropForeignKey(
                name: "FK_ServiceBookings_ServicePackages_ServicePackageId1",
                table: "ServiceBookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Wishlists_AspNetUsers_UserId",
                table: "Wishlists");

            migrationBuilder.DropForeignKey(
                name: "FK_Wishlists_AspNetUsers_UserId1",
                table: "Wishlists");

            migrationBuilder.DropForeignKey(
                name: "FK_Wishlists_Products_ProductId",
                table: "Wishlists");

            // Check if ChatMessages table exists before dropping it
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sysobjects WHERE name='ChatMessages' AND xtype='U')
                BEGIN
                    DROP TABLE [ChatMessages];
                END
            ");

            // Check if ConversationSessions table exists before dropping it
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sysobjects WHERE name='ConversationSessions' AND xtype='U')
                BEGIN
                    DROP TABLE [ConversationSessions];
                END
            ");

            // Check if indexes exist before dropping them
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Wishlists_UserId1' AND object_id = OBJECT_ID('Wishlists'))
                BEGIN
                    DROP INDEX [IX_Wishlists_UserId1] ON [Wishlists];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes WHERE name='IX_ServiceBookings_CustomerId1' AND object_id = OBJECT_ID('ServiceBookings'))
                BEGIN
                    DROP INDEX [IX_ServiceBookings_CustomerId1] ON [ServiceBookings];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes WHERE name='IX_ServiceBookings_ServicePackageId1' AND object_id = OBJECT_ID('ServiceBookings'))
                BEGIN
                    DROP INDEX [IX_ServiceBookings_ServicePackageId1] ON [ServiceBookings];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes WHERE name='IX_Reviews_UserId1' AND object_id = OBJECT_ID('Reviews'))
                BEGIN
                    DROP INDEX [IX_Reviews_UserId1] ON [Reviews];
                END
            ");

            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes WHERE name='IX_CategoryAttribute_CategoryId' AND object_id = OBJECT_ID('CategoryAttribute'))
                BEGIN
                    DROP INDEX [IX_CategoryAttribute_CategoryId] ON [CategoryAttribute];
                END
            ");

            // Check if index exists before dropping it
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sys.indexes WHERE name='IX_ChatMessages_ConversationSessionId' AND object_id = OBJECT_ID('ChatMessages'))
                BEGIN
                    DROP INDEX [IX_ChatMessages_ConversationSessionId] ON [ChatMessages];
                END
            ");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReviewMedias",
                table: "ReviewMedias");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CategoryAttribute",
                table: "CategoryAttribute");

            migrationBuilder.DropIndex(
                name: "IX_CategoryAttribute_CategoryId",
                table: "CategoryAttribute");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttributeValue",
                table: "AttributeValue");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttributeDefinition",
                table: "AttributeDefinition");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "Wishlists");

            migrationBuilder.DropColumn(
                name: "CustomerId1",
                table: "ServiceBookings");

            migrationBuilder.DropColumn(
                name: "ServicePackageId1",
                table: "ServiceBookings");

            migrationBuilder.DropColumn(
                name: "UserId1",
                table: "Reviews");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "CategoryAttribute");

            migrationBuilder.RenameTable(
                name: "ReviewMedias",
                newName: "ReviewMedia");

            migrationBuilder.RenameTable(
                name: "CategoryAttribute",
                newName: "CategoryAttributes");

            migrationBuilder.RenameTable(
                name: "AttributeValue",
                newName: "AttributeValues");

            migrationBuilder.RenameTable(
                name: "AttributeDefinition",
                newName: "AttributeDefinitions");

            migrationBuilder.RenameIndex(
                name: "IX_ReviewMedias_ReviewId",
                table: "ReviewMedia",
                newName: "IX_ReviewMedia_ReviewId");

            migrationBuilder.RenameIndex(
                name: "IX_CategoryAttribute_AttributeDefinitionId",
                table: "CategoryAttributes",
                newName: "IX_CategoryAttributes_AttributeDefinitionId");

            migrationBuilder.RenameIndex(
                name: "IX_AttributeValue_AttributeDefinitionId",
                table: "AttributeValues",
                newName: "IX_AttributeValues_AttributeDefinitionId");

            migrationBuilder.AlterColumn<int>(
                name: "ProductId",
                table: "Wishlists",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Wishlists",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)")
                .OldAnnotation("Relational:ColumnOrder", 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Products",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETUTCDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReviewMedia",
                table: "ReviewMedia",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CategoryAttributes",
                table: "CategoryAttributes",
                columns: new[] { "CategoryId", "AttributeDefinitionId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttributeValues",
                table: "AttributeValues",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttributeDefinitions",
                table: "AttributeDefinitions",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Slug",
                table: "Products",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pages_Slug",
                table: "Pages",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NewsletterSubscribers_Email",
                table: "NewsletterSubscribers",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                table: "Categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Brands_Slug",
                table: "Brands",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttributeDefinitions_Code",
                table: "AttributeDefinitions",
                column: "Code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AttributeValues_AttributeDefinitions_AttributeDefinitionId",
                table: "AttributeValues",
                column: "AttributeDefinitionId",
                principalTable: "AttributeDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Categories_Categories_ParentId",
                table: "Categories",
                column: "ParentId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryAttributes_AttributeDefinitions_AttributeDefinitionId",
                table: "CategoryAttributes",
                column: "AttributeDefinitionId",
                principalTable: "AttributeDefinitions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryAttributes_Categories_CategoryId",
                table: "CategoryAttributes",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Products_ProductId",
                table: "OrderItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_AspNetUsers_CustomerId",
                table: "Orders",
                column: "CustomerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductAttributes_AttributeValues_AttributeValueId",
                table: "ProductAttributes",
                column: "AttributeValueId",
                principalTable: "AttributeValues",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Brands_BrandId",
                table: "Products",
                column: "BrandId",
                principalTable: "Brands",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewMedia_Reviews_ReviewId",
                table: "ReviewMedia",
                column: "ReviewId",
                principalTable: "Reviews",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reviews_AspNetUsers_UserId",
                table: "Reviews",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceBookings_AspNetUsers_CustomerId",
                table: "ServiceBookings",
                column: "CustomerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceBookings_ServicePackages_ServicePackageId",
                table: "ServiceBookings",
                column: "ServicePackageId",
                principalTable: "ServicePackages",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Wishlists_AspNetUsers_UserId",
                table: "Wishlists",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Wishlists_Products_ProductId",
                table: "Wishlists",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
