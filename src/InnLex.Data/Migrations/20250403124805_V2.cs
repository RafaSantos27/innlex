using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InnLex.Data.Migrations
{
    /// <inheritdoc />
    public partial class V2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Recorrencia",
                table: "Tarefa",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RecorrenciaFim",
                table: "Tarefa",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RecorrenciaReferencia",
                table: "Tarefa",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Recorrencia",
                table: "Tarefa");

            migrationBuilder.DropColumn(
                name: "RecorrenciaFim",
                table: "Tarefa");

            migrationBuilder.DropColumn(
                name: "RecorrenciaReferencia",
                table: "Tarefa");
        }
    }
}
