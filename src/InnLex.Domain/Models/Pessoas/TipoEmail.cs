using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Pessoas
{
    public enum TipoEmail
    {
        [EnumName("Comercial")]
        Comercial,
        [EnumName("Pessoal")]
        Pessoal
    }
}
