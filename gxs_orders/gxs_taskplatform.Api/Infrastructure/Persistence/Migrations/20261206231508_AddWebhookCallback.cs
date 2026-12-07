using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gxs_taskplatform.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddWebhookCallback : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CallbackUrl",
                table: "TaskRequests",
                type: "nvarchar(2048)",
                maxLength: 2048,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "NotifiedAt",
                table: "TaskRequests",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CallbackUrl",
                table: "TaskRequests");

            migrationBuilder.DropColumn(
                name: "NotifiedAt",
                table: "TaskRequests");
        }
    }
}
