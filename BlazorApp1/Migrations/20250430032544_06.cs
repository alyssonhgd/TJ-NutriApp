using System;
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
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7967bb02-1eaa-4e37-9899-6fb93870179f");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ae43509b-7653-4cb9-ba13-12ef5483743a");

            migrationBuilder.CreateTable(
                name: "Checkins",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Observacao = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Treino = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Luxos = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Fome = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Motivacao = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DesejoFurarDieta = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Saciedade = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Humor = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Sono = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Recuperacao = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Digestao = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Performance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Estresse = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NotaSemana = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Peso = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PacienteId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Checkins", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Checkins_Pacientes_PacienteId1",
                        column: x => x.PacienteId1,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "5d9756c8-c8d4-4f6f-91c8-5d12f41fe93c", "11419463-9d7b-4e70-9f36-1634d038abf4", "Paciente", "PACIENTE" },
                    { "a5848acf-3de9-43a2-a16f-79dd7817680a", "b085b817-2014-4029-865c-672ea66e3504", "Admin", "ADMIN" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Checkins_PacienteId1",
                table: "Checkins",
                column: "PacienteId1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Checkins");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5d9756c8-c8d4-4f6f-91c8-5d12f41fe93c");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a5848acf-3de9-43a2-a16f-79dd7817680a");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "7967bb02-1eaa-4e37-9899-6fb93870179f", "31440f01-2f02-488b-b1e4-58a58b4cf71c", "Paciente", "PACIENTE" },
                    { "ae43509b-7653-4cb9-ba13-12ef5483743a", "ad087e75-780c-43bf-917e-e2588a6b2a2f", "Admin", "ADMIN" }
                });
        }
    }
}
