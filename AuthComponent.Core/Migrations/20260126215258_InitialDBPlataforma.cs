using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class InitialDBPlataforma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cat_Ambientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    IconoId = table.Column<int>(type: "int", nullable: true),
                    HexColor = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cat_Ambientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cat_DobleFactor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cat_DobleFactor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cat_Estatus_Plataforma",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HexColor = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cat_Estatus_Plataforma", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cat_Lenguaje",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    HexColor = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    IconoId = table.Column<int>(type: "int", nullable: true),
                    Version = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cat_Lenguaje", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Configuraciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Clave = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Valor = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: false),
                    FechaCreacion = table.Column<DateOnly>(type: "date", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Configuraciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Plataformas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Siglas = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true),
                    Responsable = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CorreoResp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AppKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plataformas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlataformasAuth",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Siglas = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true),
                    Responsable = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CorreoResp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    WebService = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Metodo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Parametros = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    bInterna = table.Column<bool>(type: "bit", nullable: false),
                    DtCreacion = table.Column<DateOnly>(type: "date", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlataformasAuth", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombres = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    ApellidoPaterno = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ApellidoMaterno = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Usuario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Pwd = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PrimerLogin = table.Column<bool>(type: "bit", nullable: false),
                    NoIntentos = table.Column<int>(type: "int", nullable: false),
                    bBloqueo = table.Column<bool>(type: "bit", nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bitacora",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IpPublica = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IpPrivada = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Origen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cliente = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cat_DobleFactorId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bitacora", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bitacora_Cat_DobleFactor_Cat_DobleFactorId",
                        column: x => x.Cat_DobleFactorId,
                        principalTable: "Cat_DobleFactor",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Cat_Carpeta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PadreId = table.Column<int>(type: "int", nullable: true),
                    PlataformaId = table.Column<int>(type: "int", nullable: true),
                    DtCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cat_Carpeta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cat_Carpeta_Cat_Carpeta_PadreId",
                        column: x => x.PadreId,
                        principalTable: "Cat_Carpeta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cat_Carpeta_Plataformas_PlataformaId",
                        column: x => x.PlataformaId,
                        principalTable: "Plataformas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Rel_Plataforma_Ambiente",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlataformaId = table.Column<int>(type: "int", nullable: false),
                    AmbienteId = table.Column<int>(type: "int", nullable: false),
                    Dominio = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IpServidor = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IpBaseDatos = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    EstatusPlatId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rel_Plataforma_Ambiente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rel_Plataforma_Ambiente_Cat_Ambientes_AmbienteId",
                        column: x => x.AmbienteId,
                        principalTable: "Cat_Ambientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Rel_Plataforma_Ambiente_Cat_Estatus_Plataforma_EstatusPlatId",
                        column: x => x.EstatusPlatId,
                        principalTable: "Cat_Estatus_Plataforma",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Rel_Plataforma_Ambiente_Plataformas_PlataformaId",
                        column: x => x.PlataformaId,
                        principalTable: "Plataformas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rel_Plataforma_Lenguaje",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LenguajeId = table.Column<int>(type: "int", nullable: false),
                    PlataformaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rel_Plataforma_Lenguaje", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rel_Plataforma_Lenguaje_Cat_Lenguaje_LenguajeId",
                        column: x => x.LenguajeId,
                        principalTable: "Cat_Lenguaje",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Rel_Plataforma_Lenguaje_Plataformas_PlataformaId",
                        column: x => x.PlataformaId,
                        principalTable: "Plataformas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rel_Plataforma_PlataformaAuth",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlataformaId = table.Column<int>(type: "int", nullable: false),
                    PlataformaAuthId = table.Column<int>(type: "int", nullable: false),
                    bDobleFactor = table.Column<bool>(type: "bit", nullable: false),
                    UrlRetorno = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true),
                    UrlError = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rel_Plataforma_PlataformaAuth", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rel_Plataforma_PlataformaAuth_PlataformasAuth_PlataformaAuthId",
                        column: x => x.PlataformaAuthId,
                        principalTable: "PlataformasAuth",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Rel_Plataforma_PlataformaAuth_Plataformas_PlataformaId",
                        column: x => x.PlataformaId,
                        principalTable: "Plataformas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Rel_Usuario_DobleFactor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    DobleFactorId = table.Column<int>(type: "int", nullable: false),
                    Cat_DobleFactorId = table.Column<int>(type: "int", nullable: true),
                    Codigo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DtConfirmacion = table.Column<DateOnly>(type: "date", nullable: true),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rel_Usuario_DobleFactor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rel_Usuario_DobleFactor_Cat_DobleFactor_Cat_DobleFactorId",
                        column: x => x.Cat_DobleFactorId,
                        principalTable: "Cat_DobleFactor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Rel_Usuario_DobleFactor_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Det_BitacoraSesion",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BitacoraId = table.Column<long>(type: "bigint", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    PlataformaId = table.Column<int>(type: "int", nullable: false),
                    PlataAuthId = table.Column<int>(type: "int", nullable: false),
                    PlataformaAuthId = table.Column<int>(type: "int", nullable: true),
                    Tipo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Entrada = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Respuesta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DtCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Det_BitacoraSesion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Det_BitacoraSesion_Bitacora_BitacoraId",
                        column: x => x.BitacoraId,
                        principalTable: "Bitacora",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Det_BitacoraSesion_PlataformasAuth_PlataformaAuthId",
                        column: x => x.PlataformaAuthId,
                        principalTable: "PlataformasAuth",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Det_BitacoraSesion_Plataformas_PlataformaId",
                        column: x => x.PlataformaId,
                        principalTable: "Plataformas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Det_BitacoraSesion_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cat_Archivo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PathArchivo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    FolderId = table.Column<int>(type: "int", nullable: false),
                    CarpetaId = table.Column<int>(type: "int", nullable: false),
                    DtCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cat_Archivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cat_Archivo_Cat_Carpeta_CarpetaId",
                        column: x => x.CarpetaId,
                        principalTable: "Cat_Carpeta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Cat_Ambientes",
                columns: new[] { "Id", "Descripcion", "HexColor", "IconoId", "Nombre" },
                values: new object[,]
                {
                    { 1, "Ambiente local o de desarrollo", "#28a745", null, "DESARROLLO (DEV)" },
                    { 2, "Ambiente de calidad y pruebas", "#ffc107", null, "PRUEBAS (QA)" },
                    { 3, "Ambiente final para usuarios", "#dc3545", null, "PRODUCCIÓN (PROD)" }
                });

            migrationBuilder.InsertData(
                table: "Cat_DobleFactor",
                columns: new[] { "Id", "Activa", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "Aúntentificación por código via correo electrónico", "CORREO ELECTRONICO" },
                    { 2, true, "Aúntentificación por aplicación (Google Authenticator, Microsoft Authenticator)", "APP DE AUNTENTICACION" },
                    { 3, true, "Aúntentificación por código de recuperación", "CODIGO DE RECUPERACION" }
                });

            migrationBuilder.InsertData(
                table: "Cat_Estatus_Plataforma",
                columns: new[] { "Id", "HexColor", "Nombre" },
                values: new object[,]
                {
                    { 1, "#28a745", "ACTIVA" },
                    { 2, "#ffc107", "MANTENIMIENTO" },
                    { 3, "#6c757d", "DEPRECIADA" },
                    { 4, "#dc3545", "FUERA DE SERVICIO" }
                });

            migrationBuilder.InsertData(
                table: "Configuraciones",
                columns: new[] { "Id", "Activo", "Clave", "FechaCreacion", "Valor" },
                values: new object[,]
                {
                    { 1, true, "URL_SEGURIDAD", new DateOnly(1, 1, 1), "https://dev-wsseguridad.yucatan.gob.mx" },
                    { 2, true, "USR_SEGURIDAD", new DateOnly(1, 1, 1), "EAAAAAMDeLGkbx+GL60TzfwfyUjVhmOq1a+01ofUWhHxCcL6" },
                    { 3, true, "PWD_SEGURIDAD", new DateOnly(1, 1, 1), "EAAAAI/XrleGxT0WMpSXBg4VwV1608EuwoChI8dXF+XZiQNa3Hu3UgvnVZkt19mVw52dXjTBFe5Ixq6UamTYYvZC0T5J+QjlOUCwp/KjMDziwvNO" },
                    { 4, true, "KEY_SEGURIDAD", new DateOnly(1, 1, 1), "EAAAAB1fVfYKvdueLfNe6vnTwpx26AfV4S2Rqb2pMa3Rp7uDXSIqNWLxVvneFSnX47NnXg==" },
                    { 5, true, "TOKEN_SEGURIDAD", new DateOnly(1, 1, 1), "" },
                    { 6, true, "URL_APP", new DateOnly(1, 1, 1), "http://localhost:5173/" }
                });

            migrationBuilder.InsertData(
                table: "Plataformas",
                columns: new[] { "Id", "Activa", "AppKey", "CorreoResp", "Descripcion", "Nombre", "Responsable", "Siglas" },
                values: new object[] { 1, true, "ADMIN-KEY-DEV-001", "jaded.ruiz@yucatan.gob.mx", "Plataforma administrativa para el control del Servicio de Autenticación de Yucatán", "Plataforma Administrativa", "Jaded Enrique Ruiz Pech", "PA" });

            migrationBuilder.InsertData(
                table: "PlataformasAuth",
                columns: new[] { "Id", "Activo", "CorreoResp", "Descripcion", "DtCreacion", "Metodo", "Nombre", "Parametros", "Responsable", "Siglas", "WebService", "bInterna" },
                values: new object[] { 1, true, "jaded.ruiz@yucatan.gob.mx", "Servicio web para la autenticación interna", new DateOnly(2026, 1, 1), null, "Servicio Web de Autenticación de Yucatán", null, "Jaded Enrique Ruiz Pech", "WSAUTH", null, true });

            migrationBuilder.InsertData(
                table: "Rel_Plataforma_PlataformaAuth",
                columns: new[] { "Id", "Activa", "PlataformaAuthId", "PlataformaId", "Tipo", "UrlError", "UrlRetorno", "bDobleFactor" },
                values: new object[] { 1, true, 1, 1, 0, null, null, false });

            migrationBuilder.CreateIndex(
                name: "IX_Bitacora_Cat_DobleFactorId",
                table: "Bitacora",
                column: "Cat_DobleFactorId");

            migrationBuilder.CreateIndex(
                name: "IX_Cat_Archivo_CarpetaId",
                table: "Cat_Archivo",
                column: "CarpetaId");

            migrationBuilder.CreateIndex(
                name: "IX_Cat_Carpeta_PadreId",
                table: "Cat_Carpeta",
                column: "PadreId");

            migrationBuilder.CreateIndex(
                name: "IX_Cat_Carpeta_PlataformaId",
                table: "Cat_Carpeta",
                column: "PlataformaId");

            migrationBuilder.CreateIndex(
                name: "IX_Det_BitacoraSesion_BitacoraId",
                table: "Det_BitacoraSesion",
                column: "BitacoraId");

            migrationBuilder.CreateIndex(
                name: "IX_Det_BitacoraSesion_PlataformaAuthId",
                table: "Det_BitacoraSesion",
                column: "PlataformaAuthId");

            migrationBuilder.CreateIndex(
                name: "IX_Det_BitacoraSesion_PlataformaId",
                table: "Det_BitacoraSesion",
                column: "PlataformaId");

            migrationBuilder.CreateIndex(
                name: "IX_Det_BitacoraSesion_UsuarioId",
                table: "Det_BitacoraSesion",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Rel_Plataforma_Ambiente_AmbienteId",
                table: "Rel_Plataforma_Ambiente",
                column: "AmbienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Rel_Plataforma_Ambiente_EstatusPlatId",
                table: "Rel_Plataforma_Ambiente",
                column: "EstatusPlatId");

            migrationBuilder.CreateIndex(
                name: "IX_Rel_Plataforma_Ambiente_PlataformaId",
                table: "Rel_Plataforma_Ambiente",
                column: "PlataformaId");

            migrationBuilder.CreateIndex(
                name: "IX_Rel_Plataforma_Lenguaje_LenguajeId",
                table: "Rel_Plataforma_Lenguaje",
                column: "LenguajeId");

            migrationBuilder.CreateIndex(
                name: "IX_Rel_Plataforma_Lenguaje_PlataformaId",
                table: "Rel_Plataforma_Lenguaje",
                column: "PlataformaId");

            migrationBuilder.CreateIndex(
                name: "IX_Rel_Plataforma_PlataformaAuth_PlataformaAuthId",
                table: "Rel_Plataforma_PlataformaAuth",
                column: "PlataformaAuthId");

            migrationBuilder.CreateIndex(
                name: "IX_Rel_Plataforma_PlataformaAuth_PlataformaId_PlataformaAuthId",
                table: "Rel_Plataforma_PlataformaAuth",
                columns: new[] { "PlataformaId", "PlataformaAuthId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rel_Usuario_DobleFactor_Cat_DobleFactorId",
                table: "Rel_Usuario_DobleFactor",
                column: "Cat_DobleFactorId");

            migrationBuilder.CreateIndex(
                name: "IX_Rel_Usuario_DobleFactor_UsuarioId",
                table: "Rel_Usuario_DobleFactor",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Correo",
                table: "Usuarios",
                column: "Correo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cat_Archivo");

            migrationBuilder.DropTable(
                name: "Configuraciones");

            migrationBuilder.DropTable(
                name: "Det_BitacoraSesion");

            migrationBuilder.DropTable(
                name: "Rel_Plataforma_Ambiente");

            migrationBuilder.DropTable(
                name: "Rel_Plataforma_Lenguaje");

            migrationBuilder.DropTable(
                name: "Rel_Plataforma_PlataformaAuth");

            migrationBuilder.DropTable(
                name: "Rel_Usuario_DobleFactor");

            migrationBuilder.DropTable(
                name: "Cat_Carpeta");

            migrationBuilder.DropTable(
                name: "Bitacora");

            migrationBuilder.DropTable(
                name: "Cat_Ambientes");

            migrationBuilder.DropTable(
                name: "Cat_Estatus_Plataforma");

            migrationBuilder.DropTable(
                name: "Cat_Lenguaje");

            migrationBuilder.DropTable(
                name: "PlataformasAuth");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Plataformas");

            migrationBuilder.DropTable(
                name: "Cat_DobleFactor");
        }
    }
}
