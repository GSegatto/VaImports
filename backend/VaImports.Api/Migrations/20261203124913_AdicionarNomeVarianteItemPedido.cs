using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VaImports.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarNomeVarianteItemPedido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NomeVariante",
                table: "ItensPedido",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NomeVariante",
                table: "ItensPedido");
        }
    }
}
