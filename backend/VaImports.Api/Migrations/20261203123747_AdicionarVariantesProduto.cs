using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VaImports.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarVariantesProduto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VarianteProdutoId",
                table: "ItensPedido",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VarianteProdutoId",
                table: "ItensCarrinho",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "VariantesProdutos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProdutoId = table.Column<int>(type: "int", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Preco = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Estoque = table.Column<int>(type: "int", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataModificacao = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VariantesProdutos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VariantesProdutos_Produtos_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "Produtos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItensPedido_VarianteProdutoId",
                table: "ItensPedido",
                column: "VarianteProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_ItensCarrinho_VarianteProdutoId",
                table: "ItensCarrinho",
                column: "VarianteProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_VariantesProdutos_ProdutoId_Nome",
                table: "VariantesProdutos",
                columns: new[] { "ProdutoId", "Nome" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ItensCarrinho_VariantesProdutos_VarianteProdutoId",
                table: "ItensCarrinho",
                column: "VarianteProdutoId",
                principalTable: "VariantesProdutos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ItensPedido_VariantesProdutos_VarianteProdutoId",
                table: "ItensPedido",
                column: "VarianteProdutoId",
                principalTable: "VariantesProdutos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItensCarrinho_VariantesProdutos_VarianteProdutoId",
                table: "ItensCarrinho");

            migrationBuilder.DropForeignKey(
                name: "FK_ItensPedido_VariantesProdutos_VarianteProdutoId",
                table: "ItensPedido");

            migrationBuilder.DropTable(
                name: "VariantesProdutos");

            migrationBuilder.DropIndex(
                name: "IX_ItensPedido_VarianteProdutoId",
                table: "ItensPedido");

            migrationBuilder.DropIndex(
                name: "IX_ItensCarrinho_VarianteProdutoId",
                table: "ItensCarrinho");

            migrationBuilder.DropColumn(
                name: "VarianteProdutoId",
                table: "ItensPedido");

            migrationBuilder.DropColumn(
                name: "VarianteProdutoId",
                table: "ItensCarrinho");
        }
    }
}
