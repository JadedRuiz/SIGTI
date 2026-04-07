using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddMenuPlatform : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "Menus",
                columns: new[] { "Id", "Activo", "Descripcion", "Icono", "IdPadre", "IdPlataforma", "Imagen", "Tag", "Titulo" },
                values: new object[,]
                {
                    { 3, false, "", "", null, 1, null, "CatalogosPage", "Cátalogos" },
                    { 4, false, "Muestra la información principal de todas las plataformas internas dadas de alta.", null, 1, 1, "ms-appx:///Assets/Icons/plataforma_int_ico.png", "PlataformasIntPage", "Plataformas Internas" },
                    { 5, false, "Muestra la información principal de todas las plataformas de auntenticación dadas de alta.", null, 1, 1, "ms-appx:///Assets/Icons/plataforma_auth_ico.png", "PlataformasAuthPage", "Plataformas de Auntenticación" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "Catalogo",
                table: "Menus",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "Catalogo",
                table: "Menus",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "Catalogo",
                table: "Menus",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
