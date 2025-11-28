using InnLex.Api.Dtos.Configuracoes;
using InnLex.Api.Notification;
using InnLex.Data;
using InnLex.Domain.Identity;

namespace InnLex.Api.Queries
{
    public interface IConfiguracaoQueries
    {
        ConfiguracaoDto Get();
    }

    public class ConfiguracaoQueries : BaseQueries, IConfiguracaoQueries
    {
        public ConfiguracaoQueries(
            ApplicationDbContext context,
            INotificator notificator, IAspNetUser user) : base(context, notificator, user) { }

        public ConfiguracaoDto Get()
        {
            var configuracao = _context.Configuracao.First();

            return ConfiguracaoDto.FromModel(configuracao);
        }
    }
}
