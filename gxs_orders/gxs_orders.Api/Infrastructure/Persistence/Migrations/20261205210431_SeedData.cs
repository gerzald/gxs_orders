using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace gxs_orders.Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "CreatedAt", "Email", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ana.perez@example.com", "Ana Pérez", null },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "luis.gomez@example.com", "Luis Gómez", null },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "maria.lopez@example.com", "María López", null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Color", "CreatedAt", "Name", "Price", "ProductType", "Size", "Sku", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Blanco", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Camiseta Clásica", 19.99m, "TShirt", "M", "TSH-001", null },
                    { 2, "Negro", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Camiseta Premium", 29.99m, "TShirt", "L", "TSH-002", null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CapacityMl", "Color", "CreatedAt", "Name", "Price", "ProductType", "Sku", "UpdatedAt" },
                values: new object[,]
                {
                    { 3, 330, "Blanco", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Taza Estándar", 9.99m, "Mug", "MUG-001", null },
                    { 4, 450, "Negro", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Taza Grande", 12.99m, "Mug", "MUG-002", null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CreatedAt", "HeightCm", "Name", "Paper", "Price", "ProductType", "Sku", "UpdatedAt", "WidthCm" },
                values: new object[,]
                {
                    { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 42.0m, "Póster A3", "Mate", 14.99m, "Poster", "POS-001", null, 29.7m },
                    { 6, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 59.4m, "Póster A2", "Brillante", 24.99m, "Poster", "POS-002", null, 42.0m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CreatedAt", "CustomerId", "Description", "OrderDate", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Pedido de camisetas y tazas", new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Utc), "Recibida", null },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Pedido de pósters", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), "EnProduccion", null },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, "Pedido mixto", new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Utc), "Entregada", null }
                });

            migrationBuilder.InsertData(
                table: "OrderAttachments",
                columns: new[] { "Id", "OrderId", "Type", "Url" },
                values: new object[,]
                {
                    { 1, 1, "image/png", "https://example.com/arte/orden-1-diseno.png" },
                    { 2, 2, "application/pdf", "https://example.com/arte/orden-2-poster.pdf" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderId", "ProductId", "Price", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 19.99m, 2 },
                    { 1, 3, 9.99m, 1 },
                    { 2, 5, 14.99m, 3 },
                    { 2, 6, 24.99m, 1 },
                    { 3, 2, 29.99m, 1 },
                    { 3, 4, 12.99m, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderAttachments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderAttachments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 2, 5 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 2, 6 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumns: new[] { "OrderId", "ProductId" },
                keyValues: new object[] { 3, 4 });

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
