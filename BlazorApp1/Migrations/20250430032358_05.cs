using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class _05 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6344817c-fea5-4917-a883-cb0600fc55e5");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "e6b8a2d1-8e17-40e5-b5bd-5f955798b727");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "7967bb02-1eaa-4e37-9899-6fb93870179f", "31440f01-2f02-488b-b1e4-58a58b4cf71c", "Paciente", "PACIENTE" },
                    { "ae43509b-7653-4cb9-ba13-12ef5483743a", "ad087e75-780c-43bf-917e-e2588a6b2a2f", "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7967bb02-1eaa-4e37-9899-6fb93870179f");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ae43509b-7653-4cb9-ba13-12ef5483743a");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "6344817c-fea5-4917-a883-cb0600fc55e5", "0bcc6e6c-3bea-45d7-8626-246de265b2d7", "Paciente", "PACIENTE" },
                    { "e6b8a2d1-8e17-40e5-b5bd-5f955798b727", "aa008b22-a010-4c19-b960-bef45645b716", "Admin", "ADMIN" }
                });
        }
    }
}
