using InnLex.Api.DTOs.Dashboard;
using InnLex.Api.Notification;
using InnLex.Api.Queries;
using InnLex.Data;

namespace InnLex.Api.Services;

/// <summary>
/// Interface para serviço do Dashboard
/// </summary>
public interface IDashboardService
{
    /// <summary>
    /// Obtém todos os dados do dashboard
    /// </summary>
    Task<DashboardGeralDTO> ObterDashboardGeralAsync();
    
    /// <summary>
    /// Obtém apenas as métricas principais
    /// </summary>
    Task<MetricasPrincipaisDTO> ObterMetricasPrincipaisAsync();
}

/// <summary>
/// Implementação do serviço do Dashboard
/// </summary>
public class DashboardService : BaseService, IDashboardService
{
    private readonly IDashboardQueries _dashboardQueries;

    public DashboardService(
        ApplicationDbContext context, 
        INotificator notificator,
        IDashboardQueries dashboardQueries) 
        : base(context, notificator)
    {
        _dashboardQueries = dashboardQueries;
    }

    /// <summary>
    /// Obtém todos os dados do dashboard
    /// </summary>
    public async Task<DashboardGeralDTO> ObterDashboardGeralAsync()
    {
        try
        {
            return await _dashboardQueries.ObterDadosGeraisAsync();
        }
        catch (Exception ex)
        {
            Notify($"Erro ao obter dados do dashboard: {ex.Message}");
            return new DashboardGeralDTO();
        }
    }

    /// <summary>
    /// Obtém apenas as métricas principais
    /// </summary>
    public async Task<MetricasPrincipaisDTO> ObterMetricasPrincipaisAsync()
    {
        try
        {
            return await _dashboardQueries.ObterMetricasPrincipaisAsync();
        }
        catch (Exception ex)
        {
            Notify($"Erro ao obter métricas: {ex.Message}");
            return new MetricasPrincipaisDTO();
        }
    }
}

