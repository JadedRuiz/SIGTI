using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnActivoOnArchivo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Activo",
                schema: "Catalogo",
                table: "Archivos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Archivos",
                keyColumn: "Id",
                keyValue: 1,
                column: "Activo",
                value: false);

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Archivos",
                keyColumn: "Id",
                keyValue: 2,
                column: "Activo",
                value: false);

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Archivos",
                keyColumn: "Id",
                keyValue: 3,
                column: "Activo",
                value: false);

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Archivos",
                keyColumn: "Id",
                keyValue: 4,
                column: "Activo",
                value: false);

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Activo",
                schema: "Catalogo",
                table: "Archivos");

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 17));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 17));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 17));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 17));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 17));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 17));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 17));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 17));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 17));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 17));
        }
    }
}
