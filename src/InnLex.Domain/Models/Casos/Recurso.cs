using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Casos
{
    public enum Recurso
    {
        [EnumName("Processos e Casos")]
        ProcessosCasos,
        [EnumName("Publicação")]
        Publicacao,
        [EnumName("Tarefa")]
        Tarefa,
        [EnumName("Evento")]
        Evento
    }
}
