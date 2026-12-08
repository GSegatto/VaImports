using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VaImports.Api.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarControleExpiracaoPedido : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CupomUtilizado",
                table: "Pedidos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "DataExpiracao",
                table: "Pedidos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EstoqueBaixado",
                table: "Pedidos",
                type: "bit",
                nullable: false,
                defaultValue: false);
            // Preserva os recursos já processados pela lógica anterior.
            migrationBuilder.Sql(@"
                UPDATE [Pedidos]
                SET
                    [EstoqueBaixado] = 1,
                    [CupomUtilizado] = CASE
                        WHEN [CupomId] IS NOT NULL THEN 1
                        ELSE 0
                    END,
                    [DataExpiracao] = CASE
                        WHEN [Status] = 'Pendente'
                            THEN DATEADD(MINUTE, 20, [DataCriacao])
                        ELSE NULL
                    END;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CupomUtilizado",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "DataExpiracao",
                table: "Pedidos");

            migrationBuilder.DropColumn(
                name: "EstoqueBaixado",
                table: "Pedidos");
        }
    }
}
