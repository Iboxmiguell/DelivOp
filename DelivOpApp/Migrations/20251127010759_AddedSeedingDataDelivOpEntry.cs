using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DelivOpApp.Migrations
{
    /// <inheritdoc />
    public partial class AddedSeedingDataDelivOpEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DelivOpEntries",
                columns: new[] { "IdPedido", "FechaPedido", "IdCliente", "NombreCliente", "RutCliente" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 6, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), 101, "Antonio Lopez", "12345678-9" },
                    { 2, new DateTime(2025, 9, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 102, "Maria Perez", "98765432-1" },
                    { 3, new DateTime(2025, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 103, "Juan Gonzalez", "11223344-5" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DelivOpEntries",
                keyColumn: "IdPedido",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DelivOpEntries",
                keyColumn: "IdPedido",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DelivOpEntries",
                keyColumn: "IdPedido",
                keyValue: 3);
        }
    }
}
