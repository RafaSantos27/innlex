using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Casos
{
    public enum TipoPolo
    {
        [EnumName("Ativo")]
        Ativo,
        [EnumName("Passivo")]
        Passivo,
        [EnumName("Neutro")]
        Neutro
    }
}
