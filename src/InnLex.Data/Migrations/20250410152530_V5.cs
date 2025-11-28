using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnLex.Data.Migrations
{
    /// <inheritdoc />
    public partial class V5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Audiencia_Caso_CasoId",
                table: "Audiencia");

            migrationBuilder.AddColumn<Guid>(
                name: "AtendimentoId",
                table: "Evento",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Tipo",
                table: "Evento",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Evento_AtendimentoId",
                table: "Evento",
                column: "AtendimentoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Audiencia_Caso_CasoId",
                table: "Audiencia",
                column: "CasoId",
                principalTable: "Caso",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Evento_Atendimento_AtendimentoId",
                table: "Evento",
                column: "AtendimentoId",
                principalTable: "Atendimento",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Audiencia_Caso_CasoId",
                table: "Audiencia");

            migrationBuilder.DropForeignKey(
                name: "FK_Evento_Atendimento_AtendimentoId",
                table: "Evento");

            migrationBuilder.DropIndex(
                name: "IX_Evento_AtendimentoId",
                table: "Evento");

            migrationBuilder.DropColumn(
                name: "AtendimentoId",
                table: "Evento");

            migrationBuilder.DropColumn(
                name: "Tipo",
                table: "Evento");

            migrationBuilder.AddForeignKey(
                name: "FK_Audiencia_Caso_CasoId",
                table: "Audiencia",
                column: "CasoId",
                principalTable: "Caso",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
