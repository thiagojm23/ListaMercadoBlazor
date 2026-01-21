using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TreinoWebApi.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ListasCompras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Data_Criacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataPrevistaCompra = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataCompraRealizada = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Finalizada = table.Column<bool>(type: "INTEGER", nullable: false),
                    ValorMaximo = table.Column<decimal>(type: "TEXT", nullable: true),
                    ValorTotalGasto = table.Column<decimal>(type: "TEXT", nullable: true),
                    Observacoes = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListasCompras", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Item",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Quantidade = table.Column<int>(type: "INTEGER", nullable: false),
                    Comprado = table.Column<bool>(type: "INTEGER", nullable: false),
                    ValorMaximo = table.Column<decimal>(type: "TEXT", nullable: true),
                    ListaComprasId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Item", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Item_ListasCompras_ListaComprasId",
                        column: x => x.ListaComprasId,
                        principalTable: "ListasCompras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Item_ListaComprasId",
                table: "Item",
                column: "ListaComprasId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Item");

            migrationBuilder.DropTable(
                name: "ListasCompras");
        }
    }
}
