namespace InnLex.Api.Dtos
{
    public class AutocompleteBuscaDto
	{
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public object? Dados { get; set; } = null;
    }
}
