using InnLex.Api.DTOs.Dashboard;
using InnLex.Data;
using InnLex.Domain.Models.Atendimentos;
using InnLex.Shared.Extensions;
using Microsoft.EntityFrameworkCore;

namespace InnLex.Api.Queries;

/// <summary>
/// Interface para queries do Dashboard
/// </summary>
public interface IDashboardQueries
{
    /// <summary>
    /// Obtém dados gerais do dashboard
    /// </summary>
    Task<DashboardGeralDTO> ObterDadosGeraisAsync();
    
    /// <summary>
    /// Obtém métricas principais
    /// </summary>
    Task<MetricasPrincipaisDTO> ObterMetricasPrincipaisAsync();
    
    /// <summary>
    /// Obtém casos agrupados por status
    /// </summary>
    Task<List<CasosPorStatusDTO>> ObterCasosPorStatusAsync();
    
    /// <summary>
    /// Obtém atendimentos agrupados por prioridade
    /// </summary>
    Task<List<AtendimentosPorPrioridadeDTO>> ObterAtendimentosPorPrioridadeAsync();
    
    /// <summary>
    /// Obtém próximos compromissos da agenda
    /// </summary>
    Task<List<ProximoCompromissoDTO>> ObterProximosCompromissosAsync(int quantidade = 10);
    
    /// <summary>
    /// Obtém evolução de casos dos últimos meses
    /// </summary>
    Task<List<EvolucaoCasosDTO>> ObterEvolucaoCasosAsync(int meses = 6);
    
    /// <summary>
    /// Obtém evolução de atendimentos dos últimos meses
    /// </summary>
    Task<List<EvolucaoAtendimentosDTO>> ObterEvolucaoAtendimentosAsync(int meses = 6);
}

/// <summary>
/// Implementação das queries do Dashboard
/// </summary>
public class DashboardQueries : IDashboardQueries
{
    private readonly ApplicationDbContext _context;

