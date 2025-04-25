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
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "00a7f571-f955-4513-bfd1-f778ce53b822");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "21cdc8c8-5bcf-40ba-a6c9-46a01cdb9579");

            migrationBuilder.AddColumn<bool>(
                name: "Pre_Cadastro",
                table: "Pacientes",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.InsertData(
                table: "IdentityRole",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "2cee0663-134a-4a7d-a7c0-32fb4577d718", "e9f1bd13-f47a-4795-b33f-076b5ec0f631", "Paciente", "PACIENTE" },
                    { "eba5fa0a-0ccc-4244-9b6e-86fee7e0d78f", "97176e78-5d94-4b3b-9f9d-a5f4de913593", "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "2cee0663-134a-4a7d-a7c0-32fb4577d718");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "eba5fa0a-0ccc-4244-9b6e-86fee7e0d78f");

            migrationBuilder.DropColumn(
                name: "Pre_Cadastro",
                table: "Pacientes");

            migrationBuilder.InsertData(
                table: "IdentityRole",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "00a7f571-f955-4513-bfd1-f778ce53b822", "a6585a6f-f4de-4449-97c7-aedffb3f35bb", "Paciente", "PACIENTE" },
                    { "21cdc8c8-5bcf-40ba-a6c9-46a01cdb9579", "e423dbb6-2c76-4e28-8dea-d9dc6e6725ce", "Admin", "ADMIN" }
                });
        }
    }
}
