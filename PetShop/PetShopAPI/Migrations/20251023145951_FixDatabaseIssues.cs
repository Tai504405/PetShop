using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetShopAPI.Migrations
{
    /// <inheritdoc />
    public partial class FixDatabaseIssues : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name='IX_ChatMessages_ConversationSessionId' AND object_id = OBJECT_ID('ChatMessages'))
                BEGIN
                    CREATE INDEX [IX_ChatMessages_ConversationSessionId] ON [ChatMessages] ([ConversationSessionId]);
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Check if ChatMessages table exists before dropping it
            migrationBuilder.Sql(@"
                IF EXISTS (SELECT * FROM sysobjects WHERE name='ChatMessages' AND xtype='U')
                BEGIN
                    DROP INDEX [IX_ChatMessages_ConversationSessionId] ON [ChatMessages];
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
        }
    }
}
