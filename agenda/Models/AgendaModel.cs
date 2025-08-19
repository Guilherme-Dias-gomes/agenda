namespace agenda.Models
{
    public class AgendaModel
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;

        public string Apelido { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public DateOnly dataCadastro { get; set; }

        public DateOnly dataUltimaAlteracao { get; set; }
    }
}