    public DashboardQueries(ApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Obtém dados gerais do dashboard
    /// </summary>
    public async Task<DashboardGeralDTO> ObterDadosGeraisAsync()
    {
        var dashboard = new DashboardGeralDTO
        {
            Metricas = await ObterMetricasPrincipaisAsync(),
            CasosPorStatus = await ObterCasosPorStatusAsync(),
            AtendimentosPorPrioridade = await ObterAtendimentosPorPrioridadeAsync(),
            ProximosCompromissos = await ObterProximosCompromissosAsync(),
            EvolucaoCasos = await ObterEvolucaoCasosAsync(),
            EvolucaoAtendimentos = await ObterEvolucaoAtendimentosAsync()
        };

        return dashboard;
    }

    /// <summary>
    /// Obtém métricas principais
    /// </summary>
    public async Task<MetricasPrincipaisDTO> ObterMetricasPrincipaisAsync()
    {
        var hoje = DateTime.Now.Date;
        var inicioMes = new DateTime(hoje.Year, hoje.Month, 1);
        var fimSemana = hoje.AddDays(7);

        var metricas = new MetricasPrincipaisDTO
        {
            TotalCasosAtivos = await _context.Caso
                .Where(c => c.Ativo)
                .CountAsync(),

            TotalCasosConcluidos = await _context.Caso
                .Where(c => !c.Ativo)
                .CountAsync(),

            TotalAtendimentosMes = await _context.Atendimento
                .Where(a => a.DataInicio >= inicioMes && a.Ativo)
                .CountAsync(),

            TotalAtendimentosPendentes = await _context.Atendimento
                .Where(a => a.Status == SituacaoAtendimento.EmAndamento && a.Ativo)
                .CountAsync(),

            TotalCompromissosHoje = await ContarCompromissosAsync(hoje, hoje.AddDays(1)),

            TotalCompromissosSemana = await ContarCompromissosAsync(hoje, fimSemana),

            TotalClientesAtivos = await _context.Pessoa
                .Where(p => p.Ativo)
                .CountAsync(),

            TotalPrazosVencendoSemana = await _context.Prazo
                .Where(p => p.DataLimite >= hoje && p.DataLimite <= fimSemana && p.Ativo)
                .CountAsync()
        };

        return metricas;
    }

    /// <summary>
    /// Obtém casos agrupados por status
    /// </summary>
    public async Task<List<CasosPorStatusDTO>> ObterCasosPorStatusAsync()
    {
        var totalCasos = await _context.Caso.Where(c => c.Ativo || !c.Ativo).CountAsync();
        if (totalCasos == 0) return new List<CasosPorStatusDTO>();

        var casosAtivos = await _context.Caso.Where(c => c.Ativo).CountAsync();
        var casosInativos = totalCasos - casosAtivos;

        var casosPorStatus = new List<CasosPorStatusDTO>
        {
            new CasosPorStatusDTO
            {
                Status = "Ativo",
                Quantidade = casosAtivos,
                Percentual = Math.Round((decimal)casosAtivos / totalCasos * 100, 2)
            },
            new CasosPorStatusDTO
            {
                Status = "Encerrado",
                Quantidade = casosInativos,
                Percentual = Math.Round((decimal)casosInativos / totalCasos * 100, 2)
            }
        };

        return casosPorStatus.Where(x => x.Quantidade > 0).OrderByDescending(x => x.Quantidade).ToList();
    }

    /// <summary>
    /// Obtém atendimentos agrupados por prioridade
    /// </summary>
    public async Task<List<AtendimentosPorPrioridadeDTO>> ObterAtendimentosPorPrioridadeAsync()
    {
        var totalAtendimentos = await _context.Atendimento.Where(a => a.Ativo).CountAsync();
            
        if (totalAtendimentos == 0) return new List<AtendimentosPorPrioridadeDTO>();

        var atendimentosPorPrioridade = await _context.Atendimento
            .Where(a => a.Ativo)
            .GroupBy(a => a.Prioridade)
            .Select(g => new AtendimentosPorPrioridadeDTO
            {
                Prioridade = g.Key.ToString(),
                Quantidade = g.Count(),
                Percentual = 0
            })
            .ToListAsync();

        // Calcular percentuais
        foreach (var item in atendimentosPorPrioridade)
        {
            item.Percentual = Math.Round((decimal)item.Quantidade / totalAtendimentos * 100, 2);
        }

        return atendimentosPorPrioridade.OrderByDescending(x => x.Quantidade).ToList();
    }

    /// <summary>
    /// Obtém próximos compromissos da agenda
    /// </summary>
    public async Task<List<ProximoCompromissoDTO>> ObterProximosCompromissosAsync(int quantidade = 10)
    {
        var hoje = DateTime.Now.Date;
        var compromissos = new List<ProximoCompromissoDTO>();

        // Audiências
        var audiencias = await _context.Audiencia
            .Where(a => a.Data >= hoje && a.Ativo)
            .OrderBy(a => a.Data).ThenBy(a => a.HoraInicio)
            .Take(quantidade)
            .Select(a => new ProximoCompromissoDTO
            {
                Id = a.Id,
                Tipo = "Audiência",
                Titulo = a.Titulo,
                DataHora = a.Data.Add(a.HoraInicio.TimeOfDay),
                Caso = a.Caso != null ? a.Caso.Titulo : null,
                Local = a.EnderecoLocal ?? (a.Forum + " - " + a.Sala)
            })
            .ToListAsync();

        compromissos.AddRange(audiencias);

        // Eventos
        var eventos = await _context.Evento
            .Where(e => e.DataInicio >= hoje && e.Ativo)
            .OrderBy(e => e.DataInicio)
            .Take(quantidade)
            .Select(e => new ProximoCompromissoDTO
            {
                Id = e.Id,
                Tipo = "Evento",
                Titulo = e.Titulo,
                DataHora = e.HoraInicio.HasValue ? e.DataInicio.Add(e.HoraInicio.Value.TimeOfDay) : e.DataInicio,
                Caso = e.Caso != null ? e.Caso.Titulo : null,
                Local = e.EnderecoLocal
            })
            .ToListAsync();

        compromissos.AddRange(eventos);

        // Prazos
        var prazos = await _context.Prazo
            .Where(p => p.DataLimite >= hoje && p.Ativo)
            .OrderBy(p => p.DataLimite)
            .Take(quantidade)
            .Select(p => new ProximoCompromissoDTO
            {
                Id = p.Id,
                Tipo = "Prazo",
                Titulo = p.Titulo,
                DataHora = p.DataLimite,
                Caso = p.Caso != null ? p.Caso.Titulo : null,
                Local = null
            })
            .ToListAsync();

        compromissos.AddRange(prazos);

        // Tarefas
        var tarefas = await _context.Tarefa
            .Where(t => t.Data >= hoje && t.Ativo)
            .OrderBy(t => t.Data)
            .Take(quantidade)
            .Select(t => new ProximoCompromissoDTO
            {
                Id = t.Id,
                Tipo = "Tarefa",
                Titulo = t.Descricao,
                DataHora = t.Data,
                Caso = t.Caso != null ? t.Caso.Titulo : null,
                Local = null
            })
            .ToListAsync();

        compromissos.AddRange(tarefas);

        return compromissos
            .OrderBy(c => c.DataHora)
            .Take(quantidade)
            .ToList();
    }

    /// <summary>
    /// Obtém evolução de casos dos últimos meses
    /// </summary>
    public async Task<List<EvolucaoCasosDTO>> ObterEvolucaoCasosAsync(int meses = 6)
    {
        var evolucao = new List<EvolucaoCasosDTO>();

        for (int i = meses; i >= 0; i--)
        {
            var mes = DateTime.Now.AddMonths(-i);
            var primeiroDia = new DateTime(mes.Year, mes.Month, 1);
            var ultimoDia = primeiroDia.AddMonths(1).AddDays(-1);

            var casosNovos = await _context.Caso
                .Where(c => c.CriadoEm >= primeiroDia && c.CriadoEm <= ultimoDia)
                .CountAsync();

            var casosEncerrados = await _context.Caso
                .Where(c => c.AlteradoEm.HasValue &&
                           c.AlteradoEm.Value >= primeiroDia && 
                           c.AlteradoEm.Value <= ultimoDia && 
                           !c.Ativo)
                .CountAsync();

            var casosAtivos = await _context.Caso
                .Where(c => c.CriadoEm <= ultimoDia && c.Ativo)
                .CountAsync();

            evolucao.Add(new EvolucaoCasosDTO
            {
                Periodo = mes.ToString("MMM/yyyy"),
                CasosNovos = casosNovos,
                CasosConcluidos = casosEncerrados,
                CasosAtivos = casosAtivos
            });
        }

        return evolucao;
    }

    /// <summary>
    /// Obtém evolução de atendimentos dos últimos meses
    /// </summary>
    public async Task<List<EvolucaoAtendimentosDTO>> ObterEvolucaoAtendimentosAsync(int meses = 6)
    {
        var evolucao = new List<EvolucaoAtendimentosDTO>();

        for (int i = meses; i >= 0; i--)
        {
            var mes = DateTime.Now.AddMonths(-i);
            var primeiroDia = new DateTime(mes.Year, mes.Month, 1);
            var ultimoDia = primeiroDia.AddMonths(1).AddDays(-1);

            var emAndamento = await _context.Atendimento
                .Where(a => a.DataInicio >= primeiroDia && 
                           a.DataInicio <= ultimoDia && 
                           a.Status == SituacaoAtendimento.EmAndamento)
                .CountAsync();

            var encerrados = await _context.Atendimento
                .Where(a => a.DataInicio >= primeiroDia && 
                           a.DataInicio <= ultimoDia && 
                           a.Status == SituacaoAtendimento.Encerrado)
                .CountAsync();

            evolucao.Add(new EvolucaoAtendimentosDTO
            {
                Periodo = mes.ToString("MMM/yyyy"),
                Realizados = encerrados,
                Agendados = emAndamento,
                Cancelados = 0 // Não existe status cancelado no modelo atual
            });
        }

        return evolucao;
    }

    /// <summary>
    /// Conta compromissos em um período
    /// </summary>
    private async Task<int> ContarCompromissosAsync(DateTime inicio, DateTime fim)
    {
        var audiencias = await _context.Audiencia
            .Where(a => a.Data >= inicio && a.Data < fim && a.Ativo)
            .CountAsync();

        var eventos = await _context.Evento
            .Where(e => e.DataInicio >= inicio && e.DataInicio < fim && e.Ativo)
            .CountAsync();

        var prazos = await _context.Prazo
            .Where(p => p.DataLimite >= inicio && p.DataLimite < fim && p.Ativo)
            .CountAsync();

        var tarefas = await _context.Tarefa
            .Where(t => t.Data >= inicio && t.Data < fim && t.Ativo)
            .CountAsync();

        return audiencias + eventos + prazos + tarefas;
    }
}