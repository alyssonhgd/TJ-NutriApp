using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BlazorApp1.Migrations
{
    /// <inheritdoc />
    public partial class _03 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pacientes_Fotos_FotoId",
                table: "Pacientes");

            migrationBuilder.DropIndex(
                name: "IX_Pacientes_FotoId",
                table: "Pacientes");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "ca7d9970-1cbd-4b40-aaca-129fb77af0c5");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "db6e8dc6-cfeb-439d-a860-65a5844dc8e8");

            migrationBuilder.AddColumn<Guid>(
                name: "PacienteId",
                table: "Fotos",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.InsertData(
                table: "IdentityRole",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "305cceb4-b367-4861-aeeb-78c3f1039ea5", "b9b66b83-c550-4dbd-b390-c0d53c223b46", "Paciente", "PACIENTE" },
                    { "bff2446b-b3dd-4d95-b44e-ab894996e1ce", "a07c38b1-e0c2-475d-a574-345fdc0d78bc", "Admin", "ADMIN" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Fotos_PacienteId",
                table: "Fotos",
                column: "PacienteId",
                unique: true,
                filter: "[PacienteId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Fotos_Pacientes_PacienteId",
                table: "Fotos",
                column: "PacienteId",
                principalTable: "Pacientes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Fotos_Pacientes_PacienteId",
                table: "Fotos");

            migrationBuilder.DropIndex(
                name: "IX_Fotos_PacienteId",
                table: "Fotos");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "305cceb4-b367-4861-aeeb-78c3f1039ea5");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "bff2446b-b3dd-4d95-b44e-ab894996e1ce");

            migrationBuilder.DropColumn(
                name: "PacienteId",
                table: "Fotos");

            migrationBuilder.InsertData(
                table: "IdentityRole",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "ca7d9970-1cbd-4b40-aaca-129fb77af0c5", "70c86a5f-14e3-42ea-83a4-24d0eff6ba38", "Paciente", "PACIENTE" },
                    { "db6e8dc6-cfeb-439d-a860-65a5844dc8e8", "4f047c3a-560c-417b-b21a-d0d809a7c2c3", "Admin", "ADMIN" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Pacientes_FotoId",
                table: "Pacientes",
                column: "FotoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pacientes_Fotos_FotoId",
                table: "Pacientes",
                column: "FotoId",
                principalTable: "Fotos",
                principalColumn: "Id");
        }
    }
}
