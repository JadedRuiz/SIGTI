using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class FixRelPlataformaAmbiente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rel_Plataforma_Ambiente_Cat_Ambientes_AmbienteId",
                table: "Rel_Plataforma_Ambiente");

            migrationBuilder.DropForeignKey(
                name: "FK_Rel_Plataforma_Ambiente_Cat_Estatus_Plataforma_EstatusPlatId",
                table: "Rel_Plataforma_Ambiente");

            migrationBuilder.DropForeignKey(
                name: "FK_Rel_Plataforma_Ambiente_Plataformas_PlataformaId",
                table: "Rel_Plataforma_Ambiente");

            migrationBuilder.RenameColumn(
                name: "EstatusPlatId",
                table: "Rel_Plataforma_Ambiente",
                newName: "EstatusId");

            migrationBuilder.RenameIndex(
                name: "IX_Rel_Plataforma_Ambiente_EstatusPlatId",
                table: "Rel_Plataforma_Ambiente",
                newName: "IX_Rel_Plataforma_Ambiente_EstatusId");

            migrationBuilder.AddColumn<string>(
                name: "TipoBaseDatos",
                table: "Rel_Plataforma_Ambiente",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoServidor",
                table: "Rel_Plataforma_Ambiente",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Cat_Ambientes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Nombre",
                value: "DEV");

            migrationBuilder.UpdateData(
                table: "Cat_Ambientes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Nombre",
                value: "QA");

            migrationBuilder.UpdateData(
                table: "Cat_Ambientes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Nombre",
                value: "PROD");

            migrationBuilder.AddForeignKey(
                name: "FK_Rel_Plataforma_Ambiente_Cat_Ambientes_AmbienteId",
                table: "Rel_Plataforma_Ambiente",
                column: "AmbienteId",
                principalTable: "Cat_Ambientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Rel_Plataforma_Ambiente_Cat_Estatus_Plataforma_EstatusId",
                table: "Rel_Plataforma_Ambiente",
                column: "EstatusId",
                principalTable: "Cat_Estatus_Plataforma",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Rel_Plataforma_Ambiente_Plataformas_PlataformaId",
                table: "Rel_Plataforma_Ambiente",
                column: "PlataformaId",
                principalTable: "Plataformas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rel_Plataforma_Ambiente_Cat_Ambientes_AmbienteId",
                table: "Rel_Plataforma_Ambiente");

            migrationBuilder.DropForeignKey(
                name: "FK_Rel_Plataforma_Ambiente_Cat_Estatus_Plataforma_EstatusId",
                table: "Rel_Plataforma_Ambiente");

            migrationBuilder.DropForeignKey(
                name: "FK_Rel_Plataforma_Ambiente_Plataformas_PlataformaId",
                table: "Rel_Plataforma_Ambiente");

            migrationBuilder.DropColumn(
                name: "TipoBaseDatos",
                table: "Rel_Plataforma_Ambiente");

            migrationBuilder.DropColumn(
                name: "TipoServidor",
                table: "Rel_Plataforma_Ambiente");

            migrationBuilder.RenameColumn(
                name: "EstatusId",
                table: "Rel_Plataforma_Ambiente",
                newName: "EstatusPlatId");

            migrationBuilder.RenameIndex(
                name: "IX_Rel_Plataforma_Ambiente_EstatusId",
                table: "Rel_Plataforma_Ambiente",
                newName: "IX_Rel_Plataforma_Ambiente_EstatusPlatId");

            migrationBuilder.UpdateData(
                table: "Cat_Ambientes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Nombre",
                value: "DESARROLLO (DEV)");

            migrationBuilder.UpdateData(
                table: "Cat_Ambientes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Nombre",
                value: "PRUEBAS (QA)");

            migrationBuilder.UpdateData(
                table: "Cat_Ambientes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Nombre",
                value: "PRODUCCIÓN (PROD)");

            migrationBuilder.AddForeignKey(
                name: "FK_Rel_Plataforma_Ambiente_Cat_Ambientes_AmbienteId",
                table: "Rel_Plataforma_Ambiente",
                column: "AmbienteId",
                principalTable: "Cat_Ambientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Rel_Plataforma_Ambiente_Cat_Estatus_Plataforma_EstatusPlatId",
                table: "Rel_Plataforma_Ambiente",
                column: "EstatusPlatId",
                principalTable: "Cat_Estatus_Plataforma",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Rel_Plataforma_Ambiente_Plataformas_PlataformaId",
                table: "Rel_Plataforma_Ambiente",
                column: "PlataformaId",
                principalTable: "Plataformas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
