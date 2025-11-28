using Microsoft.AspNetCore.Authorization;
using InnLex.Emails;
using InnLex.Api.Notification;
using InnLex.Api.Services;
using InnLex.Api.Queries;
using InnLex.Domain.Identity.Permissions;
using InnLex.Domain.Identity;

namespace InnLex.Api.Configs
{
	public static class RegisterServicesDependencies
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
            services.AddScoped<IContaService, ContaService>();
            services.AddScoped<IAspNetUser, AspNetUser>();

            services.AddScoped<INotificator, Notificator>();
            services.AddTransient<IEmailRender, EmailRender>();
            services.AddTransient<ISendEmail, SendEmail>();
            services.AddTransient<IFileService, FileService>();

		#region Queries

		services.AddScoped<ICasoQueries, CasoQueries>();
		services.AddScoped<IConfiguracaoQueries, ConfiguracaoQueries>();
            services.AddScoped<IContaQueries, ContaQueries>();
            services.AddScoped<IPessoaQueries, PessoaQueries>();
            services.AddScoped<IAtendimentoQueries, AtendimentoQueries>();
		services.AddScoped<IAgendaQueries, AgendaQueries>();
		services.AddScoped<IDashboardQueries, DashboardQueries>();

		#endregion

		#region Services

		services.AddScoped<ICasoService, CasoService>();
		services.AddScoped<IConfiguracaoService, ConfiguracaoService>();
            services.AddScoped<IPessoaService, PessoaService>();
            services.AddScoped<IAgendaService, AgendaService>();
            services.AddScoped<IAtendimentoService, AtendimentoService>();
		services.AddScoped<IDashboardService, DashboardService>();

            #endregion

            return services;
        }
    }
}
