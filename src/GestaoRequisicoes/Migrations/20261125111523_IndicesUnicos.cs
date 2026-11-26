using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoRequisicoes.Migrations;

/// <inheritdoc />
public partial class _20261125111523_IndicesUnicos : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_Requisitantes_Email",
            table: "Requisitantes",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Recursos_Codigo",
            table: "Recursos",
            column: "Codigo",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Requisitantes_Email",
            table: "Requisitantes");

        migrationBuilder.DropIndex(
            name: "IX_Recursos_Codigo",
            table: "Recursos");
    }
}
