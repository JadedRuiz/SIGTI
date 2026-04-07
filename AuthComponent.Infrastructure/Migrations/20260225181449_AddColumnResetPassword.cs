using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnResetPassword : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ResetPassword",
                schema: "Seguridad",
                table: "Usuarios",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 25));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 25));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 25));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 25));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 25));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 25));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 25));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 25));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 25));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 25));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResetPassword",
                schema: "Seguridad",
                table: "Usuarios");

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));
        }
    }
}
