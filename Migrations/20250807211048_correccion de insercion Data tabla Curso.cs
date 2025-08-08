using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RegistroMaterias.Migrations
{
    /// <inheritdoc />
    public partial class correcciondeinsercionDatatablaCurso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Estudiante",
                columns: new[] { "IdEstudiante", "Email", "NombreEstudiante" },
                values: new object[,]
                {
                    { 1, "ana@prueba.com", "Ana Rodríguez" },
                    { 2, "luis@prueba1.com", "Luis Martínez" },
                    { 3, "carmen@prueba2.com", "Carmen Silva" }
                });

            migrationBuilder.InsertData(
                table: "Profesor",
                columns: new[] { "IdProfesor", "NombreProfesor" },
                values: new object[,]
                {
                    { 1, "Juan Pérez" },
                    { 2, "María García" },
                    { 3, "Carlos López" }
                });

            migrationBuilder.InsertData(
                table: "Calificacion",
                columns: new[] { "IdCalificacion", "FechaCalificacion", "IdCurso", "IdEstudiante", "Nota" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 7, 8, 16, 10, 46, 196, DateTimeKind.Local).AddTicks(6922), 1, 1, 85.5 },
                    { 2, new DateTime(2025, 7, 13, 16, 10, 46, 196, DateTimeKind.Local).AddTicks(6936), 2, 1, 92.0 },
                    { 3, new DateTime(2025, 7, 18, 16, 10, 46, 196, DateTimeKind.Local).AddTicks(6944), 1, 2, 78.5 },
                    { 4, new DateTime(2025, 7, 23, 16, 10, 46, 196, DateTimeKind.Local).AddTicks(7144), 3, 3, 88.0 }
                });

            migrationBuilder.InsertData(
                table: "Curso",
                columns: new[] { "IdCurso", "IdProfesor", "NombreCurso" },
                values: new object[] { 4, 3, "Bases de Datos" });

            migrationBuilder.InsertData(
                table: "EstudianteCurso",
                columns: new[] { "IdCurso", "IdEstudiante", "Activo", "FechaInscripcion" },
                values: new object[,]
                {
                    { 1, 1, true, new DateTime(2025, 6, 8, 16, 10, 46, 198, DateTimeKind.Local).AddTicks(6631) },
                    { 2, 1, true, new DateTime(2025, 6, 13, 16, 10, 46, 198, DateTimeKind.Local).AddTicks(6649) },
                    { 1, 2, true, new DateTime(2025, 6, 18, 16, 10, 46, 198, DateTimeKind.Local).AddTicks(6654) },
                    { 3, 2, true, new DateTime(2025, 6, 23, 16, 10, 46, 198, DateTimeKind.Local).AddTicks(6659) },
                    { 3, 3, true, new DateTime(2025, 6, 28, 16, 10, 46, 198, DateTimeKind.Local).AddTicks(6663) },
                    { 4, 3, true, new DateTime(2025, 7, 3, 16, 10, 46, 198, DateTimeKind.Local).AddTicks(6670) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Calificacion",
                keyColumn: "IdCalificacion",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Calificacion",
                keyColumn: "IdCalificacion",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Calificacion",
                keyColumn: "IdCalificacion",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Calificacion",
                keyColumn: "IdCalificacion",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "EstudianteCurso",
                keyColumns: new[] { "IdCurso", "IdEstudiante" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "EstudianteCurso",
                keyColumns: new[] { "IdCurso", "IdEstudiante" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "EstudianteCurso",
                keyColumns: new[] { "IdCurso", "IdEstudiante" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "EstudianteCurso",
                keyColumns: new[] { "IdCurso", "IdEstudiante" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "EstudianteCurso",
                keyColumns: new[] { "IdCurso", "IdEstudiante" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "EstudianteCurso",
                keyColumns: new[] { "IdCurso", "IdEstudiante" },
                keyValues: new object[] { 4, 3 });

            migrationBuilder.DeleteData(
                table: "Profesor",
                keyColumn: "IdProfesor",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Profesor",
                keyColumn: "IdProfesor",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Curso",
                keyColumn: "IdCurso",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Estudiante",
                keyColumn: "IdEstudiante",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Estudiante",
                keyColumn: "IdEstudiante",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Estudiante",
                keyColumn: "IdEstudiante",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Profesor",
                keyColumn: "IdProfesor",
                keyValue: 3);
        }
    }
}
