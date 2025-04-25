using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class _06 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "2cee0663-134a-4a7d-a7c0-32fb4577d718");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "eba5fa0a-0ccc-4244-9b6e-86fee7e0d78f");

            migrationBuilder.AddColumn<string>(
                name: "Horario_Atendimento",
                table: "Pacientes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "IdentityRole",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "2daa0ee4-0515-4b7b-ac56-366311b12c68", "739e62cd-aa8b-4b77-a4d5-64a361ba1712", "Paciente", "PACIENTE" },
                    { "a61589de-2982-45cd-a19d-16a79f65402c", "5b4ef8d0-dadd-4603-bf87-bf0ad61d7f61", "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "2daa0ee4-0515-4b7b-ac56-366311b12c68");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "a61589de-2982-45cd-a19d-16a79f65402c");

            migrationBuilder.DropColumn(
                name: "Horario_Atendimento",
                table: "Pacientes");

            migrationBuilder.InsertData(
                table: "IdentityRole",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "2cee0663-134a-4a7d-a7c0-32fb4577d718", "e9f1bd13-f47a-4795-b33f-076b5ec0f631", "Paciente", "PACIENTE" },
                    { "eba5fa0a-0ccc-4244-9b6e-86fee7e0d78f", "97176e78-5d94-4b3b-9f9d-a5f4de913593", "Admin", "ADMIN" }
                });
        }
    }
}
