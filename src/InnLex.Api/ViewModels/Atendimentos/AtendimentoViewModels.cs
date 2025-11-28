using InnLex.Domain.Models.Atendimentos;

namespace InnLex.Api.ViewModels.Atendimentos
{
    public class AddAtendimentoViewModel
    {
        public List<AutocompleteViewModel> Clientes = new();
        public string Assunto { get; set; } = string.Empty;
        public AutocompleteViewModel? Caso { get; set; }
        public string Anotacao { get; set; } = string.Empty;
        public bool Privado { get; set; }
        public Prioridade Prioridade { get; set; }
    }

    public class UpdateAtendimentoViewModel : AddAtendimentoViewModel
    {
        public Guid Id { get; set; }

        public DateTime DataInicio { get; set; }

        public Guid Responsavel { get; set; }

        public new List<AutocompleteViewModel> Clientes = new();
    }

    public class AddAnotacaoViewModel
    {
        public Guid AtendimentoId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public bool Privado { get; set; }
    }

    public class UpdateAnotacaoViewModel : AddAnotacaoViewModel
    {
        public Guid Id { get; set; }
    }
}
