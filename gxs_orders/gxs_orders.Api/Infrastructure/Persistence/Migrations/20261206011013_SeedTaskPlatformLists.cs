using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace gxs_orders.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedTaskPlatformLists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "TaskPlatformLists",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ExternalListId", "Platform", "Status", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "system", "6b14b480490b84a0a24ad257", "Trello", 0, null, null },
                    { 2, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "system", "6b14b485a69a4c9b0acf0ed8", "Trello", 1, null, null },
                    { 3, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "system", "6b14b48ad8e9dd16b2b050fc", "Trello", 2, null, null },
                    { 4, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "system", "6b14b490ec6a495ec2e8259a", "Trello", 3, null, null },
                    { 5, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "system", "6b14b492359b865fb0b01238", "Trello", 4, null, null },
                    { 6, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "system", "6b14b496faf14d24892bd2ec", "Trello", 5, null, null },
                    { 7, new DateTime(2026, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "system", "6b14b49b51a4c601d3073150", "Trello", 6, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TaskPlatformLists",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TaskPlatformLists",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TaskPlatformLists",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "TaskPlatformLists",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "TaskPlatformLists",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "TaskPlatformLists",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "TaskPlatformLists",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
