namespace agenda.Dto
{
    public class AgendaCreateDto
    {
        public string Nome { get; set; } = string.Empty;

        public string Apelido { get; set; } = string.Empty;
        public string Cpf { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }
}
