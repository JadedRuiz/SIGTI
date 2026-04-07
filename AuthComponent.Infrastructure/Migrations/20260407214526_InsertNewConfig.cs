using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class InsertNewConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Informacion",
                table: "Configuracion",
                columns: new[] { "Id", "Activo", "Clave", "FechaCreacion", "Valor" },
                values: new object[,]
                {
                    { 11, true, "SEMILLA_FIRMA", new DateOnly(2026, 4, 7), "SecretKeyDelServicioWebDeAuntenticacionDelGobiernoDelEstadoDeYucatan" },
                    { 12, true, "VERSION_APP", new DateOnly(2026, 4, 7), "v1" },
                    { 13, true, "JWT_SECRET", new DateOnly(2026, 4, 7), "+Gr6W/52JI48ckJrIsFCJIlgTkNMIHaafrMM6UFdhkGcur3AtqV8whGpWdI4YOPi8L4Nl0STYLo4jXbiQXaImw==" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 13);
        }
    }
}
