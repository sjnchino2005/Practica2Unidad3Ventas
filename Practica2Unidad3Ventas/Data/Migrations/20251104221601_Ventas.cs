using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Practica2Unidad3Ventas.Data.Migrations
{
    /// <inheritdoc />
    public partial class Ventas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5d4725d6-6dc4-4d3f-ab81-dda36159300e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "aa9839a8-8ea7-42f8-a1c1-b83ef2923f31", "AQAAAAIAAYagAAAAEHqfGS+73NfNpVab99nP+hA0H3DLWjFDsCJ0isfkVg4AjQUtCkL2snBiDMBaz+dg/A==", "2390bf6e-a513-43f1-b40c-34208c18d5e8" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "5d4725d6-6dc4-4d3f-ab81-dda36159300e",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9ba0c622-e8ca-4c9c-89b3-b1416a6cbaec", "AQAAAAIAAYagAAAAEFoMGMSviihdLMsWAf/toc9PJ1+y6bkxhAcoooMrTfthunT5wjyAT9FcR0OejiN6EA==", "ff5c6b73-40e6-47f8-b53e-66aa20b6a8ea" });
        }
    }
}
