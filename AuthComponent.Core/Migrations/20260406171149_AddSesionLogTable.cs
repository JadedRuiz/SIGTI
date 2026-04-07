using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddSesionLogTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SesionLog",
                schema: "Log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioSesionId = table.Column<int>(type: "int", nullable: true),
                    Accion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Exitoso = table.Column<bool>(type: "bit", nullable: false),
                    RazonFallo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Nonce = table.Column<Guid>(type: "uniqueidentifier", maxLength: 36, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SesionLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SesionLog_UsuarioSesion_UsuarioSesionId",
                        column: x => x.UsuarioSesionId,
                        principalSchema: "Seguridad",
                        principalTable: "UsuarioSesion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateOnly(2026, 4, 6));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateOnly(2026, 4, 6));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateOnly(2026, 4, 6));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateOnly(2026, 4, 6));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateOnly(2026, 4, 6));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateOnly(2026, 4, 6));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateOnly(2026, 4, 6));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateOnly(2026, 4, 6));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateOnly(2026, 4, 6));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateOnly(2026, 4, 6));

            migrationBuilder.CreateIndex(
                name: "IX_SesionLog_Exitoso_CreadoEn",
                schema: "Log",
                table: "SesionLog",
                columns: new[] { "Exitoso", "CreadoEn" },
                filter: "[Exitoso] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_SesionLog_UsuarioSesionId",
                schema: "Log",
                table: "SesionLog",
                column: "UsuarioSesionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SesionLog",
                schema: "Log");

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 31));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 31));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 31));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 31));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 31));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 31));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 31));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 31));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 31));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 31));
        }
    }
}
