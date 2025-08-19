using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace agenda.Migrations
{
    /// <inheritdoc />
    public partial class AtualizandoModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "telefone",
                table: "Agendas",
                newName: "Telefone");

            migrationBuilder.RenameColumn(
                name: "nome",
                table: "Agendas",
                newName: "Nome");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "Agendas",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "cpf",
                table: "Agendas",
                newName: "Cpf");

            migrationBuilder.RenameColumn(
                name: "apelido",
                table: "Agendas",
                newName: "Apelido");

            migrationBuilder.AlterColumn<string>(
                name: "Telefone",
                table: "Agendas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Cpf",
                table: "Agendas",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Telefone",
                table: "Agendas",
                newName: "telefone");

            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Agendas",
                newName: "nome");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Agendas",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Cpf",
                table: "Agendas",
                newName: "cpf");

            migrationBuilder.RenameColumn(
                name: "Apelido",
                table: "Agendas",
                newName: "apelido");

            migrationBuilder.AlterColumn<int>(
                name: "telefone",
                table: "Agendas",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "cpf",
                table: "Agendas",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
