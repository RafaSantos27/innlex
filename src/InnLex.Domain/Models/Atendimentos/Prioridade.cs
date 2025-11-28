using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Atendimentos
{
    public enum Prioridade
    {
        [EnumName("Baixa")]
        Baixa,
        [EnumName("Média")]
        Media,
        [EnumName("Alta")]
        Alta
    }
}
