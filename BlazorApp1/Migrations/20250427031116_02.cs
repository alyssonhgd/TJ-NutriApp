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
            migrationBuilder.DropForeignKey(
                name: "FK_Fotos_Pacientes_PacienteId",
                table: "Fotos");

            migrationBuilder.DropForeignKey(
                name: "FK_Pacientes_Planos_PlanoId",
                table: "Pacientes");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "4c2589ba-b868-406d-8b0f-dacc90021e98");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "ca50d677-965e-440f-aae3-f793e88a3d69");

            migrationBuilder.AlterColumn<Guid>(
                name: "PlanoId",
                table: "Pacientes",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "IdentityRole",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "3609674e-b3f7-47ca-afee-7b4f31de3ded", "68d79749-e51d-48d6-b717-516ceb0db077", "Admin", "ADMIN" },
                    { "542c942a-f0cd-4983-8c23-09939b57ada9", "78a23ca9-a730-4605-9cfb-ea63ebcf6dfa", "Paciente", "PACIENTE" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Fotos_Pacientes_PacienteId",
                table: "Fotos",
                column: "PacienteId",
                principalTable: "Pacientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Pacientes_Planos_PlanoId",
                table: "Pacientes",
                column: "PlanoId",
                principalTable: "Planos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Fotos_Pacientes_PacienteId",
                table: "Fotos");

            migrationBuilder.DropForeignKey(
                name: "FK_Pacientes_Planos_PlanoId",
                table: "Pacientes");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "3609674e-b3f7-47ca-afee-7b4f31de3ded");

            migrationBuilder.DeleteData(
                table: "IdentityRole",
                keyColumn: "Id",
                keyValue: "542c942a-f0cd-4983-8c23-09939b57ada9");

            migrationBuilder.AlterColumn<Guid>(
                name: "PlanoId",
                table: "Pacientes",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.InsertData(
                table: "IdentityRole",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "4c2589ba-b868-406d-8b0f-dacc90021e98", "918428f7-1d37-4cfe-8962-51311e585a21", "Paciente", "PACIENTE" },
                    { "ca50d677-965e-440f-aae3-f793e88a3d69", "859c6dbc-0749-4f4c-bd1d-afa448350141", "Admin", "ADMIN" }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_Fotos_Pacientes_PacienteId",
                table: "Fotos",
                column: "PacienteId",
                principalTable: "Pacientes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Pacientes_Planos_PlanoId",
                table: "Pacientes",
                column: "PlanoId",
                principalTable: "Planos",
                principalColumn: "Id");
        }
    }
}
