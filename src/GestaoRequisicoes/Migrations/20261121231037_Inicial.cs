using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoRequisicoes.Migrations;

/// <inheritdoc />
public partial class _20261121231037_Inicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Recursos",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Codigo = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                Designacao = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Tipo = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                Disponivel = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Recursos", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Requisitantes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                Departamento = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Requisitantes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Requisicoes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                RecursoId = table.Column<int>(type: "INTEGER", nullable: false),
                RequisitanteId = table.Column<int>(type: "INTEGER", nullable: false),
                DataInicio = table.Column<DateTime>(type: "TEXT", nullable: false),
                DataFim = table.Column<DateTime>(type: "TEXT", nullable: false),
                Estado = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Requisicoes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Requisicoes_Recursos_RecursoId",
                    column: x => x.RecursoId,
                    principalTable: "Recursos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Requisicoes_Requisitantes_RequisitanteId",
                    column: x => x.RequisitanteId,
                    principalTable: "Requisitantes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Requisicoes_RecursoId",
            table: "Requisicoes",
            column: "RecursoId");

        migrationBuilder.CreateIndex(
            name: "IX_Requisicoes_RequisitanteId",
            table: "Requisicoes",
            column: "RequisitanteId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Requisicoes");

        migrationBuilder.DropTable(
            name: "Recursos");

        migrationBuilder.DropTable(
            name: "Requisitantes");
    }
}
