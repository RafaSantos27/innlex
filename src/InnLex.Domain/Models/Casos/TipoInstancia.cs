using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Casos
{
    public enum TipoInstancia
    {
        [EnumName("Primeiro Grau")]
        PrimerioGrau,
        [EnumName("Segundo Grau")]
        SegundoGrau,
        [EnumName("Superior")]
        Superior,
        [EnumName("Supremo")]
        Supremo,
        [EnumName("Outra")]
        Outra
    }
}
