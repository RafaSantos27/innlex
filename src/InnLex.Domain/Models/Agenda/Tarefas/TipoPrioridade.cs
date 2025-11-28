using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Agenda.Tarefas
{
    public enum TipoPrioridade
    {
        [EnumName("Baixa")]
        Baixa,
        [EnumName("Média")]
        Media,
        [EnumName("Alta")]
        Alta
    }
}
