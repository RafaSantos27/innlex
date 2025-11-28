using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Pessoas
{
    public enum TipoPerfil
    {
        [EnumName("Usuário")]
        Usuario,
        [EnumName("Cliente")]
        Cliente,
        [EnumName("Contato")]
        Contato
    }
}
