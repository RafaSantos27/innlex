using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Agenda
{
    public enum TipoModalidade
    {
        [EnumName("Presencial")]
        Presencial,
        [EnumName("Virtual")]
        Virtual,
        [EnumName("Não Se Aplica")]
        NaoSeAplica
    }
}
