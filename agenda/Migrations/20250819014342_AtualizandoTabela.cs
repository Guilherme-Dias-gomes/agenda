using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace agenda.Migrations
{
    /// <inheritdoc />
    public partial class AtualizandoTabela : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "apelido",
                table: "Agendas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "apelido",
                table: "Agendas");
        }
    }
}
