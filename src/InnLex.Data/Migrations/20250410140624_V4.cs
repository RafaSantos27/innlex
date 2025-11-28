using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnLex.Data.Migrations
{
    /// <inheritdoc />
    public partial class V4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Audiencia",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Titulo = table.Column<string>(type: "varchar(500)", nullable: false),
                    Data = table.Column<DateTime>(type: "date", nullable: false),
                    HoraInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HoraFim = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Alerta = table.Column<int>(type: "int", nullable: false),
                    TipoAlerta = table.Column<int>(type: "int", nullable: false),
                    Forum = table.Column<string>(type: "varchar(150)", nullable: true),
                    Sala = table.Column<string>(type: "varchar(50)", nullable: true),
                    EnderecoLocal = table.Column<string>(type: "varchar(150)", nullable: true),
                    Modalidade = table.Column<int>(type: "int", nullable: true),
                    Observacao = table.Column<string>(type: "varchar(2000)", nullable: false),
                    CasoId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ResponsavelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Audiencia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Audiencia_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Audiencia_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Audiencia_Caso_CasoId",
                        column: x => x.CasoId,
                        principalTable: "Caso",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Audiencia_Pessoa_ResponsavelId",
                        column: x => x.ResponsavelId,
                        principalTable: "Pessoa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Evento",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AlteradoEm = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Titulo = table.Column<string>(type: "varchar(500)", nullable: false),
                    DataInicio = table.Column<DateTime>(type: "date", nullable: false),
                    HoraInicio = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DataFim = table.Column<DateTime>(type: "date", nullable: false),
                    HoraFim = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DiaTodo = table.Column<bool>(type: "bit", nullable: false),
                    Recorrencia = table.Column<int>(type: "int", nullable: true),
                    RecorrenciaFim = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RecorrenciaReferencia = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    EnderecoLocal = table.Column<string>(type: "varchar(150)", nullable: true),
                    Modalidade = table.Column<int>(type: "int", nullable: true),
                    Alerta = table.Column<int>(type: "int", nullable: false),
                    TipoAlerta = table.Column<int>(type: "int", nullable: false),
                    Observacao = table.Column<string>(type: "varchar(2000)", nullable: false),
                    CasoId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ResponsavelId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CriadoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AlteradoPorId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Evento_AspNetUsers_AlteradoPorId",
                        column: x => x.AlteradoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Evento_AspNetUsers_CriadoPorId",
                        column: x => x.CriadoPorId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Evento_Caso_CasoId",
                        column: x => x.CasoId,
                        principalTable: "Caso",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Evento_Pessoa_ResponsavelId",
                        column: x => x.ResponsavelId,
                        principalTable: "Pessoa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AudienciaEtiqueta",
                columns: table => new
                {
                    AudienciaEtiquetaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AudienciasId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AudienciaEtiqueta", x => new { x.AudienciaEtiquetaId, x.AudienciasId });
                    table.ForeignKey(
                        name: "FK_AudienciaEtiqueta_Audiencia_AudienciasId",
                        column: x => x.AudienciasId,
                        principalTable: "Audiencia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AudienciaEtiqueta_Etiqueta_AudienciaEtiquetaId",
                        column: x => x.AudienciaEtiquetaId,
                        principalTable: "Etiqueta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EventoEtiqueta",
                columns: table => new
                {
                    EventoEtiquetaId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventosId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EventoEtiqueta", x => new { x.EventoEtiquetaId, x.EventosId });
                    table.ForeignKey(
                        name: "FK_EventoEtiqueta_Etiqueta_EventoEtiquetaId",
                        column: x => x.EventoEtiquetaId,
                        principalTable: "Etiqueta",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EventoEtiqueta_Evento_EventosId",
                        column: x => x.EventosId,
                        principalTable: "Evento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Audiencia_AlteradoPorId",
                table: "Audiencia",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Audiencia_CasoId",
                table: "Audiencia",
                column: "CasoId");

            migrationBuilder.CreateIndex(
                name: "IX_Audiencia_CriadoPorId",
                table: "Audiencia",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Audiencia_ResponsavelId",
                table: "Audiencia",
                column: "ResponsavelId");

            migrationBuilder.CreateIndex(
                name: "IX_AudienciaEtiqueta_AudienciasId",
                table: "AudienciaEtiqueta",
                column: "AudienciasId");

            migrationBuilder.CreateIndex(
                name: "IX_Evento_AlteradoPorId",
                table: "Evento",
                column: "AlteradoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Evento_CasoId",
                table: "Evento",
                column: "CasoId");

            migrationBuilder.CreateIndex(
                name: "IX_Evento_CriadoPorId",
                table: "Evento",
                column: "CriadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Evento_ResponsavelId",
                table: "Evento",
                column: "ResponsavelId");

            migrationBuilder.CreateIndex(
                name: "IX_EventoEtiqueta_EventosId",
                table: "EventoEtiqueta",
                column: "EventosId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AudienciaEtiqueta");

            migrationBuilder.DropTable(
                name: "EventoEtiqueta");

            migrationBuilder.DropTable(
                name: "Audiencia");

            migrationBuilder.DropTable(
                name: "Evento");
        }
    }
}
