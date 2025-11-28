using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Atendimentos
{
    public enum SituacaoAtendimento
    {
        [EnumName("Em Andamento")]
        EmAndamento,
        [EnumName("Encerado")]
        Encerrado
    }
}
