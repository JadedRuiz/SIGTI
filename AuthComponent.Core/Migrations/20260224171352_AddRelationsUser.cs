using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class AddRelationsUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Tipo",
                schema: "Seguridad",
                table: "Usuarios",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Menus",
                schema: "Catalogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPlataforma = table.Column<int>(type: "int", nullable: false),
                    IdPadre = table.Column<int>(type: "int", nullable: true),
                    Titulo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tag = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Imagen = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Icono = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menus", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Menus_Menus_IdPadre",
                        column: x => x.IdPadre,
                        principalSchema: "Catalogo",
                        principalTable: "Menus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Menus_Plataformas_IdPlataforma",
                        column: x => x.IdPlataforma,
                        principalSchema: "Informacion",
                        principalTable: "Plataformas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Permisos",
                schema: "Catalogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdPlataforma = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permisos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Permisos_Plataformas_IdPlataforma",
                        column: x => x.IdPlataforma,
                        principalSchema: "Informacion",
                        principalTable: "Plataformas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuario_Plataforma",
                schema: "Relacion",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    IdPlataforma = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    PlataformasId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario_Plataforma", x => new { x.IdUsuario, x.IdPlataforma });
                    table.ForeignKey(
                        name: "FK_Usuario_Plataforma_Plataformas_IdPlataforma",
                        column: x => x.IdPlataforma,
                        principalSchema: "Informacion",
                        principalTable: "Plataformas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Usuario_Plataforma_Plataformas_PlataformasId",
                        column: x => x.PlataformasId,
                        principalSchema: "Informacion",
                        principalTable: "Plataformas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Usuario_Plataforma_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalSchema: "Seguridad",
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuario_Menu",
                schema: "Relacion",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    IdMenu = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario_Menu", x => new { x.IdUsuario, x.IdMenu });
                    table.ForeignKey(
                        name: "FK_Usuario_Menu_Menus_IdMenu",
                        column: x => x.IdMenu,
                        principalSchema: "Catalogo",
                        principalTable: "Menus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Usuario_Menu_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalSchema: "Seguridad",
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuario_Permiso",
                schema: "Relacion",
                columns: table => new
                {
                    IdUsuario = table.Column<int>(type: "int", nullable: false),
                    IdPermiso = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario_Permiso", x => new { x.IdUsuario, x.IdPermiso });
                    table.ForeignKey(
                        name: "FK_Usuario_Permiso_Permisos_IdPermiso",
                        column: x => x.IdPermiso,
                        principalSchema: "Catalogo",
                        principalTable: "Permisos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Usuario_Permiso_Usuarios_IdUsuario",
                        column: x => x.IdUsuario,
                        principalSchema: "Seguridad",
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 24));

            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "Menus",
                columns: new[] { "Id", "Activo", "Descripcion", "Icono", "IdPadre", "IdPlataforma", "Imagen", "Tag", "Titulo" },
                values: new object[,]
                {
                    { 1, false, "", "", null, 1, null, "PlataformasPage", "Plataformas" },
                    { 2, false, "", "", null, 1, null, "ArchivosPage", "Archivos" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Menus_IdPadre",
                schema: "Catalogo",
                table: "Menus",
                column: "IdPadre");

            migrationBuilder.CreateIndex(
                name: "IX_Menus_IdPlataforma",
                schema: "Catalogo",
                table: "Menus",
                column: "IdPlataforma");

            migrationBuilder.CreateIndex(
                name: "IX_Permisos_IdPlataforma",
                schema: "Catalogo",
                table: "Permisos",
                column: "IdPlataforma");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Menu_IdMenu",
                schema: "Relacion",
                table: "Usuario_Menu",
                column: "IdMenu");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Menu_IdUsuario_IdMenu",
                schema: "Relacion",
                table: "Usuario_Menu",
                columns: new[] { "IdUsuario", "IdMenu" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Permiso_IdPermiso",
                schema: "Relacion",
                table: "Usuario_Permiso",
                column: "IdPermiso");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Permiso_IdUsuario_IdPermiso",
                schema: "Relacion",
                table: "Usuario_Permiso",
                columns: new[] { "IdUsuario", "IdPermiso" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Plataforma_IdPlataforma",
                schema: "Relacion",
                table: "Usuario_Plataforma",
                column: "IdPlataforma");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Plataforma_PlataformasId",
                schema: "Relacion",
                table: "Usuario_Plataforma",
                column: "PlataformasId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Usuario_Menu",
                schema: "Relacion");

            migrationBuilder.DropTable(
                name: "Usuario_Permiso",
                schema: "Relacion");

            migrationBuilder.DropTable(
                name: "Usuario_Plataforma",
                schema: "Relacion");

            migrationBuilder.DropTable(
                name: "Menus",
                schema: "Catalogo");

            migrationBuilder.DropTable(
                name: "Permisos",
                schema: "Catalogo");

            migrationBuilder.DropColumn(
                name: "Tipo",
                schema: "Seguridad",
                table: "Usuarios");

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 1,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 23));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 2,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 23));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 3,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 23));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 4,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 23));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 5,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 23));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 6,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 23));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 7,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 23));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 8,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 23));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 9,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 23));

            migrationBuilder.UpdateData(
                schema: "Informacion",
                table: "Configuracion",
                keyColumn: "Id",
                keyValue: 10,
                column: "FechaCreacion",
                value: new DateOnly(2026, 2, 23));
        }
    }
}
