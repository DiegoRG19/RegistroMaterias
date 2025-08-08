using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RegistroMaterias.Migrations
{
    /// <inheritdoc />
    public partial class InsercionDataCurso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Curso",
                columns: new[] { "IdCurso", "IdProfesor", "NombreCurso" },
                values: new object[,]
                {
                    { 1, 1, "Algebra" },
                    { 2, 1, "Calculo" },
                    { 3, 2, "Programacion" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Curso",
                keyColumn: "IdCurso",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Curso",
                keyColumn: "IdCurso",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Curso",
                keyColumn: "IdCurso",
                keyValue: 3);
        }
    }
}
