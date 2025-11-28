using InnLex.Api.Notification;
using InnLex.Api.Services;
using InnLex.Domain.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InnLex.Api.Controllers;

/// <summary>
/// Controller para operações do Dashboard
/// </summary>
public class DashboardController : MainController
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(
        INotificator notificador, 
        IAspNetUser user,
        IDashboardService dashboardService) 
        : base(notificador, user)
    {
        _dashboardService = dashboardService;
    }

    /// <summary>
    /// Obtém todos os dados do dashboard
    /// </summary>
    /// <returns>Dados completos do dashboard</returns>
    [HttpGet]
    public async Task<ActionResult> Get()
    {
        var dashboard = await _dashboardService.ObterDashboardGeralAsync();
        return CustomResponse(dashboard);
    }

    /// <summary>
    /// Obtém apenas as métricas principais
    /// </summary>
    /// <returns>Métricas principais do dashboard</returns>
    [HttpGet("metricas")]
    public async Task<ActionResult> GetMetricas()
    {
        var metricas = await _dashboardService.ObterMetricasPrincipaisAsync();
        return CustomResponse(metricas);
    }
}
