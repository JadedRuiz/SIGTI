using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddTablesAccesos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Log");

            migrationBuilder.CreateTable(
                name: "Accesos",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PublicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AppKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Dominio = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Vigencia = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tier = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accesos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Componentes",
                schema: "Catalogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Clave = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Componentes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sesiones",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccesoId = table.Column<int>(type: "int", nullable: false),
                    Nonce = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Fingerprint = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Expira = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreadaEn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sesiones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sesiones_Accesos_AccesoId",
                        column: x => x.AccesoId,
                        principalSchema: "Seguridad",
                        principalTable: "Accesos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccesoComponente",
                schema: "Relacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccesoId = table.Column<int>(type: "int", nullable: false),
                    ComponenteId = table.Column<int>(type: "int", nullable: false),
                    PermisoRead = table.Column<bool>(type: "bit", nullable: false),
                    PermisoWrite = table.Column<bool>(type: "bit", nullable: false),
                    PermisoAdmin = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccesoComponente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccesoComponente_Accesos_AccesoId",
                        column: x => x.AccesoId,
                        principalSchema: "Seguridad",
                        principalTable: "Accesos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccesoComponente_Componentes_ComponenteId",
                        column: x => x.ComponenteId,
                        principalSchema: "Catalogo",
                        principalTable: "Componentes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AccesosLog",
                schema: "Log",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccesoId = table.Column<int>(type: "int", nullable: false),
                    SesionId = table.Column<int>(type: "int", nullable: true),
                    Accion = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ComponenteId = table.Column<int>(type: "int", nullable: true),
                    Exitoso = table.Column<bool>(type: "bit", nullable: false),
                    RazonFallo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AccesosLog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AccesosLog_Accesos_AccesoId",
                        column: x => x.AccesoId,
                        principalSchema: "Seguridad",
                        principalTable: "Accesos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccesosLog_Componentes_ComponenteId",
                        column: x => x.ComponenteId,
                        principalSchema: "Catalogo",
                        principalTable: "Componentes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AccesosLog_Sesiones_SesionId",
                        column: x => x.SesionId,
                        principalSchema: "Seguridad",
                        principalTable: "Sesiones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 20));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 20));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 20));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 20));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 20));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 20));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 20));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 20));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 20));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 20));

            migrationBuilder.CreateIndex(
                name: "IX_AccesoComponente_AccesoId_ComponenteId",
                schema: "Relacion",
                table: "AccesoComponente",
                columns: new[] { "AccesoId", "ComponenteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccesoComponente_ComponenteId",
                schema: "Relacion",
                table: "AccesoComponente",
                column: "ComponenteId");

            migrationBuilder.CreateIndex(
                name: "IX_Accesos_PublicId",
                schema: "Seguridad",
                table: "Accesos",
                column: "PublicId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AccesosLog_AccesoId_CreadoEn",
                schema: "Log",
                table: "AccesosLog",
                columns: new[] { "AccesoId", "CreadoEn" });

            migrationBuilder.CreateIndex(
                name: "IX_AccesosLog_ComponenteId",
                schema: "Log",
                table: "AccesosLog",
                column: "ComponenteId");

            migrationBuilder.CreateIndex(
                name: "IX_AccesosLog_Exitoso_CreadoEn",
                schema: "Log",
                table: "AccesosLog",
                columns: new[] { "Exitoso", "CreadoEn" },
                filter: "[Exitoso] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_AccesosLog_SesionId",
                schema: "Log",
                table: "AccesosLog",
                column: "SesionId");

            migrationBuilder.CreateIndex(
                name: "IX_Componentes_Clave",
                schema: "Catalogo",
                table: "Componentes",
                column: "Clave",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sesiones_AccesoId_Nonce",
                schema: "Seguridad",
                table: "Sesiones",
                columns: new[] { "AccesoId", "Nonce" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AccesoComponente",
                schema: "Relacion");

            migrationBuilder.DropTable(
                name: "AccesosLog",
                schema: "Log");

            migrationBuilder.DropTable(
                name: "Componentes",
                schema: "Catalogo");

            migrationBuilder.DropTable(
                name: "Sesiones",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "Accesos",
                schema: "Seguridad");

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateOnly(2026, 3, 18));
        }
    }
}
