using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Unphu.Votaciones.Migrations
{
    /// <inheritdoc />
    public partial class AjustesDbContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "cat");

            migrationBuilder.EnsureSchema(
                name: "elections");

            migrationBuilder.EnsureSchema(
                name: "auth");

            migrationBuilder.EnsureSchema(
                name: "audit");

            migrationBuilder.EnsureSchema(
                name: "slates");

            migrationBuilder.EnsureSchema(
                name: "notify");

            migrationBuilder.EnsureSchema(
                name: "voting");

            migrationBuilder.CreateTable(
                name: "CargosPlanchas",
                columns: table => new
                {
                    CargoId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCargo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Orden = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__CargosPl__B4E665CD40988F78", x => x.CargoId);
                });

            migrationBuilder.CreateTable(
                name: "Elecciones",
                schema: "elections",
                columns: table => new
                {
                    ElectionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AbreUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    CierraUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    Estado = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false, defaultValue: "BORRADOR"),
                    ReglamentoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreadoUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false, defaultValueSql: "(sysutcdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Eleccion__C626C42643C7DBC4", x => x.ElectionId);
                });

            migrationBuilder.CreateTable(
                name: "Facultades",
                schema: "cat",
                columns: table => new
                {
                    FacultyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Facultad__306F630E0F95C2BA", x => x.FacultyId);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                schema: "auth",
                columns: table => new
                {
                    RoleId = table.Column<byte>(type: "tinyint", nullable: false),
                    Nombre = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Roles__8AFACE1ACE33F5D8", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "Carreras",
                schema: "cat",
                columns: table => new
                {
                    CareerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FacultyId = table.Column<int>(type: "int", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Codigo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Carreras__A4D2D7F7C4C58437", x => x.CareerId);
                    table.ForeignKey(
                        name: "FK__Carreras__Facult__4D94879B",
                        column: x => x.FacultyId,
                        principalSchema: "cat",
                        principalTable: "Facultades",
                        principalColumn: "FacultyId");
                });

            migrationBuilder.CreateTable(
                name: "ElectionCarreras",
                schema: "elections",
                columns: table => new
                {
                    ElectionId = table.Column<long>(type: "bigint", nullable: false),
                    CareerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ElectionCarreras", x => new { x.ElectionId, x.CareerId });
                    table.ForeignKey(
                        name: "FK__ElectionC__Caree__656C112C",
                        column: x => x.CareerId,
                        principalSchema: "cat",
                        principalTable: "Carreras",
                        principalColumn: "CareerId");
                    table.ForeignKey(
                        name: "FK__ElectionC__Elect__6477ECF3",
                        column: x => x.ElectionId,
                        principalSchema: "elections",
                        principalTable: "Elecciones",
                        principalColumn: "ElectionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Estudiantes",
                schema: "auth",
                columns: table => new
                {
                    Matricula = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CorreoInstitucional = table.Column<string>(type: "varchar(320)", unicode: false, maxLength: 320, nullable: false),
                    Telefono = table.Column<string>(type: "varchar(30)", unicode: false, maxLength: 30, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CareerId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Estudian__0FB9FB4E8C2F22A1", x => x.Matricula);
                    table.ForeignKey(
                        name: "FK__Estudiant__Caree__52593CB8",
                        column: x => x.CareerId,
                        principalSchema: "cat",
                        principalTable: "Carreras",
                        principalColumn: "CareerId");
                });

            migrationBuilder.CreateTable(
                name: "Planchas",
                schema: "slates",
                columns: table => new
                {
                    PlanchaId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ElectionId = table.Column<long>(type: "bigint", nullable: false),
                    CareerId = table.Column<int>(type: "int", nullable: false),
                    NombrePlancha = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    NumeroPlancha = table.Column<int>(type: "int", nullable: true),
                    Estado = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false, defaultValue: "REGISTRADA")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Planchas__EA289AE9245353AD", x => x.PlanchaId);
                    table.ForeignKey(
                        name: "FK__Planchas__Career__6D0D32F4",
                        column: x => x.CareerId,
                        principalSchema: "cat",
                        principalTable: "Carreras",
                        principalColumn: "CareerId");
                    table.ForeignKey(
                        name: "FK__Planchas__Electi__6C190EBB",
                        column: x => x.ElectionId,
                        principalSchema: "elections",
                        principalTable: "Elecciones",
                        principalColumn: "ElectionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EstudianteRoles",
                schema: "auth",
                columns: table => new
                {
                    Matricula = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    RoleId = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstudianteRoles", x => new { x.Matricula, x.RoleId });
                    table.ForeignKey(
                        name: "FK__Estudiant__Matri__5AEE82B9",
                        column: x => x.Matricula,
                        principalSchema: "auth",
                        principalTable: "Estudiantes",
                        principalColumn: "Matricula");
                    table.ForeignKey(
                        name: "FK__Estudiant__RoleI__5BE2A6F2",
                        column: x => x.RoleId,
                        principalSchema: "auth",
                        principalTable: "Roles",
                        principalColumn: "RoleId");
                });

            migrationBuilder.CreateTable(
                name: "Login",
                schema: "auth",
                columns: table => new
                {
                    Matricula = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    ContrasenaHash = table.Column<byte[]>(type: "varbinary(256)", maxLength: 256, nullable: false),
                    ContrasenaSalt = table.Column<byte[]>(type: "varbinary(128)", maxLength: 128, nullable: true),
                    UltimoAccesoUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Login__0FB9FB4E235BD73C", x => x.Matricula);
                    table.ForeignKey(
                        name: "FK__Login__Matricula__5535A963",
                        column: x => x.Matricula,
                        principalSchema: "auth",
                        principalTable: "Estudiantes",
                        principalColumn: "Matricula");
                });

            migrationBuilder.CreateTable(
                name: "Logs",
                schema: "audit",
                columns: table => new
                {
                    LogId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventoUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    ActorMatricula = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    TipoEvento = table.Column<string>(type: "varchar(40)", unicode: false, maxLength: 40, nullable: false),
                    ElectionId = table.Column<long>(type: "bigint", nullable: true),
                    Ip = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: true),
                    Detalles = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Logs__5E5486480E5149CC", x => x.LogId);
                    table.ForeignKey(
                        name: "FK__Logs__ActorMatri__1332DBDC",
                        column: x => x.ActorMatricula,
                        principalSchema: "auth",
                        principalTable: "Estudiantes",
                        principalColumn: "Matricula");
                    table.ForeignKey(
                        name: "FK__Logs__ElectionId__14270015",
                        column: x => x.ElectionId,
                        principalSchema: "elections",
                        principalTable: "Elecciones",
                        principalColumn: "ElectionId");
                });

            migrationBuilder.CreateTable(
                name: "OutboxCorreo",
                schema: "notify",
                columns: table => new
                {
                    NotificacionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Tipo = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    ParaCorreo = table.Column<string>(type: "varchar(320)", unicode: false, maxLength: 320, nullable: false),
                    Asunto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Cuerpo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<string>(type: "varchar(12)", unicode: false, maxLength: 12, nullable: false, defaultValue: "PENDIENTE"),
                    Intentos = table.Column<byte>(type: "tinyint", nullable: false),
                    RelacionadoElectionId = table.Column<long>(type: "bigint", nullable: true),
                    Matricula = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    CreadoUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    EnviadoUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    Error = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__OutboxCo__BCC12024CD4A915E", x => x.NotificacionId);
                    table.ForeignKey(
                        name: "FK__OutboxCor__Matri__0E6E26BF",
                        column: x => x.Matricula,
                        principalSchema: "auth",
                        principalTable: "Estudiantes",
                        principalColumn: "Matricula");
                    table.ForeignKey(
                        name: "FK__OutboxCor__Relac__0D7A0286",
                        column: x => x.RelacionadoElectionId,
                        principalSchema: "elections",
                        principalTable: "Elecciones",
                        principalColumn: "ElectionId");
                });

            migrationBuilder.CreateTable(
                name: "SobreVoto",
                schema: "voting",
                columns: table => new
                {
                    SobreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "(newid())"),
                    ElectionId = table.Column<long>(type: "bigint", nullable: false),
                    Matricula = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    EmitidoUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    ConsumidoUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__SobreVot__D28DA01A9C7A62C8", x => x.SobreId);
                    table.ForeignKey(
                        name: "FK__SobreVoto__Elect__787EE5A0",
                        column: x => x.ElectionId,
                        principalSchema: "elections",
                        principalTable: "Elecciones",
                        principalColumn: "ElectionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__SobreVoto__Matri__797309D9",
                        column: x => x.Matricula,
                        principalSchema: "auth",
                        principalTable: "Estudiantes",
                        principalColumn: "Matricula");
                });

            migrationBuilder.CreateTable(
                name: "VoteOtp",
                schema: "voting",
                columns: table => new
                {
                    OtpId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ElectionId = table.Column<long>(type: "bigint", nullable: false),
                    Matricula = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Token = table.Column<string>(type: "varchar(6)", unicode: false, maxLength: 6, nullable: false),
                    EmitidoUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    ExpiraUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false),
                    ConsumidoUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: true),
                    IpConsumidor = table.Column<string>(type: "varchar(60)", unicode: false, maxLength: 60, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__VoteOtp__3143C4A39302360D", x => x.OtpId);
                    table.ForeignKey(
                        name: "FK__VoteOtp__Electio__06CD04F7",
                        column: x => x.ElectionId,
                        principalSchema: "elections",
                        principalTable: "Elecciones",
                        principalColumn: "ElectionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__VoteOtp__Matricu__07C12930",
                        column: x => x.Matricula,
                        principalSchema: "auth",
                        principalTable: "Estudiantes",
                        principalColumn: "Matricula");
                });

            migrationBuilder.CreateTable(
                name: "MiembrosPlancha",
                schema: "slates",
                columns: table => new
                {
                    MiembroPlanchaId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlanchaId = table.Column<long>(type: "bigint", nullable: false),
                    CargoId = table.Column<int>(type: "int", nullable: false),
                    Matricula = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    NombreCompleto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Miembros__C7A76DE6AA9EE138", x => x.MiembroPlanchaId);
                    table.ForeignKey(
                        name: "FK__MiembrosP__Cargo__73BA3083",
                        column: x => x.CargoId,
                        principalTable: "CargosPlanchas",
                        principalColumn: "CargoId");
                    table.ForeignKey(
                        name: "FK__MiembrosP__Matri__74AE54BC",
                        column: x => x.Matricula,
                        principalSchema: "auth",
                        principalTable: "Estudiantes",
                        principalColumn: "Matricula");
                    table.ForeignKey(
                        name: "FK__MiembrosP__Planc__72C60C4A",
                        column: x => x.PlanchaId,
                        principalSchema: "slates",
                        principalTable: "Planchas",
                        principalColumn: "PlanchaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PropuestasPlanchas",
                schema: "slates",
                columns: table => new
                {
                    PropuestaId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlanchaId = table.Column<long>(type: "bigint", nullable: false),
                    Orden = table.Column<byte>(type: "tinyint", nullable: false),
                    Titulo = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: true),
                    Descripcion = table.Column<string>(type: "varchar(1000)", unicode: false, maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropuestasPlanchas", x => x.PropuestaId);
                    table.ForeignKey(
                        name: "FK_PropuestasPlanchas_Planchas_PlanchaId",
                        column: x => x.PlanchaId,
                        principalSchema: "slates",
                        principalTable: "Planchas",
                        principalColumn: "PlanchaId");
                });

            migrationBuilder.CreateTable(
                name: "UrnaSeleccionPlancha",
                schema: "voting",
                columns: table => new
                {
                    VotoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlanchaId = table.Column<long>(type: "bigint", nullable: false),
                    Matricula = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false, defaultValueSql: "(sysutcdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__UrnaSele__5D77CA92D602CC62", x => x.VotoId);
                    table.ForeignKey(
                        name: "FK__UrnaSelec__Matri__04E4BC85",
                        column: x => x.Matricula,
                        principalSchema: "auth",
                        principalTable: "Estudiantes",
                        principalColumn: "Matricula");
                    table.ForeignKey(
                        name: "FK__UrnaSelec__Planc__03F0984C",
                        column: x => x.PlanchaId,
                        principalSchema: "slates",
                        principalTable: "Planchas",
                        principalColumn: "PlanchaId");
                });

            migrationBuilder.CreateTable(
                name: "UrnaVotos",
                schema: "voting",
                columns: table => new
                {
                    VotoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ElectionId = table.Column<long>(type: "bigint", nullable: false),
                    SobreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreadoUtc = table.Column<DateTime>(type: "datetime2(0)", precision: 0, nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    CipherNonce = table.Column<byte[]>(type: "varbinary(16)", maxLength: 16, nullable: true),
                    CipherTag = table.Column<byte[]>(type: "varbinary(16)", maxLength: 16, nullable: true),
                    CipherText = table.Column<byte[]>(type: "varbinary(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__UrnaVoto__5D77CA9222A4EBCD", x => x.VotoId);
                    table.ForeignKey(
                        name: "FK__UrnaVotos__Elect__7E37BEF6",
                        column: x => x.ElectionId,
                        principalSchema: "elections",
                        principalTable: "Elecciones",
                        principalColumn: "ElectionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK__UrnaVotos__Sobre__7F2BE32F",
                        column: x => x.SobreId,
                        principalSchema: "voting",
                        principalTable: "SobreVoto",
                        principalColumn: "SobreId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Carreras_FacultyId",
                schema: "cat",
                table: "Carreras",
                column: "FacultyId");

            migrationBuilder.CreateIndex(
                name: "UQ_Carreras_Nombre",
                schema: "cat",
                table: "Carreras",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ElectionCarreras_CareerId",
                schema: "elections",
                table: "ElectionCarreras",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "IX_EstudianteRoles_RoleId",
                schema: "auth",
                table: "EstudianteRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Estudiantes_CareerId",
                schema: "auth",
                table: "Estudiantes",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "UQ__Estudian__24A32E06AF2988CA",
                schema: "auth",
                table: "Estudiantes",
                column: "CorreoInstitucional",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Facultad__75E3EFCF3E24C4FD",
                schema: "cat",
                table: "Facultades",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Logs_ActorMatricula",
                schema: "audit",
                table: "Logs",
                column: "ActorMatricula");

            migrationBuilder.CreateIndex(
                name: "IX_Logs_ElectionTiempo",
                schema: "audit",
                table: "Logs",
                columns: new[] { "ElectionId", "EventoUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_MiembrosPlancha_CargoId",
                schema: "slates",
                table: "MiembrosPlancha",
                column: "CargoId");

            migrationBuilder.CreateIndex(
                name: "IX_MiembrosPlancha_Matricula",
                schema: "slates",
                table: "MiembrosPlancha",
                column: "Matricula");

            migrationBuilder.CreateIndex(
                name: "IX_MiembrosPlancha_PlanchaId",
                schema: "slates",
                table: "MiembrosPlancha",
                column: "PlanchaId");

            migrationBuilder.CreateIndex(
                name: "IX_Outbox_Pendiente",
                schema: "notify",
                table: "OutboxCorreo",
                column: "Estado");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxCorreo_Matricula",
                schema: "notify",
                table: "OutboxCorreo",
                column: "Matricula");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxCorreo_RelacionadoElectionId",
                schema: "notify",
                table: "OutboxCorreo",
                column: "RelacionadoElectionId");

            migrationBuilder.CreateIndex(
                name: "IX_Planchas_CareerId",
                schema: "slates",
                table: "Planchas",
                column: "CareerId");

            migrationBuilder.CreateIndex(
                name: "UQ_Planchas_Numero",
                schema: "slates",
                table: "Planchas",
                columns: new[] { "ElectionId", "CareerId", "NumeroPlancha" },
                unique: true,
                filter: "[NumeroPlancha] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PropuestasPlanchas_PlanchaId",
                schema: "slates",
                table: "PropuestasPlanchas",
                column: "PlanchaId");

            migrationBuilder.CreateIndex(
                name: "UQ__Roles__75E3EFCF9EFC87CF",
                schema: "auth",
                table: "Roles",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SobreVoto_ElectionId",
                schema: "voting",
                table: "SobreVoto",
                column: "ElectionId");

            migrationBuilder.CreateIndex(
                name: "UX_SobreVoto_Matricula_Election",
                schema: "voting",
                table: "SobreVoto",
                columns: new[] { "Matricula", "ElectionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UrnaSeleccionPlancha_Matricula",
                schema: "voting",
                table: "UrnaSeleccionPlancha",
                column: "Matricula");

            migrationBuilder.CreateIndex(
                name: "IX_UrnaSeleccionPlancha_Plancha",
                schema: "voting",
                table: "UrnaSeleccionPlancha",
                column: "PlanchaId");

            migrationBuilder.CreateIndex(
                name: "IX_UrnaVotos_Election",
                schema: "voting",
                table: "UrnaVotos",
                column: "ElectionId");

            migrationBuilder.CreateIndex(
                name: "UQ__UrnaVoto__D28DA01BD171A7F7",
                schema: "voting",
                table: "UrnaVotos",
                column: "SobreId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VoteOtp_Activo",
                schema: "voting",
                table: "VoteOtp",
                columns: new[] { "Matricula", "ElectionId", "ExpiraUtc" },
                filter: "([ConsumidoUtc] IS NULL)");

            migrationBuilder.CreateIndex(
                name: "IX_VoteOtp_ElectionId",
                schema: "voting",
                table: "VoteOtp",
                column: "ElectionId");

            migrationBuilder.CreateIndex(
                name: "UX_VoteOtp_Token",
                schema: "voting",
                table: "VoteOtp",
                column: "Token",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ElectionCarreras",
                schema: "elections");

            migrationBuilder.DropTable(
                name: "EstudianteRoles",
                schema: "auth");

            migrationBuilder.DropTable(
                name: "Login",
                schema: "auth");

            migrationBuilder.DropTable(
                name: "Logs",
                schema: "audit");

            migrationBuilder.DropTable(
                name: "MiembrosPlancha",
                schema: "slates");

            migrationBuilder.DropTable(
                name: "OutboxCorreo",
                schema: "notify");

            migrationBuilder.DropTable(
                name: "PropuestasPlanchas",
                schema: "slates");

            migrationBuilder.DropTable(
                name: "UrnaSeleccionPlancha",
                schema: "voting");

            migrationBuilder.DropTable(
                name: "UrnaVotos",
                schema: "voting");

            migrationBuilder.DropTable(
                name: "VoteOtp",
                schema: "voting");

            migrationBuilder.DropTable(
                name: "Roles",
                schema: "auth");

            migrationBuilder.DropTable(
                name: "CargosPlanchas");

            migrationBuilder.DropTable(
                name: "Planchas",
                schema: "slates");

            migrationBuilder.DropTable(
                name: "SobreVoto",
                schema: "voting");

            migrationBuilder.DropTable(
                name: "Elecciones",
                schema: "elections");

            migrationBuilder.DropTable(
                name: "Estudiantes",
                schema: "auth");

            migrationBuilder.DropTable(
                name: "Carreras",
                schema: "cat");

            migrationBuilder.DropTable(
                name: "Facultades",
                schema: "cat");
        }
    }
}
