using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Pessoas
{
    public enum TipoContaBancaria
    {
        [EnumName("Corrente")]
        Corrente,
        [EnumName("Poupança")]
        Poupanca
    }
}
