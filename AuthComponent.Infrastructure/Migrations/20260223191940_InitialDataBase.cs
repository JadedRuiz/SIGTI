using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthComponent.Core.Migrations
{
    /// <inheritdoc />
    public partial class InitialDataBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Catalogo");

            migrationBuilder.EnsureSchema(
                name: "Seguridad");

            migrationBuilder.EnsureSchema(
                name: "Informacion");

            migrationBuilder.EnsureSchema(
                name: "Relacion");

            migrationBuilder.CreateTable(
                name: "Ambientes",
                schema: "Catalogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Siglas = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    HexColor = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ambientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bitacora",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IpPublica = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IpPrivada = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Origen = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cliente = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bitacora", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Configuracion",
                schema: "Informacion",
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
                    table.PrimaryKey("PK_Configuracion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dependencias",
                schema: "Catalogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Siglas = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dependencias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DobleFactor",
                schema: "Catalogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: false),
                    Clave = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DobleFactor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Estatus",
                schema: "Catalogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    HexColor = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estatus", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlataformasAuth",
                schema: "Informacion",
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
                name: "Tecnologias",
                schema: "Catalogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    HexColor = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    ArchivoId = table.Column<int>(type: "int", nullable: true),
                    Version = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tecnologias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                schema: "Seguridad",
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
                name: "Departamentos",
                schema: "Catalogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DependenciaId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Siglas = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departamentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Departamentos_Dependencias_DependenciaId",
                        column: x => x.DependenciaId,
                        principalSchema: "Catalogo",
                        principalTable: "Dependencias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Servidores",
                schema: "Informacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tipo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AmbienteId = table.Column<int>(type: "int", nullable: false),
                    TecnologiaId = table.Column<int>(type: "int", nullable: false),
                    Ip = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstatusId = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servidores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Servidores_Ambientes_AmbienteId",
                        column: x => x.AmbienteId,
                        principalSchema: "Catalogo",
                        principalTable: "Ambientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Servidores_Estatus_EstatusId",
                        column: x => x.EstatusId,
                        principalSchema: "Catalogo",
                        principalTable: "Estatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Servidores_Tecnologias_TecnologiaId",
                        column: x => x.TecnologiaId,
                        principalSchema: "Catalogo",
                        principalTable: "Tecnologias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuario_DobleFactor",
                schema: "Relacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    DobleFactorId = table.Column<int>(type: "int", nullable: false),
                    Codigo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DtConfirmacion = table.Column<DateOnly>(type: "date", nullable: true),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario_DobleFactor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuario_DobleFactor_DobleFactor_DobleFactorId",
                        column: x => x.DobleFactorId,
                        principalSchema: "Catalogo",
                        principalTable: "DobleFactor",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Usuario_DobleFactor_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalSchema: "Seguridad",
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Plataformas",
                schema: "Informacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DepartamentoId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Siglas = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(350)", maxLength: 350, nullable: true),
                    FechaLiberacion = table.Column<DateOnly>(type: "date", nullable: false),
                    Ambito = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    Accesibilidad = table.Column<string>(type: "nvarchar(1)", maxLength: 1, nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Responsable = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    CorreoResp = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Enlace = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CorreoEnlace = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnlaceDependenciaId = table.Column<int>(type: "int", nullable: true),
                    Procedencia = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppKey = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Activa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plataformas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Plataformas_Departamentos_DepartamentoId",
                        column: x => x.DepartamentoId,
                        principalSchema: "Catalogo",
                        principalTable: "Departamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Plataformas_Dependencias_EnlaceDependenciaId",
                        column: x => x.EnlaceDependenciaId,
                        principalSchema: "Catalogo",
                        principalTable: "Dependencias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Carpetas",
                schema: "Catalogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PadreId = table.Column<int>(type: "int", nullable: true),
                    PlataformaId = table.Column<int>(type: "int", nullable: true),
                    DtCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Publico = table.Column<bool>(type: "bit", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carpetas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Carpetas_Carpetas_PadreId",
                        column: x => x.PadreId,
                        principalSchema: "Catalogo",
                        principalTable: "Carpetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Carpetas_Plataformas_PlataformaId",
                        column: x => x.PlataformaId,
                        principalSchema: "Informacion",
                        principalTable: "Plataformas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Det_BitacoraSesion",
                schema: "Seguridad",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BitacoraId = table.Column<long>(type: "bigint", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    PlataformaId = table.Column<int>(type: "int", nullable: false),
                    PlataAuthId = table.Column<int>(type: "int", nullable: false),
                    Tipo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Token = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Entrada = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Respuesta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DtCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PlataformasId = table.Column<int>(type: "int", nullable: true),
                    UsuariosId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Det_BitacoraSesion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Det_BitacoraSesion_Bitacora_BitacoraId",
                        column: x => x.BitacoraId,
                        principalSchema: "Seguridad",
                        principalTable: "Bitacora",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Det_BitacoraSesion_PlataformasAuth_PlataAuthId",
                        column: x => x.PlataAuthId,
                        principalSchema: "Informacion",
                        principalTable: "PlataformasAuth",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Det_BitacoraSesion_Plataformas_PlataformaId",
                        column: x => x.PlataformaId,
                        principalSchema: "Informacion",
                        principalTable: "Plataformas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Det_BitacoraSesion_Plataformas_PlataformasId",
                        column: x => x.PlataformasId,
                        principalSchema: "Informacion",
                        principalTable: "Plataformas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Det_BitacoraSesion_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalSchema: "Seguridad",
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Det_BitacoraSesion_Usuarios_UsuariosId",
                        column: x => x.UsuariosId,
                        principalSchema: "Seguridad",
                        principalTable: "Usuarios",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Plataforma_Ambiente",
                schema: "Relacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlataformaId = table.Column<int>(type: "int", nullable: false),
                    AmbienteId = table.Column<int>(type: "int", nullable: false),
                    Dominio = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    IpServidor = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TipoServidor = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    IpBaseDatos = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TipoBaseDatos = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    EstatusId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plataforma_Ambiente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Plataforma_Ambiente_Ambientes_AmbienteId",
                        column: x => x.AmbienteId,
                        principalSchema: "Catalogo",
                        principalTable: "Ambientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Plataforma_Ambiente_Estatus_EstatusId",
                        column: x => x.EstatusId,
                        principalSchema: "Catalogo",
                        principalTable: "Estatus",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Plataforma_Ambiente_Plataformas_PlataformaId",
                        column: x => x.PlataformaId,
                        principalSchema: "Informacion",
                        principalTable: "Plataformas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Plataforma_PlataformaAuth",
                schema: "Relacion",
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
                    table.PrimaryKey("PK_Plataforma_PlataformaAuth", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Plataforma_PlataformaAuth_PlataformasAuth_PlataformaAuthId",
                        column: x => x.PlataformaAuthId,
                        principalSchema: "Informacion",
                        principalTable: "PlataformasAuth",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Plataforma_PlataformaAuth_Plataformas_PlataformaId",
                        column: x => x.PlataformaId,
                        principalSchema: "Informacion",
                        principalTable: "Plataformas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Plataforma_Tecnologia",
                schema: "Relacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TecnologiaId = table.Column<int>(type: "int", nullable: false),
                    PlataformaId = table.Column<int>(type: "int", nullable: false),
                    TecnologiasId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plataforma_Tecnologia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Plataforma_Tecnologia_Plataformas_PlataformaId",
                        column: x => x.PlataformaId,
                        principalSchema: "Informacion",
                        principalTable: "Plataformas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Plataforma_Tecnologia_Tecnologias_TecnologiaId",
                        column: x => x.TecnologiaId,
                        principalSchema: "Catalogo",
                        principalTable: "Tecnologias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Plataforma_Tecnologia_Tecnologias_TecnologiasId",
                        column: x => x.TecnologiasId,
                        principalSchema: "Catalogo",
                        principalTable: "Tecnologias",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Archivos",
                schema: "Catalogo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    TipoArchivo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Tamaño = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CarpetaId = table.Column<int>(type: "int", nullable: false),
                    DtCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Archivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Archivos_Carpetas_CarpetaId",
                        column: x => x.CarpetaId,
                        principalSchema: "Catalogo",
                        principalTable: "Carpetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "Ambientes",
                columns: new[] { "Id", "Activo", "HexColor", "Nombre", "Siglas" },
                values: new object[,]
                {
                    { 1, true, "#006400", "Desarrollo", "DEV" },
                    { 2, true, "#ffc107", "Pruebas", "QA" },
                    { 3, true, "#dc3545", "Producción", "PROD" }
                });

            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "Carpetas",
                columns: new[] { "Id", "Activo", "DtCreacion", "Nombre", "PadreId", "PlataformaId", "Publico" },
                values: new object[] { 1, true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Raiz", null, null, true });

            migrationBuilder.InsertData(
                schema: "Informacion",
                table: "Configuracion",
                columns: new[] { "Id", "Activo", "Clave", "FechaCreacion", "Valor" },
                values: new object[,]
                {
                    { 1, true, "URL_SEGURIDAD", new DateOnly(2026, 2, 23), "https://dev-wsseguridad.yucatan.gob.mx" },
                    { 2, true, "USR_SEGURIDAD", new DateOnly(2026, 2, 23), "EAAAAAMDeLGkbx+GL60TzfwfyUjVhmOq1a+01ofUWhHxCcL6" },
                    { 3, true, "PWD_SEGURIDAD", new DateOnly(2026, 2, 23), "EAAAAI/XrleGxT0WMpSXBg4VwV1608EuwoChI8dXF+XZiQNa3Hu3UgvnVZkt19mVw52dXjTBFe5Ixq6UamTYYvZC0T5J+QjlOUCwp/KjMDziwvNO" },
                    { 4, true, "KEY_SEGURIDAD", new DateOnly(2026, 2, 23), "EAAAAB1fVfYKvdueLfNe6vnTwpx26AfV4S2Rqb2pMa3Rp7uDXSIqNWLxVvneFSnX47NnXg==" },
                    { 5, true, "TOKEN_SEGURIDAD", new DateOnly(2026, 2, 23), "" },
                    { 6, true, "URL_APP", new DateOnly(2026, 2, 23), "http://localhost:5173/" },
                    { 7, true, "CARPETA_RAIZ", new DateOnly(2026, 2, 23), "\\\\192.168.24.79\\srv-webappyuc-02\\Pruebas_POSD" },
                    { 8, true, "USUARIO_RED", new DateOnly(2026, 2, 23), "usrdev" },
                    { 9, true, "PASSWORD_RED", new DateOnly(2026, 2, 23), "Pd3m0wivYd3q7G?" },
                    { 10, true, "SERVIDOR_ARCHIVOS", new DateOnly(2026, 2, 23), "\\\\192.168.24.79" }
                });

            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "Dependencias",
                columns: new[] { "Id", "Activo", "Nombre", "Siglas" },
                values: new object[] { 1, true, "Secretaría de Técnologías de la Información y Comunicaciones", "STIC" });

            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "DobleFactor",
                columns: new[] { "Id", "Activo", "Clave", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, true, "2FA_CORREO", "Aúntentificación por código via correo electrónico", "CORREO ELECTRONICO" },
                    { 2, true, "2FA_OTP", "Aúntentificación por aplicación (Google Authenticator, Microsoft Authenticator)", "APP DE AUNTENTICACION" },
                    { 3, true, "2FA_CODES", "Aúntentificación por código de recuperación", "CODIGO DE RECUPERACION" }
                });

            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "Estatus",
                columns: new[] { "Id", "Activo", "HexColor", "Nombre", "Tipo" },
                values: new object[,]
                {
                    { 1, true, "#006400", "ACTIVA", "P" },
                    { 2, true, "#ffc107", "MANTENIMIENTO", "P" },
                    { 3, true, "#6c757d", "DEPRECIADA", "P" },
                    { 4, true, "#dc3545", "FUERA DE SERVICIO", "P" }
                });

            migrationBuilder.InsertData(
                schema: "Informacion",
                table: "PlataformasAuth",
                columns: new[] { "Id", "Activo", "CorreoResp", "Descripcion", "DtCreacion", "Metodo", "Nombre", "Parametros", "Responsable", "Siglas", "WebService", "bInterna" },
                values: new object[] { 1, true, "jaded.ruiz@yucatan.gob.mx", "Servicio web para la autenticación interna", new DateOnly(1, 1, 1), null, "Servicio Web de Autenticación de Yucatán", null, "Jaded Enrique Ruiz Pech", "WSAUTH", null, true });

            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "Tecnologias",
                columns: new[] { "Id", "ArchivoId", "HexColor", "Nombre", "Tipo", "Version" },
                values: new object[,]
                {
                    { 1, null, "#007ACC", "ASP.NET Core", "L", "10" },
                    { 2, null, "#68217A", "Windows Server", "SV", "2019" },
                    { 3, null, "#CC2927", "SQL Server", "BD", "2019" },
                    { 4, null, "#777BB4", "PHP", "L", "8.2" }
                });

            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "Carpetas",
                columns: new[] { "Id", "Activo", "DtCreacion", "Nombre", "PadreId", "PlataformaId", "Publico" },
                values: new object[] { 2, true, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Iconos", 1, null, false });

            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "Departamentos",
                columns: new[] { "Id", "Activo", "DependenciaId", "Nombre", "Siglas" },
                values: new object[] { 1, true, 1, "Dirección de desa. de plataformas | Departamento Web y Aplicaciones", "DDP|DWA" });

            migrationBuilder.InsertData(
                schema: "Catalogo",
                table: "Archivos",
                columns: new[] { "Id", "CarpetaId", "DtCreacion", "Nombre", "Tamaño", "TipoArchivo", "UsuarioId" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "icono-aspnetcore.png", "15 Kb", "image/png", 0 },
                    { 2, 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "icono-windowsserver.png", "20 Kb", "image/png", 0 },
                    { 3, 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "icono-sqlserver.png", "18 Kb", "image/png", 0 },
                    { 4, 2, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "icono-php.png", "12 Kb", "image/png", 0 }
                });

            migrationBuilder.InsertData(
                schema: "Informacion",
                table: "Plataformas",
                columns: new[] { "Id", "Accesibilidad", "Activa", "Ambito", "AppKey", "CorreoEnlace", "CorreoResp", "DepartamentoId", "Descripcion", "Enlace", "EnlaceDependenciaId", "FechaLiberacion", "Nombre", "Observaciones", "Procedencia", "Responsable", "Siglas", "Tipo" },
                values: new object[] { 1, "G", true, "I", "ADMIN-KEY-DEV-001", null, "jaded.ruiz@yucatan.gob.mx", 1, "Plataforma administrativa para el control interno del departamento", null, null, new DateOnly(2026, 1, 1), "Portal de Servicios Digitales", null, null, "Jaded Enrique Ruiz Pech", "POSD", "APE" });

            migrationBuilder.InsertData(
                schema: "Relacion",
                table: "Plataforma_PlataformaAuth",
                columns: new[] { "Id", "Activa", "PlataformaAuthId", "PlataformaId", "Tipo", "UrlError", "UrlRetorno", "bDobleFactor" },
                values: new object[] { 1, true, 1, 1, 0, null, null, false });

            migrationBuilder.CreateIndex(
                name: "IX_Archivos_CarpetaId",
                schema: "Catalogo",
                table: "Archivos",
                column: "CarpetaId");

            migrationBuilder.CreateIndex(
                name: "IX_Carpetas_PadreId",
                schema: "Catalogo",
                table: "Carpetas",
                column: "PadreId");

            migrationBuilder.CreateIndex(
                name: "IX_Carpetas_PlataformaId",
                schema: "Catalogo",
                table: "Carpetas",
                column: "PlataformaId");

            migrationBuilder.CreateIndex(
                name: "IX_Departamentos_DependenciaId",
                schema: "Catalogo",
                table: "Departamentos",
                column: "DependenciaId");

            migrationBuilder.CreateIndex(
                name: "IX_Det_BitacoraSesion_BitacoraId",
                schema: "Seguridad",
                table: "Det_BitacoraSesion",
                column: "BitacoraId");

            migrationBuilder.CreateIndex(
                name: "IX_Det_BitacoraSesion_PlataAuthId",
                schema: "Seguridad",
                table: "Det_BitacoraSesion",
                column: "PlataAuthId");

            migrationBuilder.CreateIndex(
                name: "IX_Det_BitacoraSesion_PlataformaId",
                schema: "Seguridad",
                table: "Det_BitacoraSesion",
                column: "PlataformaId");

            migrationBuilder.CreateIndex(
                name: "IX_Det_BitacoraSesion_PlataformasId",
                schema: "Seguridad",
                table: "Det_BitacoraSesion",
                column: "PlataformasId");

            migrationBuilder.CreateIndex(
                name: "IX_Det_BitacoraSesion_UsuarioId",
                schema: "Seguridad",
                table: "Det_BitacoraSesion",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Det_BitacoraSesion_UsuariosId",
                schema: "Seguridad",
                table: "Det_BitacoraSesion",
                column: "UsuariosId");

            migrationBuilder.CreateIndex(
                name: "IX_Plataforma_Ambiente_AmbienteId",
                schema: "Relacion",
                table: "Plataforma_Ambiente",
                column: "AmbienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Plataforma_Ambiente_EstatusId",
                schema: "Relacion",
                table: "Plataforma_Ambiente",
                column: "EstatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Plataforma_Ambiente_PlataformaId_AmbienteId",
                schema: "Relacion",
                table: "Plataforma_Ambiente",
                columns: new[] { "PlataformaId", "AmbienteId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Plataforma_PlataformaAuth_PlataformaAuthId",
                schema: "Relacion",
                table: "Plataforma_PlataformaAuth",
                column: "PlataformaAuthId");

            migrationBuilder.CreateIndex(
                name: "IX_Plataforma_PlataformaAuth_PlataformaId_PlataformaAuthId",
                schema: "Relacion",
                table: "Plataforma_PlataformaAuth",
                columns: new[] { "PlataformaId", "PlataformaAuthId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Plataforma_Tecnologia_PlataformaId_TecnologiaId",
                schema: "Relacion",
                table: "Plataforma_Tecnologia",
                columns: new[] { "PlataformaId", "TecnologiaId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Plataforma_Tecnologia_TecnologiaId",
                schema: "Relacion",
                table: "Plataforma_Tecnologia",
                column: "TecnologiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Plataforma_Tecnologia_TecnologiasId",
                schema: "Relacion",
                table: "Plataforma_Tecnologia",
                column: "TecnologiasId");

            migrationBuilder.CreateIndex(
                name: "IX_Plataformas_DepartamentoId",
                schema: "Informacion",
                table: "Plataformas",
                column: "DepartamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Plataformas_EnlaceDependenciaId",
                schema: "Informacion",
                table: "Plataformas",
                column: "EnlaceDependenciaId");

            migrationBuilder.CreateIndex(
                name: "IX_Servidores_AmbienteId",
                schema: "Informacion",
                table: "Servidores",
                column: "AmbienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Servidores_EstatusId",
                schema: "Informacion",
                table: "Servidores",
                column: "EstatusId");

            migrationBuilder.CreateIndex(
                name: "IX_Servidores_TecnologiaId",
                schema: "Informacion",
                table: "Servidores",
                column: "TecnologiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_DobleFactor_DobleFactorId",
                schema: "Relacion",
                table: "Usuario_DobleFactor",
                column: "DobleFactorId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_DobleFactor_UsuarioId",
                schema: "Relacion",
                table: "Usuario_DobleFactor",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Correo",
                schema: "Seguridad",
                table: "Usuarios",
                column: "Correo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Archivos",
                schema: "Catalogo");

            migrationBuilder.DropTable(
                name: "Configuracion",
                schema: "Informacion");

            migrationBuilder.DropTable(
                name: "Det_BitacoraSesion",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "Plataforma_Ambiente",
                schema: "Relacion");

            migrationBuilder.DropTable(
                name: "Plataforma_PlataformaAuth",
                schema: "Relacion");

            migrationBuilder.DropTable(
                name: "Plataforma_Tecnologia",
                schema: "Relacion");

            migrationBuilder.DropTable(
                name: "Servidores",
                schema: "Informacion");

            migrationBuilder.DropTable(
                name: "Usuario_DobleFactor",
                schema: "Relacion");

            migrationBuilder.DropTable(
                name: "Carpetas",
                schema: "Catalogo");

            migrationBuilder.DropTable(
                name: "Bitacora",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "PlataformasAuth",
                schema: "Informacion");

            migrationBuilder.DropTable(
                name: "Ambientes",
                schema: "Catalogo");

            migrationBuilder.DropTable(
                name: "Estatus",
                schema: "Catalogo");

            migrationBuilder.DropTable(
                name: "Tecnologias",
                schema: "Catalogo");

            migrationBuilder.DropTable(
                name: "DobleFactor",
                schema: "Catalogo");

            migrationBuilder.DropTable(
                name: "Usuarios",
                schema: "Seguridad");

            migrationBuilder.DropTable(
                name: "Plataformas",
                schema: "Informacion");

            migrationBuilder.DropTable(
                name: "Departamentos",
                schema: "Catalogo");

            migrationBuilder.DropTable(
                name: "Dependencias",
                schema: "Catalogo");
        }
    }
}
