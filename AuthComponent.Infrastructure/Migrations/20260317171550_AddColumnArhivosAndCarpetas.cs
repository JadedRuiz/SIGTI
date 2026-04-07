using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddColumnArhivosAndCarpetas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RutaRelativa",
                schema: "Catalogo",
                table: "Carpetas",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RutaFisica",
                schema: "Catalogo",
                table: "Archivos",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Archivos",
                keyColumn: "Id",
                keyValue: 1,
                column: "RutaFisica",
                value: "/SIGIY/Iconos/icono-aspnetcore.png");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Archivos",
                keyColumn: "Id",
                keyValue: 2,
                column: "RutaFisica",
                value: "/SIGIY/Iconos/icono-windowsserver.png");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Archivos",
                keyColumn: "Id",
                keyValue: 3,
                column: "RutaFisica",
                value: "/SIGIY/Iconos/icono-sqlserver.png");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Archivos",
                keyColumn: "Id",
                keyValue: 4,
                column: "RutaFisica",
                value: "/SIGIY/Iconos/icono-php.png");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Carpetas",
                keyColumn: "Id",
                keyValue: 1,
                column: "RutaRelativa",
                value: "/SIGIY");

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Carpetas",
                keyColumn: "Id",
                keyValue: 2,
                column: "RutaRelativa",
                value: "/SIGIY/Iconos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RutaRelativa",
                schema: "Catalogo",
                table: "Carpetas");

            migrationBuilder.DropColumn(
                name: "RutaFisica",
                schema: "Catalogo",
                table: "Archivos");
        }
    }
}
