using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Pessoas
{
    public enum TipoPessoa
    {
        [EnumName("Física")]
        Fisica,
        [EnumName("Jurídica")]
        Juridica
    }
}
