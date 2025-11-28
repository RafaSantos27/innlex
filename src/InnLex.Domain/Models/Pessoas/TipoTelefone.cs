using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Pessoas
{
    public enum TipoTelefone
    {
        [EnumName("Celular Comercial")]
        CelularComercial,
        [EnumName("Telefone Comercial")]
        TelefoneComercial,
        [EnumName("Celular Pessoal")]
        CelularPessoal,
        [EnumName("Telefone Pessoal")]
        TelefonePessoal,
        [EnumName("Whatsapp")]
        Whatsapp,
        [EnumName("Outro")]
        Outro
    }
}
