using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class _04 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "305cceb4-b367-4861-aeeb-78c3f1039ea5");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "bff2446b-b3dd-4d95-b44e-ab894996e1ce");

            migrationBuilder.AddColumn<string>(
                name: "Cor",
                table: "Pacientes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "IdentityRole",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "00a7f571-f955-4513-bfd1-f778ce53b822", "a6585a6f-f4de-4449-97c7-aedffb3f35bb", "Paciente", "PACIENTE" },
                    { "21cdc8c8-5bcf-40ba-a6c9-46a01cdb9579", "e423dbb6-2c76-4e28-8dea-d9dc6e6725ce", "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "00a7f571-f955-4513-bfd1-f778ce53b822");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "21cdc8c8-5bcf-40ba-a6c9-46a01cdb9579");

            migrationBuilder.DropColumn(
                name: "Cor",
                table: "Pacientes");

            migrationBuilder.InsertData(
                table: "IdentityRole",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "305cceb4-b367-4861-aeeb-78c3f1039ea5", "b9b66b83-c550-4dbd-b390-c0d53c223b46", "Paciente", "PACIENTE" },
                    { "bff2446b-b3dd-4d95-b44e-ab894996e1ce", "a07c38b1-e0c2-475d-a574-345fdc0d78bc", "Admin", "ADMIN" }
                });
        }
    }
}
