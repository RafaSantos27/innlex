using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Pessoas
{
    public enum TipoEndereco
    {
        [EnumName("Residencial")]
        Residencial,
        [EnumName("Comercial")]
        Comercial
    }
}
