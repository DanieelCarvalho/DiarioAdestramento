using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DiarioAdestramento.Migrations
{
    /// <inheritdoc />
    public partial class SessaoTreinoRestrictDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessoesTreino_Cachorros_CachorroId",
                table: "SessoesTreino");

            migrationBuilder.DropForeignKey(
                name: "FK_SessoesTreino_Locais_LocalId",
                table: "SessoesTreino");

            migrationBuilder.AddForeignKey(
                name: "FK_SessoesTreino_Cachorros_CachorroId",
                table: "SessoesTreino",
                column: "CachorroId",
                principalTable: "Cachorros",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SessoesTreino_Locais_LocalId",
                table: "SessoesTreino",
                column: "LocalId",
                principalTable: "Locais",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessoesTreino_Cachorros_CachorroId",
                table: "SessoesTreino");

            migrationBuilder.DropForeignKey(
                name: "FK_SessoesTreino_Locais_LocalId",
                table: "SessoesTreino");

            migrationBuilder.AddForeignKey(
                name: "FK_SessoesTreino_Cachorros_CachorroId",
                table: "SessoesTreino",
                column: "CachorroId",
                principalTable: "Cachorros",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SessoesTreino_Locais_LocalId",
                table: "SessoesTreino",
                column: "LocalId",
                principalTable: "Locais",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
