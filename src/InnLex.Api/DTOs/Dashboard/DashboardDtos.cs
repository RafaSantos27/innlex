namespace InnLex.Api.DTOs.Dashboard;

/// <summary>
/// DTO com dados gerais do dashboard
/// </summary>
public class DashboardGeralDTO
{
    /// <summary>
    /// Métricas principais
    /// </summary>
    public MetricasPrincipaisDTO Metricas { get; set; } = new();
    
    /// <summary>
    /// Casos por status
    /// </summary>
    public List<CasosPorStatusDTO> CasosPorStatus { get; set; } = new();
    
    /// <summary>
    /// Atendimentos por prioridade
    /// </summary>
    public List<AtendimentosPorPrioridadeDTO> AtendimentosPorPrioridade { get; set; } = new();
    
    /// <summary>
    /// Próximos compromissos da agenda
    /// </summary>
    public List<ProximoCompromissoDTO> ProximosCompromissos { get; set; } = new();
    
    /// <summary>
    /// Evolução de casos por mês
    /// </summary>
    public List<EvolucaoCasosDTO> EvolucaoCasos { get; set; } = new();
    
    /// <summary>
    /// Evolução de atendimentos por mês
    /// </summary>
    public List<EvolucaoAtendimentosDTO> EvolucaoAtendimentos { get; set; } = new();
}

/// <summary>
/// DTO com métricas principais do sistema
/// </summary>
public class MetricasPrincipaisDTO
{
    /// <summary>
    /// Total de casos ativos
    /// </summary>
    public int TotalCasosAtivos { get; set; }
    
    /// <summary>
    /// Total de casos concluídos
    /// </summary>
    public int TotalCasosConcluidos { get; set; }
    
    /// <summary>
    /// Total de atendimentos do mês
    /// </summary>
    public int TotalAtendimentosMes { get; set; }
    
    /// <summary>
    /// Total de atendimentos pendentes
    /// </summary>
    public int TotalAtendimentosPendentes { get; set; }
    
    /// <summary>
    /// Total de compromissos hoje
    /// </summary>
    public int TotalCompromissosHoje { get; set; }
    
    /// <summary>
    /// Total de compromissos esta semana
    /// </summary>
    public int TotalCompromissosSemana { get; set; }
    
    /// <summary>
    /// Total de clientes ativos
    /// </summary>
    public int TotalClientesAtivos { get; set; }
    
    /// <summary>
    /// Total de prazos vencendo esta semana
    /// </summary>
    public int TotalPrazosVencendoSemana { get; set; }
}

/// <summary>
/// DTO para casos agrupados por status
/// </summary>
public class CasosPorStatusDTO
{
    /// <summary>
    /// Nome do status
    /// </summary>
    public string Status { get; set; } = string.Empty;
    
    /// <summary>
    /// Quantidade de casos
    /// </summary>
    public int Quantidade { get; set; }
    
    /// <summary>
    /// Percentual do total
    /// </summary>
    public decimal Percentual { get; set; }
}

/// <summary>
/// DTO para atendimentos agrupados por prioridade
/// </summary>
public class AtendimentosPorPrioridadeDTO
{
    /// <summary>
    /// Nome da prioridade
    /// </summary>
    public string Prioridade { get; set; } = string.Empty;
    
    /// <summary>
    /// Quantidade de atendimentos
    /// </summary>
    public int Quantidade { get; set; }
    
    /// <summary>
    /// Percentual do total
    /// </summary>
    public decimal Percentual { get; set; }
}

/// <summary>
/// DTO para próximos compromissos da agenda
/// </summary>
public class ProximoCompromissoDTO
{
    /// <summary>
    /// Identificador
    /// </summary>
    public Guid Id { get; set; }
    
    /// <summary>
    /// Tipo do compromisso (Audiência, Evento, Prazo, Tarefa)
    /// </summary>
    public string Tipo { get; set; } = string.Empty;
    
    /// <summary>
    /// Título do compromisso
    /// </summary>
    public string Titulo { get; set; } = string.Empty;
    
    /// <summary>
    /// Data e hora do compromisso
    /// </summary>
    public DateTime DataHora { get; set; }
    
    /// <summary>
    /// Caso relacionado
    /// </summary>
    public string? Caso { get; set; }
    
    /// <summary>
    /// Local (para audiências)
    /// </summary>
    public string? Local { get; set; }
}

/// <summary>
/// DTO para evolução de casos por período
/// </summary>
public class EvolucaoCasosDTO
{
    /// <summary>
    /// Período (mês/ano)
    /// </summary>
    public string Periodo { get; set; } = string.Empty;
    
    /// <summary>
    /// Casos novos
    /// </summary>
    public int CasosNovos { get; set; }
    
    /// <summary>
    /// Casos concluídos
    /// </summary>
    public int CasosConcluidos { get; set; }
    
    /// <summary>
    /// Casos ativos
    /// </summary>
    public int CasosAtivos { get; set; }
}

/// <summary>
/// DTO para evolução de atendimentos por período
/// </summary>
public class EvolucaoAtendimentosDTO
{
    /// <summary>
    /// Período (mês/ano)
    /// </summary>
    public string Periodo { get; set; } = string.Empty;
    
    /// <summary>
    /// Atendimentos realizados
    /// </summary>
    public int Realizados { get; set; }
    
    /// <summary>
    /// Atendimentos agendados
    /// </summary>
    public int Agendados { get; set; }
    
    /// <summary>
    /// Atendimentos cancelados
    /// </summary>
    public int Cancelados { get; set; }
}

