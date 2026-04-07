using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddUpdateTableUsuarioDobleFactor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Confirmado",
                schema: "Relacion",
                table: "Usuario_DobleFactor",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SecretKey",
                schema: "Relacion",
                table: "Usuario_DobleFactor",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Confirmado",
                schema: "Relacion",
                table: "Usuario_DobleFactor");

            migrationBuilder.DropColumn(
                name: "SecretKey",
                schema: "Relacion",
                table: "Usuario_DobleFactor");
        }
    }
}
