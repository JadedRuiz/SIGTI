using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddAlterTablesAccesos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AccesosLog_Accesos_AccesoId",
                schema: "Log",
                table: "AccesosLog");

            migrationBuilder.DropIndex(
                name: "IX_AccesosLog_AccesoId_CreadoEn",
                schema: "Log",
                table: "AccesosLog");

            migrationBuilder.DropColumn(
                name: "AccesoId",
                schema: "Log",
                table: "AccesosLog");

            migrationBuilder.AddColumn<string>(
                name: "PublicId",
                schema: "Log",
                table: "AccesosLog",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccesosLog_PublicId_CreadoEn",
                schema: "Log",
                table: "AccesosLog",
                columns: new[] { "PublicId", "CreadoEn" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AccesosLog_PublicId_CreadoEn",
                schema: "Log",
                table: "AccesosLog");

            migrationBuilder.DropColumn(
                name: "PublicId",
                schema: "Log",
                table: "AccesosLog");

            migrationBuilder.AddColumn<int>(
                name: "AccesoId",
                schema: "Log",
                table: "AccesosLog",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AccesosLog_AccesoId_CreadoEn",
                schema: "Log",
                table: "AccesosLog",
                columns: new[] { "AccesoId", "CreadoEn" });

            migrationBuilder.AddForeignKey(
                name: "FK_AccesosLog_Accesos_AccesoId",
                schema: "Log",
                table: "AccesosLog",
                column: "AccesoId",
                principalSchema: "Seguridad",
                principalTable: "Accesos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
