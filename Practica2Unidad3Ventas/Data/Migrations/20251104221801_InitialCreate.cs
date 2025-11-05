using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Practica2Unidad3Ventas.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5d4725d6-6dc4-4d3f-ab81-dda36159300e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "e395e571-2e73-46e2-b71c-097cdede1ba5", "AQAAAAIAAYagAAAAEKOBZr9KQbr6cJo2yEaJWod6+5l7O7z32rGvqGiDRy7jhnRtiVtRuBjhVeSF5OfnXw==", "c8bba413-37c9-4d0e-9c4e-b07f374f57a0" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5d4725d6-6dc4-4d3f-ab81-dda36159300e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "aa9839a8-8ea7-42f8-a1c1-b83ef2923f31", "AQAAAAIAAYagAAAAEHqfGS+73NfNpVab99nP+hA0H3DLWjFDsCJ0isfkVg4AjQUtCkL2snBiDMBaz+dg/A==", "2390bf6e-a513-43f1-b40c-34208c18d5e8" });
        }
    }
}
