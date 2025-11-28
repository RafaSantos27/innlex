using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Agenda
{
    public enum TipoVinculo
    {
        [EnumName("Caso")]
        Caso,
        [EnumName("Atendimento")]
        Atendimento
    }
}
