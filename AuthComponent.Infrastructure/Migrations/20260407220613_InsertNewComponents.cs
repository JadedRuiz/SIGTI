using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class InsertNewComponents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "Componentes",
                columns: new[] { "Id", "Activo", "Clave", "CreadoEn", "Descripcion", "Nombre", "Tipo" },
                values: new object[,]
                {
                    { 1, true, "widget-login", new DateTime(2026, 3, 30, 13, 16, 55, 713, DateTimeKind.Unspecified).AddTicks(3333), "Widget incrustable para homologar el estilo de inicio de sesion", "Componente de inicio de sesión", "widget" },
                    { 2, true, "auth-login", new DateTime(2026, 3, 30, 13, 16, 55, 713, DateTimeKind.Unspecified).AddTicks(3333), "Redireccion a la página de inicio de sesión de auth.yucatan.gob.mx", "Redireccion de inicio de sesion", "redirect" },
                    { 3, true, "auth-multifactor", new DateTime(2026, 3, 30, 13, 16, 55, 713, DateTimeKind.Unspecified).AddTicks(3333), "Redireccion a la página de multifactor de auth.yucatan.gob.mx", "Redireccion de multifactor", "redirect" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Catalogo",
                table: "Componentes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "Catalogo",
                table: "Componentes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "Catalogo",
                table: "Componentes",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
