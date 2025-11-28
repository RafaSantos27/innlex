using InnLex.Api.Notification;
using InnLex.Api.ViewModels.Configuracoes;
using InnLex.Data;
using InnLex.Shared.StringResources;

namespace InnLex.Api.Services
{
    public interface IConfiguracaoService
    {
        void Update(UpdateConfiguracaoViewModel viewModel);
    }

    public class ConfiguracaoService : BaseService, IConfiguracaoService
    {
        public ConfiguracaoService( ApplicationDbContext context, INotificator notificator) : base(context, notificator) { }

        public void Update(UpdateConfiguracaoViewModel viewModel)
        {
            var configuracao = _context.Configuracao.FirstOrDefault();
            var update = true;

            if (configuracao == null)
            {
                configuracao = new();
                update = false;
            }

            var atualizar = configuracao.AtualizarInformacoes(
                viewModel.SmtpServidor,
                viewModel.SmtpPorta,
                viewModel.SmtpUsuario,
                viewModel.SmtpSenha,
                viewModel.SmtpSsl,
                viewModel.FromNome,
                viewModel.FromEmail,
                string.Empty,
                viewModel.NomeEmpresa,
                viewModel.RazaoSocial,
                viewModel.Cnpj,
                viewModel.Endereco,
                viewModel.Telefone,
                viewModel.Email,
                viewModel.Site,
                viewModel.Whatsapp);

            if (!ExecuteValidation(atualizar)) return;

            if (update)
                _context.Configuracao.Update(configuracao);
            else
                _context.Configuracao.Add(configuracao);


            if (!(_context.SaveChanges() > 0))
                Notify(ContextStrings.RecordNotUpdated);

            return;
        }
    }
}
