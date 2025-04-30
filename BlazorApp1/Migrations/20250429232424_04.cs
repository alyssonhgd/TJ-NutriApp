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
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "0e4d4c11-5ea1-4330-beaf-a44191394cc1");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "43fb45c6-5fe4-4583-8b1c-8abdc4394bca");

            migrationBuilder.AlterColumn<string>(
                name: "Estrategia",
                table: "Pacientes",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "6344817c-fea5-4917-a883-cb0600fc55e5", "0bcc6e6c-3bea-45d7-8626-246de265b2d7", "Paciente", "PACIENTE" },
                    { "e6b8a2d1-8e17-40e5-b5bd-5f955798b727", "aa008b22-a010-4c19-b960-bef45645b716", "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "6344817c-fea5-4917-a883-cb0600fc55e5");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "e6b8a2d1-8e17-40e5-b5bd-5f955798b727");

            migrationBuilder.AlterColumn<string>(
                name: "Estrategia",
                table: "Pacientes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "0e4d4c11-5ea1-4330-beaf-a44191394cc1", "830298f9-acac-4ca4-85c1-65eca93c96a0", "Paciente", "PACIENTE" },
                    { "43fb45c6-5fe4-4583-8b1c-8abdc4394bca", "58f7917c-a078-4716-81db-c5246d7e6080", "Admin", "ADMIN" }
                });
        }
    }
}
