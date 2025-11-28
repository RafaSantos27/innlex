using InnLex.Shared.Attributes;

namespace InnLex.Domain.Models.Agenda
{
    public enum TipoRecorrencia
    {
        [EnumName("Repetir todos os dias")]
        TodoDia,
        [EnumName("Repetir de segunda a sexta")]
        SegundaSexta,
        [EnumName("Repetir toda semana")]
        TodaSemana,
        [EnumName("Repetir todo mês")]
        TodoMes,
        [EnumName("Repetir todo ano")]
        TodoAno
    }
}
