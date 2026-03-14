using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalgosMenu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                column: "Icono",
                value: "");

            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "Menus",
                columns: new[] { "Id", "Activo", "Descripcion", "Icono", "IdPadre", "IdPlataforma", "Imagen", "Tag", "Titulo" },
                values: new object[,]
                {
                    { 6, false, "Muestra el catálogo completo de los ambientes de desarrollo", null, 3, 1, "ms-appx:///Assets/Icons/catalogo_ambiente.png", "AmbientesPage", "Ambientes" },
                    { 7, false, "Muestra el catálogo completo de las dependencias del sistema", null, 3, 1, "ms-appx:///Assets/Icons/catalogo_dependencias.png", "DependenciasPage", "Dependencias" },
                    { 8, false, "Muestra el catálogo completo de los estatus del sistema", null, 3, 1, "ms-appx:///Assets/Icons/catalogo_estatus.png", "EstatusPage", "Estatus" },
                    { 9, false, "Muestra el catálogo completo de los metodos de doble factor disponibles en el sistema", null, 3, 1, "ms-appx:///Assets/Icons/catalogo_doblefactor.png", "DobleFactorPage", "Doble Factor" },
                    { 10, false, "Muestra el catálogo completo de las tecnologías de desarrollo", null, 3, 1, "ms-appx:///Assets/Icons/catalogo_tecnologias.png", "TecnologíasPage", "Tecnologías" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Catalogo",
                table: "Menus",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                schema: "Catalogo",
                table: "Menus",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                schema: "Catalogo",
                table: "Menus",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                schema: "Catalogo",
                table: "Menus",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                schema: "Catalogo",
                table: "Menus",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.UpdateData(
                schema: "Catalogo",
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3,
                column: "Icono",
                value: "");
        }
    }
}
