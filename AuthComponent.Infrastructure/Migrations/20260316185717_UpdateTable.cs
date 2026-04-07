using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Carpetas",
                keyColumn: "Id",
                keyValue: 2,
                column: "Publico",
                value: true);

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 16));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 16));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 16));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 16));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 16));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 16));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 16));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 16));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 16));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 16));

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "DobleFactor",
                keyColumn: "Id",
                keyValue: 1,
                column: "Nombre",
                value: "Auntenticación por correo electrónico");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "DobleFactor",
                keyColumn: "Id",
                keyValue: 2,
                column: "Nombre",
                value: "Auntenticación por app de doble factor");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "DobleFactor",
                keyColumn: "Id",
                keyValue: 3,
                column: "Nombre",
                value: "Auntenticación por código de recuperación");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Estatus",
                keyColumn: "Id",
                keyValue: 1,
                column: "Nombre",
                value: "Activa");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Estatus",
                keyColumn: "Id",
                keyValue: 2,
                column: "Nombre",
                value: "Mantenimiento");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Estatus",
                keyColumn: "Id",
                keyValue: 3,
                column: "Nombre",
                value: "Depreciada");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Estatus",
                keyColumn: "Id",
                keyValue: 4,
                column: "Nombre",
                value: "Fuera de servicio");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Tecnologias",
                keyColumn: "Id",
                keyValue: 1,
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Tecnologias",
                keyColumn: "Id",
                keyValue: 2,
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Tecnologias",
                keyColumn: "Id",
                keyValue: 3,
                column: "Activo",
                value: true);

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Tecnologias",
                keyColumn: "Id",
                keyValue: 4,
                column: "Activo",
                value: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Carpetas",
                keyColumn: "Id",
                keyValue: 2,
                column: "Publico",
                value: false);

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 13));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 13));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 13));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 13));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 13));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 13));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 13));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 13));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 13));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 13));

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "DobleFactor",
                keyColumn: "Id",
                keyValue: 1,
                column: "Nombre",
                value: "CORREO ELECTRONICO");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "DobleFactor",
                keyColumn: "Id",
                keyValue: 2,
                column: "Nombre",
                value: "APP DE AUNTENTICACION");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "DobleFactor",
                keyColumn: "Id",
                keyValue: 3,
                column: "Nombre",
                value: "CODIGO DE RECUPERACION");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Estatus",
                keyColumn: "Id",
                keyValue: 1,
                column: "Nombre",
                value: "ACTIVA");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Estatus",
                keyColumn: "Id",
                keyValue: 2,
                column: "Nombre",
                value: "MANTENIMIENTO");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Estatus",
                keyColumn: "Id",
                keyValue: 3,
                column: "Nombre",
                value: "DEPRECIADA");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Estatus",
                keyColumn: "Id",
                keyValue: 4,
                column: "Nombre",
                value: "FUERA DE SERVICIO");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Tecnologias",
                keyColumn: "Id",
                keyValue: 1,
                column: "Activo",
                value: false);

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Tecnologias",
                keyColumn: "Id",
                keyValue: 2,
                column: "Activo",
                value: false);

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Tecnologias",
                keyColumn: "Id",
                keyValue: 3,
                column: "Activo",
                value: false);

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Tecnologias",
                keyColumn: "Id",
                keyValue: 4,
                column: "Activo",
                value: false);
        }
    }
}
