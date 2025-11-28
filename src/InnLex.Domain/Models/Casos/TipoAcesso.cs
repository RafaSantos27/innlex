using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Casos
{
    public enum TipoAcesso
    {
        [EnumName("Público")]
        Publico,
        [EnumName("Privado")]
        Privado,
        [EnumName("Equipe")]
        Equipe
    }
}
