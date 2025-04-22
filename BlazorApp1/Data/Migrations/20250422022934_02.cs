using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class _02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "c346f0af-3878-47f0-9b50-9627cb09cd1b");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "c7609209-3ae6-4181-bbf1-841f29e3ebc4");

            migrationBuilder.AlterColumn<int>(
                name: "Genero",
                table: "Pacientes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataNascimento",
                table: "Pacientes",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "Avatar",
                table: "Pacientes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "IdentityRole",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "ca7d9970-1cbd-4b40-aaca-129fb77af0c5", "70c86a5f-14e3-42ea-83a4-24d0eff6ba38", "Paciente", "PACIENTE" },
                    { "db6e8dc6-cfeb-439d-a860-65a5844dc8e8", "4f047c3a-560c-417b-b21a-d0d809a7c2c3", "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "ca7d9970-1cbd-4b40-aaca-129fb77af0c5");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "db6e8dc6-cfeb-439d-a860-65a5844dc8e8");

            migrationBuilder.DropColumn(
                name: "Avatar",
                table: "Pacientes");

            migrationBuilder.AlterColumn<int>(
                name: "Genero",
                table: "Pacientes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataNascimento",
                table: "Pacientes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "IdentityRole",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "c346f0af-3878-47f0-9b50-9627cb09cd1b", "9bccedfa-12e6-41c0-b896-8215d1ae8da1", "Paciente", "PACIENTE" },
                    { "c7609209-3ae6-4181-bbf1-841f29e3ebc4", "9de33982-1a50-4388-8c0b-6c0af30e5438", "Admin", "ADMIN" }
                });
        }
    }
}
