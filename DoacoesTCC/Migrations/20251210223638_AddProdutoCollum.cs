using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DoacoesTCC.Migrations
{
    /// <inheritdoc />
    public partial class AddProdutoCollum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.AddColumn<string>(
                name: "Produto",
                table: "Doacoes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");  // ou nullable: true, se quiser permitir null
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Produto",
                table: "Doacoes");
        }
    }
}
       
